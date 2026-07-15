---
name: ABC Insurance CRD-to-Delivery
description: Transform ABC Insurance Policy Management System modernization requirements into user stories, acceptance criteria, and test cases. Use when generating delivery artifacts for .NET 8 migration.
arguments: [module, output_format]
allowed-tools: Bash(grep *) Read Write
when_to_use: ABC Insurance modernization project - converting Customer Requirements Document into actionable user stories and test cases for Customer Management, Policy Administration, Claims, Billing, Payments modules
---

# ABC Insurance Policy Management System Modernization
## AI-Powered Requirement-to-Delivery Assistant

Transform ABC Insurance Customer Requirements Document into structured software delivery artifacts optimized for .NET 8 migration with Azure cloud deployment.

## ABC Insurance Modules

Select module to generate requirements:
- **Customer Management**: Create/edit/search customers, merge duplicates, upload documents
- **Policy Administration**: Create/renew/cancel/suspend/reinstate policies, view history, print documents
- **Claims**: Register, upload evidence, assign adjuster, track status, approve/reject
- **Billing**: Premium calculation, invoicing, payment reminders, refunds, installment plans
- **Payments**: Credit card, ACH, bank transfer, online gateway, receipts, audit logs

## Workflow

```
ABC Insurance CRD
      │
      ▼
Extract Module Requirements
(Functional & Non-Functional per Module)
      │
      ▼
Map to User Roles
(Admin, Customer Service, Claims Adjuster, Finance, Manager, Auditor)
      │
      ▼
Generate User Stories with Acceptance Criteria
(.NET 8, Azure, SQL Server 2022 Context)
      │
      ▼
Generate Test Cases
(Performance SLAs: <2s search, <3s dashboard, <5s policy creation)
      │
      ▼
Build Traceability Matrix
(Requirements → Stories → ACs → Test Cases)
      │
      ▼
Export as Markdown/Excel/Azure DevOps
```

## Phase 1: ABC Insurance Requirement Extraction

Extract module-specific requirements from ABC Insurance CRD:

### For Selected Module, Extract:
- **Functional Requirements**: Core business capabilities
- **Non-Functional Requirements**: 
  - **Performance**: Search <2s, Dashboard <3s, Policy Creation <5s
  - **Availability**: 99.9% uptime
  - **Scalability**: 5,000 concurrent users, 2M policies, 10M customers
  - **Security**: Azure AD, MFA, RBAC, Encryption (TLS 1.3), Audit Logs
- **Data Constraints**: GDPR, PCI DSS, SOC2 compliance
- **Integration Points**: Salesforce, Stripe, Azure Blob Storage, Azure AD, Application Insights
- **User Roles**: Admin, Customer Service, Claims Adjuster, Finance, Manager, Auditor
- **Technical Stack**: .NET 8, SQL Server 2022, Azure App Service, Docker, Redis, Service Bus
- **Migration Constraints**: 2-hour cutover window, >99.99% data accuracy, parallel execution with legacy system

Example output for Claims module:
```
## Extracted Requirements: Claims Module

### Functional Requirements
- [REQ-C-001] Claims Adjuster can register claim with policy reference
- [REQ-C-002] System generates unique claim ID (linked to Policy Number)
- [REQ-C-003] Claim status workflow: Open → Assigned → Under Review → Pending Documents → Approved/Rejected → Closed
- [REQ-C-004] Adjuster can upload evidence documents (receipt, medical report, police report)
- [REQ-C-005] Manager can approve/reject claims with audit trail

### Non-Functional Requirements
- [NFREQ-C-001] Claim registration must complete in <5 seconds
- [NFREQ-C-002] Claim search results within <2 seconds
- [NFREQ-C-003] Support 10,000 concurrent claim submissions during peak hours
- [NFREQ-C-004] 99.9% uptime SLA
- [NFREQ-C-005] All claim data encrypted at rest (SQL Server TDE) and in transit (TLS 1.3)
- [NFREQ-C-006] Complete audit trail for all claim actions (who, what, when)

### Data Compliance
- [COMP-001] GDPR: Customer PII must be anonymized after 7 years
- [COMP-002] PCI DSS: No sensitive payment data in claim attachments
- [COMP-003] SOC2: All claim modifications logged and accessible to Auditors

### Integration Points
- [INT-001] Email notification via SMTP/Microsoft Graph when claim status changes
- [INT-002] Document storage in Azure Blob Storage with encryption
- [INT-003] User authentication via Azure AD with MFA
- [INT-004] Logging to Application Insights for monitoring
- [INT-005] Optional Salesforce CRM sync for customer claim history

### User Roles & Permissions
- **Claims Adjuster**: Register, update claim, upload evidence, view history
- **Manager**: Approve/reject claims, reassign adjuster, view reports
- **Administrator**: Full system access, user management
- **Auditor**: Read-only access to all claims and audit logs

### Identified Ambiguities
- [ ] Maximum file size for evidence documents?
- [ ] Concurrent claim registrations from same adjuster?
- [ ] Escalation workflow for rejected claims?
```

