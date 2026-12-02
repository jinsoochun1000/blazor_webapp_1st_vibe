# KMS 지식관리 시스템 바이브 코딩 규칙 (rules.md)

## 1. TECH STACK — 표준 기술 스택

### 1.1 Development Environment
- Primary IDE: Visual Studio 2026
- Secondary IDE: Visual Studio Code
- Legacy IDE: Visual Studio 2022
- Language: C# (.NET 10 LTS)
- Target Framework: `net10.0`
- .NET SDK: 10.x (현재 환경: 10.0.401)
- OS: Windows 11
- Encoding: UTF-8

### 1.2 Frontend — Blazor
- Framework: Blazor Web App / Blazor WebAssembly (.NET 10)
- Target Framework: `net10.0`
- Language: C#
- UI Technology: Razor Components (`.razor`)
- Rendering Mode: Interactive WebAssembly (`@rendermode InteractiveWebAssembly`)
- UI Library: MudBlazor (v8.x / v9.x 최신 호환 버전)
- Future UI Components: DevExpress Blazor
- HTTP Communication: `HttpClient` + `IHttpClientFactory`
- JSON Serialization: `System.Text.Json`
- Dependency Injection: `Microsoft.Extensions.DependencyInjection`
- API Communication: HTTPS / REST / JSON

### 1.3 Backend — ASP.NET Core Web API
- Framework: ASP.NET Core 10
- Target Framework: `net10.0`
- Language: C#
- API Architecture: RESTful API
- API Implementation: Controller-based Web API (`[ApiController]`)
- API Specification: OpenAPI / Scalar / Swagger UI
- ORM: Entity Framework Core 10 (`Oracle.EntityFrameworkCore` 10.x)
- ADO.NET Provider: `Oracle.ManagedDataAccess.Core`
- SQL Optimization: Dapper (필요 시)
- Logging: Serilog
- Validation: FluentValidation 또는 DataAnnotations
- Object Mapping: Manual Mapping / Mapster (선택)
- Authorization: ASP.NET Core Authorization
- Exception Handling: `IExceptionHandler` / `ProblemDetails`

### 1.4 Database
- DBMS: Oracle Database 21c Express Edition (XE)
- Architecture: CDB / PDB
- Default PDB Service: `XEPDB1` (기본 포트: 1521)
- SQL Dialect: Oracle SQL
- Procedural Language: PL/SQL
- Data Access: EF Core 기본, Dapper 선택
- Database Driver: Oracle Managed Data Access (ODP.NET Core)
- Database Connection: SERVICE_NAME 기반 연결 (`DATA SOURCE=host:port/XEPDB1`)
- SQL Compatibility: Oracle Database 21
- Schema: 업무용 스키마 (`USER21`)

### 1.5 Solution & Project Structure (표준 권장 구조)
솔루션은 유지보수성과 책임 분리를 위해 다음 3-Tier 프로젝트 구성을 준수한다.
- `*.Client`: Blazor WebAssembly 클라이언트 프로젝트 (UI, Razor Components, Page, ViewServices)
- `*.Server` (또는 `*.Api`): ASP.NET Core Web API 프로젝트 (Controllers, Services, Repositories, DbContext, Migrations)
- `*.Shared`: 공통 프로젝트 (엔티티 DTO, 요청/응답 모델, 공통 Enum, 상수)

---

## 2. ARCHITECTURE RULES — 아키텍처 규칙

- **3-Tier 계층 분리**: `Blazor Client` → `Web API` → `Oracle DB` 구조를 기본으로 한다.
- **DB 직접 접근 금지**: Blazor Client에서 Oracle DB에 직접 연결하거나 DB 드라이버를 참조하지 않는다.
- **백엔드 계층화**: Controller → Service → Data Access(DbContext/Repository) 계층을 유지한다.
- **Controller 경량화**: Controller에 비즈니스 로직을 직접 작성하지 않고 Service 계층에 위임한다.
- **UI 비의존성**: 비즈니스 및 데이터 계층이 Blazor UI 요소에 의존하지 않도록 분리한다.
- **CORS 설정**: Web API 프로젝트의 `Program.cs`에서 Blazor Client의 Origin에 대한 CORS 정책(`WithOrigins(...)`, `AllowAnyMethod()`, `AllowAnyHeader()`)을 반드시 명시적으로 설정한다.
- **API BaseAddress 주입**: Blazor Client의 `Program.cs`에서 `HttpClient`의 `BaseAddress`는 환경 설정(`appsettings.json`의 `ApiBaseUrl`) 또는 실행 환경에 맞추어 DI 등록한다.

---

## 3. CODING RULES — 코딩 규칙

- C# 공식 명명 규칙(C# Coding Conventions)을 준수한다.
  - Class, Record, Method, Property: `PascalCase`
  - Parameter, Local Variable: `camelCase`
  - Private Field: `_camelCase`
  - Interface: `I` 접두사 (`ICommonCodeService`)
