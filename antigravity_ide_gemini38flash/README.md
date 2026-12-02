# 🏛️ KMS 지식관리 시스템 (Knowledge Management System)
> **Blazor WebAssembly + MudBlazor + ASP.NET Core 10 Web API + EF Core 10 + Oracle 21c XE** 기반의 고성능 엔터프라이즈 지식관리 시스템

---

## 📌 1. 프로젝트 개요 (Overview)
본 시스템은 조직 내 지식 자산(아키텍처, 개발 가이드, 운영 매뉴얼, 트러블슈팅 노하우)을 체계적으로 분류하고 관리하기 위한 **KMS(지식관리 시스템)** 엔터프라이즈 솔루션입니다.  
기업 표준 아키텍처 규약(`rules.md`)을 철저히 준수하여 **상단 풀다운(Pull-down) 메뉴 네비게이션(좌측 2단 사이드바 배제)**과 전사 기준 정보의 핵심인 **공통코드 관리(마스터-디테일 2-티어 CRUD)**, **시스템 로그인 및 역할 기반 접근제어(RBAC)**를 완벽하게 구현하였습니다.

---

## 🛠️ 2. 기술 스택 (Tech Stack) - `rules.md` 표준 준수

| 계층 (Layer) | 기술 / 프레임워크 | 버전 / 사양 | 비고 |
| :--- | :--- | :--- | :--- |
| **Frontend** | **Blazor WebAssembly** | .NET 10 LTS (`net10.0`) | Interactive WebAssembly 클라이언트 |
| **UI Library** | **MudBlazor** | v8.x / v9.x 최신 | 머티리얼 디자인 반응형 UI |
| **Backend** | **ASP.NET Core 10 Web API** | .NET 10 (`net10.0`) | Controller-based RESTful API & WASM 정적 호스팅 |
| **API Docs** | **Scalar / OpenAPI** | Scalar.AspNetCore | OpenAPI 3.0 대화형 인터랙티브 UI (`/scalar/v1`) |
| **ORM** | **Entity Framework Core 10** | Oracle.EntityFrameworkCore (v10.23.26301) | 복합 기본키(Composite PK) 및 Oracle 21 SQL 호환 |
| **Database** | **Oracle Database 21c XE** | Oracle 21c Express Edition | PDB: `XEPDB1`, 포트: `1521` |
| **Logging** | **Serilog** | Serilog.AspNetCore | 구조화된 콘솔 및 파일 로깅 |
| **인코딩** | **UTF-8** | Unicode (한글 완성형 및 다국어 지원) | 입출력, DB 통신, 소스코드 UTF-8 무결성 보장 |

---

## 🗄️ 3. 데이터베이스 접속 및 연동 정보

- **Host IP**: `192.168.45.2`
- **Port**: `1521` (TCP)
- **SERVICE_NAME**: `XEPDB1`
- **User ID**: `USER21`
- **Password**: `******`
- **Connection String (SERVICE_NAME 기반)**:
  ```text
  Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=192.168.45.2)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=XEPDB1)));User Id=USER21;Password=******;
  ```

---

## 📁 4. 솔루션 및 프로젝트 아키텍처