## Phase 2: ABC Insurance User Story Generation

For each ABC Insurance functional requirement, generate user stories tied to module and user role:

### Claims Module Example

```
## Epic: Claims Lifecycle Management (.NET 8 Migration)

### User Story: [ABC-CLM-001] Register Insurance Claim as Claims Adjuster
**As a** Claims Adjuster  
**I want to** register a claim by providing policy number, claim type, and date of loss  
**So that** the claim enters the system with a unique claim ID and can be assigned for processing  

**Module**: Claims | **Tech Stack**: .NET 8 Core, SQL Server 2022, Azure App Service  
**Business Value**: High | **Story Points**: 8 | **Priority**: Critical  
**Performance SLA**: Claim registration must complete in <5 seconds

**Dependencies**: 
- Policy database integration (policy must exist and be active)
- Azure SQL Server 2022 connectivity
- Claim ID generation service
- Azure AD authentication for user context

**Acceptance Criteria (Given–When–Then)**

**AC-1: Valid claim registration**
- **Given** a claims adjuster is logged in via Azure AD
- **When** they enter a valid active policy number, select claim type (auto/home/health/life/commercial), and enter date of loss
- **Then** system generates unique claim ID, sets status to "Open", records timestamp, and returns confirmation within <5 seconds

**AC-2: Invalid policy number rejection**
- **Given** a claims adjuster attempts to register a claim
- **When** they enter a policy number that doesn't exist or is in "Suspended" status
- **Then** error message displays: "Policy not found or inactive" and claim registration is blocked

**AC-3: Audit trail logging**
- **Given** a claim is successfully registered
- **When** the registration completes
- **Then** audit log records: ClaimID, AdjusterID (from Azure AD), PolicyID, Timestamp, Action="ClaimCreated" in SQL Server

**AC-4: SQL Server transaction handling**
- **Given** concurrent claim registrations occur
- **When** multiple adjsters register claims simultaneously
- **Then** all claims are assigned unique IDs with no conflicts (handle 5,000 concurrent users)

**AC-5: GDPR compliance check**
- **Given** a claim is created
- **When** customer PII is captured
- **Then** system flags PII fields for encryption at rest (SQL Server TDE) and in transit (TLS 1.3)

**AC-6: Performance benchmark**
- **Given** 10,000 concurrent claims registrations
- **When** load testing runs
- **Then** 95th percentile response time is <5 seconds on Azure App Service

---

### User Story: [ABC-CLM-002] Upload Evidence Documents to Claim
**As a** Claims Adjuster  
**I want to** upload evidence documents (receipts, invoices, medical reports, police reports) to a claim  
**So that** supporting documentation is attached and accessible for review and approval  

**Module**: Claims | **Tech Stack**: .NET 8, Azure Blob Storage, Azure App Service  
**Business Value**: High | **Story Points**: 5 | **Priority**: High  

**Acceptance Criteria**

**AC-1: Supported file type upload**
- **Given** a claims adjuster has an open/assigned claim
- **When** they select and upload a supported file (PDF, JPEG, PNG, DOCX)
- **Then** file is stored in Azure Blob Storage with encryption, linked to ClaimID, and metadata (filename, upload timestamp, size, uploader ID) recorded in SQL Server

**AC-2: File size validation**
- **Given** a claims adjuster attempts to upload a document
- **When** file size exceeds 10 MB
- **Then** upload is rejected with error: "File size cannot exceed 10 MB. Your file is X MB."

**AC-3: Unsupported file type rejection**
- **Given** a claims adjuster selects a file for upload
- **When** file type is .exe, .zip, .bat, or other unsupported type
- **Then** error message: "Unsupported file type. Allowed: PDF, JPEG, PNG, DOCX"

**AC-4: Virus scanning (security)**
- **Given** a file is uploaded
- **When** upload completes
- **Then** Azure Blob Storage malware scanning runs asynchronously; if threat detected, file is quarantined and adjuster notified

**AC-5: Audit trail for compliance**
- **Given** document upload completes
- **When** action completes
- **Then** audit log records: ClaimID, DocumentType, Filename, Size, UploaderID, UploadTime, StorageLocation (for SOC2 compliance)

**AC-6: Performance SLA**
- **Given** 1000 concurrent uploads
- **When** documents upload to Azure Blob Storage
- **Then** 95th percentile upload time is <10 seconds
```

