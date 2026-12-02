# KMS (Knowledge Management System) 지식관리 시스템 개발자 가이드

본 문서는 **KMS 지식관리 시스템**의 데이터베이스(Oracle 21c XE) 구축 결과, 테이블 DDL 명세, EF Core 10 엔티티 모델링, 주입된 샘플 데이터 및 Blazor WebAssembly + MudBlazor 프론트엔드 연동을 위한 통합 개발자 가이드입니다.

---

## 1. 프로젝트 및 기술 스택 개요

`rules.md`에 정의된 개발 표준 규칙을 준수하여 3-Tier 아키텍처(.NET 10 LTS)로 구성되었습니다.

```mermaid
graph TD
    Client["Blazor WebAssembly (.NET 10)<br/>MudBlazor v8/v9 UI<br/>(상단 풀다운 메뉴 레이아웃)"]
    API["ASP.NET Core 10 Web API<br/>RESTful Controller / Service<br/>ProblemDetails 예외처리"]
    EF["EF Core 10 (KmsDbContext)<br/>Fluent API 대문자 매핑"]
    DB[("Oracle Database 21c XE<br/>Service: XEPDB1<br/>Schema: USER22 (AL32UTF8)")]

    Client -->|HTTPS / JSON REST API| API
    API -->|Data Access Layer| EF
    EF -->|ODP.NET / SQL| DB
```

| 구분 | 사양 및 기술 스택 | 세부 사항 |
| :--- | :--- | :--- |
| **프론트엔드** | Blazor WebAssembly (.NET 10) | InteractiveWebAssembly, MudBlazor 최신, 상단 풀다운 메뉴 |
| **백엔드 API** | ASP.NET Core 10 Web API | Controller 기반 RESTful API, DTO 분리, Serilog |
| **ORM / Data** | Entity Framework Core 10 (`net10.0`) | `KmsDbContext`, Fluent API 명시적 대문자 매핑 |
| **데이터베이스** | Oracle Database 21c XE | Service: `XEPDB1`, User: `USER22`, Port: `1521` |
| **문자 인코딩** | UTF-8 (`AL32UTF8` / `VARCHAR2(n CHAR)`) | 한글 완성형/조합형 완벽 지원 |

---

## 2. Oracle 21c XE 접속 정보

- **호스트 IP**: `192.168.45.2`
- **리스너 포트**: `1521`
- **PDB 서비스명**: `XEPDB1` *(주의: SID 방식 `:XE`가 아닌 멀티테넌트 플러그어블 DB 서비스명 `/XEPDB1` 필수)*
- **사용자 스키마**: `USER22`
- **비밀번호**: `******`
- **데이터베이스 캐릭터셋**: `AL32UTF8` (NCHAR: `AL16UTF16`)

### 연결 문자열 (Connection String)
```text
User Id=USER22;Password=******;Data Source=192.168.45.2:1521/XEPDB1;
```

---

## 3. 데이터베이스 테이블 구조 및 네이밍 규칙

모든 테이블은 요구사항에 따라 **`TB_`** 접두사를 포함하며, 공통코드 관련 테이블은 **`TB_COMM_`** 접두사를 포함합니다.

### 3.1 테이블 요약 목록 (총 16개 테이블 구축 완료)