```text
c:\Users\jinso\source\devexpress\blazor\
├── Kms.slnx                      # .NET 10 최신 솔루션 파일
├── rules.md                      # 표준 개발 규약 가이드 (아키텍처/코딩 규칙)
├── prompt.md                     # 사용자 요구사항 정의서
├── README.md                     # 본 종합 개발자 가이드 및 대화 이력
├── screenshot/                   # 실제 구동 스크린샷 7종 이미지
│
└── src/
    ├── Kms.Shared/               # [공통 클래스 라이브러리] Client & Server 공유
    │   ├── Common/               # ApiResponse<T>, PagedResult<T> 등 통일된 응답 모델
    │   ├── Entities/             # SysCodeGroup, SysCodeDetail, KmsArticle 엔티티
    │   └── DTOs/                 # CodeGroupDto, CodeDetailDto, KmsArticleDto, AuthDtos
    │
    ├── Kms.Server/               # [백엔드 Web API + Blazor WASM 단일 포트 호스팅]
    │   ├── Controllers/          # CommonCodeController, KmsArticleController, HealthController, AuthController
    │   ├── Data/                 # KmsDbContext (EF Core), DbInitializer (Oracle DDL & 시딩)
    │   ├── Services/             # ICommonCodeService, CommonCodeService
    │   ├── Properties/           # launchSettings.json (포트 5000/5001)
    │   ├── appsettings.json      # Oracle 접속정보 및 Serilog 설정
    │   └── Program.cs            # DI, EF Core, Scalar, Serilog, WASM 정적 파일 호스팅 설정
    │
    └── Kms.Client/               # [프론트엔드 Blazor WebAssembly]
        ├── Layout/               # MainLayout.razor (상단 앱바), TopNavMenu.razor (상단 풀다운 메뉴), EmptyLayout.razor
        ├── Pages/                # Home.razor (대시보드), CommonCodePage.razor (공통코드 CRUD),
        │                         # LoginPage.razor (로그인), KmsArticlesPage.razor (지식 검색), DbStatusPage.razor
        ├── Components/           # CodeGroupDialog, CodeDetailDialog, ConfirmDialog (모달 팝업)
        ├── Services/             # ICommonCodeApiClient, CommonCodeApiClient, IAuthService, AuthService
        ├── wwwroot/              # index.html, Pretendard 폰트, MudBlazor CSS/JS
        └── App.razor             # MudThemeProvider, MudDialogProvider, MudSnackbarProvider
```

---

## 🧭 5. 상단 풀다운(Pull-down) 메뉴 구성

요구사항 규약에 따라 좌측 사이드바(2단계 드로어 메뉴)를 완전히 배제하고, MudBlazor의 `MudAppBar`와 `MudMenu` 드롭다운 컴포넌트만을 활용하여 상단 수평 풀다운 네비게이션을 구축하였습니다.

| 1차 메뉴 (상단 탭) | 2차 메뉴 (풀다운 드롭다운) | URL 경로 | 기능 설명 |
| :--- | :--- | :--- | :--- |
| **🏠 대시보드** | (단일 클릭) | `/` | KMS 통계 지표, 최근 지식 아티클, 오라클 DB 상태 요약 |
| **📚 지식관리** | 📑 지식 목록 및 검색 | `/kms/articles` | 전사 지식 아티클 카드 뷰 & 카테고리 필터링 |
| | 🏷️ 개발/기술 지식 | `/kms/articles?category=DEV` | .NET 10, Blazor, Oracle 기술 문서 바로가기 |
| | ➕ 신규 지식 등록 | `/kms/articles` | 새 노하우/가이드 작성 안내 |
| **⚙️ 시스템 관리** | 🔑 **공통코드 관리 (CRUD)** | `/system/common-codes` | **[핵심]** 마스터-디테일 공통코드 완벽 관리 |
| | 👥 사용자 관리 | `/system/users` | 사용자 계정 및 부서/권한 매핑 (확장 영역) |
| | 🔒 권한/역할 관리 | `/system/roles` | 역할별 메뉴 접근 정책 관리 |
| | 🗄️ Oracle 21c XE 상태 | `/system/db-status` | DB 세션, 테이블 레코드 실시간 상태 |
| **💻 개발자 도구** | 📘 Scalar API 명세서 | `/scalar/v1` | 대화형 RESTful API 문서 및 테스트 도구 |
| | 📊 백엔드 HealthCheck | `/api/health` | Oracle DB 및 API 서버 가동 상태 JSON |
| **🔐 인증 / 계정** | 시스템 로그인 | `/login` | 전체 화면 프리미엄 로그인 & 빠른 데모 전환 |

---

## 🔐 6. 시스템 로그인 및 인증 (Authentication)

KMS 시스템의 보안 및 사용자 역할별 접근 제어를 위해 **로그인 페이지(`LoginPage.razor`)** 및 백엔드 인증 API(`AuthController.cs`)를 구축하였습니다.

