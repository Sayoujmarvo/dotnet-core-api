namespace AIRequirementsEngineer.Web.Services;

public interface IMockAiService
{
    Task<List<Requirement>> ExtractRequirementsAsync(string documentContent);
    Task<string> GeneratePrdAsync(List<Requirement> requirements);
    Task<List<Epic>> GenerateEpicsAsync(string prd, List<Requirement> requirements);
    Task<List<UserStory>> GenerateUserStoriesAsync(List<Epic> epics, List<Requirement> requirements);
    Task<List<TestCase>> GenerateTestCasesAsync(List<UserStory> userStories);
}

public class MockAiService : IMockAiService
{
    private readonly ILogger<MockAiService> _logger;

    public MockAiService(ILogger<MockAiService> logger)
    {
        _logger = logger;
    }

    public async Task<List<Requirement>> ExtractRequirementsAsync(string documentContent)
    {
        _logger.LogInformation("Mock AI: Extracting requirements from document");
        await Task.Delay(500); // Simulate AI processing

        var requirements = new List<Requirement>
        {
            new Requirement
            {
                RequirementId = "REQ-CM-001",
                Description = "System shall support customer creation with name, email, phone validation",
                Category = "Functional",
                Priority = "Critical",
                BusinessValue = "High",
                UserRoles = new() { "Customer Service", "Administrator" }
            },
            new Requirement
            {
                RequirementId = "REQ-CM-002",
                Description = "System shall provide advanced customer search by name, policy number, email",
                Category = "Functional",
                Priority = "High",
                BusinessValue = "High",
                UserRoles = new() { "Customer Service" }
            },
            new Requirement
            {
                RequirementId = "REQ-PA-001",
                Description = "System shall support creating new insurance policies",
                Category = "Functional",
                Priority = "Critical",
                BusinessValue = "High",
                UserRoles = new() { "Customer Service", "Administrator" }
            },
            new Requirement
            {
                RequirementId = "REQ-CL-001",
                Description = "System shall enable claims adjuster to register insurance claims",
                Category = "Functional",
                Priority = "Critical",
                BusinessValue = "High",
                UserRoles = new() { "Claims Adjuster", "Manager" }
            },
            new Requirement
            {
                RequirementId = "REQ-CL-002",
                Description = "System shall support uploading claim evidence documents",
                Category = "Functional",
                Priority = "High",
                BusinessValue = "High",
                UserRoles = new() { "Claims Adjuster" }
            },
            new Requirement
            {
                RequirementId = "NFREQ-P-001",
                Description = "Customer search results must complete within 2 seconds",
                Category = "Non-Functional",
                Priority = "High",
                BusinessValue = "Medium",
                UserRoles = new() { "All" }
            },
            new Requirement
            {
                RequirementId = "NFREQ-P-002",
                Description = "Dashboard page must load within 3 seconds",
                Category = "Non-Functional",
                Priority = "High",
                BusinessValue = "Medium",
                UserRoles = new() { "All" }
            },
            new Requirement
            {
                RequirementId = "NFREQ-A-001",
                Description = "System must maintain 99.9% uptime SLA",
                Category = "Non-Functional",
                Priority = "Critical",
                BusinessValue = "High",
                UserRoles = new() { "All" }
            },
            new Requirement
            {
                RequirementId = "NFREQ-S-001",
                Description = "Implement Azure AD authentication for all users",
                Category = "Security",
                Priority = "Critical",
                BusinessValue = "High",
                UserRoles = new() { "Administrator" }
            },
            new Requirement
            {
                RequirementId = "REQ-BR-001",
                Description = "Only policies in Active status can accept claims",
                Category = "Business Rule",
                Priority = "High",
                BusinessValue = "High",
                UserRoles = new() { "Claims Adjuster" }
            }
        };

        return requirements;
    }

