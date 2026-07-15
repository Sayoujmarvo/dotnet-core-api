using Microsoft.AspNetCore.Mvc;

namespace AIRequirementsEngineer.Web.Controllers;

public class GeneratorController : Controller
{
    private readonly IDocumentParserService _parserService;
    private readonly IArtifactGeneratorService _generatorService;
    private readonly IExportService _exportService;
    private readonly ILogger<GeneratorController> _logger;

    public GeneratorController(
        IDocumentParserService parserService,
        IArtifactGeneratorService generatorService,
        IExportService exportService,
        ILogger<GeneratorController> logger)
    {
        _parserService = parserService;
        _generatorService = generatorService;
        _exportService = exportService;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost("generator/upload")]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("File is required");
        }

        try
        {
            _logger.LogInformation("Processing uploaded file: {FileName}", file.FileName);

            // Step 1: Parse document
            var content = await _parserService.ParseDocumentAsync(file);

            // Step 2: Generate artifacts
            var result = await _generatorService.GenerateAllArtifactsAsync(content);
            result.DocumentName = file.FileName;

            // Store result in session for export
            HttpContext.Session.SetString("LastGenerationId", result.ExecutionId);
            HttpContext.Session.SetString("LastGenerationJson", System.Text.Json.JsonSerializer.Serialize(result));

            return Json(new
            {
                success = true,
                executionId = result.ExecutionId,
                summary = new
                {
                    requirementCount = result.RequirementCount,
                    epicCount = result.Epics.Count,
                    storyCount = result.UserStories.Count,
                    testCaseCount = result.TestCaseCount,
                    coverage = result.CoveragePercentage,
                    status = result.Status
                }
            });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Invalid document: {Message}", ex.Message);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing document");
            return StatusCode(500, "Error processing document");
        }
    }

    [HttpGet("generator/results/{executionId}")]
    public async Task<IActionResult> Results(string executionId)
    {
        try
        {
            var jsonData = HttpContext.Session.GetString("LastGenerationJson");
            if (string.IsNullOrEmpty(jsonData))
            {
                return NotFound("No generation results found");
            }

            var result = System.Text.Json.JsonSerializer.Deserialize<GenerationResult>(jsonData);
            return View(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving results");
            return StatusCode(500, "Error retrieving results");
        }
    }

    [HttpPost("generator/export")]
    public async Task<IActionResult> Export(string format)
    {
        try
        {
            var jsonData = HttpContext.Session.GetString("LastGenerationJson");
            if (string.IsNullOrEmpty(jsonData))
            {
                return BadRequest("No generation results found");
            }

            var result = System.Text.Json.JsonSerializer.Deserialize<GenerationResult>(jsonData);

            return format.ToLower() switch
            {
                "markdown" => await ExportMarkdown(result),
                "excel" => await ExportExcel(result),
                _ => BadRequest("Unsupported format")
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error exporting results");
            return StatusCode(500, "Error exporting results");
        }
    }

    private async Task<IActionResult> ExportMarkdown(GenerationResult result)
    {
        var markdown = await _exportService.ExportAsMarkdownAsync(result);
        var fileName = $"Requirements_{result.ExecutionId}_{DateTime.Now:yyyyMMdd_HHmmss}.md";

        return File(
            System.Text.Encoding.UTF8.GetBytes(markdown),
            "text/markdown",
            fileName);
    }

    private async Task<IActionResult> ExportExcel(GenerationResult result)
    {
        var excel = await _exportService.ExportAsExcelAsync(result);
        var fileName = $"Requirements_{result.ExecutionId}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

        return File(
            excel,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            fileName);
    }

    [HttpPost("generator/export-json")]
    public IActionResult ExportJson()
    {
        try
        {
            var jsonData = HttpContext.Session.GetString("LastGenerationJson");
            if (string.IsNullOrEmpty(jsonData))
            {
                return BadRequest("No generation results found");
            }

            var fileName = $"Requirements_{DateTime.Now:yyyyMMdd_HHmmss}.json";
            return File(
                System.Text.Encoding.UTF8.GetBytes(jsonData),
                "application/json",
                fileName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error exporting JSON");
            return StatusCode(500, "Error exporting JSON");
        }
    }
}
