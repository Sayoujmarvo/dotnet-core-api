using AIRequirementsEngineer.Web.Models;

namespace AIRequirementsEngineer.Web.Services;

public interface IArtifactGeneratorService
{
    Task<GenerationResult> GenerateAllArtifactsAsync(string documentContent);
}

public class ArtifactGeneratorService : IArtifactGeneratorService
{
    private readonly IMockAiService _aiService;
    private readonly ITraceabilityService _traceabilityService;
    private readonly ILogger<ArtifactGeneratorService> _logger;

    public ArtifactGeneratorService(
        IMockAiService aiService,
        ITraceabilityService traceabilityService,
        ILogger<ArtifactGeneratorService> logger)
    {
        _aiService = aiService;
        _traceabilityService = traceabilityService;
        _logger = logger;
    }

    public async Task<GenerationResult> GenerateAllArtifactsAsync(string documentContent)
    {
        _logger.LogInformation("Starting artifact generation pipeline");
        var result = new GenerationResult
        {
            DocumentContent = documentContent,
            Status = "Generating"
        };

        try
        {
            // Step 1: Extract requirements
            _logger.LogInformation("Step 1: Extracting requirements");
            result.ExtractedRequirements = await _aiService.ExtractRequirementsAsync(documentContent);
            _logger.LogInformation("Extracted {count} requirements", result.ExtractedRequirements.Count);

            // Step 2: Generate PRD
            _logger.LogInformation("Step 2: Generating PRD");
            result.Prd = await _aiService.GeneratePrdAsync(result.ExtractedRequirements);
            _logger.LogInformation("PRD generated");

            // Step 3: Generate Epics
            _logger.LogInformation("Step 3: Generating Epics");
            result.Epics = await _aiService.GenerateEpicsAsync(result.Prd, result.ExtractedRequirements);
            _logger.LogInformation("Generated {count} epics", result.Epics.Count);

            // Step 4: Generate User Stories
            _logger.LogInformation("Step 4: Generating User Stories");
            result.UserStories = await _aiService.GenerateUserStoriesAsync(result.Epics, result.ExtractedRequirements);
            _logger.LogInformation("Generated {count} user stories", result.UserStories.Count);

            // Step 5: Generate Test Cases
            _logger.LogInformation("Step 5: Generating Test Cases");
            result.TestCases = await _aiService.GenerateTestCasesAsync(result.UserStories);
            _logger.LogInformation("Generated {count} test cases", result.TestCases.Count);

            // Step 6: Build Traceability Matrix
            _logger.LogInformation("Step 6: Building Traceability Matrix");
            result.TraceabilityMatrix = _traceabilityService.BuildTraceabilityMatrix(
                result.ExtractedRequirements,
                result.Epics,
                result.UserStories,
                result.TestCases);

            // Calculate metrics
            result.RequirementCount = result.ExtractedRequirements.Count;
            result.TestCaseCount = result.TestCases.Count;
            result.CoveragePercentage = result.TraceabilityMatrix?.AverageCoveragePercentage ?? 0;

            result.Status = "Completed";
            _logger.LogInformation("Artifact generation completed successfully");

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during artifact generation");
            result.Status = "Failed";
            throw;
        }
    }
}