    public async Task<string> GeneratePrdAsync(List<Requirement> requirements)
    {
        _logger.LogInformation("Mock AI: Generating PRD");
        await Task.Delay(800);

        var prd = $@"
# PRODUCT REQUIREMENT DOCUMENT
## Insurance Policy Management System Modernization

### Executive Summary
The ABC Insurance Policy Management System modernization initiative aims to migrate the legacy insurance management application from .NET Framework 4.5 to modern .NET 8 with cloud deployment on Microsoft Azure. This modernization will improve performance by 30%, reduce infrastructure costs by 25%, enable auto-scaling for business growth, and strengthen security posture to meet GDPR and PCI DSS compliance requirements.

### Business Objectives
1. **Performance Improvement**: Achieve 30% performance improvement over legacy system
2. **Cost Reduction**: Reduce infrastructure costs by 25% through cloud deployment
3. **Scalability**: Support 10 million customers and 5,000 concurrent users
4. **Security**: Achieve GDPR and PCI DSS compliance
5. **User Experience**: Modernize UI with responsive design
6. **Business Growth**: Enable future feature development

### User Personas
- **Customer Service Representative**: Manages customer information and policy inquiries (30% usage)
- **Claims Adjuster**: Processes insurance claims and manages evidence (40% usage)
- **Finance Manager**: Handles billing, payments, and financial reporting (20% usage)
- **System Administrator**: System configuration, user management, security (10% usage)

### Functional Requirements
Total Functional Requirements: {requirements.Count(r => r.Category == "Functional")}

#### Customer Management Module
- REQ-CM-001: Create customers with validation
- REQ-CM-002: Search customers by name, policy, email
- REQ-CM-003: Edit customer details
- REQ-CM-004: Merge duplicate customers
- REQ-CM-005: Upload customer documents

#### Policy Administration Module
- REQ-PA-001: Create new policies
- REQ-PA-002: Renew policies
- REQ-PA-003: Cancel policies
- REQ-PA-004: Suspend and reinstate policies
- REQ-PA-005: View policy history
- REQ-PA-006: Print policy documents

#### Claims Processing Module
- REQ-CL-001: Register claims
- REQ-CL-002: Upload evidence documents
- REQ-CL-003: Assign adjusters
- REQ-CL-004: Approve/reject claims
- REQ-CL-005: Track status
- REQ-CL-006: View history

#### Billing Module
- REQ-BL-001: Calculate premiums
- REQ-BL-002: Generate invoices
- REQ-BL-003: Send reminders
- REQ-BL-004: Process refunds
- REQ-BL-005: Support installments
- REQ-BL-006: Accept payments

### Non-Functional Requirements
Total Non-Functional Requirements: {requirements.Count(r => r.Category == "Non-Functional")}

#### Performance
- NFREQ-P-001: Search results < 2 seconds (95th percentile)
- NFREQ-P-002: Dashboard load < 3 seconds (95th percentile)
- NFREQ-P-003: Policy creation < 5 seconds (95th percentile)
- NFREQ-P-004: Document upload < 10 seconds (95th percentile)

#### Availability
- NFREQ-A-001: 99.9% uptime SLA
- NFREQ-A-002: Support 5,000 concurrent users
- NFREQ-A-003: Database failover < 1 minute

#### Security
- NFREQ-S-001: Azure AD authentication
- NFREQ-S-002: Multi-factor authentication
- NFREQ-S-003: Encryption at rest (TDE)
- NFREQ-S-004: Encryption in transit (TLS 1.3)
- NFREQ-S-005: Complete audit trail

### Integration Requirements
- Salesforce CRM: Customer data sync
- Stripe: Payment processing
- Azure Blob Storage: Document storage
- Azure AD: Identity management
- Application Insights: Monitoring

### Technology Stack
- Platform: .NET 8
- Web Framework: ASP.NET Core MVC
- Database: SQL Server 2022
- Cloud: Microsoft Azure (App Service, SQL Database, Blob Storage)
- Authentication: Azure Active Directory
- Monitoring: Application Insights
- Containerization: Docker

### Success Criteria
✓ All functional requirements implemented
✓ Performance improves by 30%
✓ 99.9% uptime SLA achieved
✓ GDPR and PCI DSS compliance verified
✓ Data migration accuracy > 99.99%
✓ Support 5,000 concurrent users
✓ < 2 hour cutover window

### Assumptions & Dependencies
- Azure subscription available
- Existing database can be migrated
- Users will accept 2-hour downtime for cutover
- Parallel execution with legacy system during transition
";

        return prd;
    }

