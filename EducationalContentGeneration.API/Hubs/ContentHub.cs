using EducationalContentGeneration.API.Services;
using EducationalContentGeneration.Core.Enums;
using EducationalContentGeneration.Core.Models;
using Microsoft.AspNetCore.SignalR;
using System.Text.Json;

namespace EducationalContentGeneration.API.Hubs
{
    public class ContentHub : Hub
    {
        private readonly KernelService _kernelService;
        private readonly PromptProcessingService _promptService;

        public ContentHub(KernelService kernelService, PromptProcessingService promptService)
        {
            _kernelService = kernelService;
            _promptService = promptService;
        }

        public async Task StreamPrompt(string prompt)
        {
            try
            {
                var response = await _promptService.ProcessPromptAsync(prompt);
                var text = response.Message;
                foreach (var ch in text)
                {
                    await Clients.Caller.SendAsync("ReceiveChunk", ch.ToString());
                    await Task.Delay(3);
                }
                await Clients.Caller.SendAsync("StreamCompleted");
            }
            catch(Exception ex) 
            {
                await Clients.Caller.SendAsync("ReceiveChunk", $"⚠️ Error occurred: {ex.Message}");
            }
        }

        public async Task StreamContent(ContentGenerationRequest request)
        {
            try
            {
                int count = request.NumberOfQuestions ?? 5;
                var result = await _kernelService.GenerateContentAsync(request);

                switch (request.ContentType)
                {
                    case ContentGenerationType.Mcq:
                        var mcq = (McqResponse)result;
                        await StreamItems(mcq.Questions);
                        break;

                    case ContentGenerationType.ShortAnswer:
                        var shortAnswer = (ShortAnswerResponse)result;
                        await StreamItems(shortAnswer.Questions);
                        break;

                    case ContentGenerationType.LongAnswer:
                        var longAnswer = (LongAnswerResponse)result;
                        await StreamItems(longAnswer.Questions);
                        break;

                    case ContentGenerationType.QuestionPaper:
                        var qp = (QuestionPaperResponse)result;
                        await StreamQuestionPaper(qp);
                        break;
                }
            }
            catch
            {
                await Clients.Caller.SendAsync("ReceiveQuestion", "⚠️ Error occurred");
            }
        }

        private async Task StreamItems<T>(IEnumerable<T> items)
        {
            foreach(var item in items)
            {
                var json = JsonSerializer.Serialize(item);
                await Clients.Caller.SendAsync("ReceiveQuestion", json);
                await Task.Delay(150);
            }

            await Clients.Caller.SendAsync("StreamCompleted");
        }

        private async Task StreamQuestionPaper(QuestionPaperResponse qp)
        {
            await Clients.Caller.SendAsync("ReceiveExamInfo", qp.ExamInfo);

            foreach(var mcq in qp.Sections.Mcq)
            {
                await Clients.Caller.SendAsync("ReceiveMcq", mcq);
                await Task.Delay(120);
            }

            foreach(var sa in qp.Sections.ShortAnswers)
            {
                await Clients.Caller.SendAsync("ReceiveShortAnswer", sa);
                await Task.Delay(120);
            }

            foreach(var la in qp.Sections.LongAnswers)
            {
                await Clients.Caller.SendAsync("ReceiveLongAnswer", la);
                await Task.Delay(120);
            }

            await Clients.Caller.SendAsync("StreamCompleted");
        }
    }
}
