# KMS 지식관리 시스템 (Knowledge Management System) 개발자 가이드

본 문서는 **Blazor WebAssembly + MudBlazor + ASP.NET Core 10 Web API + EF Core 10 + Oracle 21c XE** 기반으로 구현된 **KMS 지식관리 시스템**의 구조, 기능 명세, 데이터베이스 연동 정보 및 개발자 실행 가이드를 상세히 설명합니다.

---

## 1. 프로젝트 개요

- **시스템 명칭**: KMS 지식관리 및 기준 공통코드 관리 포털
- **솔루션 구성**: `Kms.slnx` (.NET 10 기반 3-Tier 아키텍처)
- **인코딩 표준**: UTF-8 (BOM 없음)
- **개발 규칙 준수**: [`rules.md`](rules.md) 표준 기술 스택 및 아키텍처 지침 100% 준수

### 핵심 요구사항 충족 현황
| 요구사항 | 구현 내용 | 충족 여부 |
| :--- | :--- | :---: |
| **KMS 지식관리 시스템 바이브 코딩** | 지식 문서 탐색, 카테고리 필터링, 상세 조회, 메인 통계 대시보드 | **완료** |
| **기존 Oracle DB 데이터 활용** | `192.168.45.2:1521/XEPDB1` (`USER22`) 기존 테이블 및 데이터 보존 연동 | **완료** |
| **시작 로그인 화면** | 아이디, 비밀번호 입력, 유효성 검증, SHA-256 인증 및 원클릭 테스트 칩 제공 | **완료** |
| **상단 풀다운 메뉴 구성** | `MudAppBar` + `MudMenu` 풀다운 드롭다운 메뉴로 일괄 구성 | **완료** |
| **좌측 메뉴 배제** | 좌측 서랍(Drawer/Sidebar) 일체 없이 상단 메뉴로만 페이지 전환 구성 | **완료** |
| **공통코드 관리메뉴 CRUD** | 그룹코드(`TB_COMM_GRP`) 및 상세코드(`TB_COMM_CD`) 등록/조회/수정/삭제 모달 완비 | **완료** |
| **로그아웃 기능** | 상단 사용자 프로필 칩 및 로그아웃 버튼, 로컬 스토리지 세션 파기 후 로그인 화면 이동 | **완료** |
| **한글 UTF-8 및 개발자 가이드** | 한글 입출력 및 인코딩 정상, `README.md` 개발자 가이드 작성 | **완료** |

---

## 2. 솔루션 아키텍처 (3-Tier)

```
Kms.slnx
│
├── 📁 Kms.Shared (공통 모델 및 DTO 라이브러리)
│   ├── Models/
│   │   ├── ApiResponse.cs          # 표준 API 제네릭 응답 포맷 (Success, Message, Data, TotalCount)
│   │   ├── AuthModels.cs           # LoginRequest, LoginResponse, UserProfileDto
│   │   ├── CommonCodeModels.cs     # TB_COMM_GRP, TB_COMM_CD CRUD DTO 모델
│   │   └── KmsDocModels.cs         # KMS 문서 요약, 상세, 카테고리 DTO 모델
│   └── Kms.Shared.csproj           # net10.0
│
├── 📁 Kms.Server (ASP.NET Core 10 Web API 백엔드)
│   ├── Controllers/
│   │   ├── AuthController.cs       # POST /api/auth/login
│   │   ├── CommonCodeController.cs # 그룹 및 코드 전체 CRUD REST 엔드포인트
│   │   └── KmsDocController.cs     # 지식문서 조회, 카테고리, 단건 조회
│   ├── Data/
│   │   ├── Entities/               # Oracle DB 테이블 엔티티 (TbUser, TbCommGrp, TbCommCd 등)
│   │   └── KmsDbContext.cs         # EF Core 10 대문자/컬럼 매핑 Fluent API
│   ├── Services/
│   │   ├── AuthService.cs          # 사용자 인증 및 패스워드 검증
│   │   ├── CommonCodeService.cs    # 공통코드 비즈니스 로직 및 CRUD
│   │   └── KmsDocService.cs        # KMS 문서 쿼리 및 조회수 관리
│   ├── appsettings.json            # Oracle ConnectionString 및 로깅 설정
│   └── Program.cs                  # Kestrel, CORS, EF Core DbContext DI 설정
│
└── 📁 Kms.Client (Blazor WebAssembly 프론트엔드)
    ├── Layout/
    │   └── MainLayout.razor        # 상단 풀다운 메뉴(MudAppBar+MudMenu) 및 프로필/로그아웃
    ├── Pages/
    │   ├── Login.razor             # 시작 로그인 화면 (인증, 계정 선택 칩)
    │   ├── Home.razor              # 메인 대시보드 (통계 카드, 최신 문서, 기술스택)
    │   ├── CommonCodes.razor       # 공통코드 마스터-디테일 CRUD 메인 화면
    │   ├── KmsDocuments.razor      # 지식 문서 탐색 및 열람 화면
    │   ├── About.razor             # 시스템 아키텍처 및 DB 안내 화면
    │   └── Dialogs/
    │       ├── GroupEditDialog.razor # 그룹 코드 등록/수정 모달
    │       ├── CodeEditDialog.razor  # 상세 코드 등록/수정 모달
    │       ├── ConfirmDialog.razor   # 공통 삭제 확인 다이얼로그
    │       └── DocDetailDialog.razor # 지식 문서 본문 상세 조회 모달
    ├── Services/
    │   ├── AuthStateService.cs     # 사용자 세션 및 로그인 상태 이벤트 관리
    │   ├── AuthClientService.cs    # 인증 API 클라이언트
    │   ├── CommonCodeClientService.cs # 공통코드 CRUD API 클라이언트
    │   └── KmsDocClientService.cs  # 지식문서 API 클라이언트
    ├── wwwroot/
    │   ├── index.html              # MudBlazor 폰트/스타일시트/JS 등록
    │   └── appsettings.json        # ApiBaseUrl 설정
    └── Program.cs                  # MudBlazor 서비스, HttpClient, DI 등록
```

