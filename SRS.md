# Software Requirements Specification (SRS)

**Project Name:** PP.ServiceManager  
**Version:** 1  
**Date:** 2025‑08‑16  
**Author(s):** Paulo Pocinho  
**Approved by:**

---

## 1. Introduction

### 1.1 Purpose

This document specifies the functional and non‑functional requirements for the PP.ServiceManager system — a Windows Service exposing a secure RESTful API for managing other Windows services.  
The intended audience includes software developers, QA engineers, system administrators and future maintainers.

### 1.2 Scope

PP.ServiceManager provides remote start, stop, and restart control for Windows services, with API key authentication, structured logging and OpenAPI documentation.  
It will be deployed as a Windows Service and consumed via minimal API endpoints.

### 1.3 Document Overview

Section 2 describes the overall system context.  
Section 3 defines the specific functional and non‑functional requirements.  
Sections 4–6 cover verification, traceability, and appendices.

---

## 2. Overall Description

### 2.1 System Environment

- Platform: Windows (service host)  
- Framework: .NET 9.0, ASP.NET Core Web API  
- Libraries: NLog, Microsoft.Extensions.Hosting.WindowsServices, System.ServiceProcess.ServiceController, Swashbuckle/OpenAPI

### 2.2 Product Perspective

The application operates as a Windows Service with a REST API layer. It interacts with Windows service control APIs to perform lifecycle operations.

### 2.3 Stakeholders and User Classes

- **System Administrators:** Execute service control operations remotely.  
- **Developers:** Maintain and extend the codebase.  
- **Support Personnel:** Diagnose and troubleshoot deployments.

### 2.4 Constraints

- Windows‑only (uses `System.ServiceProcess.ServiceController`)  
- API key authentication (no built‑in UI)  
- Only MIT‑licensed or compatible dependencies

### 2.5 Assumptions & Dependencies

- Caller has appropriate Windows privileges for service control.  
- Target services exist and support the requested operations.  
- Configuration provided via `appsettings.json`.

---

## 3. Specific Requirements

### 3.1 Functional Requirements (FR)

| ID   | Description | Priority | Verification | Traceability |
|------|-------------|----------|--------------|--------------|
| FR-01 | Start a Windows Service using a `ServiceControlOptions` payload and returning `ServiceOperationResult`. | High | Unit and integration test | UN‑1 → FR-01 → TC‑01 |
| FR-02 | Stop a Windows Service; same input/output pattern as FR-01. | High | Unit and integration test | UN‑01 → FR-02 → TC‑02 |
| FR-03 | Restart a Windows Service; stop then start with timeout handling. | High | Integration test | UN‑01 → FR-03 → TC‑03 |
| FR-04 | Expose API Endpoints: POST `/restart`, `/start`, `/stop` via minimal APIs. | High | API contract test | UN‑01 → FR-04 → TC‑04 |
| FR-05 | API Key Authentication middleware validates `X-Api-Key` header against configuration. | High | Security test | UN‑04 → FR-05 → TC‑05 |
| FR-06 | Generate OpenAPI documentation in development mode. | Medium | API doc inspection | UN‑4 → FR-06 → TC‑06 |
| FR-07 | Exception handling maps known errors to HTTP codes (`ServiceNotFoundException` → 404, `InvalidOperationException` → 500). | High | Error simulation test | UN‑02 → FR-07 → TC‑07 |
| FR-08 | Logging of application start, operations, and errors via NLog. | Medium | Log inspection | UN‑02 → FR-08 → TC‑08 |
| FR-09 | Host as a Windows Service named `PP.ServiceManager`. | High | Deployment validation | UN‑01 → FR-09 → TC‑09 |
| FR-10 | Configure operation timeout via `ServiceControlOptions.OperationTimeoutSeconds`. | Medium | Config test | UN‑01 → FR-10 → TC‑10 |

---

### 3.2 Non‑Functional Requirements (NFR)

