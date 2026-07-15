# AI-Powered Requirements Engineering Assistant - Quick Start Guide

## What is This Application?

This is a fully functional ASP.NET Core 8 web application that transforms **Customer Requirements Documents (CRDs)** into structured software delivery artifacts:

✅ Product Requirement Document (PRD)  
✅ Epics  
✅ User Stories with Acceptance Criteria  
✅ Functional & Negative Test Cases  
✅ Traceability Matrix  

**Note:** This version uses **Mock AI** for demonstration. In production, integrate with **Azure OpenAI** for real AI-powered generation.

---

## Prerequisites

- **.NET 8 SDK** (Download from https://dotnet.microsoft.com/download)
- **Visual Studio 2022**, **VS Code**, or any text editor
- **Git** (for version control)

---

## Installation & Setup

### Step 1: Clone Repository
```bash
cd /home/user/dotnet-core-api/src/AIRequirementsEngineer.Web
```

### Step 2: Restore NuGet Packages
```bash
dotnet restore
```

### Step 3: Build Solution
```bash
dotnet build
```

### Step 4: Run Application
```bash
dotnet run
```

### Step 5: Access Web Interface
Navigate to: **http://localhost:5000** or **https://localhost:5001**

---

## Project Structure

```
AIRequirementsEngineer.Web/
├── Models/
│   └── DomainModels.cs              # Requirement, Epic, UserStory, TestCase, etc.
├── Services/
│   ├── DocumentParserService.cs     # Parse PDF, DOCX, TXT documents
│   ├── MockAiService.cs             # Mock AI for requirement extraction & generation
│   ├── ArtifactGeneratorService.cs  # Orchestrate artifact generation
│   ├── TraceabilityService.cs       # Build traceability matrix
│   └── ExportService.cs             # Export to Markdown, Excel, JSON
├── Controllers/
│   └── GeneratorController.cs       # API & view endpoints
├── Views/
│   ├── Generator/
│   │   ├── Index.cshtml            # Document upload page
│   │   └── Results.cshtml          # Generated artifacts display
│   └── Shared/
│       └── _Layout.cshtml          # Master layout
├── appsettings.json                 # Configuration
└── Program.cs                       # Startup & DI setup
```

---

## How It Works

### 1. **Upload Document**
User uploads a Customer Requirements Document (PDF, DOCX, or TXT file)

### 2. **Parse Document**
`DocumentParserService` extracts raw text content

### 3. **Mock AI Analysis**
`MockAiService` simulates AI to:
- Extract functional & non-functional requirements
- Identify user roles, integrations, and compliance needs
- Generate structured PRD

### 4. **Generate Artifacts**
`ArtifactGeneratorService` orchestrates:
- Epic generation
- User story creation (As a..., I want..., So that...)
- Acceptance criteria (Given-When-Then format)
- Test case generation (positive, negative, boundary scenarios)

### 5. **Build Traceability**
`TraceabilityService` links:
- Requirements → Epics → User Stories → Acceptance Criteria → Test Cases
- Calculates coverage percentage

### 6. **Export Results**
`ExportService` exports to:
- **Markdown** (.md files for documentation)
- **Excel** (.xlsx workbooks with multiple sheets)
- **JSON** (raw data format)

---

## Key Features

### ✅ Document Upload
- Supports PDF, DOCX, TXT formats
- 50 MB file size limit
- Mock parsing for demonstration

### ✅ Requirement Extraction
- Identifies Functional Requirements
- Identifies Non-Functional Requirements
- Extracts Business Rules
- Identifies User Roles
- Flags gaps and ambiguities

### ✅ Artifact Generation
- **PRD**: Executive summary, business objectives, functional & non-functional requirements
- **Epics**: Major features with story point estimates
- **User Stories**: As a..., I want..., So that... format with story points
- **Acceptance Criteria**: Given-When-Then format with performance SLAs
- **Test Cases**: Functional, negative, boundary, performance, security scenarios

### ✅ Traceability
- Links every requirement to epics, user stories, ACs, and test cases
- Calculates coverage percentage
- Identifies uncovered requirements

### ✅ Multiple Export Formats
- Markdown for version control
- Excel for analysis and collaboration
- JSON for integration with other tools

---

## Mock AI Behavior

The `MockAiService` generates consistent, realistic data based on insurance domain patterns:

### Sample Generated Data:
- **10 Requirements**: Mix of functional, non-functional, security, business rules
- **5 Epics**: Customer Management, Policy Admin, Claims, Billing, System Performance
- **6 User Stories**: With realistic As-a/I-want/So-that narratives
- **8+ Test Cases**: Covering positive, negative, performance, and security scenarios
- **100% Coverage**: Complete traceability from requirements to test cases

---

## Example Workflow

### Input: Insurance Requirements Document
```
1. Executive Summary: Modernize legacy insurance system from .NET 4.5 to .NET 8
2. Functional: Create customers, manage policies, process claims, handle billing
3. Non-Functional: <2s search, <3s dashboard, 99.9% uptime
4. Security: Azure AD, MFA, encryption, audit logs
5. Integration: Salesforce, Stripe, Azure Blob Storage
```

### Generated Output:
✅ PRD with business objectives  
✅ 5 Epics (Customer Management, Policy Admin, Claims, Billing, Performance)  
✅ 6 User Stories (e.g., "As a Claims Adjuster, I want to register claims...")  
✅ 8+ Test Cases (positive, negative, boundary, performance)  
✅ Traceability Matrix (100% requirement coverage)  

### Available Exports:
- `Requirements_[timestamp].md` (Markdown)
- `Requirements_[timestamp].xlsx` (Excel)
- `Requirements_[timestamp].json` (JSON)

---

## Testing the Application

### Quick Test Flow:
1. Start the app: `dotnet run`
2. Navigate to `https://localhost:5001`
3. Click "Upload & Generate"
4. Select any text/PDF file (or create a sample .txt file with requirements)
5. View generated artifacts in tabs (Requirements, Epics, Stories, Tests, Traceability)
6. Export as Markdown, Excel, or JSON

### Sample Requirements.txt:
```
Executive Summary:
Modernize insurance policy management system from .NET Framework 4.5 to .NET 8

Functional Requirements:
- REQ-001: Create insurance policies
- REQ-002: Search customers by name or policy number
- REQ-003: Register insurance claims
- REQ-004: Upload claim evidence documents

Non-Functional Requirements:
- Search results within 2 seconds
- Dashboard load time within 3 seconds
- 99.9% system availability

Security:
- Azure AD authentication
- Multi-factor authentication
- Encryption at rest and in transit

Compliance:
- GDPR compliance
- PCI DSS compliance
- SOC2 certification
```

---

## Extending the Application

### To Integrate with Real Azure OpenAI:

1. **Create Azure OpenAI Service** in Azure Portal
2. **Update `MockAiService.cs`** to call Azure OpenAI API:

```csharp
public class RealAzureOpenAIService : IMockAiService
{
    private readonly string _endpoint = "https://{resource}.openai.azure.com/";
    private readonly string _apiKey = "your-api-key";
    private readonly string _deploymentName = "gpt-4";

    public async Task<List<Requirement>> ExtractRequirementsAsync(string documentContent)
    {
        var client = new OpenAIClient(new Uri(_endpoint), new AzureKeyCredential(_apiKey));
        
        var response = await client.GetCompletionsAsync(new CompletionsOptions
        {
            DeploymentName = _deploymentName,
            Prompt = $"Extract requirements from:\n{documentContent}",
            MaxTokens = 4000
        });

        // Parse response and return requirements
    }
}
```

3. **Register in `Program.cs`**:
```csharp
// Replace MockAiService with RealAzureOpenAIService
builder.Services.AddScoped<IMockAiService, RealAzureOpenAIService>();
```

4. **Add Azure OpenAI NuGet package**:
```bash
dotnet add package Azure.AI.OpenAI
```

---

## Troubleshooting

### Port Already in Use:
```bash
# Run on different port
dotnet run --urls=https://localhost:5002
```

### Certificate Issues:
```bash
# Trust dev certificate
dotnet dev-certs https --trust
```

### NuGet Restore Issues:
```bash
# Clear NuGet cache
dotnet nuget locals all --clear
dotnet restore
```

---

## Performance Metrics (Mock AI)

- **Document Parsing**: ~500ms
- **Requirement Extraction**: ~500ms
- **PRD Generation**: ~800ms
- **Epic Generation**: ~600ms
- **User Story Generation**: ~1000ms
- **Test Case Generation**: ~1200ms
- **Traceability Building**: ~300ms

**Total Time**: ~5-6 seconds for end-to-end generation

---

## Architecture Highlights

### ✅ Clean Architecture
- Separation of concerns (Services, Controllers, Models)
- Dependency injection for testability
- Interface-driven design for extensibility

### ✅ MVC Pattern
- Views: Razor templates for UI
- Controllers: HTTP endpoints
- Models: Domain entities

### ✅ Logging
- Serilog integration
- Structured logging
- Daily rolling log files

### ✅ Session Management
- Server-side session storage
- 30-minute idle timeout
- Result persistence across requests

---

## Future Enhancements

- [ ] Real Azure OpenAI integration
- [ ] Database persistence (SQLite/SQL Server)
- [ ] User authentication & authorization
- [ ] Project history & versioning
- [ ] Collaboration features (comments, reviews)
- [ ] API for programmatic access
- [ ] Scheduled artifact generation
- [ ] Webhook notifications
- [ ] Multi-language support
- [ ] Custom prompt templates

---

## License

MIT License - See LICENSE file for details

---

## Support

- **Documentation**: See ../../../README.md for comprehensive documentation
- **Issues**: Create GitHub issues for bugs
- **Discussions**: Use GitHub discussions for questions

---

**Version**: 1.0.0  
**Last Updated**: July 15, 2024  
**Status**: ✅ Ready for Demo/Development