- Nullable Reference Types (`<Nullable>enable</Nullable>`)를 기본 활성화하고 경고를 최소화한다.
- 비동기 I/O는 일관되게 `async/await`를 사용하며, 메서드명에 `Async` 접미사를 부여한다.
- 취소 처리가 필요한 비동기 작업에는 `CancellationToken`을 전달한다.
- 코드 중복을 지양하고 단일 책임 원칙(SRP)을 준수한다.
- 파일 인코딩은 **UTF-8 (BOM 없음)**을 기본으로 한다.

---

## 4. BLAZOR & MUDBLAZOR RULES — 프론트엔드 규칙

### 4.1 MudBlazor 필수 컴포넌트 셋업
- `App.razor` 또는 `Routes.razor` (최상위 레이아웃)에 다음 MudBlazor 필수 Provider를 반드시 포함한다:
  ```razor
  <MudThemeProvider />
  <MudPopoverProvider />
  <MudDialogProvider />
  <MudSnackbarProvider />
  ```
- `index.html` 또는 `App.razor`에 MudBlazor CSS 및 JS를 누락 없이 참조한다:
  - Font: Roboto 및 Material Icons
  - CSS: `_content/MudBlazor/MudBlazor.min.css`
  - JS: `_content/MudBlazor/MudBlazor.min.js`
- `_Imports.razor`에 `MudBlazor`, `MudBlazor.Services`를 추가한다.

### 4.2 레이아웃 및 상단 풀다운 메뉴 구성
- 메뉴 구성은 요구사항에 따라 **상단 풀다운 메뉴** 구조를 적용한다:
  - `MudAppBar` 내부에 `MudMenu`를 배치하여 마우스 클릭/호버 시 하위 메뉴 항목이 드롭다운되도록 구현한다.
  - 좌측: 시스템 로고 및 상단 풀다운 메뉴 바 (`MudMenu`, `MudMenuItem`)
  - 우측: 테마 전환(Dark/Light), 사용자 프로필 정보, 알림 아이콘
- 사이드 내비게이션 드로어는 모바일 뷰 또는 보조 메뉴 용도로 제한적으로 사용한다.

### 4.3 컴포넌트 및 API 통신
- UI는 재사용 가능한 Razor Component로 분리한다.
- 복잡한 데이터 처리 및 비즈니스 로직은 Razor 컴포넌트에 직접 작성하지 않고 Client Service 클래스(`ICommonCodeClientService` 등)로 위임한다.
- `HttpClient`는 `Program.cs`에서 DI 주입받아 사용하며 컴포넌트 내에서 직접 `new HttpClient()`를 생성하지 않는다.
- 데이터 초기 로딩은 `OnInitializedAsync()` 라이프사이클 메서드에서 수행한다.
- 데이터 그리드/테이블은 `MudTable` 또는 `MudDataGrid`를 활용하여 페이징, 정렬, 필터링, CRUD 다이얼로그(`IDialogService`)를 구현한다.

---

## 5. WEB API RULES — 백엔드 규칙

- RESTful API 설계 원칙을 준수하며 일관된 URI 라우팅(`api/[controller]`)을 적용한다.
- 모든 API 요청 및 응답에는 전용 DTO(Data Transfer Object)를 사용하고, 도메인/EF 엔티티를 외부에 직접 노출하지 않는다.
- 모델 검증(Validation)은 서버 측에서 철저히 수행하며, 실패 시 `400 Bad Request`와 상세 오류 목록을 반환한다.
- HTTP Status Code를 의미에 맞게 사용한다 (`200 OK`, `201 Created`, `204 NoContent`, `400 BadRequest`, `404 NotFound`, `500 InternalServerError`).
- 전역 예외 처리는 ASP.NET Core `IExceptionHandler` 및 `ProblemDetails` 형식을 적용한다.
- 비즈니스 서비스 계층을 통하여 트랜잭션 경계를 설정하고 결과를 반환한다.

---

## 6. DATABASE RULES — Oracle 21c XE & EF Core 규칙

### 6.1 접속 및 프로바이더
- Oracle 공식 EF Core 패키지인 `Oracle.EntityFrameworkCore` (10.x)를 사용한다.
- 고성능 대량 처리 또는 복잡 쿼리 필요 시 `Dapper` + `Oracle.ManagedDataAccess.Core`를 병행 사용한다.
- 연결 문자열(Connection String) 예시:
  ```text
  User Id=USER21;Password=******;Data Source=192.168.45.2:1521/XEPDB1;
  ```
  *(운영 시 패스워드는 `appsettings.json`에 평문 저장하지 않고 환경변수/보안 저장소를 사용)*