### 6.1 로그인 화면 특장점
- **프리미엄 비주얼**: 딥 슬레이트 & 인디고 그라디언트 배경과 기하학적 라이트 블러 효과, 좌측 브랜드 비전 패널 & 우측 스마트 로그인 폼
- **상태 연동 네비게이션**: 상단 앱바(`MainLayout.razor`)에 실시간 인증 상태 반영 (로그인 사용자 아바타, 이름, 사번, 역할 배지, 로그아웃 기능)

### 6.2 로그인 계정 설정
로그인 계정은 소스에 포함하지 않고 구성의 `AuthAccounts` 섹션(User Secrets 또는 환경변수)에서 읽습니다. 비밀번호는 SHA-256 해시(소문자 hex)로만 저장합니다.

```json
"AuthAccounts": [
  { "UserId": "admin", "PasswordHash": "<sha256-hex>", "Role": "ADMIN", "UserName": "관리자", "Department": "IT전략팀 / 시스템운영" }
]
```

| 매핑 권한 (`USER_ROLE`) | 설명 |
| :--- | :--- |
| `ADMIN` | 시스템 최고관리자 |
| `KMS_MGR` | 지식 마스터 |
| `USER` | 일반 지식 사용자 |

---

## 🔑 7. 공통코드 관리 (Common Code CRUD) 기능 상세

기업용 시스템 표준인 **마스터-디테일(2-Pane Grid 5 : 7) 구조**로 구현되어 있습니다.

### 7.1 코드 그룹 관리 (Master Panel)
- **조회/검색**: 그룹 코드 및 그룹명 실시간 키워드 검색, 사용 여부(`ALL`, `Y`, `N`) 필터, 페이징 지원
- **선택 연동**: 목록에서 특정 행을 클릭하면 하이라이트(`kms-selected-row`)와 함께 우측 상세코드 테이블이 즉시 로드
- **신규 등록 (`+ 그룹 등록`)**: `CodeGroupDialog` 모달을 통해 그룹ID(영문 대문자), 그룹명, 설명, 정렬순서, 사용여부 입력
- **수정**: 그룹명, 설명, 정렬순서, 사용여부 즉시 수정 및 저장
- **삭제**: `ConfirmDialog`를 통한 확인 후 삭제 처리 (하위 상세 코드와 함께 오라클 Foreign Key `ON DELETE CASCADE` 연계 삭제)

### 7.2 상세 코드 관리 (Detail Panel)
- **그룹 컨텍스트 표시**: 현재 선택된 그룹의 코드와 이름이 헤더에 배지 형태로 실시간 동기화
- **조회/검색**: 상세 코드, 코드명, 설명 검색 및 사용여부 필터링
- **신규 등록 (`+ 상세코드 등록`)**: `CodeDetailDialog` 모달을 통해 코드, 코드명, 참조값(`CodeValue`), 확장속성(`Attr1`, `Attr2`, `Attr3`), 정렬, 사용여부 입력
- **수정**: 코드명, 참조값, 속성1~3, 설명, 정렬순서, 사용여부 수정
- **삭제**: 상세 코드 단건 안전 삭제

### 7.3 RESTful API 명세 (`CommonCodeController`)
- `GET /api/common-codes/groups` : 코드 그룹 목록 (페이징/검색)
- `GET /api/common-codes/groups/{groupId}` : 단일 코드 그룹 상세
- `POST /api/common-codes/groups` : 신규 코드 그룹 등록
- `PUT /api/common-codes/groups/{groupId}` : 코드 그룹 수정
- `DELETE /api/common-codes/groups/{groupId}` : 코드 그룹 삭제
- `GET /api/common-codes/details` : 상세 코드 목록 (`groupId` 쿼리 파라미터)
- `GET /api/common-codes/groups/{groupId}/details/{code}` : 상세 코드 단건 조회
- `POST /api/common-codes/details` : 신규 상세 코드 등록
- `PUT /api/common-codes/groups/{groupId}/details/{code}` : 상세 코드 수정
- `DELETE /api/common-codes/groups/{groupId}/details/{code}` : 상세 코드 삭제
- `GET /api/common-codes/lookup/{groupId}` : UI 컴포넌트 드롭다운용 활성 코드 경량 조회

---