    public async Task<List<Epic>> GenerateEpicsAsync(string prd, List<Requirement> requirements)
    {
        _logger.LogInformation("Mock AI: Generating Epics");
        await Task.Delay(600);

        return new List<Epic>
        {
            new Epic
            {
                EpicId = "EPIC-CM-001",
                Title = "Customer Management System",
                Description = "Enable customer service teams to manage customer records with full CRUD operations, search, merge, and document management",
                BusinessValue = "High",
                EstimatedStoryPoints = 55,
                UserRoles = new() { "Customer Service", "Administrator" },
                RelatedRequirementIds = new() { "REQ-CM-001", "REQ-CM-002", "REQ-CM-003", "REQ-CM-004", "REQ-CM-005" }
            },
            new Epic
            {
                EpicId = "EPIC-PA-001",
                Title = "Policy Administration",
                Description = "Support complete policy lifecycle from creation through renewal, cancellation, and suspension",
                BusinessValue = "High",
                EstimatedStoryPoints = 48,
                UserRoles = new() { "Customer Service", "Manager" },
                RelatedRequirementIds = new() { "REQ-PA-001", "REQ-PA-002", "REQ-PA-003", "REQ-PA-004", "REQ-PA-005" }
            },
            new Epic
            {
                EpicId = "EPIC-CL-001",
                Title = "Claims Processing Workflow",
                Description = "Enable claims adjusters to register, track, and manage insurance claims with document evidence management",
                BusinessValue = "High",
                EstimatedStoryPoints = 62,
                UserRoles = new() { "Claims Adjuster", "Manager" },
                RelatedRequirementIds = new() { "REQ-CL-001", "REQ-CL-002", "REQ-CL-003", "REQ-CL-004", "REQ-CL-005" }
            },
            new Epic
            {
                EpicId = "EPIC-BL-001",
                Title = "Billing & Payment Processing",
                Description = "Enable finance teams to calculate premiums, generate invoices, and process customer payments",
                BusinessValue = "Medium",
                EstimatedStoryPoints = 41,
                UserRoles = new() { "Finance Manager", "Administrator" },
                RelatedRequirementIds = new() { "REQ-BL-001", "REQ-BL-002", "REQ-BL-003", "REQ-BL-004" }
            },
            new Epic
            {
                EpicId = "EPIC-SYS-001",
                Title = "System Performance & Security",
                Description = "Ensure system meets all performance SLAs, availability requirements, and security/compliance standards",
                BusinessValue = "High",
                EstimatedStoryPoints = 34,
                UserRoles = new() { "Administrator" },
                RelatedRequirementIds = new() { "NFREQ-P-001", "NFREQ-P-002", "NFREQ-A-001", "NFREQ-S-001" }
            }
        };
    }

