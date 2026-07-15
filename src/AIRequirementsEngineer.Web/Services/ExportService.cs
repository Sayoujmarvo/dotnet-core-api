using System.Text;
using AIRequirementsEngineer.Web.Models;
using ClosedXML.Excel;

namespace AIRequirementsEngineer.Web.Services;

public interface IExportService
{
    Task<string> ExportAsMarkdownAsync(GenerationResult result);
    Task<byte[]> ExportAsExcelAsync(GenerationResult result);
}

public class ExportService : IExportService
{
    private readonly ILogger<ExportService> _logger;

    public ExportService(ILogger<ExportService> logger)
    {
        _logger = logger;
    }

    public async Task<string> ExportAsMarkdownAsync(GenerationResult result)
    {
        _logger.LogInformation("Exporting to Markdown format");

        var sb = new StringBuilder();

        // Header
        sb.AppendLine("# Generated Requirements Engineering Artifacts");
        sb.AppendLine();
        sb.AppendLine($"**Generated:** {result.GeneratedAt:g}");
        sb.AppendLine($"**Execution ID:** {result.ExecutionId}");
        sb.AppendLine();

        // Summary
        sb.AppendLine("## Summary Statistics");
        sb.AppendLine();
        sb.AppendLine($"| Metric | Count |");
        sb.AppendLine("|--------|-------|");
        sb.AppendLine($"| Requirements Extracted | {result.RequirementCount} |");
        sb.AppendLine($"| Epics Generated | {result.Epics.Count} |");
        sb.AppendLine($"| User Stories Generated | {result.UserStories.Count} |");
        sb.AppendLine($"| Test Cases Generated | {result.TestCaseCount} |");
        sb.AppendLine($"| Coverage Percentage | {result.CoveragePercentage:F2}% |");
        sb.AppendLine();

        // Requirements
        sb.AppendLine("## Extracted Requirements");
        sb.AppendLine();
        foreach (var req in result.ExtractedRequirements)
        {
            sb.AppendLine($"### {req.RequirementId}: {req.Description}");
            sb.AppendLine();
            sb.AppendLine($"- **Category:** {req.Category}");
            sb.AppendLine($"- **Priority:** {req.Priority}");
            sb.AppendLine($"- **Business Value:** {req.BusinessValue}");
            sb.AppendLine($"- **User Roles:** {string.Join(", ", req.UserRoles)}");
            sb.AppendLine();
        }

        // Epics
        sb.AppendLine("## Generated Epics");
        sb.AppendLine();
        foreach (var epic in result.Epics)
        {
            sb.AppendLine($"### {epic.EpicId}: {epic.Title}");
            sb.AppendLine();
            sb.AppendLine(epic.Description);
            sb.AppendLine();
            sb.AppendLine($"- **Business Value:** {epic.BusinessValue}");
            sb.AppendLine($"- **Story Points:** {epic.EstimatedStoryPoints}");
            sb.AppendLine($"- **User Roles:** {string.Join(", ", epic.UserRoles)}");
            sb.AppendLine();
        }

        // User Stories
        sb.AppendLine("## Generated User Stories");
        sb.AppendLine();
        foreach (var story in result.UserStories)
        {
            sb.AppendLine($"### {story.StoryId}: {story.Title}");
            sb.AppendLine();
            sb.AppendLine($"**As a** {story.AsA}  ");
            sb.AppendLine($"**I want to** {story.IWant}  ");
            sb.AppendLine($"**So that** {story.SoThat}");
            sb.AppendLine();
            sb.AppendLine($"- **Story Points:** {story.StoryPoints}");
            sb.AppendLine($"- **Priority:** {story.Priority}");
            sb.AppendLine();

            if (story.AcceptanceCriteria.Any())
            {
                sb.AppendLine("#### Acceptance Criteria");
                sb.AppendLine();
                foreach (var ac in story.AcceptanceCriteria)
                {
                    sb.AppendLine($"**{ac.AcId}:**");
                    sb.AppendLine($"- **Given:** {ac.Given}");
                    sb.AppendLine($"- **When:** {ac.When}");
                    sb.AppendLine($"- **Then:** {ac.Then}");
                    if (!string.IsNullOrEmpty(ac.PerformanceSla))
                    {
                        sb.AppendLine($"- **SLA:** {ac.PerformanceSla}");
                    }
                    sb.AppendLine();
                }
            }
        }

        // Test Cases
        sb.AppendLine("## Generated Test Cases");
        sb.AppendLine();
        foreach (var tc in result.TestCases)
        {
            sb.AppendLine($"### {tc.TestId}: {tc.Title}");
            sb.AppendLine();
            sb.AppendLine($"- **Type:** {tc.Type}");
            sb.AppendLine($"- **Priority:** {tc.Priority}");
            sb.AppendLine($"- **Linked AC:** {tc.LinkedAcId}");
            sb.AppendLine($"- **Expected Result:** {tc.ExpectedResult}");
            sb.AppendLine($"- **Test Data:** {tc.TestData}");
            sb.AppendLine();

            if (tc.Steps.Any())
            {
                sb.AppendLine("#### Steps");
                sb.AppendLine();
                foreach (var step in tc.Steps.OrderBy(s => s.StepNumber))
                {
                    sb.AppendLine($"{step.StepNumber}. {step.Action} → {step.ExpectedResult}");
                }
                sb.AppendLine();
            }
        }

        // Traceability Matrix
        if (result.TraceabilityMatrix != null && result.TraceabilityMatrix.Links.Any())
        {
            sb.AppendLine("## Traceability Matrix");
            sb.AppendLine();
            sb.AppendLine($"**Average Coverage:** {result.TraceabilityMatrix.AverageCoveragePercentage:F2}%");
            sb.AppendLine();

            sb.AppendLine("| Requirement | Epics | User Stories | Test Cases | Coverage |");
            sb.AppendLine("|-------------|-------|--------------|------------|----------|");

            foreach (var link in result.TraceabilityMatrix.Links)
            {
                var epics = string.Join(", ", link.LinkedEpicIds.Take(2));
                var stories = string.Join(", ", link.LinkedUserStoryIds.Take(2));
                var tests = string.Join(", ", link.LinkedTestCaseIds.Take(2));

                sb.AppendLine($"| {link.RequirementId} | {epics} | {stories} | {tests} | {link.CoveragePercentage:F0}% |");
            }
            sb.AppendLine();
        }

        return await Task.FromResult(sb.ToString());
    }