| ID    | Description | Priority | Verification | Traceability |
|-------|-------------|----------|--------------|--------------|
| NFR-01 | Security: Enforce API key auth, minimal exposed surface, run with least privileges. | High | Penetration test | QP‑01 → NFR-01 → TC‑12 |
| NFR-02 | Reliability: Handle exceptions, ensure clean lifecycle with timeouts; MTTR ≤ 5 min. | High | Reliability test | QP‑02 → NFR-02 → TC‑13 |
| NFR-03 | Scalability: Stateless API, async methods, handle ≥ 50 concurrent requests. | Medium | Load test | QP‑03 → NFR-03 → TC‑14 |
| NFR-04 | Performance: Respond to API calls within 500 ms after receiving service status change confirmation. | Medium | Performance test | QP‑04 → NFR-04 → TC‑15 |
| NFR-05 | Maintainability: Interfaces segregated; code modules with cyclomatic complexity ≤ 10; full unit test coverage of service manager methods. | High | Code analysis | QP‑05 → NFR-05 → TC‑16 |
| NFR-06 | Observability: Log retention ≥ 90 days, error categorization, expose OpenAPI spec in development. | Medium | Log review | QP‑06 → NFR-06 → TC‑17 |
| NFR-07 | Portability: Explicitly Windows‑only; not cross‑platform. | Low | Platform review | QP‑07 → NFR-07 → TC‑18 |
| NFR-08 | Compliance: Licensed under MIT; include versioning and documentation. | High | Compliance audit | QP‑08 → NFR-08 → TC‑19 |

---

### 3.3 External Interface Requirements

**User Interfaces**  

- None; API is machine‑consumed.

**Software Interfaces**  

- REST API: JSON payloads, `application/json` content type.  
- Authentication: `X-Api-Key` header required on all requests.  
- OpenAPI JSON at `/openapi/PP.ServiceManager.json` in development.

**Communication Interfaces**  

- HTTPS endpoints; TLS 1.3 required.

---

### 3.4 Data Requirements

- **ServiceControlOptions:** `{ ServiceName: string, OperationTimeoutSeconds: ushort }`  
- **ServiceOperationResult:** `{ ServiceName: string, Action: string, Status: string, Message?: string }`

---

## 4. Verification & Validation

- **Verification Plan:** Unit tests for service logic, integration tests for API routes, security tests for authentication.  
- **Validation Plan:** Deploy in test environment; confirm requirements met with simulated target services.

---

## 5. Traceability

| Requirement ID | Stakeholder Need | Design Component | Test Case ID |
|----------------|------------------|------------------|--------------|
| FR-01 | UN‑01 | WindowsServiceManager.StartServiceAsync | TC‑01 |
| FR-02 | UN‑01 | WindowsServiceManager.StopServiceAsync | TC‑02 |
| FR-03 | UN‑01 | WindowsServiceManager.RestartServiceAsync | TC‑03 |
| NFR-02 | QP‑02 | Timeout handling in ServiceControlOptions | TC‑13 |

---

## 6. Appendices

### 6.1 Change Log

| Version | Date | Description |
|---------|------|-------------|
| 1 | 2025‑08‑16 | Initial release |

### 6.2 Future Enhancements

- Add endpoint to query service status.  
- Support JWT token authentication.  
- Implement health‑check endpoint.  
- Develop UI dashboard.

### 6.3 Definitions, Acronyms, Abbreviations

- **API** — Application Programming Interface  
- **DTO** — Data Transfer Object  
- **FR** — Functional Requirement  
- **NFR** — Non‑Functional Requirement  
- **MTTR** — Mean Time to Recovery
- **QP** — Quality Property
- **TC** — Test Case
- **UN** — User Need  

### 6.4 References

- .NET 9.0 documentation (Microsoft)  
- NLog documentation

### Appendix A - User Needs (Baseline vs Proposed Additions)

