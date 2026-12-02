## 1. TECH STACK — 표준 기술 스택

### 1.1 Development Environment
- Primary IDE: Visual Studio 2026
- Secondary IDE: Visual Studio Code
- Legacy IDE: Visual Studio 2022
- Language: C#
- Target Framework: .NET 10 LTS
- .NET SDK: 10.x
- OS: Windows 11
- Encoding: UTF-8

### 1.2 Frontend — Blazor
- Framework: Blazor Web App (.NET 10)
- Target Framework: net10.0
- Language: C#
- UI Technology: Razor Components (.razor)
- Rendering Mode: Interactive WebAssembly
- UI Library: MudBlazor
- Future UI Components: DevExpress Blazor
- HTTP Communication: HttpClient + IHttpClientFactory
- JSON Serialization: System.Text.Json
- Dependency Injection: Microsoft.Extensions.DependencyInjection
- API Communication: HTTPS / REST / JSON

### 1.3 Backend — ASP.NET Core Web API
- Framework: ASP.NET Core 10
- Language: C#
- API Architecture: RESTful API
- API Implementation: Controller-based Web API
- API Specification: OpenAPI
- API Documentation UI: Swagger UI 또는 Scalar
- ORM: Entity Framework Core 10
- Database Provider: Oracle.EntityFrameworkCore
- ADO.NET Provider: Oracle.ManagedDataAccess.Core
- SQL Optimization: Dapper (필요 시)
- Logging: Serilog
- Validation: FluentValidation
- Object Mapping: Manual Mapping / Mapster (선택)
- Authentication: 프로젝트 인증 정책에 따름
- Authorization: ASP.NET Core Authorization
- Exception Handling: IExceptionHandler / ProblemDetails

### 1.4 Database
- DBMS: Oracle Database 21c Express Edition (XE)
- Database Architecture: CDB / PDB
- Default PDB Service: XEPDB1
- SQL Dialect: Oracle SQL
- Procedural Language: PL/SQL
- Data Access: EF Core 기본, Dapper 선택
- Database Driver: Oracle Managed Data Access (ODP.NET)
- Database Connection: SERVICE_NAME 기반 연결
- SQL Compatibility: Oracle Database 21
- Database Schema: 업무용 별도 Schema 사용
- Database Schema Management: 프로젝트 DB 변경 정책 준수
- Database Migration: EF Core Migrations는 승인 후 실행