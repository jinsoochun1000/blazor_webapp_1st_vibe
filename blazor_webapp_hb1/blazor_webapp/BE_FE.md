# 🏛️ Blazor Web App 프론트엔드(FE) 및 백엔드(BE) 아키텍처 구성 가이드

## 1. 개요 (Overview)
본 프로젝트(`blazor_webapp`)는 프론트엔드(React, Vue 등)와 백엔드(Spring, Express 등)가 별도의 프로젝트나 서버로 나뉜 구조가 아닌, **C# 단일 언어 스택(Full-stack C#) 기반의 Blazor Web App**입니다.

물리적으로는 **단일 프로젝트 파일(`blazor_webapp.csproj`)**로 빌드 및 배포되지만, 논리적으로는 **Clean Architecture(계층형 아키텍처)** 원칙에 따라 **프론트엔드(UI/Presentation)** 계층과 **백엔드(Business/Data Access)** 계층이 폴더 및 네임스페이스 수준에서 명확히 분리되어 있습니다.

---

## 2. 계층별 FE / BE 소속 요약

```mermaid
flowchart LR
    subgraph Frontend ["🖥️ 프론트엔드 (Front-end 영역)"]
        direction TB
        UI_Components["Components/<br/>(Pages, Layout, Razor UI)"]
        UI_ViewModels["Application/ViewModels/<br/>(화면 상태 관리 & 이벤트 핸들러)"]
        UI_Assets["wwwroot/<br/>(CSS, JS, 폰트, 정적 파일)"]
        UI_Components <--> UI_ViewModels
        UI_Components --- UI_Assets
    end

    subgraph Communication ["⚡ 실시간 통신"]
        SignalR["ASP.NET Core SignalR<br/>(WebSocket 양방향 회로)"]
    end

    subgraph Backend ["⚙️ 백엔드 (Back-end 영역)"]
        direction TB
        App_Services["Application/Services/<br/>(비즈니스 로직 & 유스케이스)"]
        Domain_Core["Domain/<br/>(엔티티, 레포지토리 인터페이스)"]
        Infra_DB["Infrastructure/<br/>(Oracle DB, Dapper, EF Core 10)"]
        App_Services --> Domain_Core
        App_Services --> Infra_DB
    end

    Frontend <--> Communication <--> Backend
```

| 구분 | 소속 폴더 / 네임스페이스 | 주요 기술 및 역할 | 세부 파일 예시 |
| :--- | :--- | :--- | :--- |
| **프론트엔드<br/>(Front-end)** | **`Components/`**<br/>(UI 뷰 계층) | - 사용자 화면 렌더링 (Razor 컴포넌트)<br/>- MudBlazor 기반 반응형 UI (테이블, 다이얼로그)<br/>- 사이드바 네비게이션 및 마스터 레이아웃 | - `Pages/Boards.razor`<br/>- `Pages/Users.razor`<br/>- `Layout/MainLayout.razor`<br/>- `Layout/NavMenu.razor` |
| | **`Application/ViewModels/`**<br/>(MVVM 상태 제어) | - 화면 상태(Loading, Dialog Open 등) 관리<br/>- 사용자 입력/클릭 이벤트 핸들링<br/>- MudSnackbar 피드백 알림 | - `BoardListViewModel.cs`<br/>- `UserListViewModel.cs` |
| | **`wwwroot/`**<br/>(정적 에셋) | - 브라우저 CSS, 폰트, 클라이언트 JS | - `app.css`, MudBlazor 정적 리소스 |
| **백엔드<br/>(Back-end)** | **`Application/Services/`**<br/>(비즈니스 서비스) | - 도메인 유스케이스 처리<br/>- 트랜잭션 및 구조화된 로깅(ILogger)<br/>- 엔티티와 DTO 간 데이터 매핑 | - `BoardService.cs`<br/>- `UserService.cs` |
| | **`Domain/`**<br/>(도메인 핵심) | - 핵심 데이터 엔티티 모델<br/>- 레포지토리 인터페이스 정의 | - `Entities/TbBoard.cs`<br/>- `Entities/TbUser.cs`<br/>- `Repositories/IBoardRepository.cs`<br/>- `Repositories/IUserRepository.cs` |
| | **`Infrastructure/`**<br/>(데이터베이스 & 인프라) | - Oracle 21c 데이터베이스 연동<br/>- Dapper 원시 SQL 고속 그리드 조회<br/>- EF Core 10 비즈니스 CUD 트랜잭션<br/>- DB 연결 격리 및 커넥션 팩토리 | - `Repositories/BoardRepository.cs`<br/>- `Repositories/UserRepository.cs`<br/>- `Persistence/AppDbContext.cs`<br/>- `Persistence/OracleDbConnectionFactory.cs` |