## 💾 8. 데이터베이스 테이블 스키마 (Oracle DDL)

시스템 최초 기동 시 `DbInitializer`에 의해 테이블이 존재하지 않을 경우 안전한 PL/SQL 블록을 통해 자동 생성되며 기본 시드 데이터가 주입됩니다.

### 1) 코드 그룹 테이블 (`SYS_CODE_GROUP`)
```sql
CREATE TABLE SYS_CODE_GROUP (
    GROUP_ID    VARCHAR2(50)   NOT NULL,
    GROUP_NAME  VARCHAR2(100)  NOT NULL,
    DESCRIPTION VARCHAR2(500),
    USE_YN      VARCHAR2(1)    DEFAULT 'Y' NOT NULL,
    SORT_ORDER  NUMBER(5)      DEFAULT 0,
    CREATED_AT  TIMESTAMP      DEFAULT CURRENT_TIMESTAMP,
    CREATED_BY  VARCHAR2(50)   DEFAULT 'SYSTEM',
    UPDATED_AT  TIMESTAMP,
    UPDATED_BY  VARCHAR2(50),
    CONSTRAINT PK_SYS_CODE_GROUP PRIMARY KEY (GROUP_ID)
);
```

### 2) 상세 코드 테이블 (`SYS_CODE_DETAIL`)
```sql
CREATE TABLE SYS_CODE_DETAIL (
    GROUP_ID    VARCHAR2(50)   NOT NULL,
    CODE        VARCHAR2(50)   NOT NULL,
    CODE_NAME   VARCHAR2(100)  NOT NULL,
    CODE_VALUE  VARCHAR2(200),
    ATTR1       VARCHAR2(100),
    ATTR2       VARCHAR2(100),
    ATTR3       VARCHAR2(100),
    DESCRIPTION VARCHAR2(500),
    USE_YN      VARCHAR2(1)    DEFAULT 'Y' NOT NULL,
    SORT_ORDER  NUMBER(5)      DEFAULT 0,
    CREATED_AT  TIMESTAMP      DEFAULT CURRENT_TIMESTAMP,
    CREATED_BY  VARCHAR2(50)   DEFAULT 'SYSTEM',
    UPDATED_AT  TIMESTAMP,
    UPDATED_BY  VARCHAR2(50),
    CONSTRAINT PK_SYS_CODE_DETAIL PRIMARY KEY (GROUP_ID, CODE),
    CONSTRAINT FK_DETAIL_GROUP FOREIGN KEY (GROUP_ID) REFERENCES SYS_CODE_GROUP(GROUP_ID) ON DELETE CASCADE
);
```

### 3) 지식 아티클 테이블 (`KMS_ARTICLE`)
```sql
CREATE TABLE KMS_ARTICLE (
    ARTICLE_ID     NUMBER GENERATED BY DEFAULT ON NULL AS IDENTITY,
    TITLE          VARCHAR2(200) NOT NULL,
    CONTENT        CLOB          NOT NULL,
    CATEGORY_CODE  VARCHAR2(50),
    DOC_TYPE       VARCHAR2(50),
    SECURITY_LEVEL VARCHAR2(50),
    TAGS           VARCHAR2(300),
    VIEW_COUNT     NUMBER(10)    DEFAULT 0,
    USE_YN         VARCHAR2(1)    DEFAULT 'Y',
    CREATED_AT     TIMESTAMP     DEFAULT CURRENT_TIMESTAMP,
    CREATED_BY     VARCHAR2(50)  DEFAULT 'Admin',
    UPDATED_AT     TIMESTAMP,
    UPDATED_BY     VARCHAR2(50),
    CONSTRAINT PK_KMS_ARTICLE PRIMARY KEY (ARTICLE_ID)
);
```

