# 🚀 Blazor Web App 회원목록(TB_USERS) 개발 및 운영 실무 가이드

## 1. 개요 (Overview)
본 문서는 Oracle 21c 데이터베이스의 `TB_USERS` 테이블을 기반으로 Blazor Web App(.NET 10) 환경에서 **회원목록 조회 및 상태 관리 신규 기능**을 구축한 개발 내역과 아키텍처 가이드라인을 제공합니다.  
`rules.md`의 엔터프라이즈 설계 표준을 준수하여 **Clean Architecture(계층 분리)**, **Dapper 및 EF Core 10 혼용 패턴**, **Blazor Circuit 동시성 격리**, **MudBlazor 기반 모던 반응형 UI**, **ViewModel 기반 관심사 분리(MVVM 패턴)**를 적용하였습니다.

---

## 2. 기술 스택 (Tech Stack Specification)

| 영역 | 도입 기술 / 프레임워크 | 세부 설명 및 버전 |
| :--- | :--- | :--- |
| **Framework & SDK** | .NET 10 (LTS) / C# 13 | 최신 언어 스펙 (Primary Constructors, File-scoped Namespaces 등) |
| **Web Architecture** | Blazor Web App | Interactive Server 렌더링 모드 기반 고성능 실시간 UI |
| **UI Component System**| MudBlazor 9.11.0 | 반응형 테이블(MudTable), 다이얼로그(MudDialog), 통계 카드, 스낵바 |
| **Database** | Oracle 21c Database | `XEPDB1` 플러그형 데이터베이스 |
| **Data Access (Query)**| Dapper 2.1.89 | 대용량 회원 그리드 조회 및 동적 복합 조건 필터링 고속 처리 |
| **Data Access (CUD)**  | Oracle.EntityFrameworkCore 10.x | 엔티티 추적 및 상태 변경 등 비즈니스 트랜잭션 전용 DbContext |
| **Database Driver**   | Oracle.ManagedDataAccess.Core 23.x | 오라클 공식 매니지드 ADO.NET 프로바이더 |
| **Logging & Feedback** | Microsoft.Extensions.Logging / MudSnackbar | 구조화된 로깅(Structured Logging) 및 사용자 알림 토스트 UI |

---

## 3. 시스템 아키텍처 (Clean Architecture)

본 시스템은 Presentation, Application, Domain, Infrastructure의 4개 계층으로 명확히 분리되어 있으며, Blazor Circuit 수명 주기와 DB Connection 충돌을 방지하는 수명 주기 격리 정책을 적용했습니다.

```mermaid
flowchart TB
    subgraph UI_Layer ["Web / UI 계층 (Blazor)"]
        Nav["NavMenu.razor (신규 메뉴: 회원목록)"]
        View["Users.razor (@rendermode InteractiveServer)"]
        VM["UserListViewModel (상태 관리 & 이벤트 핸들링)"]
        Nav --> View
        View <--> VM
    end

    subgraph App_Layer ["Application 계층"]
        Service["IUserService / UserService"]
        DTO["UserDto / UserFilterDto"]
        VM --> Service
        Service --> DTO
    end

    subgraph Domain_Layer ["Domain 계층"]
        RepoInterface["IUserRepository"]
        Entity["TbUser (엔티티)"]
        Service --> RepoInterface
        RepoInterface --> Entity
    end

    subgraph Infra_Layer ["Infrastructure 계층"]
        RepoImpl["UserRepository"]
        ConnFactory["IDbConnectionFactory (OracleDbConnectionFactory)"]
        ContextFactory["IDbContextFactory<AppDbContext>"]
        RepoInterface -.-> RepoImpl
        RepoImpl --> ConnFactory
        RepoImpl --> ContextFactory
    end

    subgraph DB_Layer ["Database 계층"]
        Oracle["Oracle 21c (TB_USERS)"]
        ConnFactory -- "Dapper (고속 조회)" --> Oracle
        ContextFactory -- "EF Core (CUD 트랜잭션)" --> Oracle
    end
```

---

## 4. 데이터베이스 및 스키마 명세 (Database Specification)

### 4.1 접속 정보 (보안 마스킹 준수)
- **Host**: `192.168.45.2`
- **Port**: `1521`
- **Service Name**: `XEPDB1`
- **User ID**: `USER24`
- **Password**: `******`