| 번호 | 테이블명 | 접두사 구분 | 테이블 한글명 | 생성 행수 |
| :---: | :--- | :---: | :--- | :---: |
| 1 | `TB_COMM_GRP` | `TB_COMM_` | 공통 코드 그룹 마스터 | 6 |
| 2 | `TB_COMM_CD` | `TB_COMM_` | 공통 상세 코드 마스터 | 22 |
| 3 | `TB_DEPT` | `TB_` | 부서 및 조직 정보 | 8 |
| 4 | `TB_USER` | `TB_` | 사용자 및 사원 계정 | 6 |
| 5 | `TB_KMS_CATEGORY` | `TB_` | 지식 분류 계층 카테고리 | 9 |
| 6 | `TB_KMS_DOC` | `TB_` | 지식 문서 마스터 | 5 |
| 7 | `TB_KMS_DOC_HIST` | `TB_` | 지식 문서 버전 및 변경 이력 | 2 |
| 8 | `TB_KMS_TAG` | `TB_` | 태그/키워드 마스터 | 10 |
| 9 | `TB_KMS_DOC_TAG` | `TB_` | 문서 - 태그 N:M 매핑 | 17 |
| 10 | `TB_KMS_ATTACH_FILE` | `TB_` | 첨부파일 메타데이터 | 2 |
| 11 | `TB_KMS_COMMENT` | `TB_` | 문서 피드백 및 댓글 (대댓글 지원) | 3 |
| 12 | `TB_KMS_LIKE` | `TB_` | 문서 추천 / 좋아요 | 7 |
| 13 | `TB_KMS_BOOKMARK` | `TB_` | 사용자별 북마크 / 보관함 | 3 |
| 14 | `TB_KMS_QA` | `TB_` | 지식 문답 (Q&A) 질문 | 2 |
| 15 | `TB_KMS_QA_ANS` | `TB_` | 지식 문답 (Q&A) 답변 | 1 |
| 16 | `TB_KMS_VIEW_LOG` | `TB_` | 문서 열람 감사 로그 및 통계 | 5 |

---

## 4. 테이블 상세 명세서 (Data Dictionary)

### 4.1 `TB_COMM_GRP` (공통 코드 그룹)
| 컬럼명 | 데이터 타입 | Null | 기본값 | PK/FK | 설명 |
| :--- | :--- | :---: | :---: | :---: | :--- |
| `GRP_CD` | `VARCHAR2(50 CHAR)` | N | - | **PK** | 코드 그룹 ID |
| `GRP_NM` | `VARCHAR2(100 CHAR)` | N | - | - | 그룹명 |
| `GRP_DESC` | `VARCHAR2(500 CHAR)` | Y | - | - | 그룹 설명 |
| `DISP_ORD` | `NUMBER(5)` | N | `0` | - | 화면 표시 정렬 순서 |
| `USE_YN` | `VARCHAR2(1 CHAR)` | N | `'Y'` | - | 사용 여부 (Y/N) |
| `REG_ID` | `VARCHAR2(50 CHAR)` | N | `'SYSTEM'` | - | 최초 등록자 ID |
| `REG_DT` | `DATE` | N | `SYSDATE` | - | 최초 등록 일시 |
| `MOD_ID` | `VARCHAR2(50 CHAR)` | Y | - | - | 최종 수정자 ID |
| `MOD_DT` | `DATE` | Y | - | - | 최종 수정 일시 |

### 4.2 `TB_COMM_CD` (공통 상세 코드)
| 컬럼명 | 데이터 타입 | Null | 기본값 | PK/FK | 설명 |
| :--- | :--- | :---: | :---: | :---: | :--- |
| `GRP_CD` | `VARCHAR2(50 CHAR)` | N | - | **PK, FK** | 상위 코드 그룹 ID (`TB_COMM_GRP`) |
| `CD_ID` | `VARCHAR2(50 CHAR)` | N | - | **PK** | 상세 코드 ID |
| `CD_NM` | `VARCHAR2(100 CHAR)` | N | - | - | 코드명 (한글) |
| `CD_ENG_NM` | `VARCHAR2(100 CHAR)` | Y | - | - | 코드 영문명 |
| `CD_DESC` | `VARCHAR2(500 CHAR)` | Y | - | - | 코드 설명 |
| `ATTR1` | `VARCHAR2(100 CHAR)` | Y | - | - | 추가 속성 1 (MudBlazor 아이콘, Hex 색상 등) |
| `ATTR2` | `VARCHAR2(100 CHAR)` | Y | - | - | 추가 속성 2 |
| `ATTR3` | `VARCHAR2(100 CHAR)` | Y | - | - | 추가 속성 3 |
| `DISP_ORD` | `NUMBER(5)` | N | `0` | - | 표시 순서 |
| `USE_YN` | `VARCHAR2(1 CHAR)` | N | `'Y'` | - | 사용 여부 (Y/N) |
| `REG_ID` | `VARCHAR2(50 CHAR)` | N | `'SYSTEM'` | - | 등록자 ID |
| `REG_DT` | `DATE` | N | `SYSDATE` | - | 등록 일시 |
| `MOD_ID` | `VARCHAR2(50 CHAR)` | Y | - | - | 수정자 ID |
| `MOD_DT` | `DATE` | Y | - | - | 수정 일시 |