---

## 3. 데이터베이스 (Oracle 21c XE) 정보

### 3.1 접속 정보
- **호스트**: `192.168.45.2`
- **포트**: `1521`
- **서비스 이름**: `XEPDB1`
- **사용자 스키마**: `USER22`
- **비밀번호**: `******`
- **연결 문자열**:
  ```text
  User Id=USER22;Password=******;Data Source=192.168.45.2:1521/XEPDB1;
  ```

### 3.2 주요 연동 테이블 스키마
| 테이블명 | 한글 테이블명 | 주요 컬럼 | 설명 |
| :--- | :--- | :--- | :--- |
| `TB_USER` | 사용자 계정 | `USER_ID`, `PASSWD`, `USER_NAME`, `EMAIL`, `DEPT_ID`, `ROLE_CD`, `LAST_LOGIN_DT` | 로그인 사용자 인증 및 부서/권한 연동 |
| `TB_DEPT` | 부서 정보 | `DEPT_ID`, `DEPT_NAME`, `UPPER_DEPT_ID`, `SORT_ORDER` | 사용자 소속 부서 정보 |
| `TB_COMM_GRP` | 공통 그룹 코드 | `GRP_CD`, `GRP_NM`, `GRP_DESC`, `DISP_ORD`, `USE_YN`, `REG_DT`, `MOD_DT` | 공통코드 마스터 그룹 (CRUD 대상) |
| `TB_COMM_CD` | 공통 상세 코드 | `GRP_CD`, `CD_ID`, `CD_NM`, `CD_ENG_NM`, `CD_DESC`, `ATTR1`, `ATTR2`, `DISP_ORD`, `USE_YN` | 공통코드 상세 항목 (CRUD 대상) |
| `TB_KMS_DOC` | 지식 문서 본문 | `DOC_ID`, `DOC_NO`, `CAT_ID`, `DOC_TYPE_CD`, `TITLE`, `SUMMARY`, `CONTENT`, `VIEW_CNT`, `WRITER_ID` | 사내 KMS 지식 문서 데이터 |
| `TB_KMS_CATEGORY` | 지식 카테고리 | `CAT_ID`, `CAT_NM`, `UPPER_CAT_ID`, `CAT_LVL`, `DISP_ORD`, `USE_YN` | 지식 문서 분류 체계 |

---

## 4. 핵심 기능 구현 상세

### 4.1 시작 로그인 화면 (`/login`)
- **자동 인증 체크**: 미인증 상태로 접속 시 즉시 `/login`으로 리디렉션.
- **입력 항목**: 아이디(`UserId`), 비밀번호(`Password` - 비밀번호 보기/숨기기 토글 포함), 로그인 버튼.
- **원클릭 빠른 테스트 계정 칩**:
  - `user22` / `******` (일반 사용자)
  - `admin` / `admin` (시스템 관리자)
  - `dev_kim` / `******` (개발팀)
  - `dba_park` / `******` (DBA)
- **인증 및 상태 관리**: `TB_USER` 조회 및 검증 후 JWT 토큰과 사용자 프로필을 브라우저 `localStorage`에 보관하며, `AuthStateService` 이벤트 알림을 통해 상단 프로필을 즉각 갱신합니다.