### 4.2 `TB_USERS` 테이블 스키마
| 컬럼명 | 데이터 타입 | Null 허용 | PK 여부 | 설명 |
| :--- | :--- | :---: | :---: | :--- |
| `USER_ID` | `VARCHAR2(50)` | N | **PK** | 사용자 고유 식별자 |
| `PASSWORD` | `VARCHAR2(255)` | N | - | 비밀번호 해시값 |
| `USER_NAME` | `VARCHAR2(100)` | N | - | 사용자 이름 |
| `EMAIL` | `VARCHAR2(150)` | Y | - | 이메일 주소 |
| `ROLE` | `VARCHAR2(20)` | N | - | 권한 (`ADMIN`, `MANAGER`, `USER`) |
| `IS_ACTIVE` | `CHAR(1)` | N | - | 계정 활성화 여부 (`Y` / `N`) |
| `CREATED_AT` | `TIMESTAMP(6)` | N | - | 계정 생성 일시 |
| `UPDATED_AT` | `TIMESTAMP(6)` | Y | - | 계정 최종 수정 일시 |

---

## 5. 비즈니스 로직 및 데이터 흐름도

### 5.1 회원 목록 조회 및 동적 필터링 흐름 (Dapper 기반)
그리드 대용량 조회 성능을 극대화하기 위해 Dapper 기반의 동적 SQL 쿼리를 실행합니다.

```mermaid
sequenceDiagram
    autonumber
    actor User as 사용자 (브라우저)
    participant Page as Users.razor
    participant VM as UserListViewModel
    participant Service as UserService
    participant Repo as UserRepository
    participant Factory as OracleDbConnectionFactory
    participant DB as Oracle (TB_USERS)

    User->>Page: 회원목록 페이지 접근 (/users)
    Page->>VM: InitializeAsync() / LoadUsersAsync()
    VM->>Service: GetUsersAsync(filter)
    Service->>Repo: SearchUsersAsync(term, role, isActive)
    Repo->>Factory: CreateOpenConnectionAsync()
    Factory-->>Repo: 독립된 OracleConnection 인스턴스 반환
    Repo->>DB: Dynamic SQL 실행 (SELECT ... WHERE ... ORDER BY)
    DB-->>Repo: 쿼리 결과 반환 (33건)
    Repo-->>Service: IReadOnlyList<TbUser> 반환
    Service-->>VM: IReadOnlyList<UserDto> 변환 및 매핑
    VM-->>Page: Users 상태 갱신 & MudSnackbar 알림
    Page-->>User: 반응형 MudTable & 통계 카드 렌더링
```

### 5.2 회원 활성/비활성 상태 변경 흐름 (EF Core 기반)
데이터 변경(CUD)은 EF Core `IDbContextFactory`를 통해 Blazor Circuit 충돌 없이 안전하게 독립 수명 주기로 트랜잭션을 커밋합니다.

```mermaid
sequenceDiagram
    autonumber
    actor User as 관리자
    participant Page as Users.razor
    participant VM as UserListViewModel
    participant Service as UserService
    participant Repo as UserRepository
    participant DbFactory as IDbContextFactory<AppDbContext>
    participant DB as Oracle (TB_USERS)

    User->>Page: 상태 토글 버튼 클릭 (Y <-> N)
    Page->>VM: ToggleStatusAsync(userDto)
    VM->>Service: ToggleUserStatusAsync(userId, currentStatus)
    Service->>Repo: UpdateUserStatusAsync(userId, nextStatus)
    Repo->>DbFactory: CreateDbContextAsync()
    DbFactory-->>Repo: AppDbContext 인스턴스 생성
    Repo->>DB: FirstOrDefaultAsync(u => u.UserId == userId)
    DB-->>Repo: 엔티티 조회 완료
    Repo->>Repo: user.IsActive = nextStatus, UpdatedAt = UtcNow
    Repo->>DB: SaveChangesAsync()
    DB-->>Repo: 수정 완료 (1 Row Affected)
    Repo-->>Service: true 반환
    Service-->>VM: 성공 여부 반환
    VM->>VM: LoadUsersAsync() 재호출로 그리드 자동 갱신
    VM-->>Page: MudSnackbar 안내 토스트 표출
    Page-->>User: 변경된 상태 칩(Chip) 반영
```

---

## 6. 프로젝트 디렉터리 및 파일 구조 (상대 경로 표기)

프로젝트 루트 디렉터리를 기준으로 다음과 같이 모듈화되어 구현되었습니다.