## Phase 3: ABC Insurance Test Case Generation

For each ABC Insurance acceptance criterion, generate test cases covering:
- **Positive scenarios** (happy path)
- **Negative scenarios** (error conditions & security)
- **Boundary & Performance tests** (SLA compliance: <5s registration, <2s search, <3s dashboard)
- **Security & Compliance tests** (Azure AD, TLS 1.3 encryption, audit trail, GDPR, PCI DSS, SOC2)
- **Load & Scalability tests** (5,000 concurrent users, 2M policies, 10M customers)

### Example: Test Cases for ABC-CLM-001 & ABC-CLM-002

```
### TC-CLM-001-001 | Valid Claim Registration - Positive
**Requirement**: AC-1 (ABC-CLM-001) | **Module**: Claims | **Tech**: .NET 8, SQL Server 2022, Azure AD  
**Test Type**: Positive | **Priority**: Critical | **SLA**: <5 seconds

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Login as Claims Adjuster via Azure AD | Authentication successful, user ID captured |
| 2 | Navigate to Claims > Register Claim | Page loads in <3 seconds |
| 3 | Enter valid policy number (POL-2024-001) | Policy lookup returns Active status |
| 4 | Select claim type: "Auto Insurance" | Dropdown displays claim types |
| 5 | Click "Register Claim" | Unique ClaimID generated (CLM-2024-XXXXX), Status=Open |
| 6 | Confirm registration <5 seconds | Success page with ClaimID displayed |
| 7 | Verify SQL Server audit log | Log entry: ClaimID, AdjusterID, PolicyID, Timestamp, Action=ClaimCreated |

**Expected Result**: ✅ PASS (Claim registered, ID generated, audit logged)

---

### TC-CLM-001-002 | Invalid Policy Rejection - Negative
**Requirement**: AC-2 (ABC-CLM-001) | **Priority**: High

**Expected Result**: ✅ PASS (Registration blocked, error message displayed)

---

### TC-CLM-001-006 | Performance: Concurrent Claims - Load Test
**Requirement**: AC-6 (ABC-CLM-001) | **Priority**: Critical | **SLA**: 5,000 concurrent users

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Load test: 1,000 concurrent claim registrations | Azure App Service handles requests |
| 2 | Monitor Application Insights | 95th percentile response time <5 seconds |
| 3 | Verify SQL Server transaction isolation | All claims assigned unique IDs, no conflicts |

**Expected Result**: ✅ PASS (All registrations complete within SLA)

---

### TC-CLM-002-001 | Valid PDF Upload to Azure Blob - Positive
**Requirement**: AC-1 (ABC-CLM-002) | **Tech**: .NET 8, Azure Blob Storage, TLS 1.3  
**Test Type**: Positive | **Priority**: Critical | **SLA**: <10 seconds

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Login as Claims Adjuster via Azure AD | Authentication successful |
| 2 | Open claim CLM-2024-00001 | Page loads in <3 seconds |
| 3 | Click "Upload Evidence" | File picker opens |
| 4 | Select valid PDF (receipt.pdf, 500 KB) | File selected |
| 5 | Click "Upload" | File transmitted via TLS 1.3 |
| 6 | Verify completion <10 seconds | Success message displayed |
| 7 | Verify metadata in SQL Server | Record: ClaimID, DocumentID, Filename, Size, UploaderID, UploadTime |
| 8 | Verify Azure Blob encryption | File encrypted at rest |

**Expected Result**: ✅ PASS (File uploaded, metadata logged, encrypted)

---

### TC-CLM-002-003 | Unsupported File .EXE Blocked - Security
**Requirement**: AC-3 (ABC-CLM-002) | **Priority**: Critical | **Security**: Malware prevention

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Select unsupported file (script.exe) | File selected |
| 2 | Click "Upload" | Error: "Unsupported file type. Allowed: PDF, JPEG, PNG, DOCX" |
| 3 | Upload blocked | File NOT transmitted to Azure Blob |

**Expected Result**: ✅ PASS (File blocked, security enforced)

---

### TC-CLM-002-005 | Audit Trail - SOC2 Compliance
**Requirement**: AC-5 (ABC-CLM-002) | **Priority**: High | **Compliance**: SOC2

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Upload document to claim | Upload completes |
| 2 | Query SQL Server audit log | Entry: ClaimID, DocumentID, Filename, Size, UploaderID, UploadTime, StorageLocation |
| 3 | Verify RBAC on audit log | Only Auditor & Admin can read; Claims Adjuster has no access |

**Expected Result**: ✅ PASS (Audit logged, RBAC enforced)

---

### TC-CLM-002-006 | Performance: 1000 Concurrent Uploads
**Requirement**: AC-6 (ABC-CLM-002) | **Priority**: High | **SLA**: 95th percentile <10 seconds

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Load test: 1,000 concurrent uploads to Azure Blob Storage | All requests processed |
| 2 | Monitor via Application Insights | 95th percentile upload time <10 seconds |

**Expected Result**: ✅ PASS (All uploads within SLA)
```