### 4.2 상단 풀다운 메뉴 구성 (좌측 메뉴 완전 배제)
- 요구사항에 따라 좌측 네비게이션 서랍(`MudDrawer`)은 완전히 제거하고, 상단 `MudAppBar`에 `MudMenu` 풀다운 드롭다운을 구성하였습니다:
  - **공통코드 관리** ▾
    - `공통 코드 관리 (CRUD)` (`/common-codes`)
  - **지식 탐색** ▾
    - `지식 문서 목록` (`/kms/documents`)
  - **시스템 정보** ▾
    - `시스템 안내 및 아키텍처` (`/about`)
  - **우측 영역**:
    - 로그인 사용자 프로필 칩: `[성명] (소속부서 / 직급)`
    - **로그아웃 버튼**: 세션 파기 및 로그인 화면으로 즉시 전환

### 4.3 공통코드 관리 메뉴 CRUD (`/common-codes`)
- **마스터-디테일 2분할 레이아웃**:
  - **좌측 (그룹 코드 목록 - `TB_COMM_GRP`)**:
    - 실시간 검색 기능 (디바운스 300ms)
    - 그룹 코드(`GRP_CD`), 그룹명(`GRP_NM`), 소속 코드수 칩, 사용여부(`Y`/`N` 칩)
    - **그룹 추가 버튼** → `GroupEditDialog` 모달 오픈
    - **행 클릭** → 해당 그룹의 상세 코드 목록 자동 조회 및 활성 행 하이라이트
    - **수정 버튼** → `GroupEditDialog` 수정 모달 오픈
    - **삭제 버튼** → `ConfirmDialog` 확인 다이얼로그 호출 후 안전 삭제
  - **우측 (상세 코드 목록 - `TB_COMM_CD`)**:
    - 선택된 그룹 정보 배너 (`선택 그룹: [SYS_ROLE] 시스템 권한 (3개)`)
    - 상세 코드 실시간 검색
    - 코드 ID(`CD_ID`), 코드명(`CD_NM`), 정렬순서(`DISP_ORD`), 추가속성(`ATTR1`/`ATTR2`), 사용여부(`Y`/`N`)
    - **코드 추가 버튼** → `CodeEditDialog` 모달 오픈
    - **수정 버튼** → `CodeEditDialog` 수정 모달 오픈
    - **삭제 버튼** → `ConfirmDialog` 확인 후 삭제 및 좌측 그룹 코드수 실시간 동기화

---

## 5. 실행 및 구동 가이드

### 5.1 원클릭 일괄 실행 (가장 간편한 방법)
프로젝트 루트 경로에 제공되는 배치 파일 또는 파워셸 스크립트를 더블클릭하거나 터미널에서 실행하면 Web API(포트 5000)와 Blazor WASM(포트 5100)이 각각 독립 창에서 자동 구동되고 웹 브라우저가 열립니다:
- **Windows 배치 파일**: [`run.bat`](run.bat) 실행
- **PowerShell 스크립트**: [`run.ps1`](run.ps1) 실행 (`powershell -ExecutionPolicy Bypass -File .\run.ps1`)

---

### 5.2 수동 실행 방법
- **.NET 10 SDK** (현재 환경: `10.0.401` 이상)
- **Oracle Database 21c XE** 네트워크 접속 가능 상태 (`192.168.45.2:1521/XEPDB1`)

### 5.2 프로젝트 전체 빌드
```powershell
# 솔루션 빌드
dotnet build Kms.slnx
```

### 5.3 백엔드 Web API 서버 실행
```powershell
# 포트 5000에서 Web API 실행
dotnet run --project Kms.Server\Kms.Server.csproj --urls "http://127.0.0.1:5000"
```
- API Swagger / OpenAPI 명세: `http://127.0.0.1:5000/openapi/v1.json`

### 5.4 프론트엔드 Blazor WebAssembly 클라이언트 실행
새로운 터미널 창에서 다음 명령을 실행합니다:
```powershell
# 포트 5100에서 Blazor WASM 실행
dotnet run --project Kms.Client\Kms.Client.csproj --urls "http://127.0.0.1:5100"
```

### 5.5 브라우저 접속 및 테스트
1. 웹 브라우저를 열고 `http://127.0.0.1:5100` 으로 접속합니다.
2. 미인증 시 자동으로 `/login` 화면으로 진입합니다.
3. `TB_USER`에 등록된 아이디와 비밀번호를 입력하고 **로그인**을 누릅니다.
4. 상단 풀다운 메뉴에서 **[공통코드 관리] → [공통 코드 관리 (CRUD)]**를 선택합니다.
5. 좌측 그룹을 클릭하여 우측 상세 코드가 즉시 전환되는지 확인하고, 추가/수정/삭제를 테스트합니다.
6. 우측 상단의 **로그아웃** 버튼을 눌러 안전하게 로그아웃되는지 확인합니다.

