# Blazor 바이브 코딩 실습 저장소 — 개발자 가이드

.NET 10 Blazor + MudBlazor + Oracle 21c XE 조합으로, 같은 요구사항을 여러 AI 코딩 도구와 모델로 구현해 본 **실습 결과물 모음**입니다.
각 하위 폴더는 서로 의존하지 않는 **독립 솔루션**이며, 각자의 `prompt.md`(요구사항), `rules.md`(개발 규칙), `README.md`(상세 결과 문서)를 가지고 있습니다.

이 문서는 저장소 전체를 처음 접하는 개발자가 **구조 파악 → 환경 설정 → DB 준비 → 실행**까지 진행할 수 있도록 정리한 루트 가이드입니다. 프로젝트별 세부 구현은 각 폴더의 `README.md`를 참고하십시오.

---

## 1. 프로젝트 한눈에 보기

| 폴더 | 주제 | 아키텍처 / 렌더링 | DB 스키마 | 주요 테이블 | 로컬 주소 |
| :--- | :--- | :--- | :--- | :--- | :--- |
| [db/](db/) | KMS DB 설계: DDL, 샘플 데이터, EF Core 엔터티 | SQL 스크립트 + Python 배포 도구 + 엔터티 클래스 라이브러리 | `USER22` | `TB_USER`, `TB_DEPT`, `TB_COMM_*`, `TB_KMS_*` (16개) | — |
| [antigravity_gemini38flash/](antigravity_gemini38flash/) | KMS: 로그인, 공통코드 CRUD, 지식문서 조회 | Blazor WASM(별도 호스트) + Web API | `USER22` | `TB_USER`, `TB_DEPT`, `TB_COMM_GRP/CD`, `TB_KMS_DOC/CATEGORY` | Client `:5100` / API `:5000` |
| [antigravity_ide_gemini38/](antigravity_ide_gemini38/) | KMS: 로그인, 공통코드 CRUD | Blazor WASM(별도 호스트) + Web API | `USER22` | `TB_USER`, `TB_DEPT`, `TB_COMM_GRP/CD` 외 KMS 엔터티 | Client `:5146` / API `:5152` |
| [antigravity_ide_gemini38flash/](antigravity_ide_gemini38flash/) | KMS: 로그인, 공통코드 CRUD, 지식 아티클, DB 상태 | Blazor WASM **Hosted**(API가 클라이언트 정적 파일 서빙) | `USER21` | `SYS_CODE_GROUP`, `SYS_CODE_DETAIL`, `KMS_ARTICLE` (기동 시 자동 생성) | `:5000` |
| [argon2touch/](argon2touch/) | 스마트팩토리 CMMS 튜토리얼 + 게시판 CRUD | Blazor Web App(Interactive Server) + **Clean Architecture** 4계층 + SignalR | `USER23` | `SYS_USERS`, `SYS_ROLES`, `ASSETS`, `WORK_ORDERS`, `TB_BOARD` 등 | `:5198` (https `:7054`) |
| [blazor_webapp_hb1/](blazor_webapp_hb1/) | 회원 목록, 게시판 목록(제목만) | Blazor Web App(Interactive Server), 단일 프로젝트 내 계층 분리 | `USER24` | `TB_USERS`, `TB_BOARD` | `:5292` (https `:7094`) |

> 폴더명은 결과물을 만든 도구와 모델을 뜻합니다(예: `antigravity_ide_gemini38flash` = Antigravity IDE + Gemini 3.8 Flash). 같은 KMS 요구사항이라도 구현 방식과 테이블 설계가 서로 다르므로, 코드를 옮겨 쓸 때는 대상 스키마를 꼭 확인하십시오.

---

## 2. 공통 기술 스택

| 영역 | 기술 | 버전 |
| :--- | :--- | :--- |
| 런타임 / SDK | .NET | 10.0 (`net10.0`) |
| UI | Blazor (WebAssembly / Interactive Server), MudBlazor | MudBlazor 9.11.0 |
| Backend | ASP.NET Core Web API, Minimal API(argon2touch 인증) | 10.0.x |
| ORM / 데이터 접근 | EF Core 10 (`Oracle.EntityFrameworkCore`), Dapper(조회 전용) | Oracle EF 10.23.26301, Dapper 2.1.89 |
| DB 드라이버 | `Oracle.ManagedDataAccess.Core` | 23.26.301 |
| DB | Oracle Database 21c XE (서비스명 `XEPDB1`) | 21c |
| 실시간 | SignalR (argon2touch `FactoryHub`) | 10.0.x |
| 기타 | Serilog, Scalar(OpenAPI UI), FluentValidation (ide_gemini38flash) | — |
| DB 스크립트 | Python 3 + `oracledb` | — |
| 솔루션 형식 | `.slnx` (XML 기반 솔루션 파일) | — |