    public async Task<byte[]> ExportAsExcelAsync(GenerationResult result)
    {
        _logger.LogInformation("Exporting to Excel format");

        using (var workbook = new XLWorkbook())
        {
            // Summary Sheet
            var summarySheet = workbook.Worksheets.Add("Summary");
            summarySheet.Cell("A1").Value = "Artifact Generation Summary";
            summarySheet.Cell("A1").Style.Font.Bold = true;
            summarySheet.Cell("A2").Value = "Generated";
            summarySheet.Cell("B2").Value = result.GeneratedAt;
            summarySheet.Cell("A3").Value = "Execution ID";
            summarySheet.Cell("B3").Value = result.ExecutionId;
            summarySheet.Cell("A4").Value = "Status";
            summarySheet.Cell("B4").Value = result.Status;

            summarySheet.Cell("A6").Value = "Metric";
            summarySheet.Cell("B6").Value = "Count";
            summarySheet.Cell("A6").Style.Font.Bold = true;
            summarySheet.Cell("B6").Style.Font.Bold = true;

            int row = 7;
            summarySheet.Cell($"A{row}").Value = "Requirements";
            summarySheet.Cell($"B{row}").Value = result.RequirementCount;
            row++;
            summarySheet.Cell($"A{row}").Value = "Epics";
            summarySheet.Cell($"B{row}").Value = result.Epics.Count;
            row++;
            summarySheet.Cell($"A{row}").Value = "User Stories";
            summarySheet.Cell($"B{row}").Value = result.UserStories.Count;
            row++;
            summarySheet.Cell($"A{row}").Value = "Test Cases";
            summarySheet.Cell($"B{row}").Value = result.TestCaseCount;
            row++;
            summarySheet.Cell($"A{row}").Value = "Coverage %";
            summarySheet.Cell($"B{row}").Value = result.CoveragePercentage;

            summarySheet.Columns().AdjustToContents();

            // Requirements Sheet
            var reqSheet = workbook.Worksheets.Add("Requirements");
            AddRequirementsSheet(reqSheet, result.ExtractedRequirements);

            // Epics Sheet
            var epicsSheet = workbook.Worksheets.Add("Epics");
            AddEpicsSheet(epicsSheet, result.Epics);

            // User Stories Sheet
            var storiesSheet = workbook.Worksheets.Add("User Stories");
            AddUserStoriesSheet(storiesSheet, result.UserStories);

            // Test Cases Sheet
            var testsSheet = workbook.Worksheets.Add("Test Cases");
            AddTestCasesSheet(testsSheet, result.TestCases);

            // Traceability Sheet
            if (result.TraceabilityMatrix != null && result.TraceabilityMatrix.Links.Any())
            {
                var traceSheet = workbook.Worksheets.Add("Traceability");
                AddTraceabilitySheet(traceSheet, result.TraceabilityMatrix);
            }

            using (var ms = new MemoryStream())
            {
                workbook.SaveAs(ms);
                return ms.ToArray();
            }
        }
    }

    private void AddRequirementsSheet(IXLWorksheet sheet, List<Requirement> requirements)
    {
        int row = 1;
        sheet.Cell($"A{row}").Value = "ID";
        sheet.Cell($"B{row}").Value = "Description";
        sheet.Cell($"C{row}").Value = "Category";
        sheet.Cell($"D{row}").Value = "Priority";
        sheet.Cell($"E{row}").Value = "Business Value";

        var headerRow = sheet.Row(row);
        headerRow.Style.Font.Bold = true;
        headerRow.Style.Fill.BackgroundColor = XLColor.LightGray;

        foreach (var req in requirements)
        {
            row++;
            sheet.Cell($"A{row}").Value = req.RequirementId;
            sheet.Cell($"B{row}").Value = req.Description;
            sheet.Cell($"C{row}").Value = req.Category;
            sheet.Cell($"D{row}").Value = req.Priority;
            sheet.Cell($"E{row}").Value = req.BusinessValue;
        }

        sheet.Columns().AdjustToContents();
    }