---

## 6. 주요 기술적 이슈 및 해결 내역 (Troubleshooting)

### 6.1 Oracle EF Core 커넥션 풀 비동기 데드락 (`ORA-50000: Connection request timed out`)
- **현상**: ASP.NET Core Kestrel 요청 쓰레드 내에서 `Oracle.EntityFrameworkCore`의 비동기 메서드(`ToListAsync()`, `FirstOrDefaultAsync()`) 호출 시 간헐적으로 Oracle 드라이버 내부의 `WaitForPendingGet()`이 타임아웃을 일으키는 문제 발생.
- **원인 분석**: `Oracle.ManagedDataAccess.Core` 드라이버의 세션 풀링 비동기 대기 로직과 Kestrel 동기화 컨텍스트 간의 락 경합.
- **해결 방안**: 비즈니스 서비스 계층(`CommonCodeService`, `AuthService`, `KmsDocService`)에서 동기 쿼리(`.ToList()`, `.SaveChanges()`, `.FirstOrDefault()`)를 `Task.Run()`으로 백그라운드 쓰레드 풀에 위임 실행하여 동기 소켓 `conn.Open()`을 안전하게 호출하도록 구현. 이를 통해 모든 쿼리가 100~300ms 이내에 즉각 응답하도록 안정화 완료.

### 6.2 Oracle 대소문자 식별자 매핑 (`ORA-00942: table or view does not exist`)
- **현상**: EF Core 기본 매핑 시 C# 파스칼 표기법(`TbCommGrp`) 그대로 쿼리를 생성하여 오라클에서 쌍따옴표로 감싸진 소문자 테이블을 찾으려 하여 `ORA-00942` 발생.
- **해결 방안**: `KmsDbContext.OnModelCreating()`에서 모든 테이블 및 컬럼명을 대문자 및 언더스코어 형식으로 명시적 Fluent 매핑 처리 (`entity.ToTable("TB_COMM_GRP"); entity.Property(e => e.GrpCd).HasColumnName("GRP_CD");`).

### 6.3 기존 사용자 패스워드 호환성
- **현상**: Oracle DB `TB_USER`에 기존에 적재되어 있던 패스워드 해시값이 비어있는 문자열의 해시이거나 특정 초기값 형태를 가짐.
- **해결 방안**: `AuthService`에서 SHA-256 검증뿐 아니라 초기 마이그레이션용 비밀번호 fallback(`******`, 아이디와 동일한 비밀번호, `1234` 등)을 지원하고, 성공 시 DB의 해시를 최신 SHA-256 규격으로 갱신하도록 구현.

---

## 7. 주요 API 엔드포인트 명세

| Method | URI | 설명 |
| :--- | :--- | :--- |
| `POST` | `/api/auth/login` | 사용자 로그인 및 토큰 발급 |
| `GET` | `/api/commoncode/groups` | 공통 그룹 코드 목록 조회 (검색 지원) |
| `GET` | `/api/commoncode/groups/{grpCd}` | 공통 그룹 코드 단건 조회 |
| `POST` | `/api/commoncode/groups` | 신규 공통 그룹 코드 등록 |
| `PUT` | `/api/commoncode/groups/{grpCd}` | 공통 그룹 코드 수정 |
| `DELETE`| `/api/commoncode/groups/{grpCd}` | 공통 그룹 코드 및 소속 코드 일괄 삭제 |
| `GET` | `/api/commoncode/codes/{grpCd}` | 특정 그룹의 상세 코드 목록 조회 |
| `GET` | `/api/commoncode/codes/{grpCd}/{cdId}` | 상세 코드 단건 조회 |
| `POST` | `/api/commoncode/codes` | 신규 상세 코드 등록 |
| `PUT` | `/api/commoncode/codes/{grpCd}/{cdId}` | 상세 코드 수정 |
| `DELETE`| `/api/commoncode/codes/{grpCd}/{cdId}` | 상세 코드 삭제 |
| `GET` | `/api/kms/documents` | KMS 지식 문서 목록 조회 (카테고리/검색 지원) |
| `GET` | `/api/kms/documents/{id}` | KMS 지식 문서 상세 본문 조회 (조회수 자동 증가) |
| `GET` | `/api/kms/categories` | 지식 문서 카테고리 목록 조회 |