---

## 3. 저장소 구조

```text
.
├── README.md                          # (현재 문서) 저장소 전체 개발자 가이드
├── .gitignore
├── db/                                # KMS 공통 DB 설계 산출물
│   ├── sql/                           #   00_DROP → 01_CREATE → 02_INSERT 순서로 실행
│   ├── scripts/                       #   deploy_kms_db.py, verify_kms_db.py
│   └── src/Kms.Entities/              #   EF Core 엔터티 및 KmsDbContext (클래스 라이브러리)
├── antigravity_gemini38flash/         # KMS (WASM + API, 별도 호스트)
│   ├── Kms.Client/  Kms.Server/  Kms.Shared/
│   ├── Kms.slnx  run.bat  run.ps1
├── antigravity_ide_gemini38/          # KMS (WASM + API, 별도 호스트)
│   ├── KmsSystem.Client/  KmsSystem.Server/  KmsSystem.Shared/
│   ├── KmsSystem.slnx  run.bat  run.ps1
├── antigravity_ide_gemini38flash/     # KMS (WASM Hosted)
│   ├── src/Kms.Client/  src/Kms.Server/  src/Kms.Shared/
│   └── Kms.slnx
├── argon2touch/                       # CMMS 튜토리얼 (Clean Architecture)
│   ├── BlazorTutorial.Domain/  BlazorTutorial.Application/
│   ├── BlazorTutorial.Infrastructure/  BlazorTutorial.Web/
│   ├── scratch/OracleTest/            #   DB 연결 확인용 콘솔 앱
│   ├── BlazorTutorial.slnx  Dockerfile
└── blazor_webapp_hb1/                 # 회원/게시판 목록 (단일 프로젝트)
    ├── blazor_webapp/                 #   Domain / Application / Infrastructure / Components
    └── blazor_webapp.slnx
```

모든 프로젝트 폴더에는 다음 문서가 들어 있습니다.

| 파일 | 내용 |
| :--- | :--- |
| `prompt.md` | AI에게 준 요구사항 원문 (접속 비밀번호는 마스킹됨) |
| `rules.md` | 기술 스택, 아키텍처, 코딩, Oracle 매핑, 보안 규칙 (작업 전 필독) |
| `README.md` | 해당 프로젝트의 상세 구현 문서 |
| `YYMMDD_HHMM.md` | 기존 README를 덮어쓰지 않고 남긴 작업 이력 문서 |

---

## 4. 아키텍처 패턴

저장소에는 아래 세 가지 구성이 섞여 있습니다.

### 4.1 Blazor WASM + Web API (별도 호스트)
`antigravity_gemini38flash`, `antigravity_ide_gemini38`

```mermaid
flowchart LR
    Browser["브라우저<br/>Blazor WASM + MudBlazor<br/>(Kms.Client)"] -- "HTTP JSON<br/>(CORS 허용)" --> API["ASP.NET Core Web API<br/>(Kms.Server)"]
    API -- "EF Core 10" --> DB[("Oracle 21c XE<br/>XEPDB1")]
    Shared["Kms.Shared<br/>DTO / ApiResponse"] -.참조.-> Browser
    Shared -.참조.-> API
```

- 클라이언트와 API를 **각각 실행**합니다(`run.bat` / `run.ps1`이 두 프로세스를 함께 띄움).
- 클라이언트는 `wwwroot/appsettings.json`의 `ApiBaseUrl`로 API 주소를 정합니다. `antigravity_gemini38flash`에서는 이 값이 비어 있으면 `현재 호스트:5000`을 사용합니다.

### 4.2 Blazor WASM Hosted
`antigravity_ide_gemini38flash`