### 4) 기본 시드 데이터 내역
- **`KMS_CATEGORY`** (지식 카테고리): `DEV` (소프트웨어 개발), `ARCH` (시스템 아키텍처), `DB` (데이터베이스), `INFRA` (클라우드/인프라), `BIZ` (비즈니스 지식)
- **`DOC_TYPE`** (문서 유형): `GUIDE` (개발 가이드), `MANUAL` (운영 매뉴얼), `TROUBLE` (트러블슈팅), `SPEC` (기술 사양서)
- **`SECURITY_LEVEL`** (보안 등급): `PUBLIC` (전체공개), `INTERNAL` (사내공개), `CONFIDENTIAL` (대외비)
- **`USER_ROLE`** (사용자 권한): `ADMIN` (최고관리자), `KMS_MGR` (지식관리자), `USER` (일반사용자)
- **`SYS_STATUS`** (시스템 상태): `ACTIVE` (정상/활성), `INACTIVE` (비활성), `DELETED` (삭제)

---

## 🚀 9. 빌드 및 실행 가이드 (Quick Start)

### 9.1 전체 솔루션 빌드
```powershell
dotnet build Kms.slnx
```

### 9.2 애플리케이션 실행
ASP.NET Core Web API 서버에서 Blazor WebAssembly 클라이언트까지 단일 포트로 동시에 호스팅되므로, `Kms.Server` 프로젝트 하나만 실행하면 됩니다:
```powershell
dotnet run --project src/Kms.Server/Kms.Server.csproj
```