```plaintext
blazor_webapp/
├── Components/
│   ├── App.razor                          # MudBlazor CSS, Font, JS 스크립트 전역 참조 추가
│   ├── _Imports.razor                     # MudBlazor, Application, Domain 네임스페이스 전역 등록
│   ├── Layout/
│   │   ├── MainLayout.razor               # MudThemeProvider, MudSnackbarProvider 등 프로바이더 배치
│   │   └── NavMenu.razor                  # [신규] '회원목록 (/users)' 사이드바 네비게이션 메뉴 신설
│   └── Pages/
│       └── Users.razor                    # [신규] 회원목록 메인 페이지 (MudTable, 통계카드, 필터, 모달)
├── Domain/
│   ├── Entities/
│   │   └── TbUser.cs                      # [신규] TB_USERS 매핑 엔티티 정의
│   └── Repositories/
│       └── IUserRepository.cs             # [신규] 도메인 레포지토리 인터페이스 정의
├── Application/
│   ├── DTOs/
│   │   ├── UserDto.cs                     # [신규] 프레젠테이션용 DTO (포맷팅 및 뷰 모델)
│   │   └── UserFilterDto.cs               # [신규] 검색어, 권한, 상태 조건 DTO
│   ├── Services/
│   │   ├── IUserService.cs                # [신규] 유스케이스 서비스 인터페이스
│   │   └── UserService.cs                 # [신규] 회원 비즈니스 로직 및 예외 로깅 구현체
│   └── ViewModels/
│       └── UserListViewModel.cs           # [신규] MVVM 패턴 기반 Blazor UI 상태/이벤트 전담 ViewModel
├── Infrastructure/
│   ├── Persistence/
│   │   ├── AppDbContext.cs                # [신규] EF Core 10 DbContext (TB_USERS 매핑)
│   │   ├── IDbConnectionFactory.cs        # [신규] DB 연결 격리 인터페이스
│   │   └── OracleDbConnectionFactory.cs   # [신규] OracleConnection 전용 팩토리 구현체
│   └── Repositories/
│       └── UserRepository.cs              # [신규] Dapper(조회) + EF Core(수정) 혼용 레포지토리 구현체
├── Properties/
│   └── launchSettings.json                # Kestrel 로컬 실행 프로필 (포트 5292)
├── appsettings.json                       # [설정] Oracle 연결 문자열 설정 (보안 마스킹)
└── Program.cs                             # [설정] MudBlazor, Oracle DbContextFactory, DI 서비스 등록
```

---

## 7. 주요 구현 코드 및 실무 핵심 포인트

### 7.1 데이터 연결 문자열 설정 (`appsettings.json`)
비밀번호와 주요 접속 정보는 안전하게 관리하며, 배포 환경에서는 환경변수나 시크릿 관리자를 사용할 수 있도록 구조화했습니다.
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "OracleDb": "Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=192.168.45.2)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=XEPDB1)));User Id=USER24;Password=******;"
  }
}
```

### 7.2 Blazor Circuit 및 Threading 충돌 방지 구조 (`Program.cs`)
Blazor Server 환경에서는 Scoped DbContext를 장시간 단일 서킷에서 공유할 경우 동시성 예외(`InvalidOperationException: A second operation was started on this context...`)가 발생할 수 있습니다. 이를 방지하기 위해 **`IDbContextFactory<AppDbContext>`** 및 **`IDbConnectionFactory`**를 등록하여 요청 단위로 수명 주기를 완벽히 격리하였습니다.
```csharp
// Program.cs
builder.Services.AddMudServices();

var connectionString = builder.Configuration.GetConnectionString("OracleDb")
    ?? throw new InvalidOperationException("Connection string 'OracleDb' not found.");