```mermaid
flowchart LR
    Browser["브라우저<br/>Blazor WASM"] -- "같은 Origin<br/>/api/*" --> Server["Kms.Server<br/>Controllers + UseBlazorFrameworkFiles<br/>+ MapFallbackToFile(index.html)"]
    Server -- "EF Core 10" --> DB[("Oracle<br/>SYS_CODE_*, KMS_ARTICLE")]
    Server -. "개발 환경" .-> Scalar["/scalar<br/>OpenAPI 문서"]
```

- 서버 하나만 실행하면 클라이언트까지 함께 제공됩니다.
- 기동 시 `Data/DbInitializer.cs`가 테이블이 없으면 생성하고 기본 공통코드를 시딩합니다.

### 4.3 Blazor Web App (Interactive Server)
`argon2touch`(Clean Architecture), `blazor_webapp_hb1`(단일 프로젝트 계층 분리)

```mermaid
flowchart TB
    subgraph Web["BlazorTutorial.Web (Presentation)"]
        Pages["Razor Components<br/>+ ViewModels"]
        Auth["/auth/login, /auth/logout<br/>(Minimal API, Cookie 인증)"]
        Hub["SignalR FactoryHub<br/>/hubs/factory"]
    end
    subgraph App["BlazorTutorial.Application"]
        IF["Interfaces / DTOs"]
    end
    subgraph Infra["BlazorTutorial.Infrastructure"]
        EF["EF Core DbContextFactory<br/>(CUD 트랜잭션)"]
        Dapper["Dapper + IDbConnectionFactory<br/>(대용량 조회)"]
    end
    Domain["BlazorTutorial.Domain<br/>Entities"]
    Pages --> IF
    Auth --> IF
    Infra -. 구현 .-> IF
    App --> Domain
    Infra --> Domain
    EF --> DB[("Oracle 21c XE")]
    Dapper --> DB
```

- **쓰기는 EF Core, 대량 조회는 Dapper**로 나누는 하이브리드 데이터 접근 방식입니다.
- Blazor Server 회로(Circuit)에서 동시에 DB를 쓰더라도 안전하도록 `IDbContextFactory`를 사용합니다.
- `blazor_webapp_hb1`도 같은 사상을 단일 프로젝트 안의 `Domain/ Application/ Infrastructure/ Components/` 폴더로 나눠 적용했습니다. 이 프로젝트에는 로그인 기능이 없습니다.

---

## 5. 개발 환경 준비

