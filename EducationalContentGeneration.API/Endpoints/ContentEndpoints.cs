using EducationalContentGeneration.API.Services;
using EducationalContentGeneration.Core.Models;

namespace EducationalContentGeneration.API.Endpoints
{
    public static class ContentEndpoints
    {
        public static void MapContentEndpoints(this WebApplication app)
        {
            app.MapPost("/api/content/generate", async Task<IResult> (ContentGenerationRequest request, KernelService kernelService) => 
               {
                   if (request == null) return Results.BadRequest("Invalid request");

                   var result = await kernelService.GenerateContentAsync(request);
                return Results.Ok(result);
            })
            .WithName("GenerateContent");

            app.MapPost("/api/content/prompt", async Task<IResult> (PromptRequest request, PromptProcessingService promptService) =>
            {
                var result = await promptService.ProcessPromptAsync(request.Prompt);
                return Results.Ok(result);
            }) 
            .WithName("GeneratePrompt");
        }
    }
}