## Phase 4: ABC Insurance Traceability Matrix

Complete traceability across all ABC Insurance modules with focus on data accuracy (>99.99%) and cutover constraints (2-hour downtime max):

```
## Example Traceability: Claims Module

| Requirement | User Story | Acceptance Criteria | Test Cases | Compliance | Coverage |
|-------------|-----------|-------------------|-----------|-----------|----------|
| REQ-C-001: Register claim | ABC-CLM-001 | AC-1, AC-2, AC-3, AC-4, AC-5, AC-6 | TC-CLM-001-001 to TC-CLM-001-006 | SOC2, GDPR | 100% |
| REQ-C-004: Upload evidence | ABC-CLM-002 | AC-1, AC-2, AC-3, AC-4, AC-5, AC-6 | TC-CLM-002-001 to TC-CLM-002-006 | PCI DSS, SOC2 | 100% |
| NFREQ-C-001: <5s registration | ABC-CLM-001 (Perf) | AC-6 | TC-CLM-001-006 | SLA | 100% |
| NFREQ-C-002: <2s claim search | ABC-CLM-003 (Search) | AC-7 | TC-CLM-003-001 to TC-CLM-003-003 | Performance | 100% |
| COMP-001: GDPR PII protection | ABC-CLM-001, ABC-CLM-002 | AC-5 (encryption) | TC-CLM-004-001 to TC-CLM-004-002 | GDPR | 100% |
| INT-001: Email notification | ABC-CLM-004 (Notification) | AC-8, AC-9 | TC-CLM-005-001 to TC-CLM-005-002 | Integration | 100% |
```

## Phase 5: ABC Insurance Export Formats

### Markdown Output
Complete module breakdown with:
- Requirements (Functional, Non-Functional, Business Rules)
- User Stories with Acceptance Criteria (Given–When–Then)
- Test Cases (Positive, Negative, Performance, Security, Compliance)
- Traceability Matrix (Requirement → Story → AC → Test Case)
- Compliance mapping (GDPR, PCI DSS, SOC2)