| 항목 | 요구 사항 |
| :--- | :--- |
| .NET SDK | 10.0 이상 (`dotnet --version`으로 확인) |
| IDE | Visual Studio 2026 / VS Code(C# Dev Kit) / Rider. `.slnx` 지원 버전이어야 함 |
| DB | Oracle 21c XE에 접속 가능한 네트워크와 프로젝트별 스키마 계정 |
| Python (선택) | 3.10 이상, `pip install oracledb` (`db/scripts` 실행 시) |
| Docker (선택) | `argon2touch/Dockerfile` 빌드 시 |

---

## 6. 구성 설정 (민감정보 관리)

> **원칙: DB 비밀번호와 로그인 비밀번호는 저장소에 커밋하지 않습니다.**
> 모든 `appsettings.json`의 접속 문자열 값은 비어 있고(`""`), 실제 값은 **User Secrets**(로컬 개발) 또는 **환경변수**(서버/컨테이너)로 넣습니다.
> 값이 없으면 애플리케이션이 설정 방법을 담은 `InvalidOperationException`을 내며 기동을 멈춥니다.

### 6.1 접속 문자열 키

| 프로젝트 (`--project` 경로) | 구성 키 | 환경변수 이름 |
| :--- | :--- | :--- |
| `antigravity_gemini38flash/Kms.Server` | `ConnectionStrings:OracleConnection` | `ConnectionStrings__OracleConnection` |
| `antigravity_ide_gemini38/KmsSystem.Server` | `ConnectionStrings:OracleDbContext` | `ConnectionStrings__OracleDbContext` |
| `antigravity_ide_gemini38flash/src/Kms.Server` | `ConnectionStrings:OracleConnection` | `ConnectionStrings__OracleConnection` |
| `argon2touch/BlazorTutorial.Web` | `ConnectionStrings:OracleConnection` | `ConnectionStrings__OracleConnection` |
| `blazor_webapp_hb1/blazor_webapp` | `ConnectionStrings:OracleDb` | `ConnectionStrings__OracleDb` |

### 6.2 User Secrets 설정 예시

```bash
# 각 서버 프로젝트의 .csproj에는 이미 UserSecretsId가 등록되어 있습니다.
dotnet user-secrets set "ConnectionStrings:OracleConnection" \
  "Data Source=<DB_HOST>:1521/XEPDB1;User Id=<SCHEMA>;Password=******;" \
  --project antigravity_gemini38flash/Kms.Server

# 확인
dotnet user-secrets list --project antigravity_gemini38flash/Kms.Server
```

User Secrets는 `%APPDATA%\Microsoft\UserSecrets\<UserSecretsId>\secrets.json`(Windows)에 저장되며, 저장소 밖에 있으므로 커밋되지 않습니다. 다른 PC에서 작업할 때는 위 명령을 다시 실행해야 합니다.

### 6.3 기타 비밀 설정

| 대상 | 방법 |
| :--- | :--- |
| `antigravity_ide_gemini38flash` 로그인 계정 | 사용자 테이블이 없으므로 `AuthAccounts` 구성 섹션(User Secrets)에 `UserId`, `PasswordHash`(SHA-256 소문자 hex), `Role`, `UserName`, `Department`를 등록. 형식은 [antigravity_ide_gemini38flash/README.md](antigravity_ide_gemini38flash/README.md)의 6.2절 참고 |
| `db/scripts/*.py` | 환경변수 `KMS_DB_USER`, `KMS_DB_PASSWORD`, `KMS_DB_DSN` |
| `argon2touch/scratch/OracleTest` | 환경변수 `ORACLE_CONNECTION_STRING` |

PowerShell 예시:

```powershell
$env:KMS_DB_USER = "<SCHEMA>"
$env:KMS_DB_PASSWORD = "******"
$env:KMS_DB_DSN = "<DB_HOST>:1521/XEPDB1"
python db/scripts/deploy_kms_db.py
```

---

## 7. 데이터베이스 준비

### 7.1 KMS 표준 스키마 (`db/`)

```mermaid
flowchart LR
    A["00_DROP_TABLES_KMS.sql<br/>기존 객체 삭제"] --> B["01_CREATE_TABLES_KMS.sql<br/>테이블·시퀀스·제약조건"]
    B --> C["02_INSERT_SAMPLE_DATA_KMS.sql<br/>샘플 데이터"]
    C --> D["verify_kms_db.py<br/>적재 결과 검증"]
```

- SQL Developer 등으로 `db/sql/`의 스크립트를 번호 순서대로 실행하거나, `db/scripts/deploy_kms_db.py`로 한 번에 배포합니다.
- 테이블 명명 규칙은 일반 테이블 `TB_`, 공통코드 `TB_COMM_` 접두사입니다.
- 이 스키마를 사용하는 프로젝트는 `antigravity_gemini38flash`, `antigravity_ide_gemini38`입니다. `db/src/Kms.Entities`는 같은 테이블의 EF Core 엔터티 참조 구현입니다.

### 7.2 프로젝트별 DB 메모

| 프로젝트 | 테이블 준비 방식 |
| :--- | :--- |
| `antigravity_ide_gemini38flash` | 서버 기동 시 `DbInitializer`가 `SYS_CODE_GROUP`, `SYS_CODE_DETAIL`, `KMS_ARTICLE`을 자동 생성하고 시딩 |
| `argon2touch` | `SYS_*`, `ASSETS`, `WORK_ORDERS`, `TB_BOARD` 등이 `USER23` 스키마에 미리 있어야 함. 상세 구조는 [argon2touch/README.md](argon2touch/README.md) 참고 |
| `blazor_webapp_hb1` | `TB_USERS`, `TB_BOARD`가 `USER24` 스키마에 미리 있어야 함 |

### 7.3 로그인 비밀번호 해시 설정 (중요)

로그인은 **DB에 저장된 SHA-256 해시와 일치할 때만** 통과합니다. 소스에 있던 우회 비밀번호(고정 비밀번호, 아이디와 같은 비밀번호 등)는 모두 제거했습니다.
샘플 데이터의 사용자는 빈 문자열의 해시(`e3b0c442…`)를 갖고 있어 **그대로는 로그인할 수 없으므로**, 개발용 계정의 비밀번호 해시를 먼저 설정하십시오.

```sql
-- KMS 스키마 (antigravity_gemini38flash, antigravity_ide_gemini38)
UPDATE TB_USER   SET USER_PWD      = LOWER(STANDARD_HASH('<새 비밀번호>', 'SHA256')) WHERE USER_ID  = '<아이디>';

-- argon2touch
UPDATE SYS_USERS SET PASSWORD_HASH = LOWER(STANDARD_HASH('<새 비밀번호>', 'SHA256')) WHERE LOGIN_ID = '<아이디>';
COMMIT;
```

---

## 8. 빌드 및 실행

모든 명령은 **저장소 루트 기준 상대 경로**입니다.

### 8.1 antigravity_gemini38flash

```bash
cd antigravity_gemini38flash
./run.ps1        # 또는 run.bat — API(:5000)와 Client(:5100)를 함께 실행
# 수동 실행
dotnet run --project Kms.Server --urls http://127.0.0.1:5000
dotnet run --project Kms.Client --urls http://127.0.0.1:5100
```
접속: `http://127.0.0.1:5100`

### 8.2 antigravity_ide_gemini38

```bash
cd antigravity_ide_gemini38
./run.bat        # API(:5152)와 Client(:5146)를 함께 실행
```
접속: `http://localhost:5146` (API 주소는 `KmsSystem.Client/wwwroot/appsettings.json`의 `ApiBaseUrl`)

### 8.3 antigravity_ide_gemini38flash

```bash
dotnet run --project antigravity_ide_gemini38flash/src/Kms.Server
```
접속: `http://localhost:5000`, API 문서: `http://localhost:5000/scalar` (Development 환경)

### 8.4 argon2touch

```bash
dotnet build argon2touch/BlazorTutorial.slnx
dotnet run --project argon2touch/BlazorTutorial.Web
# Docker (컨테이너 포트 8080, 접속 문자열은 환경변수로 주입)
docker build -t blazor-tutorial argon2touch
docker run -p 8080:8080 -e ConnectionStrings__OracleConnection="..." blazor-tutorial
```
접속: `http://localhost:5198`

### 8.5 blazor_webapp_hb1

```bash
dotnet run --project blazor_webapp_hb1/blazor_webapp
```
접속: `https://localhost:7094` 또는 `http://localhost:5292`

---

## 9. 프로젝트별 기능 및 엔드포인트

### 9.1 antigravity_gemini38flash

| 화면 | 경로 | 설명 |
| :--- | :--- | :--- |
| 로그인 | `/login` | `TB_USER` 인증, 토큰을 `localStorage`에 저장 |
| 홈 | `/` | 대시보드 |
| 공통코드 관리 | `/common-codes` | 그룹/코드 CRUD (다이얼로그 편집) |
| 지식문서 | `/kms/documents` | 카테고리·유형·검색 필터 조회 |
| 소개 | `/about` | 시스템 및 테이블 소개 |

| API | 메서드 / 경로 |
| :--- | :--- |
| 인증 | `POST /api/auth/login`, `GET /api/auth/user/{userId}` |
| 공통코드 그룹 | `GET/POST /api/commoncode/groups`, `GET/PUT/DELETE /api/commoncode/groups/{grpCd}` |
| 공통코드 | `GET /api/commoncode/codes[/{grpCd}[/{cdId}]]`, `POST /api/commoncode/codes`, `PUT/DELETE /api/commoncode/codes/{grpCd}/{cdId}` |
| 지식문서 | `GET /api/kms/documents`, `GET /api/kms/documents/{id}`, `GET /api/kms/categories` |

### 9.2 antigravity_ide_gemini38

| 화면 | 경로 | 설명 |
| :--- | :--- | :--- |
| 로그인 | (전 화면 공통) | 로그인하지 않았으면 `Layout/MainLayout.razor`가 페이지 대신 `Components/LoginForm.razor`를 표시 |
| 홈 | `/` | 로그인 후 대시보드 |
| 공통코드 관리 | `/common-codes` | 그룹/코드 CRUD |

| API | 메서드 / 경로 |
| :--- | :--- |
| 인증 | `POST /api/auth/login`, `GET /api/auth/user/{userId}` |
| 공통코드 | `GET/POST /api/common-code/groups`, `GET/PUT/DELETE /api/common-code/groups/{grpCd}`, `GET/POST /api/common-code/groups/{grpCd}/codes`, `GET/PUT/DELETE /api/common-code/groups/{grpCd}/codes/{cdId}` |

### 9.3 antigravity_ide_gemini38flash

| 화면 | 경로 | 설명 |
| :--- | :--- | :--- |
| 로그인 | `/login` | `AuthAccounts` 구성 기반 인증 |
| 홈 | `/` | 포털 대시보드 |
| 공통코드 | `/system/common-codes` | 그룹/상세코드 CRUD |
| DB 상태 | `/system/db-status` | `/api/health` 연동 |
| 지식 아티클 | `/kms/articles` | 아티클 목록 |

| API | 메서드 / 경로 |
| :--- | :--- |
| 인증 | `POST /api/auth/login`, `GET /api/auth/roles` |
| 공통코드 | `GET/POST /api/common-codes/groups`, `GET/PUT/DELETE /api/common-codes/groups/{groupId}`, `GET/POST /api/common-codes/details`, `GET/PUT/DELETE /api/common-codes/groups/{groupId}/details/{code}`, `GET /api/common-codes/lookup/{groupId}` |
| 기타 | `GET /api/health`, `GET /api/kms-articles` |

### 9.4 argon2touch

| 메뉴 | 경로 | 핵심 학습 포인트 |
| :--- | :--- | :--- |
| 로그인 | `/login` | SSR 폼 → `POST /auth/login` → Claims 쿠키 발급(8시간) |
| 대시보드 | `/dashboard` | Dapper 집계 조회, 감사 로그 |
| 설비 자산 | `/assets` | EF Core CUD + Dapper 조회 하이브리드 |
| 작업 오더 | `/workorders` | 상태 워크플로우 |
| 실시간 텔레메트리 | `/telemetry` | SignalR `/hubs/factory` |
| 사용자 목록 | `/users` | `SYS_USERS` 조회 |
| 게시판CRUD | `/board` | `TB_BOARD` 등록·수정·삭제·상세(조회수) |
| 튜토리얼 | `/tutorial` | Blazor 상태 바인딩 실습 |
| 로그아웃 | `/auth/logout` | 쿠키 삭제 |

### 9.5 blazor_webapp_hb1

| 메뉴 | 경로 | 설명 |
| :--- | :--- | :--- |
| 회원 목록 | `/users` | `TB_USERS` 조회·필터 (Dapper 리포지토리) |
| 게시판 목록 | `/boards` | `TB_BOARD`의 제목(Title)만 표시 |

---

## 10. 주요 흐름

### 10.1 로그인 (WASM + Web API 프로젝트)

```mermaid
sequenceDiagram
    actor U as 사용자
    participant C as Blazor WASM (Login.razor)
    participant A as AuthController
    participant S as AuthService
    participant D as Oracle (TB_USER)
    U->>C: 아이디 / 비밀번호 입력
    C->>A: POST /api/auth/login
    A->>S: LoginAsync(request)
    S->>D: USER_ID로 사용자 조회
    D-->>S: 사용자 행 (USER_PWD = SHA-256 해시)
    S->>S: 사용 여부·잠금 확인 후 SHA256(입력값)과 저장 해시 비교
    alt 일치
        S->>D: LAST_LOGIN_DT 갱신
        S-->>C: 성공 + 사용자 정보 + 토큰
        C->>C: 로그인 상태 저장 후 메인 화면 이동
    else 불일치
        S-->>C: 실패 메시지
    end
```

### 10.2 로그인 (argon2touch, SSR + 쿠키)

```mermaid
sequenceDiagram
    actor U as 사용자
    participant L as Login.razor (SSR 폼)
    participant M as POST /auth/login (Minimal API)
    participant S as AuthService (Dapper + EF)
    participant D as Oracle (SYS_USERS, SYS_USER_ROLES)
    U->>L: 아이디 / 비밀번호 제출
    L->>M: form post (antiforgery)
    M->>S: AuthenticateAsync
    S->>D: 사용자·역할 조회 (Dapper)
    S->>S: SHA-256 해시 비교
    S->>D: LAST_LOGIN_AT 갱신, SYS_AUDIT_LOGS 기록 (EF Core)
    S-->>M: UserSessionDto
    M-->>U: Claims 쿠키 발급 후 returnUrl로 리다이렉트
```

---

## 11. 개발 규칙 요약

작업 전에 해당 프로젝트의 `rules.md`를 반드시 읽으십시오. 공통 핵심은 다음과 같습니다.

- **Oracle 식별자**: 테이블과 컬럼은 대문자로 매핑합니다(`ToTable("TB_USER")`, `HasColumnName("USER_ID")`). 시퀀스나 IDENTITY 사용 방식은 기존 DDL을 따릅니다.
- **명명 규칙**: 테이블 `TB_`, 공통코드 `TB_COMM_` 접두사를 씁니다(KMS 표준 스키마).
- **계층 분리**: UI(Razor)에서 DbContext를 직접 쓰지 않고 Service나 Repository를 거칩니다.
- **비동기**: DB 호출은 `async/await`와 `CancellationToken`을 사용합니다.
- **MudBlazor**: `MudThemeProvider`, `MudDialogProvider`, `MudSnackbarProvider`를 설정하고, 상단 풀다운 메뉴(2단계, 좌측 메뉴 없음)를 사용합니다(KMS 프로젝트).
- **인코딩**: 모든 소스와 문서는 UTF-8을 사용합니다(한글 깨짐 방지).
- **문서화**: 결과 문서에는 상대 경로만 쓰고, 비밀번호·키·토큰은 `******`로 마스킹하며, 구조와 흐름은 Mermaid 다이어그램으로 표현합니다. 기존 `README.md`가 있으면 덮어쓰지 않고 `YYMMDD_HHMM.md`로 새로 저장합니다.

---

## 12. 보안 체크리스트

- [ ] `appsettings*.json`, `*.md`, `*.sql`, `*.py`에 실제 비밀번호를 넣지 않는다 (User Secrets / 환경변수 사용).
- [ ] 로그인 화면에 기본 아이디·비밀번호나 "빠른 로그인" 버튼을 넣지 않는다. WASM 클라이언트 코드는 브라우저에 그대로 노출된다.
- [ ] 인증 로직에 고정 비밀번호나 마스터 비밀번호 같은 우회 조건을 넣지 않는다.
- [ ] 접속 문자열을 로그나 콘솔에 출력하지 않는다.
- [ ] 커밋 전에 `git diff`로 민감정보가 포함되지 않았는지 확인한다.

---

## 13. 알려진 제약 및 개선 과제

| 구분 | 내용 | 권장 개선 |
| :--- | :--- | :--- |
| API 인가 | WASM 프로젝트의 Web API에 `[Authorize]`가 없고 서버가 토큰을 검증하지 않아, 로그인하지 않아도 API를 호출할 수 있음 | JWT 발급·검증 + `[Authorize]` 적용 |
| 비밀번호 저장 | Salt 없는 SHA-256 사용. `argon2touch`라는 폴더명과 달리 Argon2는 적용되지 않음 | Argon2id 또는 PBKDF2(`PasswordHasher<T>`)로 전환 |
| CORS | `antigravity_ide_gemini38flash`는 `AllowAll` 정책 사용 | 허용 Origin을 명시 |
| 인증 없음 | `blazor_webapp_hb1`은 로그인 기능이 없음 | 필요 시 argon2touch의 쿠키 인증 방식 적용 |
| Git 히스토리 | 과거 커밋에 DB 접속 비밀번호가 평문으로 남아 있음 | DB 계정 비밀번호 변경 (필요 시 `git filter-repo`로 히스토리 정리) |
| 템플릿 잔재 | `Counter`, `Weather`, `WeatherForecastController` 등 기본 템플릿 파일이 남아 있음 | 사용하지 않으면 제거 |

---

## 14. 참고 문서

| 문서 | 설명 |
| :--- | :--- |
| [db/README.md](db/README.md) | KMS 테이블 설계, DDL, 샘플 데이터 |
| [antigravity_gemini38flash/README.md](antigravity_gemini38flash/README.md) | KMS (WASM + API) 상세 |
| [antigravity_ide_gemini38/README.md](antigravity_ide_gemini38/README.md) | KMS (WASM + API) 상세 |
| [antigravity_ide_gemini38flash/README.md](antigravity_ide_gemini38flash/README.md) | KMS (WASM Hosted) 상세 |
| [argon2touch/README.md](argon2touch/README.md) | CMMS 튜토리얼 단계별 가이드, Docker |
| [blazor_webapp_hb1/README.md](blazor_webapp_hb1/README.md) | 회원·게시판 목록 상세 |
| [blazor_webapp_hb1/blazor_webapp/BE_FE.md](blazor_webapp_hb1/blazor_webapp/BE_FE.md) | 백엔드/프론트엔드 역할 구분 설명 |
