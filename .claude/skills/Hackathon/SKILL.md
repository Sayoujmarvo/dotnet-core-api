---
name: Hackathon CRD-to-Delivery
description: Transform Customer Requirements Document into user stories, acceptance criteria, and test cases. Use when analyzing requirements documents and need structured delivery artifacts.
arguments: [requirement_document, output_format]
allowed-tools: Bash(grep *) Read Write
when_to_use: Converting insurance/enterprise requirements documents into actionable user stories and test cases
---

# AI-Powered Requirement-to-Delivery Assistant

Transform a Customer Requirements Document (CRD) into structured software delivery artifacts: user stories, acceptance criteria, and test cases.

## Workflow

```
Customer Requirements Document
         │
         ▼
Extract Requirements
(Functional & Non-Functional)
         │
         ▼
Generate User Stories with Acceptance Criteria
         │
         ▼
Generate Test Cases
(Positive, Negative, Boundary)
         │
         ▼
Build Traceability Matrix
         │
         ▼
Export as Markdown/Excel
```

## Phase 1: Requirement Extraction

Analyze the CRD and extract:

- **Functional Requirements**: What the system must do
- **Non-Functional Requirements**: Performance, security, usability, scalability
- **Business Rules**: Constraints and validations
- **Integration Points**: External systems, APIs
- **User Roles**: Who interacts with the system
- **Ambiguities**: Missing or unclear requirements

Output format:
```
## Extracted Requirements

### Functional Requirements
- [REQ-001] User role: Claims Adjuster | Capability: Upload documents | Business Value: Accelerate claims processing

### Non-Functional Requirements
- [NFREQ-001] Performance: Document upload must complete within 30 seconds
- [NFREQ-002] Security: All documents encrypted at rest and in transit

### Business Rules
- [BR-001] Only policies in "Active" status can accept claims
- [BR-002] Claims must be assigned within 24 hours of submission

### Identified Ambiguities/Gaps
- [ ] What file formats are supported for document upload?
- [ ] What is the maximum file size for documents?
```

## Phase 2: User Story Generation

For each functional requirement, generate a user story using this format:

```
## Epic: Claims Management System

### User Story: [US-001] Upload Supporting Documents for Claim
**As a** Claims Adjuster  
**I want to** upload supporting documents (receipts, medical reports, police reports)  
**So that** claim processing can begin without delays  

**Business Value**: Medium | **Story Points**: 5 | **Priority**: High

**Dependencies**: 
- Claims database must be accessible
- File storage service must be operational

### Acceptance Criteria (Given–When–Then)

**AC-1: Valid document upload**
- **Given** a claims adjuster has an open claim
- **When** they upload a supported document (PDF, JPEG, PNG, DOCX)
- **Then** the document is stored successfully and assigned to the claim

**AC-2: File size validation**
- **Given** a claims adjuster attempts to upload a document
- **When** the file size exceeds 10 MB
- **Then** an error message is displayed: "File size exceeds 10 MB limit"

**AC-3: Unsupported file type rejection**
- **Given** a claims adjuster attempts to upload a document
- **When** the file type is not in the supported list
- **Then** an error is shown: "File type not supported. Supported formats: PDF, JPEG, PNG, DOCX"

**AC-4: Document metadata capture**
- **Given** a document is successfully uploaded
- **When** the upload completes
- **Then** metadata is captured: upload timestamp, user ID, document type, file size
```

## Phase 3: Test Case Generation

For each acceptance criterion, generate test cases covering:
- **Positive scenarios** (happy path)
- **Negative scenarios** (error conditions)
- **Boundary value tests** (edge cases)

Format:

```
## Test Cases for US-001: Upload Supporting Documents

### Test Case 1: TC-001-001 | Valid Document Upload - Positive
**Requirement**: AC-1  
**Test Type**: Positive | **Priority**: Critical  

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Navigate to Claims Details page | Page loads successfully |
| 2 | Click "Upload Document" button | File picker dialog opens |
| 3 | Select a valid PDF file (e.g., receipt.pdf) | File is selected |
| 4 | Click "Upload" button | Document is uploaded; success message appears |
| 5 | Verify document appears in claim record | Document listed with timestamp and file size |

**Test Data**: receipt.pdf (500 KB), claim_id: CLM-2024-001  
**Expected Result**: Document uploaded successfully  
**Status**: Pass/Fail

---

### Test Case 2: TC-001-002 | File Size Exceeds Limit - Negative
**Requirement**: AC-2  
**Test Type**: Negative | **Priority**: High  

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Navigate to Claims Details page | Page loads successfully |
| 2 | Click "Upload Document" button | File picker opens |
| 3 | Select a large file (15 MB) | File is selected |
| 4 | Click "Upload" button | Error displayed: "File size exceeds 10 MB limit" |
| 5 | Verify document is NOT added to claim | No document appears in claim record |

**Test Data**: large_file.pdf (15 MB)  
**Expected Result**: Upload rejected with error message  
**Status**: Pass/Fail

---

### Test Case 3: TC-001-003 | Unsupported File Type - Negative
**Requirement**: AC-3  
**Test Type**: Negative | **Priority**: High  

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Navigate to Claims Details page | Page loads successfully |
| 2 | Click "Upload Document" button | File picker opens |
| 3 | Select an unsupported file (e.g., script.exe, data.xlsx) | File is selected |
| 4 | Click "Upload" button | Error shown: "File type not supported..." |
| 5 | Verify document is NOT added | No document appears in claim |

**Test Data**: script.exe, data.xlsx  
**Expected Result**: Upload rejected  
**Status**: Pass/Fail

---

### Test Case 4: TC-001-004 | Boundary: Maximum Supported File Size - Positive
**Requirement**: AC-2  
**Test Type**: Boundary | **Priority**: Medium  

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Navigate to Claims Details | Page loads |
| 2 | Upload a file exactly 10 MB | File picker opens |
| 3 | Click "Upload" | Document uploaded successfully |

**Test Data**: file_10mb.pdf (exactly 10 MB)  
**Expected Result**: Upload succeeds (boundary value)  
**Status**: Pass/Fail

---

### Test Case 5: TC-001-005 | Boundary: Minimum File Size - Positive
**Requirement**: AC-1  
**Test Type**: Boundary | **Priority**: Low  

| Step | Action | Expected Result |
|------|--------|-----------------|
| 1 | Navigate to Claims Details | Page loads |
| 2 | Upload a minimal file (1 KB) | File picker opens |
| 3 | Click "Upload" | Document uploaded successfully |

**Test Data**: file_1kb.pdf (1 KB)  
**Expected Result**: Upload succeeds  
**Status**: Pass/Fail
```

## Phase 4: Traceability Matrix

Build complete traceability from requirement → user story → acceptance criteria → test cases:

```
## Traceability Matrix

| Requirement | User Story | Acceptance Criteria | Test Cases | Coverage |
|-------------|-----------|-------------------|-----------|----------|
| REQ-001: Upload documents | US-001 | AC-1, AC-2, AC-3, AC-4 | TC-001-001 to TC-001-005 | 100% |
| REQ-002: Search claims | US-002 | AC-5, AC-6, AC-7 | TC-002-001 to TC-002-004 | 100% |
| REQ-003: Assign claim adjuster | US-003 | AC-8, AC-9 | TC-003-001 to TC-003-003 | 100% |
| NFREQ-001: 30sec upload | US-001 (Performance) | AC-10 | TC-004-001 | 100% |
| BR-001: Active status check | US-003 | AC-11 | TC-005-001, TC-005-002 | 100% |
```

## Phase 5: Export Formats

### Markdown Output
Generates a complete `.md` file with all sections above.

### Excel Export
Creates structured Excel with sheets:
- Requirements
- User Stories
- Acceptance Criteria
- Test Cases
- Traceability Matrix

### Azure DevOps/Jira Format
JSON format compatible with Azure DevOps and Jira for direct import.

## Best Practices

1. **Clarify Ambiguities**: Flag missing information and ask for clarification
2. **Use Standard Formats**: Follow Given–When–Then for acceptance criteria; Arrange–Act–Assert for test cases
3. **Ensure Complete Coverage**: Every requirement should map to at least one user story and test case
4. **Prioritize**: Mark user stories and test cases as Critical, High, Medium, Low
5. **Track Dependencies**: Document interdependencies between stories
6. **Test Edge Cases**: Include boundary value and negative test scenarios

## Execution Steps

1. **Read the CRD document** (provided as argument)
2. **Extract all requirements** using Phase 1 methodology
3. **Generate user stories** with acceptance criteria (Phase 2)
4. **Create test cases** for each acceptance criterion (Phase 3)
5. **Build traceability matrix** linking all artifacts (Phase 4)
6. **Export in requested format** (Markdown, Excel, or JSON)

## Output Deliverables

- ✅ Extracted Requirements document
- ✅ Epic & User Stories with Acceptance Criteria (Given–When–Then)
- ✅ Comprehensive Test Cases (Positive, Negative, Boundary)
- ✅ Traceability Matrix (Requirement → Story → AC → Test Case)
- ✅ Summary metrics (requirement coverage, test case count, gaps identified)