### Excel Export
Structured workbook with sheets:
- **Module Summary**: Overview of selected module
- **Requirements**: All requirements with tags (Functional, Non-Functional, Compliance)
- **User Stories**: Stories with story points, priorities, dependencies
- **Acceptance Criteria**: Given–When–Then format, testability, SLAs
- **Test Cases**: Positive, negative, boundary, performance, security scenarios
- **Traceability Matrix**: Cross-links requirements, stories, ACs, test cases
- **Compliance Checklist**: GDPR, PCI DSS, SOC2 verification per test case

### Azure DevOps JSON
Import-ready format for Azure DevOps with:
- Work Items (epics, user stories, tasks)
- Test Plans & Test Cases
- Acceptance Criteria as test step descriptions
- Traceability links between work items
- Compliance tags for audit trails

### Jira JSON
Import-ready format for Jira with:
- Epics, User Stories, Tasks
- Test Cases as subtasks
- Custom fields: SLA, Compliance, Module
- Story point estimates
- Priority & dependency mapping

## ABC Insurance-Specific Considerations

### Performance SLAs
- Customer search: <2 seconds
- Dashboard load: <3 seconds
- Policy creation: <5 seconds
- Document upload: <10 seconds
- Claim registration: <5 seconds

### Compliance & Security
- **GDPR**: PII anonymization after 7 years, encryption at rest (TDE) & in transit (TLS 1.3)
- **PCI DSS**: No payment card data in documents; secure payment gateway (Stripe)
- **SOC2**: Complete audit trail for all claim modifications; role-based access control
- **Data Accuracy**: >99.99% for migration validation

### Migration Constraints
- **Cutover Window**: Max 2 hours downtime
- **Parallel Execution**: Legacy system runs alongside new system during transition
- **Policy Number Preservation**: All existing policy numbers remain unchanged
- **Data Loss**: Zero tolerance for historical data loss
- **Reporting**: Legacy reporting format supported for 6+ months post-migration

### User Roles (RBAC)
- **Administrator**: Full access to all modules, user management
- **Customer Service**: Customer Management, Policy Lookup only
- **Claims Adjuster**: Claims module only (register, upload, track)
- **Finance**: Billing & Payments only
- **Manager**: Reports & Dashboards, claim approvals
- **Auditor**: Read-only access to all modules + audit logs

## Best Practices

1. **Module-Focused Generation**: Select one ABC Insurance module per skill invocation for precision
2. **SLA Validation**: Every test case includes performance benchmark aligned to ABC's SLAs
3. **Compliance Mapping**: Each test case tagged with compliance requirement (GDPR, PCI DSS, SOC2)
4. **Tech Stack Alignment**: User stories reference .NET 8, SQL Server 2022, Azure stack
5. **Cutover Readiness**: Test cases include data migration validation & parallel execution scenarios
6. **Traceability**: Every requirement maps to user story, acceptance criteria, and test case

## Execution Steps

1. **Select ABC Insurance module** (Customer Management, Policy, Claims, Billing, Payments)
2. **Extract module-specific requirements** using Phase 1 (ABC Insurance context)
3. **Generate user stories** with .NET 8/Azure-aware acceptance criteria (Phase 2)
4. **Create test cases** covering positive, negative, performance, security, compliance (Phase 3)
5. **Build traceability matrix** with compliance tags (Phase 4)
6. **Export** as Markdown, Excel, Azure DevOps, or Jira (Phase 5)

## Output Deliverables

- ✅ Module-specific Requirements extraction (Functional, Non-Functional, Business Rules)
- ✅ Epics & User Stories with .NET 8/Azure acceptance criteria (Given–When–Then)
- ✅ Comprehensive Test Cases (Positive, Negative, Boundary, Performance, Security, Compliance)
- ✅ Traceability Matrix (Requirement → Story → AC → Test Case → Compliance)
- ✅ ABC Insurance SLA & Compliance metrics
- ✅ Data migration validation checklist
- ✅ Summary: requirement coverage, test case count, compliance gaps, cutover readiness