### 4.3 `TB_DEPT` (부서 정보)
| 컬럼명 | 데이터 타입 | Null | 기본값 | PK/FK | 설명 |
| :--- | :--- | :---: | :---: | :---: | :--- |
| `DEPT_ID` | `VARCHAR2(50 CHAR)` | N | - | **PK** | 부서 코드 ID |
| `DEPT_NM` | `VARCHAR2(100 CHAR)` | N | - | - | 부서명 |
| `UPPER_DEPT_ID` | `VARCHAR2(50 CHAR)` | Y | - | **FK** | 상위 부서 ID (`TB_DEPT`) |
| `DEPT_LVL` | `NUMBER(3)` | N | `1` | - | 조직 계층 레벨 (1: 본사, 2: 본부, 3: 팀) |
| `DISP_ORD` | `NUMBER(5)` | N | `0` | - | 정렬 순서 |
| `USE_YN` | `VARCHAR2(1 CHAR)` | N | `'Y'` | - | 사용 여부 |

### 4.4 `TB_USER` (사용자 계정)
| 컬럼명 | 데이터 타입 | Null | 기본값 | PK/FK | 설명 |
| :--- | :--- | :---: | :---: | :---: | :--- |
| `USER_ID` | `VARCHAR2(50 CHAR)` | N | - | **PK** | 사용자 계정 ID / 사번 |
| `USER_NM` | `VARCHAR2(100 CHAR)` | N | - | - | 사용자 성명 |
| `USER_PWD` | `VARCHAR2(256 CHAR)` | N | - | - | 비밀번호 해시 |
| `EMAIL` | `VARCHAR2(150 CHAR)` | N | - | - | 이메일 주소 |
| `PHONE` | `VARCHAR2(50 CHAR)` | Y | - | - | 연락처 |
| `DEPT_ID` | `VARCHAR2(50 CHAR)` | N | - | **FK** | 소속 부서 ID (`TB_DEPT`) |
| `POSITION` | `VARCHAR2(50 CHAR)` | Y | - | - | 직급 / 직책 |
| `ROLE_CD` | `VARCHAR2(50 CHAR)` | N | `'ROLE_USER'`| - | 권한 (`ROLE_ADMIN`, `ROLE_MANAGER`, `ROLE_USER`) |
| `STATUS_CD` | `VARCHAR2(20 CHAR)` | N | `'ACTIVE'` | - | 상태 (`ACTIVE`, `INACTIVE`, `LOCKED`) |
| `PROFILE_IMG_URL`| `VARCHAR2(500 CHAR)` | Y | - | - | 프로필 아바타 이미지 URL |
| `LAST_LOGIN_DT` | `DATE` | Y | - | - | 최근 로그인 일시 |

### 4.5 `TB_KMS_CATEGORY` (지식 카테고리)
| 컬럼명 | 데이터 타입 | Null | 기본값 | PK/FK | 설명 |
| :--- | :--- | :---: | :---: | :---: | :--- |
| `CAT_ID` | `NUMBER(10)` | N | `IDENTITY` | **PK** | 카테고리 고유 ID (자동증가) |
| `UPPER_CAT_ID` | `NUMBER(10)` | Y | - | **FK** | 상위 카테고리 ID (`TB_KMS_CATEGORY`) |
| `CAT_NM` | `VARCHAR2(100 CHAR)` | N | - | - | 카테고리명 |
| `CAT_DESC` | `VARCHAR2(500 CHAR)` | Y | - | - | 카테고리 설명 |
| `CAT_LVL` | `NUMBER(3)` | N | `1` | - | 계층 레벨 (1: 대분류, 2: 중분류) |
| `ICON_NM` | `VARCHAR2(50 CHAR)` | Y | - | - | MudBlazor 아이콘명 |
| `COLOR_HEX` | `VARCHAR2(20 CHAR)` | Y | - | - | 배지 색상 Hex |
| `DISP_ORD` | `NUMBER(5)` | N | `0` | - | 정렬 순서 |

