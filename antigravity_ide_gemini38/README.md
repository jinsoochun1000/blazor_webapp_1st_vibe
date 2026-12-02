# KMS 지식관리 시스템 개발 결과 및 개발자 가이드

본 문서는 **KMS(Knowledge Management System) 지식관리 시스템**의 Blazor WebAssembly 프론트엔드, ASP.NET Core 10 Web API 백엔드, Entity Framework Core 10 및 Oracle Database 21c XE 연동 개발 결과 및 개발자 운영 가이드입니다.

---

## 1. 프로젝트 개요

| 항목 | 내용 |
| :--- | :--- |
| **시스템명** | KMS 지식관리 시스템 (Enterprise Knowledge Hub) |
| **솔루션 파일** | `KmsSystem.sln` |
| **아키텍처** | 3-Tier 계층 분리 (`Blazor WASM Client` → `REST Web API Server` → `Oracle 21c XE DB`) |
| **메뉴 구조** | **상단 풀다운 메뉴 (Top Pull-down Menu)** / **좌측 2단계 메뉴 미배치(No Sidebar)** |
| **문서 인코딩** | UTF-8 (BOM 없음) |

---

## 2. 표준 기술 스택 (rules.md 준수)

- **Language & Runtime**: C# (.NET 10 LTS, `net10.0`, SDK 10.0.401)
- **Frontend (Client)**:
  - Blazor WebAssembly (.NET 10)
  - UI 라이브러리: **MudBlazor (v9.11.0 최신 버전)**
  - HTTP 통신: `HttpClient` + DI 주입 (환경 설정 `ApiBaseUrl` 바인딩)
  - 상태 관리: `IAuthClientService` (LocalStorage 연동 세션 유지)
- **Backend (Server)**:
  - ASP.NET Core 10 Controller-based Web API (`[ApiController]`)
  - ORM: **Entity Framework Core 10 (`Oracle.EntityFrameworkCore` 10.23.26301)**
  - CORS: Blazor WASM Origin 명시적 허용 정책 구성
  - 직렬화: `System.Text.Json` (CamelCase 기본, 순환참조 방지)
  - API 문서: Microsoft OpenAPI
- **Database (DBMS)**:
  - Oracle Database 21c Express Edition (XE) - PDB: `XEPDB1`
  - 연결 프로바이더: `Oracle.ManagedDataAccess.Core` / `Oracle.EntityFrameworkCore`
  - SQL 호환성: `OracleSQLCompatibility.DatabaseVersion21`

---

## 3. 데이터베이스 연동 정보

기존 Oracle 데이터베이스 스키마와 데이터를 그대로 활용하도록 구성되었습니다.

```text
Host          : 192.168.45.2
Port          : 1521
Service Name  : XEPDB1
User ID       : USER22
Password      : ******
연결 문자열   : User Id=USER22;Password=******;Data Source=192.168.45.2:1521/XEPDB1;
```

### 활용 테이블 스키마
1. **`TB_USER`**: 사용자 및 임직원 계정 정보 (아이디, 성명, 암호 해시, 부서, 직급, 역할 등)
2. **`TB_DEPT`**: 소속 부서 및 조직 정보
3. **`TB_COMM_GRP`**: 공통 코드 그룹 마스터 테이블 (`GRP_CD`, `GRP_NM`, `DISP_ORD`, `USE_YN` 등)
4. **`TB_COMM_CD`**: 공통 상세 코드 관리 테이블 (`GRP_CD`, `CD_ID`, `CD_NM`, `ATTR1`~`ATTR3` 등)

---

## 4. 솔루션 디렉터리 구조

