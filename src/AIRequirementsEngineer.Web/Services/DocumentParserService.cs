using System.Text;

namespace AIRequirementsEngineer.Web.Services;

public interface IDocumentParserService
{
    Task<string> ParseDocumentAsync(IFormFile file);
}

public class DocumentParserService : IDocumentParserService
{
    private readonly ILogger<DocumentParserService> _logger;
    private readonly string[] _allowedExtensions = { ".pdf", ".docx", ".txt" };

    public DocumentParserService(ILogger<DocumentParserService> logger)
    {
        _logger = logger;
    }

    public async Task<string> ParseDocumentAsync(IFormFile file)
    {
        if (file == null || file.Length == 0)
            throw new InvalidOperationException("File is empty");

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!_allowedExtensions.Contains(extension))
            throw new InvalidOperationException($"File type {extension} not supported. Allowed: .pdf, .docx, .txt");

        if (file.Length > 52428800) // 50 MB
            throw new InvalidOperationException("File size exceeds 50 MB limit");

        _logger.LogInformation("Parsing document: {FileName}", file.FileName);

        return extension switch
        {
            ".txt" => await ExtractFromTxtAsync(file),
            ".docx" => await ExtractFromDocxAsync(file),
            ".pdf" => await ExtractFromPdfAsync(file),
            _ => throw new InvalidOperationException("Unsupported file type")
        };
    }

    private async Task<string> ExtractFromTxtAsync(IFormFile file)
    {
        using var reader = new StreamReader(file.OpenReadStream());
        return await reader.ReadToEndAsync();
    }

    private async Task<string> ExtractFromDocxAsync(IFormFile file)
    {
        // Mock implementation - in production use DocumentFormat.OpenXml
        using var stream = new MemoryStream();
        await file.CopyToAsync(stream);

        var sb = new StringBuilder();
        sb.AppendLine("[DOCX Content - Mock Parser]");
        sb.AppendLine("File: " + file.FileName);
        sb.AppendLine("Size: " + file.Length + " bytes");
        sb.AppendLine();
        sb.AppendLine("EXTRACTED CONTENT:");
        sb.AppendLine("=================");
        sb.AppendLine();
        sb.AppendLine(GetMockDocxContent());

        return sb.ToString();
    }

    private async Task<string> ExtractFromPdfAsync(IFormFile file)
    {
        // Mock implementation - in production use iTextSharp or similar
        using var stream = new MemoryStream();
        await file.CopyToAsync(stream);

        var sb = new StringBuilder();
        sb.AppendLine("[PDF Content - Mock Parser]");
        sb.AppendLine("File: " + file.FileName);
        sb.AppendLine("Size: " + file.Length + " bytes");
        sb.AppendLine();
        sb.AppendLine("EXTRACTED CONTENT:");
        sb.AppendLine("=================");
        sb.AppendLine();
        sb.AppendLine(GetMockPdfContent());

        return sb.ToString();
    }

    private string GetMockDocxContent()
    {
        return @"
1. Executive Summary
The insurance policy management system modernization aims to migrate from legacy .NET Framework 4.5
to modern .NET 8 with cloud deployment on Azure.

2. Current System Overview
Current Technology Stack:
- ASP.NET Web Forms with .NET Framework 4.5
- SQL Server 2012 database
- Windows Services for background jobs
- On-premises deployment

3. Functional Requirements
3.1 Customer Management
- REQ-CM-001: Create customer with validation
- REQ-CM-002: Search customers by name, policy number, email
- REQ-CM-003: Edit customer details
- REQ-CM-004: Merge duplicate customer records
- REQ-CM-005: Upload customer documents

3.2 Policy Administration
- REQ-PA-001: Create new insurance policies
- REQ-PA-002: Renew existing policies
- REQ-PA-003: Cancel policies
- REQ-PA-004: Suspend and reinstate policies
- REQ-PA-005: View policy history
- REQ-PA-006: Print policy documents

3.3 Claims Processing
- REQ-CL-001: Register insurance claims
- REQ-CL-002: Upload claim evidence documents
- REQ-CL-003: Assign claims to adjusters
- REQ-CL-004: Approve or reject claims
- REQ-CL-005: Track claim status
- REQ-CL-006: View complete claim history

3.4 Billing & Payments
- REQ-BL-001: Calculate premium amounts
- REQ-BL-002: Generate invoices
- REQ-BL-003: Send payment reminders
- REQ-BL-004: Process refunds
- REQ-BL-005: Support installment plans
- REQ-BL-006: Accept credit card, ACH, bank transfer payments

4. Non-Functional Requirements
4.1 Performance
- NFREQ-P-001: Customer search results <2 seconds
- NFREQ-P-002: Dashboard load time <3 seconds
- NFREQ-P-003: Policy creation <5 seconds
- NFREQ-P-004: Document upload <10 seconds

4.2 Availability
- NFREQ-A-001: System availability 99.9% uptime
- NFREQ-A-002: Support 5,000 concurrent users
- NFREQ-A-003: Database failover <1 minute

4.3 Security
- NFREQ-S-001: Implement Azure AD authentication
- NFREQ-S-002: Enable multi-factor authentication
- NFREQ-S-003: Encryption at rest (SQL Server TDE)
- NFREQ-S-004: Encryption in transit (TLS 1.3)
- NFREQ-S-005: Complete audit trail for all operations

5. Integration Requirements
- Salesforce CRM for customer data sync
- Stripe for online payment processing
- Azure Blob Storage for document storage
- Azure AD for identity and access management
- Application Insights for monitoring and logging

6. User Roles
- Administrator: Full system access
- Customer Service Representative: Customer and policy lookup
- Claims Adjuster: Claims processing
- Finance Manager: Billing and payments
- Manager: Reporting and dashboards
- Auditor: Read-only access to all data

7. Data Migration Requirements
- Migrate all existing customer records
- Migrate all active and historical policies
- Migrate complete claim history
- Migrate billing and payment records
- Zero data loss requirement
- Data accuracy >99.99%

8. Compliance & Security
- GDPR compliance for customer data
- PCI DSS compliance for payment processing
- SOC2 certification for security controls
- Complete audit logging for compliance
";
    }

    private string GetMockPdfContent()
    {
        return @"
CUSTOMER REQUIREMENTS DOCUMENT
ABC Insurance Policy Management System Modernization

Project Scope:
Modernize legacy insurance management system from .NET Framework 4.5 to .NET 8 with cloud deployment.

Business Goals:
1. Improve application performance by 30%
2. Reduce infrastructure costs by 25%
3. Enable cloud deployment with auto-scaling
4. Improve security posture and compliance
5. Enhance user experience with modern UI
6. Support business growth to 10 million customers

Functional Requirements:
The system must support the following key capabilities:

Customer Management Module:
- Support creation of customer records with validation
- Provide advanced search by name, policy number, or email
- Allow editing of customer details
- Enable merging of duplicate customer records
- Support document upload for customer files

Policy Administration Module:
- Create new insurance policies with validation
- Renew policies at expiration
- Cancel active policies
- Suspend and reinstate suspended policies
- Maintain complete policy history
- Support policy document generation

Claims Processing Module:
- Register new insurance claims
- Upload supporting evidence documents
- Assign claims to claims adjusters
- Track claim status through workflow
- Approve or reject claims with audit trail
- Maintain complete claim history

Billing Module:
- Calculate premium amounts
- Generate invoices
- Send payment reminders
- Process refunds
- Support installment plans
- Track payment history

Non-Functional Requirements:

Performance:
- Customer search queries must complete in less than 2 seconds
- Dashboard page must load in less than 3 seconds
- Policy creation must complete in less than 5 seconds
- Document uploads must complete in less than 10 seconds

Availability:
- System must maintain 99.9% uptime SLA
- Support 5,000 concurrent users
- Database failover must occur within 1 minute
- No single point of failure

Security:
- Implement Azure Active Directory authentication
- Require multi-factor authentication for all users
- Encrypt all data at rest using SQL Server TDE
- Encrypt all data in transit using TLS 1.3
- Maintain complete audit trail of all operations
- Implement role-based access control

Compliance:
- GDPR compliance for customer data
- PCI DSS compliance for payment processing
- SOC2 Type II certification

Data Migration:
- Migrate all existing customer records
- Migrate all policies (active and historical)
- Migrate complete claim history
- Migrate billing and payment records
- Zero data loss requirement
- Maintain data accuracy >99.99%

Technology Stack:
- Platform: .NET 8
- Web Framework: ASP.NET Core
- Database: SQL Server 2022
- Cloud: Microsoft Azure
- Authentication: Azure AD
- Storage: Azure Blob Storage
- Monitoring: Application Insights

Implementation Constraints:
- Cutover window: Maximum 2 hours downtime
- Parallel execution: Legacy and new system must run concurrently during transition
- Policy numbers must remain unchanged
- No loss of customer data is acceptable
";
    }
}