### 4.6 `TB_KMS_DOC` (지식 문서 마스터)
| 컬럼명 | 데이터 타입 | Null | 기본값 | PK/FK | 설명 |
| :--- | :--- | :---: | :---: | :---: | :--- |
| `DOC_ID` | `NUMBER(12)` | N | `IDENTITY` | **PK** | 문서 식별자 (자동증가) |
| `DOC_NO` | `VARCHAR2(50 CHAR)` | N | - | **UQ** | 문서 관리번호 (예: KMS-2026-0001) |
| `CAT_ID` | `NUMBER(10)` | N | - | **FK** | 소속 카테고리 ID (`TB_KMS_CATEGORY`) |
| `DOC_TYPE_CD` | `VARCHAR2(50 CHAR)` | N | - | - | 문서 유형 (`DOC_TECH`, `DOC_MANUAL` 등) |
| `TITLE` | `VARCHAR2(300 CHAR)` | N | - | - | 지식 문서 제목 |
| `SUMMARY` | `VARCHAR2(1000 CHAR)`| Y | - | - | 문서 핵심 요약 |
| `CONTENT` | `CLOB` | N | - | - | 본문 전체 내용 (Markdown / HTML) |
| `CONTENT_TEXT`| `CLOB` | Y | - | - | 검색용 순수 텍스트 |
| `SEC_GRADE_CD` | `VARCHAR2(20 CHAR)` | N | `'SEC_NORMAL'`| - | 보안 등급 (`SEC_NORMAL`, `SEC_INTERNAL` 등) |
| `STATUS_CD` | `VARCHAR2(20 CHAR)` | N | `'ST_PUBLISHED'`| - | 문서 상태 (`ST_DRAFT`, `ST_PUBLISHED` 등) |
| `VERSION_NO` | `VARCHAR2(20 CHAR)` | N | `'1.0'` | - | 버전 번호 |
| `VIEW_CNT` | `NUMBER(10)` | N | `0` | - | 조회수 |
| `LIKE_CNT` | `NUMBER(10)` | N | `0` | - | 추천수 |
| `BOOKMARK_CNT` | `NUMBER(10)` | N | `0` | - | 북마크수 |
| `COMMENT_CNT` | `NUMBER(10)` | N | `0` | - | 댓글수 |
| `WRITER_ID` | `VARCHAR2(50 CHAR)` | N | - | **FK** | 작성자 ID (`TB_USER`) |
| `WRITER_DEPT_ID`| `VARCHAR2(50 CHAR)`| N | - | **FK** | 작성자 부서 ID (`TB_DEPT`) |
| `APPROVER_ID` | `VARCHAR2(50 CHAR)` | Y | - | **FK** | 승인자 ID (`TB_USER`) |
| `APPROVE_DT` | `DATE` | Y | - | - | 승인 일시 |
| `APPROVE_COMMENT`| `VARCHAR2(1000 CHAR)`| Y | - | - | 승인/반려 사유 |
| `DEL_YN` | `VARCHAR2(1 CHAR)` | N | `'N'` | - | 삭제 여부 (Y/N) |

---

## 5. C# EF Core 10 엔티티 및 DbContext 매핑 (`rules.md` 준수)

Oracle Database는 기본적으로 따옴표가 없는 모든 테이블명/컬럼명을 **대문자(UPPERCASE)**로 인식합니다.
C# PascalCase 모델과 Oracle 테이블 간의 불일치로 인한 `ORA-00942 (테이블 또는 뷰가 존재하지 않습니다)` 오류를 원천 차단하기 위해, `KmsDbContext.cs`에서 Fluent API를 통해 명시적 대문자 매핑을 완료했습니다.