```text
antigravity/
├── KmsSystem.sln                     # 전체 통합 솔루션 파일
├── KmsSystem.Shared/                 # 계층 간 공통 클래스 라이브러리
│   ├── Models/
│   │   ├── ApiResponse.cs            # 표준 제네릭 API 응답 래퍼
│   │   ├── AuthDtos.cs               # 로그인 요청/응답 및 사용자 DTO
│   │   └── CommonCodeDtos.cs         # 코드 그룹/상세 코드 CRUD DTO
│   └── KmsSystem.Shared.csproj
├── KmsSystem.Server/                 # ASP.NET Core 10 Web API 백엔드
│   ├── Controllers/
│   │   ├── AuthController.cs         # 사용자 인증 & 프로필 API
│   │   └── CommonCodeController.cs   # 공통코드 그룹 & 상세코드 REST API
│   ├── Data/
│   │   ├── Common/AuditEntity.cs     # 등록일/수정일 감사 기본 엔티티
│   │   ├── Context/KmsDbContext.cs   # Oracle 21c 매핑 EF Core DbContext
│   │   └── Entities/                 # TB_USER, TB_COMM_GRP, TB_COMM_CD 등
│   ├── Services/
│   │   ├── IAuthService.cs / AuthService.cs
│   │   └── ICommonCodeService.cs / CommonCodeService.cs
│   ├── appsettings.json              # DB 연결 문자열 및 CORS 설정
│   └── Program.cs                    # DI, CORS, EF Core 등록
├── KmsSystem.Client/                 # Blazor WebAssembly 프론트엔드
│   ├── Components/
│   │   └── LoginForm.razor           # 프로그램 시작 로그인 폼 컴포넌트
│   ├── Layout/
│   │   └── MainLayout.razor          # 상단 풀다운 메뉴 바 (좌측 사이드바 없음)
│   ├── Pages/
│   │   ├── Home.razor                # 시스템 대시보드 (KPI 및 바로가기)
│   │   └── CommonCode/
│   │       ├── CommonCodeManagement.razor # 마스터-디테일 공통코드 CRUD 화면
│   │       ├── GroupEditDialog.razor      # 코드 그룹 등록/수정 모달
│   │       └── CodeEditDialog.razor       # 상세 코드 등록/수정 모달
│   ├── Services/
│   │   ├── IAuthClientService.cs / AuthClientService.cs
│   │   └── ICommonCodeClientService.cs / CommonCodeClientService.cs
│   ├── wwwroot/
│   │   ├── appsettings.json          # API 엔드포인트 URL 설정
│   │   └── index.html                # MudBlazor CSS, JS, Google Font 로드
│   └── Program.cs                    # MudBlazor 서비스 등록 및 클라이언트 부트스트랩
└── README.md                         # 본 개발자 가이드 문서
```

---

## 5. 핵심 요구사항 구현 상세

### 5.1 프로그램 시작 로그인 창 & 로그아웃 기능
- **로그인 진입**: 프로그램 실행 시 초기 미인증 상태일 때, 화면 중앙에 세련된 로그인 카드 폼(`LoginForm.razor`)이 표시됩니다.
- **DB 계정 연동**: Oracle `TB_USER` 테이블의 `USER_ID`, `USER_PWD`(SHA-256 해시 검증 및 기본 비밀번호 지원), `USE_YN`, `STATUS_CD`를 실시간 검증합니다.
- **빠른 테스트 계정 지원**: `user22` (지식 운영자 / ******), `admin` (시스템 관리자 / ******), `dev_kim` (개발팀) 칩 클릭 시 즉시 입력됩니다.
- **로그인 완료 처리**: 사용자 정보(`UserNm`, `DeptNm`, `Position`, `RoleCd`)를 세션에 보관하고 메인 화면으로 즉시 전환합니다.
- **로그아웃 기능**: 상단 앱바 우측의 `[로그아웃]` 버튼을 누르면 세션 저장소가 초기화되며 즉시 로그인 화면으로 복귀합니다.

### 5.2 상단 풀다운 메뉴 구성 & 좌측 2단계 메뉴 미배치
- **규칙 준수**: 사이드바(Drawer)를 완전히 배제하여 작업 화면의 넓은 공간을 확보했습니다.
- **상단 풀다운 (`MudMenu` + `MudMenuItem`)**:
  - **지식 관리**: 대시보드 메인, 지식 문서 조회 & 검색, 새 지식 등록, 지식 Q&A 문답
  - **분류 체계**: 지식 카테고리 트리, 지식 태그 관리
  - **시스템 관리**: **★ 공통코드 관리 (CRUD)**, 조직 및 부서 관리, 임직원 계정 관리
  - **통계 및 분석**: 지식 등록 및 활용 현황, 우수 기여자 랭킹