    private void AddEpicsSheet(IXLWorksheet sheet, List<Epic> epics)
    {
        int row = 1;
        sheet.Cell($"A{row}").Value = "ID";
        sheet.Cell($"B{row}").Value = "Title";
        sheet.Cell($"C{row}").Value = "Description";
        sheet.Cell($"D{row}").Value = "Story Points";
        sheet.Cell($"E{row}").Value = "Business Value";

        var headerRow = sheet.Row(row);
        headerRow.Style.Font.Bold = true;
        headerRow.Style.Fill.BackgroundColor = XLColor.LightGray;

        foreach (var epic in epics)
        {
            row++;
            sheet.Cell($"A{row}").Value = epic.EpicId;
            sheet.Cell($"B{row}").Value = epic.Title;
            sheet.Cell($"C{row}").Value = epic.Description;
            sheet.Cell($"D{row}").Value = epic.EstimatedStoryPoints;
            sheet.Cell($"E{row}").Value = epic.BusinessValue;
        }

        sheet.Columns().AdjustToContents();
    }

    private void AddUserStoriesSheet(IXLWorksheet sheet, List<UserStory> stories)
    {
        int row = 1;
        sheet.Cell($"A{row}").Value = "ID";
        sheet.Cell($"B{row}").Value = "Title";
        sheet.Cell($"C{row}").Value = "As A";
        sheet.Cell($"D{row}").Value = "I Want";
        sheet.Cell($"E{row}").Value = "So That";
        sheet.Cell($"F{row}").Value = "Points";
        sheet.Cell($"G{row}").Value = "Priority";

        var headerRow = sheet.Row(row);
        headerRow.Style.Font.Bold = true;
        headerRow.Style.Fill.BackgroundColor = XLColor.LightGray;

        foreach (var story in stories)
        {
            row++;
            sheet.Cell($"A{row}").Value = story.StoryId;
            sheet.Cell($"B{row}").Value = story.Title;
            sheet.Cell($"C{row}").Value = story.AsA;
            sheet.Cell($"D{row}").Value = story.IWant;
            sheet.Cell($"E{row}").Value = story.SoThat;
            sheet.Cell($"F{row}").Value = story.StoryPoints;
            sheet.Cell($"G{row}").Value = story.Priority;
        }

        sheet.Columns().AdjustToContents();
    }

    private void AddTestCasesSheet(IXLWorksheet sheet, List<TestCase> testCases)
    {
        int row = 1;
        sheet.Cell($"A{row}").Value = "ID";
        sheet.Cell($"B{row}").Value = "Title";
        sheet.Cell($"C{row}").Value = "Type";
        sheet.Cell($"D{row}").Value = "Priority";
        sheet.Cell($"E{row}").Value = "Linked AC";
        sheet.Cell($"F{row}").Value = "Expected Result";

        var headerRow = sheet.Row(row);
        headerRow.Style.Font.Bold = true;
        headerRow.Style.Fill.BackgroundColor = XLColor.LightGray;

        foreach (var tc in testCases)
        {
            row++;
            sheet.Cell($"A{row}").Value = tc.TestId;
            sheet.Cell($"B{row}").Value = tc.Title;
            sheet.Cell($"C{row}").Value = tc.Type;
            sheet.Cell($"D{row}").Value = tc.Priority;
            sheet.Cell($"E{row}").Value = tc.LinkedAcId;
            sheet.Cell($"F{row}").Value = tc.ExpectedResult;
        }

        sheet.Columns().AdjustToContents();
    }

    private void AddTraceabilitySheet(IXLWorksheet sheet, TraceabilityMatrix matrix)
    {
        int row = 1;
        sheet.Cell($"A{row}").Value = "Requirement";
        sheet.Cell($"B{row}").Value = "Linked Epics";
        sheet.Cell($"C{row}").Value = "Linked Stories";
        sheet.Cell($"D{row}").Value = "Test Cases";
        sheet.Cell($"E{row}").Value = "Coverage %";

        var headerRow = sheet.Row(row);
        headerRow.Style.Font.Bold = true;
        headerRow.Style.Fill.BackgroundColor = XLColor.LightGray;

        foreach (var link in matrix.Links)
        {
            row++;
            sheet.Cell($"A{row}").Value = link.RequirementId;
            sheet.Cell($"B{row}").Value = string.Join(", ", link.LinkedEpicIds);
            sheet.Cell($"C{row}").Value = string.Join(", ", link.LinkedUserStoryIds);
            sheet.Cell($"D{row}").Value = string.Join(", ", link.LinkedTestCaseIds);
            sheet.Cell($"E{row}").Value = link.CoveragePercentage;
        }

        sheet.Columns().AdjustToContents();
    }
}