### 6.2 Oracle 식별자 및 대소문자 매핑 (중요)
- Oracle은 따옴표가 없는 식별자를 기본적으로 **대문자(UPPERCASE)**로 처리한다.
- EF Core의 C# 모델(PascalCase)과 Oracle 테이블 간 불일치로 인한 `ORA-00942 (테이블 또는 뷰가 존재하지 않습니다)` 오류를 방지하기 위해:
  - Fluent API(`OnModelCreating`)에서 명시적으로 테이블 및 컬럼명을 대문자 또는 언더스코어 형식으로 매핑한다:
    ```csharp
    modelBuilder.Entity<CommonCode>(entity =>
    {
        entity.ToTable("COMMON_CODE");
        entity.HasKey(e => e.CodeId);
        entity.Property(e => e.CodeId).HasColumnName("CD_ID").HasMaxLength(50);
        entity.Property(e => e.CodeName).HasColumnName("CD_NM").HasMaxLength(100);
        entity.Property(e => e.GroupCode).HasColumnName("GRP_CD").HasMaxLength(50);
        entity.Property(e => e.UseYn).HasColumnName("USE_YN").HasMaxLength(1).HasDefaultValue("Y");
    });
    ```
- SQL 파라미터는 반드시 바인드 변수(`:paramName`)를 사용하며 문자열 결합을 통한 동적 쿼리를 금지한다.
- SQL Server 전용 문법(`TOP`, `ISNULL`, `GETDATE()`, `IDENTITY`)을 절대 사용하지 않고, Oracle 문법(`FETCH FIRST n ROWS ONLY`, `NVL`, `SYSDATE`, Sequence / Identity)을 사용한다.
- Oracle 데이터 타입 매핑 고려:
  - 정수/실수: `NUMBER(p, s)`
  - 일자/시간: `DATE`, `TIMESTAMP`
  - 문자열: `VARCHAR2(n)` (한글 등 UTF-8 길이를 감안하여 바이트/글자수 정의)
  - 대용량 텍스트: `CLOB`
- 대량 조회 시 서버 측 페이징(`Skip`, `Take`)과 읽기 전용 쿼리 `AsNoTracking()`을 적용한다.

---

## 7. SECURITY RULES — 보안 규칙

- API 통신에는 HTTPS를 기본 적용한다.
- DB 접속 암호 및 인증 Secret 키는 소스 코드 저장소에 하드코딩하지 않는다.
- 모든 권한 및 비즈니스 데이터 유효성 검증은 클라이언트가 아닌 서버(API) 측에서 최종 강제한다.
- 로그 출력 시 사용자의 개인정보나 암호, 민감 토큰이 평문으로 남지 않도록 마스킹 처리한다.

---

## 8. TEST & QUALITY RULES — 품질 규칙

- 프로젝트 빌드 시 컴파일 에러 및 심각한 경고가 없어야 한다.
- 불필요하거나 호환되지 않는 NuGet 패키지를 임의로 추가하지 않는다.
- 신규 비즈니스 로직(공통코드 CRUD 등)의 핵심 규칙에 대해 정상/예외 케이스 테스트 또는 동작 검증을 수행한다.
- 빌드/실행 검증 실패 시 원인과 해결 내역을 투명하게 기록한다.

---

## 9. AI CODING RULES — 바이브 코딩(AI Agent) 지침

- **사전 분석 우선**: 코드 생성 전 기존 솔루션 구조, `.csproj`, 참조 패키지를 먼저 분석하고 중복 프로젝트 생성을 방지한다.
- **점진적 구현 및 검증**:
  1. 솔루션 및 프로젝트 구조 생성 (`dotnet new`)
  2. NuGet 패키지 의존성 설치 및 빌드 확인
  3. Shared DTO 모델 정의
  4. Server: EF Core DbContext, Oracle 연결, Web API Controller & Service 구현
  5. Client: MudBlazor 등록, 상단 풀다운 메뉴 레이아웃, 공통코드 CRUD 화면 구현
  6. 최종 빌드 확인 및 실행 테스트
- **산출물 문서화**:
  - 개발 결과 요약 및 개발자 가이드는 루트 경로의 `README.md`에 상세히 기록한다.
  - 실행 방법, DB 연결 설정, 주요 API 엔드포인트, 화면 사용법을 포함한다.
- **기존 동작 보존**: 요청 범위를 벗어난 무리한 전체 리팩터링을 지양하고 명시된 요구사항을 확실하게 충족한다.

---

## 10. VERSION POLICY — 버전 관리 정책

- 신규 프로젝트 기준: **.NET 10 LTS (`net10.0`)**
- ORM: **EF Core 10.x** (Oracle.EntityFrameworkCore 호환 버전)
- UI Library: **MudBlazor 최신 호환 버전**
- DBMS: **Oracle Database 21c XE (XEPDB1)**
- 모든 프로젝트의 `<TargetFramework>` 및 참조 패키지 버전은 .NET 10 기준으로 통일하여 프로젝트 간 버전 불일치 오류를 방지한다.