builder.Services.AddSingleton<IDbConnectionFactory, OracleDbConnectionFactory>();
builder.Services.AddDbContextFactory<AppDbContext>(options =>
{
    options.UseOracle(connectionString);
});

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<UserListViewModel>();
```

### 7.3 Dapper + EF Core 10 혼용 패턴 (`Infrastructure/Repositories/UserRepository.cs`)
- **조회(Read)**: 파라미터화된 Dapper DynamicParameters 쿼리를 사용하여 SQL 인젝션을 원천 차단하고 메모리 할당을 최소화하여 대용량 데이터도 밀리초 단위로 응답.
- **상태 변경(CUD)**: EF Core를 통해 변경 사항 추적 및 일관된 타임스탬프(`UPDATED_AT`) 기록.

```csharp
// Dapper를 통한 고성능 동적 검색 예시
public async Task<IReadOnlyList<TbUser>> SearchUsersAsync(
    string? searchTerm, string? role, string? isActive, CancellationToken cancellationToken = default)
{
    using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
    var sqlBuilder = new StringBuilder("SELECT USER_ID AS UserId, USER_NAME AS UserName, EMAIL AS Email, ROLE AS Role, IS_ACTIVE AS IsActive, CREATED_AT AS CreatedAt, UPDATED_AT AS UpdatedAt FROM TB_USERS WHERE 1=1");
    var parameters = new DynamicParameters();

    if (!string.IsNullOrWhiteSpace(searchTerm))
    {
        sqlBuilder.Append(" AND (LOWER(USER_ID) LIKE :SearchTerm OR LOWER(USER_NAME) LIKE :SearchTerm OR LOWER(EMAIL) LIKE :SearchTerm)");
        parameters.Add("SearchTerm", $"%{searchTerm.Trim().ToLowerInvariant()}%");
    }

    if (!string.IsNullOrWhiteSpace(role) && role != "ALL")
    {
        sqlBuilder.Append(" AND ROLE = :Role");
        parameters.Add("Role", role.Trim());
    }

    if (!string.IsNullOrWhiteSpace(isActive) && isActive != "ALL")
    {
        sqlBuilder.Append(" AND IS_ACTIVE = :IsActive");
        parameters.Add("IsActive", isActive.Trim());
    }

    sqlBuilder.Append(" ORDER BY CREATED_AT DESC");
    var command = new CommandDefinition(sqlBuilder.ToString(), parameters, cancellationToken: cancellationToken);
    var users = await connection.QueryAsync<TbUser>(command);
    return users.AsList();
}
```

### 7.4 UI 관심사 분리 (`Application/ViewModels/UserListViewModel.cs` & `Components/Pages/Users.razor`)
Razor 컴포넌트 내부의 `@code` 블록에는 화면 바인딩 및 이벤트 전달 코드만 최소한으로 유지하고, 모든 상태와 비즈니스 호출은 `UserListViewModel`로 위임하여 유지보수성과 단위 테스트 용이성을 극대화했습니다.

- **상단 대시보드 지표**: 전체 회원 수, 활성 회원 수, ADMIN 수, MANAGER 수 실시간 집계 카드.
- **검색 바**: 키워드 입력 필드 (Enter 키 지원), 역할 필터 드롭다운, 상태 필터 드롭다운, 초기화 버튼.
- **MudTable**: 정렬 지원, 페이지당 행 수 선택(10/25/50/100), 역할/상태별 MudChip 시각화, 상태 즉시 전환 토글 버튼.
- **회원 상세 팝업**: 사용자 ID 클릭 시 MudDialog 모달을 통해 전체 메타데이터 상세 표출.

---

## 8. 빌드 및 동작 검증 결과

1. **컴파일 및 빌드 검증**:
   - `dotnet build` 수행 완료: **오류 0개, 성공 100%**.
2. **오라클 데이터베이스 연동 검증**:
   - `192.168.45.2:1521/XEPDB1` 연결 및 `TB_USERS` 33개 레코드 질의 정상 동작 확인.
3. **HTTP 엔드포인트 응답 검증**:
   - `http://localhost:5292/users` GET 요청 시 `HTTP 200 OK` 및 MudBlazor 정적 자산 로드 확인.
   - 서버 사이드 렌더링 및 인터랙티브 서킷 정상 초기화 로그 확인 완료:
     ```plaintext
     info: blazor_webapp.Application.ViewModels.UserListViewModel[0]
           Loading users list in UserListViewModel.
     info: blazor_webapp.Application.Services.UserService[0]
           Retrieving users list with filter: SearchTerm='(null)', Role='ALL', IsActive='ALL'
     info: blazor_webapp.Infrastructure.Repositories.UserRepository[0]
           Searching users with filters: SearchTerm='(null)', Role='ALL', IsActive='ALL'
     ```

---

## 9. 로컬 실행 및 테스트 방법

1. **저장소 복원 및 빌드**:
   ```bash
   dotnet restore
   dotnet build
   ```
2. **애플리케이션 실행**:
   ```bash
   dotnet run --launch-profile http
   ```
3. **브라우저 접속**:
   - 주소: `http://localhost:5292`
   - 좌측 네비게이션 바에서 **[회원목록]** 메뉴를 클릭하거나 `http://localhost:5292/users`로 직접 이동합니다.