### 프로젝트 위치: `src/Kms.Entities/`
- `Kms.Entities.csproj` (.NET 10 LTS `net10.0`, EF Core 10.0)
- `Common/AuditEntity.cs`: 등록자(`RegId`), 등록일시(`RegDt`), 수정자(`ModId`), 수정일시(`ModDt`) 추적 베이스 클래스
- `Models/`: 16개 전체 테이블 대응 엔티티 클래스
- `Context/KmsDbContext.cs`: Fluent API 대문자 매핑 및 외래키/인덱스 설정

```csharp
// KmsDbContext OnModelCreating 매핑 예시
modelBuilder.Entity<TbCommCd>(entity =>
{
    entity.ToTable("TB_COMM_CD");
    entity.HasKey(e => new { e.GrpCd, e.CdId }).HasName("PK_TB_COMM_CD");

    entity.Property(e => e.GrpCd).HasColumnName("GRP_CD").HasMaxLength(50).IsUnicode(true);
    entity.Property(e => e.CdId).HasColumnName("CD_ID").HasMaxLength(50).IsUnicode(true);
    entity.Property(e => e.CdNm).HasColumnName("CD_NM").HasMaxLength(100).IsUnicode(true);
    entity.Property(e => e.DispOrd).HasColumnName("DISP_ORD").HasDefaultValue(0);
    entity.Property(e => e.UseYn).HasColumnName("USE_YN").HasMaxLength(1).HasDefaultValue("Y").IsUnicode(true);
});
```

---

## 6. 주입된 샘플 데이터 내역

### 6.1 공통 코드 그룹 (`TB_COMM_GRP`) 및 코드 (`TB_COMM_CD`)
1. **`KMS_DOC_TYPE` (지식 문서 유형)**:
   - `DOC_TECH` (기술 문서 - MudBlazor Code 아이콘)
   - `DOC_MANUAL` (업무 매뉴얼 - MenuBook 아이콘)
   - `DOC_TROUBLE` (트러블슈팅 - BuildCircle 아이콘)
   - `DOC_POLICY` (사내 규정 - Policy 아이콘)
   - `DOC_SEMINAR` (세미나/교육 - School 아이콘)
   - `DOC_TEMPLATE` (표준 템플릿 - Article 아이콘)
2. **`KMS_DOC_STATUS` (문서 상태)**:
   - `ST_DRAFT` (임시저장), `ST_REQUEST` (승인요청), `ST_PUBLISHED` (게시완료), `ST_REJECTED` (반려), `ST_DEPRECATED` (폐기)
3. **`KMS_SEC_GRADE` (보안 등급)**:
   - `SEC_NORMAL` (일반공개), `SEC_INTERNAL` (사내한), `SEC_CONFIDENTIAL` (대외비)
4. **`USER_ROLE` (사용자 권한)**:
   - `ROLE_ADMIN` (시스템 관리자), `ROLE_MANAGER` (지식 관리자), `ROLE_USER` (일반 사원)
5. **`USER_STATUS` (계정 상태)**:
   - `ACTIVE` (정상), `INACTIVE` (휴직/중지), `LOCKED` (잠김)
6. **`QA_STATUS` (Q&A 상태)**:
   - `QA_OPEN` (답변대기), `QA_SOLVED` (해결완료)

### 6.2 조직 및 사용자
- **조직 (`TB_DEPT`)**:
  - `(주)엔터프라이즈 테크놀로지` (본사) -> `디지털플랫폼본부`, `사업기획본부`, `경영지원본부` -> `클라우드개발팀`, `플랫폼솔루션팀`, `인프라/DB운영팀`, `품질혁신팀(QA)`