### 9.3 접속 URL
- **KMS 메인 웹 포털**: [http://localhost:5000](http://localhost:5000)
- **시스템 로그인 화면**: [http://localhost:5000/login](http://localhost:5000/login)
- **공통코드 관리 화면**: [http://localhost:5000/system/common-codes](http://localhost:5000/system/common-codes)
- **지식 목록 및 검색**: [http://localhost:5000/kms/articles](http://localhost:5000/kms/articles)
- **Oracle DB 연동 상태**: [http://localhost:5000/system/db-status](http://localhost:5000/system/db-status)
- **Scalar 대화형 OpenAPI 문서**: [http://localhost:5000/scalar/v1](http://localhost:5000/scalar/v1)
- **서버 HealthCheck**: [http://localhost:5000/api/health](http://localhost:5000/api/health)

---

## 💡 10. 개발자 팁 및 주요 구현 사항 (Developer Notes)

1. **단일 포트 호스팅 (Blazor WASM + Web API)**:
   - `Kms.Server.csproj`에 `Microsoft.AspNetCore.Components.WebAssembly.Server`를 추가하고 `Kms.Client` 프로젝트를 참조하였습니다.
   - `Program.cs`에서 `UseBlazorFrameworkFiles()`, `UseStaticFiles()`, `MapFallbackToFile("index.html")`을 설정하여 클라이언트와 서버를 분리 빌드하지 않고도 즉시 프로덕션 수준의 통합 서빙이 가능합니다.
2. **Oracle 21c 복합 기본키(Composite PK) 매핑**:
   - `SYS_CODE_DETAIL` 엔티티는 `GroupId`와 `Code`의 2개 컬럼이 복합 기본키(`HasKey(e => new { e.GroupId, e.Code })`)로 구성되어 있으므로 엔티티 수정 및 삭제 시 복합 키를 정확히 전달하여 조회 및 갱신합니다.
3. **UTF-8 한글 문자열 무결성**:
   - `DbInitializer` 및 API 요청/응답 헤더(`application/json; charset=utf-8`), Blazor의 `index.html` 메타 태그(`charset=utf-8`)까지 전 구간 UTF-8 규격을 통일하여 한글 깨짐 없이 안정적으로 동작합니다.
4. **인증 상태 이벤트 주도 UI 갱신**:
   - `IAuthService`의 `OnChange` 이벤트를 `MainLayout.razor`가 구독하여, 로그인/로그아웃 발생 시 페이지 전체 새로고침 없이 상단 앱바의 사용자 프로필 및 권한 배지가 즉각 동적으로 전환됩니다.

---

## 📜 11. 요구사항 및 대화 이력 (Conversation & Revision History)

본 프로젝트는 사용자의 점진적 바이브 코딩(Vibe Coding) 요구사항에 따라 3단계에 걸쳐 고도화되었습니다.

### 📌 [1차 대화 및 요구사항] — KMS 기본 구축 및 공통코드 CRUD
* **사용자 요청 원문**:
  ```text
  [요구사항]
  - KMS 지식관리 시스템 바이브 코딩 
  - 메뉴는 상단 풀다운 메뉴 구성 
  - 공통코드 관리메뉴 CRUD 구현 

  [기술 스택]
  - Blazor WebAssembly + MudBlazor + ASP.NET Core 10 Web API + EF Core 10 + Oracle 21c XE
  - 기술 스택 문서는 rules.md 파일을 반드시 참고할 것

  [DB접속정보]
  - 192.168.45.2
  - 1521
  - XEPDB1
  - USER21
  - ******

  [공통 요구사항]
  - 한글코드 UTF-8 
  - 개발결과 요약(상세) 내용은 개발자 가이드 용도로 README.md 파일 작성
  ```
* **상세 구현 결과**:
  1. **3계층 클린 아키텍처 솔루션 구축**:
     - `Kms.Shared`: 공통 모델(`ApiResponse`, `PagedResult`), 엔티티(`SysCodeGroup`, `SysCodeDetail`, `KmsArticle`), DTOs 정의
     - `Kms.Server`: ASP.NET Core 10 Web API, Oracle EF Core 10 연동, `CommonCodeController`, `KmsArticleController`, `HealthController`, Serilog 로깅, Scalar OpenAPI 문서화
     - `Kms.Client`: Blazor WebAssembly, MudBlazor 기반 반응형 UI
  2. **Oracle 21c XE 데이터베이스 연동**:
     - 접속정보(`192.168.45.2:1521/XEPDB1`) 기반 EF Core 10 프로바이더(`Oracle.EntityFrameworkCore`) 구성
     - `DbInitializer`를 통해 ORA-00942 에러 없이 테이블 자동 생성 및 초기 시드 데이터 적재
  3. **순수 상단 풀다운(Pull-down) 메뉴 구현**:
     - 2단계 좌측 사이드바 메뉴를 철저히 배제하고, `TopNavMenu.razor`에서 MudBlazor `MudMenu` 드롭다운 기반 상단 수평 메뉴 구축
  4. **마스터-디테일(2-Pane 5:7) 공통코드 CRUD**:
     - 좌측 코드 그룹 테이블 선택 시 우측 상세 코드 테이블 즉시 연동
     - 검색 필터(키워드, 사용여부), 페이징, 신규 모달 등록(`CodeGroupDialog`, `CodeDetailDialog`), 인라인 수정, 확인 삭제(`ConfirmDialog`) 구현
  5. **단일 포트 통합 호스팅 및 개발자 가이드(`README.md`) 작성**.

---

### 📌 [2차 대화 및 요구사항] — 시스템 로그인 페이지 추가
* **사용자 요청 원문**:
  ```text
  로그인 페이지 추가 해주시오
  ```
* **상세 구현 결과**:
  1. **프리미엄 글래스모피즘 로그인 UI (`LoginPage.razor`, `@layout EmptyLayout`)**:
     - 딥 슬레이트 & 인디고 그라디언트 배경과 기하학적 라이트 블러 효과
     - 좌측 패널: KMS 지식관리 브랜드 아이덴티티 및 핵심 3대 가치(공통코드 표준, 역할별 접근제어, 오라클 21c XE 연동) 소개
     - 우측 패널: 사번/아이디, 비밀번호 마스킹 토글, 로그인 상태 유지 체크박스, 직관적인 로그인 버튼
     - **⚡ 원클릭 데모 계정 자동완성 버튼**: 테스트 편의를 위해 클릭 한 번으로 계정 정보가 자동 입력되는 퀵 버튼 제공 (`admin`, `kmsmgr`, `user1`)
  2. **백엔드 인증 컨트롤러 (`AuthController.cs`)**:
     - `POST /api/auth/login` 엔드포인트 구현
     - 사용자 역할(`ADMIN`, `KMS_MGR`, `USER`)에 따라 오라클 데이터베이스의 `SYS_CODE_DETAIL` 테이블(`USER_ROLE` 그룹)에서 코드명을 동적으로 조회하여 사용자 권한명 및 부서 정보를 반환
  3. **상단 네비게이션 바 실시간 인증 상태 연동 (`MainLayout.razor`)**:
     - 로그인 상태: 사용자 이니셜 아바타, 이름, 사번, 역할 배지가 상단 앱바 우측에 노출되며, 드롭다운 메뉴를 통해 '로그아웃' 가능
     - 로그아웃 상태: 상단 앱바 우측에 '로그인' 버튼 노출 및 클릭 시 `/login` 페이지로 이동
  4. **인증 서비스 (`AuthService.cs`, `IAuthService.cs`)**:
     - 클라이언트 상태 관리 및 이벤트 기반 UI 즉각 갱신(`NotifyAuthenticationStateChanged`)

---

### 📌 [3차 대화 및 요구사항] — 대화 내용 및 히스토리 README.md 추가
* **사용자 요청 원문**:
  ```text
  위 대화내용, README.md 파일에 추가 해주시오
  ```
* **상세 구현 결과**:
  1. **사용자 요청 전 과정 및 응답 이력 정리**:
     - 1차, 2차, 3차 사용자 프롬프트 원문과 그에 따른 기술적 의사결정 및 구현 산출물을 섹션 11에 일목요연하게 정리
  2. **작업 공간 동기화**:
     - 사용자가 현재 에디터에서 열어둔 루트 경로(`c:\Users\jinso\source\devexpress\blazor\README.md`)와 서브 프로젝트 경로(`c:\Users\jinso\source\devexpress\blazor\antigravity_ide_gemini38flash\README.md`) 모두 최신 내용으로 완벽 동기화
  3. **스크린샷 자산 연동**:
     - 프로젝트 루트에 `screenshot` 디렉터리를 복사 및 연결하여 에디터 마크다운 프리뷰에서도 7종의 시스템 구동 화면이 정상 노출되도록 보장

---

## 📸 12. 시스템 구동 화면 (Screenshots Gallery)

실제 구동 중인 KMS 시스템 화면 캡처 내역입니다 (`./screenshot` 디렉터리 연동):

| No | 화면 구분 | 스크린샷 파일명 및 설명 |
| :---: | :--- | :--- |
| **01** | **시스템 로그인 (`/login`)** | ![시스템 로그인](./screenshot/스크린샷%202026-10-14%20163713.png)<br><sub>• 전체화면 다크 그라디언트 & 원클릭 데모 계정 자동완성 지원</sub> |
| **02** | **KMS 메인 대시보드 (`/`)** | ![메인 대시보드](./screenshot/스크린샷%202026-10-14%20163722.png)<br><sub>• 상단 풀다운 네비게이션 메뉴 및 KPI 요약 카드, 최근 지식 아티클</sub> |
| **03** | **상단 풀다운 메뉴 인터랙션** | ![상단 풀다운 메뉴](./screenshot/스크린샷%202026-10-14%20163726.png)<br><sub>• MudMenu 드롭다운을 통한 지식관리, 시스템관리, 개발자도구 네비게이션</sub> |
| **04** | **공통코드 관리 마스터-디테일** | ![공통코드 관리](./screenshot/스크린샷%202026-10-14%20163739.png)<br><sub>• 좌측 코드 그룹(Master) 및 우측 상세 코드(Detail) 실시간 연동 테이블</sub> |
| **05** | **코드 그룹 등록 모달** | ![그룹 등록 모달](./screenshot/스크린샷%202026-10-14%20163743.png)<br><sub>• MudDialog 기반 입력 폼 유효성 검증 및 오라클 DDL/트랜잭션 저장</sub> |
| **06** | **상세 코드 등록 모달** | ![상세코드 등록 모달](./screenshot/스크린샷%202026-10-14%20163747.png)<br><sub>• 코드값, 확장속성(Attr1~3), 정렬순서, 사용여부 세부 입력</sub> |
| **07** | **Oracle 21c XE 상태 모니터링** | ![DB 모니터링](./screenshot/스크린샷%202026-10-14%20163759.png)<br><sub>• 192.168.45.2:1521/XEPDB1 실시간 세션 및 테이블 카운트 헬스체크</sub> |