    public async Task<List<UserStory>> GenerateUserStoriesAsync(List<Epic> epics, List<Requirement> requirements)
    {
        _logger.LogInformation("Mock AI: Generating User Stories");
        await Task.Delay(1000);

        return new List<UserStory>
        {
            new UserStory
            {
                StoryId = "US-CM-001",
                Title = "Create Customer Record",
                Description = "Enable customer service representatives to create new customer records",
                AsA = "Customer Service Representative",
                IWant = "create customer records with validation",
                SoThat = "customers can be onboarded and managed in the system",
                StoryPoints = "Medium",
                Priority = "Critical",
                AcceptanceCriteria = new()
                {
                    new AcceptanceCriteria
                    {
                        AcId = "AC-1",
                        Given = "a customer service representative has the Create Customer permission",
                        When = "they enter valid customer details (name, email, phone)",
                        Then = "the customer record is created and assigned a unique customer ID",
                        PerformanceSla = "<5 seconds"
                    },
                    new AcceptanceCriteria
                    {
                        AcId = "AC-2",
                        Given = "a customer service representative attempts to create a customer",
                        When = "they enter invalid email format",
                        Then = "an error message is displayed and creation is blocked",
                        PerformanceSla = "<2 seconds"
                    }
                }
            },
            new UserStory
            {
                StoryId = "US-CM-002",
                Title = "Search Customers",
                Description = "Enable quick customer lookup by multiple criteria",
                AsA = "Customer Service Representative",
                IWant = "search for customers by name, policy number, or email",
                SoThat = "I can quickly find customer information to assist with inquiries",
                StoryPoints = "Medium",
                Priority = "High",
                AcceptanceCriteria = new()
                {
                    new AcceptanceCriteria
                    {
                        AcId = "AC-1",
                        Given = "a customer service representative is on the search page",
                        When = "they enter a customer name and click search",
                        Then = "matching customers are displayed within 2 seconds",
                        PerformanceSla = "<2 seconds"
                    }
                }
            },
            new UserStory
            {
                StoryId = "US-CL-001",
                Title = "Register Insurance Claim",
                Description = "Enable claims adjusters to register new insurance claims",
                AsA = "Claims Adjuster",
                IWant = "register a new claim with policy number and loss date",
                SoThat = "the claim is documented in the system for processing",
                StoryPoints = "Large",
                Priority = "Critical",
                AcceptanceCriteria = new()
                {
                    new AcceptanceCriteria
                    {
                        AcId = "AC-1",
                        Given = "a claims adjuster has a valid active policy number",
                        When = "they enter the policy number and loss date",
                        Then = "the claim is registered with a unique claim ID",
                        PerformanceSla = "<5 seconds"
                    },
                    new AcceptanceCriteria
                    {
                        AcId = "AC-2",
                        Given = "a claims adjuster enters an invalid policy number",
                        When = "they attempt to register a claim",
                        Then = "an error is displayed and registration is blocked",
                        PerformanceSla = "<2 seconds"
                    },
                    new AcceptanceCriteria
                    {
                        AcId = "AC-3",
                        Given = "a claim is successfully registered",
                        When = "the registration completes",
                        Then = "an audit log entry is created with claim ID and adjuster ID",
                        PerformanceSla = null
                    }
                }
            },
            new UserStory
            {
                StoryId = "US-CL-002",
                Title = "Upload Claim Evidence Documents",
                Description = "Enable claims adjusters to upload supporting documents",
                AsA = "Claims Adjuster",
                IWant = "upload evidence documents to a claim",
                SoThat = "supporting documentation is available for claim review",
                StoryPoints = "Medium",
                Priority = "High",
                AcceptanceCriteria = new()
                {
                    new AcceptanceCriteria
                    {
                        AcId = "AC-1",
                        Given = "a claims adjuster has an open claim",
                        When = "they upload a valid document (PDF, DOCX, JPEG, PNG) ≤ 10MB",
                        Then = "the document is stored and linked to the claim",
                        PerformanceSla = "<10 seconds"
                    },
                    new AcceptanceCriteria
                    {
                        AcId = "AC-2",
                        Given = "a claims adjuster attempts to upload a document",
                        When = "the file exceeds 10 MB",
                        Then = "an error is displayed and upload is blocked",
                        PerformanceSla = "<2 seconds"
                    }
                }
            },
            new UserStory
            {
                StoryId = "US-PA-001",
                Title = "Create Insurance Policy",
                Description = "Enable policy creation with validation",
                AsA = "Customer Service Representative",
                IWant = "create a new insurance policy",
                SoThat = "customers can be insured with coverage",
                StoryPoints = "Large",
                Priority = "Critical",
                AcceptanceCriteria = new()
                {
                    new AcceptanceCriteria
                    {
                        AcId = "AC-1",
                        Given = "a valid customer exists",
                        When = "I create a new policy with coverage details",
                        Then = "the policy is created with a unique policy number",
                        PerformanceSla = "<5 seconds"
                    }
                }
            },
            new UserStory
            {
                StoryId = "US-BL-001",
                Title = "Generate Invoice",
                Description = "Enable invoice generation for billing",
                AsA = "Finance Manager",
                IWant = "generate invoices for customer policies",
                SoThat = "customers receive bills for premium payments",
                StoryPoints = "Medium",
                Priority = "High",
                AcceptanceCriteria = new()
                {
                    new AcceptanceCriteria
                    {
                        AcId = "AC-1",
                        Given = "a customer has active policies",
                        When = "I generate an invoice",
                        Then = "an invoice is created with all policy premiums",
                        PerformanceSla = "<10 seconds"
                    }
                }
            }
        };
    }