| UN ID  | Original SRS User Need (Baseline) | Proposed Addition (Not in Original SRS) |
|-|-|-|
| UN‑01  | As a system administrator, I need to remotely start and stop Windows services so that I can manage servers without physical access. | — |
| UN‑02  | I need secure authentication before executing any service control commands to prevent unauthorised changes. | — |
| UN‑03  | I need a detailed action log showing all service changes (user, timestamp, action) for audit purposes. | — |
| UN‑04  | — | I need to view the real‑time status of a specific Windows service to quickly identify operational issues. |
| UN‑05  | — | I need to configure service start parameters (delay, recovery actions) to optimise performance after restarts. |
| UN‑06  | — | I need to search and filter the list of services to quickly locate the target service. |

### Appendix B – Requirements Traceability Matrix

This appendix contains the Requirements Traceability Matrix (RTM) for PP.ServiceManager, mapping each User Need (UN) to its corresponding Functional and Non‑Functional Requirements (FR/NFR) and associated Test Cases (TC).  
Items are explicitly labeled as **Baseline** (from the original SRS scope) or **Proposed Addition** (enhancements not in the baseline scope).  

The RTM in this appendix represents the *approved baseline* at the time of this SRS’s release.  
A live, working version of the RTM — which may include updates beyond the baseline — is maintained as a separate controlled document within the project's configuration management system.  
Stakeholders should refer to the live RTM for the most current status, while this appendix serves as the reference for the signed‑off scope.

| UN ID| UN Status| User Need Description| FR/NFR ID(s)| FR/NFR Status| Requirement Description| TC ID(s)| TC Status| Test Case Description |
|-|-|-|-|-|-|-|-|-|
| UN‑01 | Baseline | As a system administrator, I need to remotely start and stop Windows services so that I can manage servers without physical access. | FR‑01, FR‑02 | Baseline | FR‑01: API shall start a given Windows service via `/start` endpoint.<br>FR‑02: API shall stop a given Windows service via `/stop` endpoint. | TC‑01, TC‑02  | Baseline | TC‑01: Call `/start` and assert service status changes to `Running` within timeout.<br>TC‑02: Call `/stop` and assert status changes to `Stopped`. |
| UN‑02  | Baseline | I need secure authentication before executing any service control commands to prevent unauthorised changes. | NFR-01 | Baseline   | NFR‑01: Enforce API key auth, minimal exposed surface, run with least privileges. | TC‑12 | Baseline | TC‑12: Attempt command without key — expect 401. |
| UN‑03  | Baseline | I need a detailed action log showing all service changes (user, timestamp, action) for audit purposes. | FR‑08, NFR‑06 | Baseline | FR‑08: System shall log all service control actions with metadata.<br>NFR‑06: Logs must be tamper proof. | TC‑08, TC‑17  | Baseline | TC‑08: Perform action and verify corresponding log entry.<br>TC‑17: Attempt to alter log and verify tamper detection. |
| UN‑04  | Proposed Addition   | I need to view the real‑time status of a specific Windows service to quickly identify operational issues. | FR‑11 | Proposed Addition   | FR‑11: System shall provide current status of a service via `/status` endpoint. | TC‑20 | Proposed Addition | TC‑20: Call `/status` and assert returned state matches actual service state on host. |
| UN‑05  | Proposed Addition   | I need secure authentication before executing any service control commands to prevent unauthorised changes. | NFR‑09, NFR-10 | Proposed Addition   | NFR‑09: All endpoints must require token‑based authentication.<br>NFR‑10: Tokens must expire after configurable timeout. | TC‑21, TC-22 | Proposed Addition | TC‑21: Attempt command without token — expect 401.<br>TC‑22: Attempt command with expired token — expect 401. |
| UN‑06  | Proposed Addition   | I need to search and filter the list of services to quickly locate the target service. | FR‑12 | Proposed Addition   | FR‑12: System shall provide search/filter capability by name, status, or startup type. | TC‑23 | Proposed Addition   | TC‑23: Apply search/filter parameters and assert returned list matches criteria. |

---