- **사용자 (`TB_USER`)**:
  - `admin` (시스템 관리자 / 총괄이사)
  - `user22` (지식 운영자 / 수석연구원)
  - `dev_kim` (김철수 / 책임연구원)
  - `dev_lee` (이영희 / 선임연구원)
  - `dba_park` (박서준 / 수석 DBA)
  - `plan_choi` (최유진 / 사업기획 팀장)

### 6.3 지식 문서 5선 (`TB_KMS_DOC`)
1. `KMS-2026-0001`: `[개발표준] .NET 10 Blazor WebAssembly + MudBlazor 연동 표준 아키텍처`
2. `KMS-2026-0002`: `[DB가이드] Oracle 21c XE & EF Core 10 Fluent API 대소문자 매핑 및 ORA-00942 방지 방안`
3. `KMS-2026-0003`: `[트러블슈팅] Blazor WebAssembly CORS 차단 원인 분석 및 Web API 해결 정책`
4. `KMS-2026-0004`: `[운영매뉴얼] KMS 지식관리 공통코드 거버넌스 및 rules.md 코딩 룰셋 준수 지침`
5. `KMS-2026-0005`: `[인프라가이드] Oracle 21c XE PDB 리스너 상태 점검 및 네트워크 연결 확인`

---

## 7. 스크립트 실행 및 유지보수 가이드

### 7.1 파일 구조
```text
antigravity/
├── sql/
│   ├── 00_DROP_TABLES_KMS.sql        # 외래키 역순 안전 삭제 스크립트
│   ├── 01_CREATE_TABLES_KMS.sql      # 16개 테이블 DDL, 인덱스, 코멘트
│   └── 02_INSERT_SAMPLE_DATA_KMS.sql # 실무형 한국어 샘플 데이터
├── src/
│   └── Kms.Entities/                 # EF Core 10 엔티티 라이브러리 (net10.0)
│       ├── Common/AuditEntity.cs
│       ├── Context/KmsDbContext.cs
│       ├── Models/*.cs
│       └── Kms.Entities.csproj
├── scripts/
│   ├── deploy_kms_db.py              # Oracle 21c 자동 배포 및 적재 스크립트
│   └── verify_kms_db.py              # 데이터 및 UTF-8 검증 스크립트
├── rules.md                          # KMS 바이브 코딩 표준 규칙
├── prompt.md                         # 사용자 요구사항 원본
└── README.md                         # 개발자 가이드 (본 문서)
```

### 7.2 DB 재배포 및 데이터 검증 실행 명령어

#### 1) DDL 및 샘플 데이터 전체 자동 배포
```powershell
python scripts\deploy_kms_db.py
```
*실행 시 기존 16개 테이블을 안전하게 제거 후, DDL 재생성 및 샘플 데이터를 일괄 주입하고 COMMIT을 수행합니다.*

#### 2) 주입 데이터 및 UTF-8 한글 정합성 검증
```powershell
python scripts\verify_kms_db.py
```

#### 3) C# Entity 라이브러리 빌드 검증
```powershell
dotnet build src\Kms.Entities\Kms.Entities.csproj
```

---

## 8. Web API 및 Blazor WebAssembly 개발 시 주의사항

1. **DB 직접 접근 금지**: Blazor Client에서 Oracle DB 드라이버를 직접 참조하지 마십시오. 반드시 ASP.NET Core Web API를 경유합니다.
2. **CORS 정책 등록**: `Program.cs`에서 Blazor WebAssembly의 호스트 주소(Origin)를 허용해야 합니다:
   ```csharp
   app.UseCors(policy => policy.WithOrigins("https://localhost:7123").AllowAnyHeader().AllowAnyMethod());
   ```
3. **MudBlazor 레이아웃**: `App.razor`에 4대 Provider (`MudThemeProvider`, `MudPopoverProvider`, `MudDialogProvider`, `MudSnackbarProvider`)를 필수로 선언하고, 상단 풀다운 메뉴(`MudAppBar` + `MudMenu`)를 적용하십시오.
4. **Service Name 방식 접속**: 연결 문자열에 `:XE`가 아닌 `/XEPDB1`을 지정하십시오.
