using Microsoft.AspNetCore.SignalR.Client;

namespace EducationalContentGeneration.UI.Services
{
    public class StreamingService 
    {
        private HubConnection? _hubConnection;

        public async Task InitializeAsync()
        {
            if (_hubConnection != null) return;

            _hubConnection = new HubConnectionBuilder()
                 .WithUrl("http://localhost:45581/contentHub")
                 .WithAutomaticReconnect()
                 .Build();
            await _hubConnection.StartAsync();
        }

        public void On<T>(string eventName, Action<T> handler) 
        {
            _hubConnection?.On(eventName, handler); 
        }

        public void OnCompleted(Action handler) 
        {
            _hubConnection?.On("StreamCompleted", handler); 
        } 

        public void Remove(string eventName)
        {
            _hubConnection?.Remove(eventName);
        }

        public async Task SendPromptAsync(string prompt)
        {
            if (_hubConnection == null) throw new InvalidOperationException("StreamingService not initialized");
            if (_hubConnection.State != HubConnectionState.Connected) await _hubConnection.StartAsync();
            await _hubConnection.SendAsync("StreamPrompt", prompt);
        }

        public async Task SendAsync(string method, object data)
        {
            if(_hubConnection == null) throw new InvalidOperationException("StreamingService not initialized");
            if (_hubConnection.State != HubConnectionState.Connected) await _hubConnection.StartAsync();
            await _hubConnection.SendAsync(method, data);
        }
    }
}