---

## 3. 디렉터리 구조 기반 FE / BE 상세 매핑

프로젝트 루트 디렉터리를 기준으로 다음과 같이 프론트엔드와 백엔드가 분리되어 있습니다:

```plaintext
blazor_webapp/
│
├── [🖥️ FRONT-END 영역] ──────────────────────────────────────────────────────────
├── Components/                             # [FE] Blazor UI 컴포넌트 루트
│   ├── App.razor                           # MudBlazor 및 HTML 메타 루트
│   ├── _Imports.razor                      # 전역 Razor 네임스페이스 등록
│   ├── Layout/                             # UI 마스터 레이아웃
│   │   ├── MainLayout.razor                # 공통 프레임 및 프로바이더 배치
│   │   └── NavMenu.razor                   # 좌측 사이드바 네비게이션 메뉴
│   └── Pages/                              # 화면(페이지) 단위 Razor 컴포넌트
│       ├── Boards.razor                    # 게시판 목록 페이지 (Title 단독 표시)
│       └── Users.razor                     # 회원 목록 페이지
│
├── wwwroot/                                # [FE] 웹 정적 리소스 (CSS, Icons 등)
│
├── [⚙️ BACK-END 영역] ───────────────────────────────────────────────────────────
├── Domain/                                 # [BE] 핵심 도메인 계층
│   ├── Entities/                           # ORM/DB 매핑 도메인 엔티티
│   │   ├── TbBoard.cs                      # TB_BOARD 테이블 엔티티
│   │   └── TbUser.cs                       # TB_USERS 테이블 엔티티
│   └── Repositories/                       # 데이터 접근 인터페이스 (계약)
│       ├── IBoardRepository.cs             # 게시판 레포지토리 인터페이스
│       └── IUserRepository.cs              # 회원 레포지토리 인터페이스
│
├── Infrastructure/                         # [BE] 외부 인프라 및 DB 연동 계층
│   ├── Persistence/                        # 데이터베이스 영속성 설정
│   │   ├── AppDbContext.cs                 # EF Core 10 DbContext
│   │   ├── IDbConnectionFactory.cs         # DB 연결 추상화 인터페이스
│   │   └── OracleDbConnectionFactory.cs    # OracleConnection 전용 풀 팩토리
│   └── Repositories/                       # DB 실제 쿼리 구현체
│       ├── BoardRepository.cs              # Dapper 기반 게시판 고속 조회 구현체
│       └── UserRepository.cs               # Dapper + EF Core 혼용 회원 구현체
│
├── [🔗 FE/BE 연결 & 공유 계층 (Application)] ──────────────────────────────────
├── Application/                            # [공유/응용] 비즈니스 로직 및 뷰모델
│   ├── DTOs/                               # [FE/BE 공유] 데이터 전송 객체
│   │   ├── BoardDto.cs                     # 게시글 DTO
│   │   └── UserDto.cs                      # 회원 DTO
│   ├── ViewModels/                         # [FE 성격] UI 전담 상태/이벤트 뷰모델
│   │   ├── BoardListViewModel.cs           # 게시판 UI 상태 바인딩 전담
│   │   └── UserListViewModel.cs            # 회원 UI 상태 바인딩 전담
│   └── Services/                           # [BE 성격] 순수 비즈니스 서비스 구현체
│       ├── IBoardService.cs / BoardService.cs # 게시판 비즈니스 서비스
│       └── IUserService.cs / UserService.cs   # 회원 비즈니스 서비스
│
├── [⚙️ 환경 설정 및 진입점] ────────────────────────────────────────────────────
├── appsettings.json                        # [BE] Oracle DB 연결 문자열 (보안 마스킹: ******)
└── Program.cs                              # [공통] ASP.NET Core 호스트, DI 컨테이너 서비스 등록
```

