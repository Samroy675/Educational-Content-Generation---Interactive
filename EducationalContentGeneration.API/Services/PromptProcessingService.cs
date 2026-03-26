using EducationalContentGeneration.Core.Models;

namespace EducationalContentGeneration.API.Services
{
    public class PromptProcessingService
    {
        private readonly GuardrailService _guardrailService;
        private readonly KernelService _kernelService;

        public PromptProcessingService(
            GuardrailService guardrailService,
            KernelService kernelService)
        {
            _guardrailService = guardrailService;
            _kernelService = kernelService;
        }

        public async Task<PromptResponse> ProcessPromptAsync(string prompt)
        {
            if (string.IsNullOrWhiteSpace(prompt))
            {
                return new PromptResponse
                {
                    Message = "Prompt cannot be empty"
                };
            }

            var score = await _guardrailService.GetPromptScoreAsync(prompt);

            if (score < 6)
            {
                return new PromptResponse
                {
                    Message = "Sorry, I can only assist with educational content."
                };
            }

            try
            {
                var result = await _kernelService.GeneratePromptContentAsync(prompt);

                if (result == null || string.IsNullOrWhiteSpace(result.Message))
                {
                    return new PromptResponse
                    {
                        Message = "Unable to process the prompt."
                    };
                }

                return result;
            }
            catch
            {
                return new PromptResponse
                {
                    Message = "Something went wrong while processing your prompt."
                };
            }
        }
    }
}