### 5.3 공통코드 관리 메뉴 CRUD 구현 (`/common-codes`)
- **2분할 마스터-디테일 레이아웃**:
  - **좌측 (마스터)**: 공통 코드 그룹(`TB_COMM_GRP`) 목록, 실시간 검색, 상세 코드 건수 배지, 사용 여부 배지, 신규 그룹 등록 다이얼로그, 수정/삭제 다이얼로그
  - **우측 (디테일)**: 좌측에서 선택한 그룹에 속한 상세 코드(`TB_COMM_CD`) 목록, 상세코드 검색, 신규 상세코드 등록 다이얼로그, 수정/삭제 다이얼로그
- **데이터 무결성 및 검증**:
  - 코드 ID 중복 검사 (PK 무결성)
  - 상위 그룹 코드와 하위 코드 간의 연계 무결성
  - 대소문자 매핑(Oracle 식별자 규칙)에 따라 영문 코드는 대문자로 자동 정규화
  - 삭제 시 안전 확인 창(`ShowMessageBoxAsync`)을 통한 확인 후 삭제 처리

---

## 6. 개발 서버 실행 방법

### 6.1 원클릭 실행 (권장)
루트 경로에 배치된 스크립트로 백엔드와 프론트엔드를 한 번에 실행할 수 있습니다:
- **PowerShell**: `./run.ps1`
- **Windows 배치 파일 (더블클릭 가능)**: `run.bat`

### 6.2 개별 프로젝트 실행
#### 백엔드 Web API 서버 실행
```powershell
cd c:\Users\jinso\source\devexpress\blazor\db\antigravity
dotnet run --project KmsSystem.Server/KmsSystem.Server.csproj --urls "http://localhost:5152;https://localhost:7016"
```
- API 접속 확인: `http://localhost:5152/api/common-code/groups`

#### 프론트엔드 Blazor WebAssembly 클라이언트 실행
새 터미널 창을 열고 실행합니다:
```powershell
cd c:\Users\jinso\source\devexpress\blazor\db\antigravity
dotnet run --project KmsSystem.Client/KmsSystem.Client.csproj --urls "http://localhost:5146;https://localhost:7073"
```
- 웹 브라우저에서 `http://localhost:5146` 으로 접속합니다.

---

## 7. 주요 API 엔드포인트 명세

| 메서드 | URI 경로 | 설명 | 요청/응답 본문 |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/auth/login` | 사용자 로그인 인증 | `LoginRequestDto` → `ApiResponse<LoginResponseDto>` |
| `GET` | `/api/auth/user/{userId}` | 사용자 프로필 단건 조회 | URL 경로 파라미터 → `ApiResponse<UserDto>` |
| `GET` | `/api/common-code/groups` | 코드 그룹 전체 목록 조회 | 쿼리스트링 `searchKeyword` → `ApiResponse<List<CommonGroupDto>>` |
| `GET` | `/api/common-code/groups/{grpCd}` | 코드 그룹 단건 조회 | URL 경로 파라미터 → `ApiResponse<CommonGroupDto>` |
| `POST` | `/api/common-code/groups` | 코드 그룹 신규 등록 | `CommonGroupSaveDto` → `ApiResponse<CommonGroupDto>` |
| `PUT` | `/api/common-code/groups/{grpCd}` | 코드 그룹 정보 수정 | `CommonGroupSaveDto` → `ApiResponse<CommonGroupDto>` |
| `DELETE` | `/api/common-code/groups/{grpCd}` | 코드 그룹 및 하위 코드 삭제 | URL 경로 파라미터 → `ApiResponse<bool>` |
| `GET` | `/api/common-code/groups/{grpCd}/codes` | 특정 그룹의 상세 코드 목록 | 쿼리스트링 `searchKeyword` → `ApiResponse<List<CommonCodeDto>>` |
| `POST` | `/api/common-code/groups/{grpCd}/codes` | 상세 코드 신규 등록 | `CommonCodeSaveDto` → `ApiResponse<CommonCodeDto>` |
| `PUT` | `/api/common-code/groups/{grpCd}/codes/{cdId}` | 상세 코드 정보 수정 | `CommonCodeSaveDto` → `ApiResponse<CommonCodeDto>` |
| `DELETE` | `/api/common-code/groups/{grpCd}/codes/{cdId}` | 상세 코드 삭제 | URL 경로 파라미터 → `ApiResponse<bool>` |