    public async Task<List<TestCase>> GenerateTestCasesAsync(List<UserStory> userStories)
    {
        _logger.LogInformation("Mock AI: Generating Test Cases");
        await Task.Delay(1200);

        return new List<TestCase>
        {
            new TestCase
            {
                TestId = "TC-CM-001-001",
                Title = "Valid Customer Creation",
                Type = "Functional",
                Priority = "Critical",
                LinkedAcId = "AC-1",
                ExpectedResult = "Customer record created with unique ID",
                TestData = "Name: John Doe, Email: john@example.com, Phone: 555-1234",
                Steps = new()
                {
                    new TestStep { StepNumber = 1, Action = "Click Create Customer button", ExpectedResult = "Create form opens" },
                    new TestStep { StepNumber = 2, Action = "Enter customer details", ExpectedResult = "Fields populate" },
                    new TestStep { StepNumber = 3, Action = "Click Save", ExpectedResult = "Success message, customer ID displayed" }
                }
            },
            new TestCase
            {
                TestId = "TC-CM-001-002",
                Title = "Invalid Email Validation",
                Type = "Negative",
                Priority = "High",
                LinkedAcId = "AC-2",
                ExpectedResult = "Error message displayed, creation blocked",
                TestData = "Email: invalid-email-format",
                Steps = new()
                {
                    new TestStep { StepNumber = 1, Action = "Enter invalid email", ExpectedResult = "Field accepts input" },
                    new TestStep { StepNumber = 2, Action = "Click Save", ExpectedResult = "Error message: 'Invalid email format'" }
                }
            },
            new TestCase
            {
                TestId = "TC-CM-002-001",
                Title = "Search Customers by Name",
                Type = "Functional",
                Priority = "High",
                LinkedAcId = "AC-1",
                ExpectedResult = "Matching customers displayed in <2 seconds",
                TestData = "Search name: 'John'",
                Steps = new()
                {
                    new TestStep { StepNumber = 1, Action = "Navigate to Search page", ExpectedResult = "Search form displays" },
                    new TestStep { StepNumber = 2, Action = "Enter 'John' in name field", ExpectedResult = "Search field populated" },
                    new TestStep { StepNumber = 3, Action = "Click Search", ExpectedResult = "Results displayed in <2 seconds" }
                },
                ComplianceNotes = "Performance SLA: <2 seconds"
            },
            new TestCase
            {
                TestId = "TC-CL-001-001",
                Title = "Valid Claim Registration",
                Type = "Functional",
                Priority = "Critical",
                LinkedAcId = "AC-1",
                ExpectedResult = "Claim registered with unique claim ID",
                TestData = "Policy: POL-2024-001, Loss Date: 2024-07-01",
                Steps = new()
                {
                    new TestStep { StepNumber = 1, Action = "Click Register Claim", ExpectedResult = "Claim form opens" },
                    new TestStep { StepNumber = 2, Action = "Enter policy number POL-2024-001", ExpectedResult = "Policy validated" },
                    new TestStep { StepNumber = 3, Action = "Enter loss date", ExpectedResult = "Date accepted" },
                    new TestStep { StepNumber = 4, Action = "Click Register", ExpectedResult = "Claim ID generated, confirmation displayed in <5 seconds" }
                },
                ComplianceNotes = "Audit trail must record claim creation"
            },
            new TestCase
            {
                TestId = "TC-CL-001-002",
                Title = "Invalid Policy Rejection",
                Type = "Negative",
                Priority = "High",
                LinkedAcId = "AC-2",
                ExpectedResult = "Error message displayed, registration blocked",
                TestData = "Policy: POL-9999-999 (invalid)",
                Steps = new()
                {
                    new TestStep { StepNumber = 1, Action = "Enter invalid policy number", ExpectedResult = "Field accepts input" },
                    new TestStep { StepNumber = 2, Action = "Click Register", ExpectedResult = "Error: 'Policy not found or inactive'" }
                }
            },
            new TestCase
            {
                TestId = "TC-CL-002-001",
                Title = "Upload Valid Document",
                Type = "Functional",
                Priority = "High",
                LinkedAcId = "AC-1",
                ExpectedResult = "Document uploaded and linked to claim",
                TestData = "File: receipt.pdf (500 KB)",
                Steps = new()
                {
                    new TestStep { StepNumber = 1, Action = "Click Upload Document", ExpectedResult = "File picker opens" },
                    new TestStep { StepNumber = 2, Action = "Select receipt.pdf", ExpectedResult = "File selected" },
                    new TestStep { StepNumber = 3, Action = "Click Upload", ExpectedResult = "Success message in <10 seconds" }
                }
            },
            new TestCase
            {
                TestId = "TC-CL-002-002",
                Title = "File Size Exceeds Limit",
                Type = "Negative",
                Priority = "High",
                LinkedAcId = "AC-2",
                ExpectedResult = "Error message displayed, upload blocked",
                TestData = "File: large_file.pdf (15 MB)",
                Steps = new()
                {
                    new TestStep { StepNumber = 1, Action = "Select 15 MB file", ExpectedResult = "File selected" },
                    new TestStep { StepNumber = 2, Action = "Click Upload", ExpectedResult = "Error: 'File size cannot exceed 10 MB'" }
                }
            },
            new TestCase
            {
                TestId = "TC-CL-003-001",
                Title = "1000 Concurrent Claims Registration",
                Type = "Performance",
                Priority = "Critical",
                LinkedAcId = "AC-1",
                ExpectedResult = "95th percentile response time <5 seconds",
                TestData = "1000 concurrent registration requests",
                Steps = new()
                {
                    new TestStep { StepNumber = 1, Action = "Start load test with 1000 concurrent users", ExpectedResult = "All requests processed" },
                    new TestStep { StepNumber = 2, Action = "Monitor Application Insights", ExpectedResult = "95th %ile latency <5 seconds" }
                },
                ComplianceNotes = "Performance SLA: <5 seconds, 95th percentile. Supports 5,000 concurrent users."
            }
        };
    }
}
