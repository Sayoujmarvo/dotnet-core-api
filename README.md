# AI-Powered Requirements Engineering Assistant
## Customer Requirements Document to Delivery Artifacts Transformation

[![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat-square)](https://dotnet.microsoft.com/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-8.0-512BD4?style=flat-square)](https://asp.net)
[![Azure OpenAI](https://img.shields.io/badge/Azure%20OpenAI-API-0078D4?style=flat-square)](https://azure.microsoft.com/services/cognitive-services/openai-service/)
[![License](https://img.shields.io/badge/License-MIT-green?style=flat-square)](LICENSE)

---

## 1. Project Overview

### Purpose
This application automates the transformation of **Customer Requirements Documents (CRDs)** into structured software delivery artifacts—**Product Requirement Documents (PRDs), Epics, User Stories, Acceptance Criteria, and Test Cases**—using AI-powered analysis and generation.

### Business Problem
Legacy insurance modernization projects require manual, time-consuming analysis of requirements documents by Business Analysts, Product Owners, Developers, and QA engineers. This process introduces:
- **Inconsistency**: Different teams create requirements in different formats
- **Incompleteness**: Missing acceptance criteria and test cases
- **Delays**: Days to weeks of manual analysis before development starts
- **Errors**: Ambiguous requirements leading to rework and production defects
- **Poor Traceability**: Difficulty linking requirements to user stories to test cases

### Expected Outcomes
✅ **Reduce requirement analysis time** from days to minutes  
✅ **Generate standardized artifacts** across all projects  
✅ **Improve requirement completeness** with auto-generated acceptance criteria and test cases  
✅ **Maintain complete traceability** from requirement to test case  
✅ **Accelerate project initiation** and sprint planning  
✅ **Reduce defects** through comprehensive test coverage  

---

## 2. Solution Architecture

### High-Level Architecture

```mermaid
graph TB
    A[Customer Requirements Document] -->|Upload| B[Document Parser & Extractor]
    B -->|Extract Requirements| C[Requirement Categorizer]
    C -->|Classify & Structure| D[Requirement Normalizer]
    D -->|Prepare Context| E[AI Prompt Builder]
    E -->|Chain Prompts| F[Azure OpenAI Service]
    F -->|Generate PRD| G[PRD Generator]
    F -->|Generate Epics| H[Epic Generator]
    F -->|Generate Stories| I[User Story Generator]
    F -->|Generate Criteria| J[Acceptance Criteria Generator]
    F -->|Generate Tests| K[Test Case Generator]
    G --> L[Traceability Matrix Builder]
    H --> L
    I --> L
    J --> L
    K --> L
    L -->|Link All Artifacts| M[Export Service]
    M -->|Markdown| N[Output: Markdown File]
    M -->|Excel| O[Output: Excel Workbook]
    M -->|Azure DevOps| P[Output: JSON for DevOps]
    M -->|Jira| Q[Output: JSON for Jira]
    N --> R[User Download]
    O --> R
    P --> R
    Q --> R
```

### Technology Stack

| Layer | Technology | Purpose |
|-------|-----------|---------|
| **Language & Framework** | .NET 8, C# | Core application runtime |
| **Web Framework** | ASP.NET Core MVC / Blazor | Web interface |
| **AI / Language Model** | Azure OpenAI (GPT-4/GPT-3.5-Turbo) | Requirement analysis & artifact generation |
| **AI Services** | Azure AI Foundry, Semantic Kernel | Prompt engineering & LLM orchestration |
| **Cloud Platform** | Microsoft Azure | Hosting, storage, compute |
| **Database** | Azure SQL Database / SQL Server | Artifact storage, audit logs |
| **Document Processing** | Apache POI / iText | Parse PDF, DOCX, TXT files |
| **Data Export** | ClosedXML / EPPlus | Generate Excel workbooks |
| **API Integration** | Azure DevOps REST API, Jira REST API | Export to project management tools |
| **Logging** | Application Insights, Serilog | Observability & diagnostics |
| **Authentication** | Azure AD / Entra ID | User authentication & authorization |

### Components

```
┌─────────────────────────────────────────────────────────────┐
│                    ASP.NET Core Web Application              │
├──────────────────┬──────────────────┬──────────────────┬─────┤
│  Document Upload │  Requirement     │  AI Orchestrator │ API │
│  Handler         │  Analyzer        │  (Semantic Kernel) │    │
└──────────────────┴──────────────────┴──────────────────┴─────┘
           ↓                 ↓                    ↓
┌─────────────────────────────────────────────────────────────┐
│              Business Logic Layer (Services)                 │
├──────────────┬──────────────────┬──────────────────┬────────┤
│ Parser       │ Categorizer      │ Generator        │ Export │
│ Service      │ Service          │ Service          │ Service│
└──────────────┴──────────────────┴──────────────────┴────────┘
           ↓                 ↓                    ↓
┌─────────────────────────────────────────────────────────────┐
│                    External Services                         │
├──────────────┬──────────────────┬──────────────────┬────────┤
│ Azure OpenAI │ Azure SQL DB     │ Azure DevOps API │ Jira   │
│ (GPT Models) │ (Data Storage)   │ (Export)         │ API    │
└──────────────┴──────────────────┴──────────────────┴────────┘
```

---

## 3. Application Workflow

### End-to-End Execution Flow

```mermaid
sequenceDiagram
    participant User
    participant WebUI as Web Interface
    participant Parser as Document Parser
    participant Analyzer as Requirement Analyzer
    participant Generator as AI Generator Service
    participant OpenAI as Azure OpenAI
    participant Export as Export Service
    participant Storage as Azure Storage

    User->>WebUI: 1. Upload CRD (PDF/DOCX/TXT)
    WebUI->>Parser: 2. Parse document
    Parser->>Analyzer: 3. Extract raw requirements
    Analyzer->>Analyzer: 4. Categorize & normalize
    Analyzer->>Generator: 5. Prepare AI context
    Generator->>OpenAI: 6. Generate PRD
    OpenAI-->>Generator: PRD content
    Generator->>OpenAI: 7. Generate Epics
    OpenAI-->>Generator: Epic definitions
    Generator->>OpenAI: 8. Generate User Stories
    OpenAI-->>Generator: Story details
    Generator->>OpenAI: 9. Generate Acceptance Criteria
    OpenAI-->>Generator: AC definitions
    Generator->>OpenAI: 10. Generate Test Cases
    OpenAI-->>Generator: Test scenarios
    Generator->>Export: 11. Build traceability matrix
    Export->>Export: 12. Link all artifacts
    Export->>Storage: 13. Export artifacts
    Storage-->>User: 14. Download (Markdown/Excel/JSON)
```

### Step-by-Step Process

#### **Step 1: Upload Customer Requirements Document**
- User uploads CRD in **PDF, DOCX, or TXT** format
- Document size limit: **50 MB**
- Supported languages: **English (primary), configurable for others**

#### **Step 2: Document Parsing & Extraction**
- Parser extracts raw text from document
- Removes formatting artifacts (headers, footers, page numbers)
- Normalizes whitespace and special characters
- Output: **Structured text blob with line numbers preserved**

#### **Step 3: Requirement Extraction & Categorization**
- AI analyzes document to identify:
  - **Functional Requirements** (what system must do)
  - **Non-Functional Requirements** (performance, security, scalability)
  - **Business Rules** (constraints, validations)
  - **User Roles** (actors interacting with system)
  - **Integration Points** (external systems)
  - **Data Constraints** (compliance, security, privacy)
  - **Gaps & Ambiguities** (missing information flagged for review)

#### **Step 4: PRD Generation**
AI generates a structured Product Requirement Document including:
- Executive Summary
- Business Objectives
- User Roles & Personas
- Functional Requirements (categorized)
- Non-Functional Requirements (Performance, Security, Availability, Scalability)
- Integration Requirements
- Data & Compliance Requirements
- Out-of-Scope Items
- Success Criteria
- Assumptions & Dependencies

#### **Step 5: Epic Generation**
AI identifies and generates **Epics** (large user-facing features):
- Epic Title & ID
- Business Value
- User Roles Involved
- Related Functional Requirements
- Success Metrics
- Dependencies

#### **Step 6: User Story Generation**
For each Epic, AI generates **User Stories**:
- Format: **"As a [Role], I want [Capability], so that [Business Value]"**
- Story Points (T-shirt sizing: XS, S, M, L, XL)
- Priority (Critical, High, Medium, Low)
- Dependencies
- Business Value Assessment
- Technical Considerations

#### **Step 7: Acceptance Criteria Generation**
For each User Story, AI generates **Acceptance Criteria** using **Given-When-Then** format:
```
Given [initial context]
When [user action]
Then [expected result]
```

#### **Step 8: Functional Test Cases**
AI generates **positive test cases** covering the happy path:
- Test ID & Title
- Requirement Link
- Priority & Type (Functional, Performance, Security, Compliance)
- Steps to Reproduce
- Expected Results
- Test Data
- Performance SLA (if applicable)

#### **Step 9: Negative Test Cases**
AI generates **error and edge case test cases**

#### **Step 10: Traceability Matrix Generation**
AI builds a **comprehensive traceability matrix** linking all artifacts

#### **Step 11: Export & Download**
Generated artifacts exported to selected format

---

## 4. Module Descriptions

### 4.1 DocumentParserService
Parses uploaded documents and extracts raw text (PDF, DOCX, TXT)

### 4.2 RequirementAnalyzerService
Extracts, categorizes, and structures requirements from raw text

### 4.3 ArtifactGeneratorService
Orchestrates AI generation of all artifacts

### 4.4 TraceabilityMatrixService
Builds traceability links between all artifacts

### 4.5 ExportService
Exports artifacts to multiple formats (Markdown, Excel, JSON)

---

## 5. Prompt Engineering

All AI prompts are stored in `Core/Prompts/` folder:

- **RequirementAnalysisPrompt.txt** - Extract & categorize requirements
- **PrdGenerationPrompt.txt** - Generate PRD
- **UserStoryPrompt.txt** - Generate user stories
- **AcceptanceCriteriaPrompt.txt** - Generate AC (Given-When-Then)
- **TestCasePrompt.txt** - Generate positive & negative tests
- **TraceabilityPrompt.txt** - Build traceability matrix

---

## 6. Error Handling

The application gracefully handles:
- Invalid documents & corrupted files
- Empty requirements
- Unsupported file types
- Azure OpenAI rate limits & failures
- Validation errors
- Traceability gaps

---

## 7. Configuration

### appsettings.json

```json
{
  "AzureOpenAI": {
    "Endpoint": "https://<your-resource>.openai.azure.com/",
    "ApiKey": "your-api-key",
    "DeploymentName": "gpt-4",
    "ApiVersion": "2024-02-15-preview",
    "MaxTokens": 4000,
    "Temperature": 0.7
  },
  "AzureSqlDatabase": {
    "ConnectionString": "Server=..."
  },
  "FileUpload": {
    "MaxFileSizeBytes": 52428800,
    "AllowedExtensions": [".pdf", ".docx", ".txt"]
  }
}
```

### Environment Variables

```bash
AZURE_OPENAI_ENDPOINT=https://<your-resource>.openai.azure.com/
AZURE_OPENAI_KEY=your-api-key
AZURE_OPENAI_DEPLOYMENT_NAME=gpt-4
AZURE_SQL_CONNECTION_STRING=Server=...
APPINSIGHTS_INSTRUMENTATIONKEY=your-key
```

---

## 8. Prerequisites

- **.NET 8 SDK**
- **Visual Studio 2022** (or VS Code)
- **Azure Subscription** with:
  - Azure OpenAI Service (gpt-4 or gpt-35-turbo)
  - Azure SQL Database
  - Azure App Service
  - Application Insights

---

## 9. How to Run Locally

### Step 1: Clone Repository
```bash
git clone https://github.com/sayoujmarvo/dotnet-core-api.git
cd dotnet-core-api
```

### Step 2: Configure Secrets
```bash
dotnet user-secrets init
dotnet user-secrets set "AzureOpenAI:ApiKey" "your-key"
dotnet user-secrets set "AzureOpenAI:Endpoint" "https://<resource>.openai.azure.com/"
dotnet user-secrets set "AzureOpenAI:DeploymentName" "gpt-4"
dotnet user-secrets set "AzureSqlDatabase:ConnectionString" "Server=..."
```

### Step 3: Build & Run
```bash
dotnet restore
dotnet build
dotnet run --project src/AIRequirementsEngineer.Web
```

Navigate to: `https://localhost:5001`

---

## 10. Sample Output

### Input
**File**: `ABC_Insurance_Requirements.docx`

Contains claims, policy, and billing requirements for modernizing ABC Insurance legacy system.

### Generated Outputs

**1. PRD** - Comprehensive Product Requirement Document  
**2. Epics** - 5 high-level features  
**3. User Stories** - 22 user stories with story points  
**4. Acceptance Criteria** - 68 Given-When-Then criteria  
**5. Functional Tests** - Positive test scenarios  
**6. Negative Tests** - Error handling & boundary tests  
**7. Traceability Matrix** - 100% requirement coverage  

---

## 11. Future Enhancements

- [ ] Code generation (.NET 8 skeleton code)
- [ ] Selenium/Playwright test script generation
- [ ] REST API test case generation
- [ ] Automatic story point estimation
- [ ] AI-powered sprint planning
- [ ] Project risk assessment
- [ ] RAG knowledge base integration
- [ ] Multi-language support
- [ ] Chat interface for requirements Q&A
- [ ] CI/CD pipeline auto-generation

---

## 12. Contributors

| Role | Name |
|------|------|
| **Project Lead** | [Your Name] |
| **Lead Developer** | [Developer Name] |
| **QA Engineer** | [QA Name] |
| **Product Manager** | [PM Name] |

---

## 13. License

This project is licensed under the **MIT License** - see [LICENSE](LICENSE) file.

- ✅ Commercial use allowed
- ✅ Modification allowed
- ✅ Distribution allowed
- ⚠️ Liability limited
- ⚠️ Warranty not provided

---

## Support & Resources

- **Docs**: See [docs/](docs/) directory
- **Issues**: Report via [GitHub Issues](../../issues)
- **Email**: support@example.com

---

**Version**: 1.0.0  
**Last Updated**: July 15, 2024  
**Status**: ✅ Production Ready

```
                         ╔═══════════════════════════════════╗
                         ║  AI Requirements Engineering      ║
                         ║        Assistant Ready!           ║
                         ╚═══════════════════════════════════╝
```