---

## 4. 데이터 흐름 및 상호작용 시퀀스

Blazor Server 환경에서는 전통적인 REST API 호출 방식과 달리, 프론트엔드와 백엔드가 서버 내부 메모리에서 직접 C# 메서드를 호출하여 통신합니다.

```mermaid
sequenceDiagram
    autonumber
    box rgba(33, 150, 243, 0.1) Frontend (UI Layer)
        actor User as 사용자 (브라우저)
        participant Page as Boards.razor
        participant VM as BoardListViewModel
    end

    box rgba(76, 175, 80, 0.1) Backend (Business & Data Layer)
        participant Service as BoardService
        participant Repo as BoardRepository
        participant DB as Oracle 21c (TB_BOARD)
    end

    Note over User,Page: 1. 화면 이벤트 발생
    User->>Page: '게시판 목록' 메뉴 클릭 또는 검색 실행
    Page->>VM: LoadBoardsAsync() 호출 (C# 직접 호출)

    Note over VM,Service: 2. 백엔드 비즈니스 로직 진입
    VM->>Service: GetBoardTitlesAsync(filter)
    Service->>Repo: GetBoardTitlesAsync(searchTerm)

    Note over Repo,DB: 3. DB 고속 쿼리 실행 (Dapper)
    Repo->>DB: SQL: SELECT BOARD_ID, TITLE FROM TB_BOARD
    DB-->>Repo: Oracle 결과 셋 반환
    Repo-->>Service: IReadOnlyList<TbBoard> 엔티티 반환
    Service->>Service: DTO 매핑 (BoardDto)
    Service-->>VM: IReadOnlyList<BoardDto> 반환

    Note over VM,Page: 4. UI 상태 갱신 (SignalR)
    VM->>VM: IsLoading = false, TotalCount 갱신
    VM-->>Page: UI 재렌더링 트리거 (StateHasChanged)
    Page-->>User: 브라우저 DOM 실시간 업데이트 (Title 칼럼 표시)
```

---

## 5. 전통적인 분리형(SPA + REST API)과의 차이점 비교

| 비교 항목 | 전통적인 분리형 구조 (React/Vue + Web API) | 현재 프로젝트 구조 (Blazor Web App) |
| :--- | :--- | :--- |
| **프로젝트 분리** | 프론트엔드 프로젝트 + 백엔드 API 프로젝트 (최소 2개 이상) | **단일 프로젝트(`blazor_webapp.csproj`) 내 계층 분리** |
| **개발 언어** | FE: TypeScript/JavaScript / BE: C# or Java | **Full-stack C# (프론트/백엔드 동일 언어)** |
| **통신 프로토콜** | HTTP REST API / JSON 직렬화·역직렬화 오버헤드 | **SignalR (WebSocket) 바이너리 통신 + C# 직접 DI 호출** |
| **데이터 모델** | FE 인터페이스와 BE DTO를 이중으로 정의 및 관리 | **단일 C# DTO(`BoardDto`, `UserDto`)를 공유하여 타입 세이프 보장** |
| **보안성** | API 인증 토큰(JWT) 노출 위험 관리 필요 | **모든 비즈니스 로직과 DB 커넥션이 서버 내부에서만 격리 실행** |

---

## 6. 결론 및 실무 관리 가이드

- **화면(UI) 수정 시**: `Components/Pages/` 및 `Application/ViewModels/`를 수정합니다.
- **비즈니스 로직 및 계산 규칙 수정 시**: `Application/Services/`를 수정합니다.
- **테이블 스키마 및 DB 쿼리 수정 시**: `Domain/Entities/` 및 `Infrastructure/Repositories/`를 수정합니다.
- 본 아키텍처는 **단일 프로젝트의 뛰어난 생산성**과 **Clean Architecture의 모듈화/유지보수성**을 동시에 충족하는 엔터프라이즈 권장 구성입니다.
