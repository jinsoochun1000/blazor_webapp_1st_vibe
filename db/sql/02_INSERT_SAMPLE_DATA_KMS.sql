-- ============================================================================
-- Script Name: 02_INSERT_SAMPLE_DATA_KMS.sql
-- Description: KMS 지식관리 시스템 샘플 데이터 등록 스크립트
-- Target DBMS: Oracle Database 21c XE (XEPDB1 / USER22)
-- Encoding   : UTF-8
-- ============================================================================

-- ----------------------------------------------------------------------------
-- 1. 공통 코드 그룹 (TB_COMM_GRP)
-- ----------------------------------------------------------------------------
INSERT INTO TB_COMM_GRP (GRP_CD, GRP_NM, GRP_DESC, DISP_ORD, USE_YN, REG_ID, REG_DT)
VALUES ('KMS_DOC_TYPE', '지식 문서 유형', 'KMS 문서의 분류 유형 (기술, 매뉴얼, 트러블슈팅 등)', 1, 'Y', 'SYSTEM', SYSDATE);

INSERT INTO TB_COMM_GRP (GRP_CD, GRP_NM, GRP_DESC, DISP_ORD, USE_YN, REG_ID, REG_DT)
VALUES ('KMS_DOC_STATUS', '지식 문서 상태', '지식 문서 생명주기 상태 (임시, 승인요청, 게시 등)', 2, 'Y', 'SYSTEM', SYSDATE);

INSERT INTO TB_COMM_GRP (GRP_CD, GRP_NM, GRP_DESC, DISP_ORD, USE_YN, REG_ID, REG_DT)
VALUES ('KMS_SEC_GRADE', '보안 등급', '지식 문서 열람 보안 등급 (일반, 사내한, 대외비)', 3, 'Y', 'SYSTEM', SYSDATE);

INSERT INTO TB_COMM_GRP (GRP_CD, GRP_NM, GRP_DESC, DISP_ORD, USE_YN, REG_ID, REG_DT)
VALUES ('USER_ROLE', '사용자 권한', '시스템 및 지식관리 권한 역할', 4, 'Y', 'SYSTEM', SYSDATE);

INSERT INTO TB_COMM_GRP (GRP_CD, GRP_NM, GRP_DESC, DISP_ORD, USE_YN, REG_ID, REG_DT)
VALUES ('USER_STATUS', '사용자 계정 상태', '임직원 계정 활성 및 잠금 상태', 5, 'Y', 'SYSTEM', SYSDATE);

INSERT INTO TB_COMM_GRP (GRP_CD, GRP_NM, GRP_DESC, DISP_ORD, USE_YN, REG_ID, REG_DT)
VALUES ('QA_STATUS', 'Q&A 질문 상태', '지식 문답 질문 해결 상태', 6, 'Y', 'SYSTEM', SYSDATE);

-- ----------------------------------------------------------------------------
-- 2. 공통 상세 코드 (TB_COMM_CD)
-- ----------------------------------------------------------------------------
-- 문서 유형
INSERT INTO TB_COMM_CD (GRP_CD, CD_ID, CD_NM, CD_ENG_NM, CD_DESC, ATTR1, DISP_ORD, USE_YN, REG_ID)
VALUES ('KMS_DOC_TYPE', 'DOC_TECH', '기술 문서', 'Technical Document', '개발 아키텍처, 프레임워크 가이드', 'MudBlazor.Icons.Material.Filled.Code', 1, 'Y', 'SYSTEM');

INSERT INTO TB_COMM_CD (GRP_CD, CD_ID, CD_NM, CD_ENG_NM, CD_DESC, ATTR1, DISP_ORD, USE_YN, REG_ID)
VALUES ('KMS_DOC_TYPE', 'DOC_MANUAL', '업무 매뉴얼', 'Operation Manual', '업무 절차 및 시스템 운영 매뉴얼', 'MudBlazor.Icons.Material.Filled.MenuBook', 2, 'Y', 'SYSTEM');

INSERT INTO TB_COMM_CD (GRP_CD, CD_ID, CD_NM, CD_ENG_NM, CD_DESC, ATTR1, DISP_ORD, USE_YN, REG_ID)
VALUES ('KMS_DOC_TYPE', 'DOC_TROUBLE', '트러블슈팅', 'Troubleshooting', '장애 원인 분석 및 해결 방안 리포트', 'MudBlazor.Icons.Material.Filled.BuildCircle', 3, 'Y', 'SYSTEM');

INSERT INTO TB_COMM_CD (GRP_CD, CD_ID, CD_NM, CD_ENG_NM, CD_DESC, ATTR1, DISP_ORD, USE_YN, REG_ID)
VALUES ('KMS_DOC_TYPE', 'DOC_POLICY', '사내 규정', 'Corporate Policy', 'IT 표준 정책 및 보안 준수 가이드라인', 'MudBlazor.Icons.Material.Filled.Policy', 4, 'Y', 'SYSTEM');

INSERT INTO TB_COMM_CD (GRP_CD, CD_ID, CD_NM, CD_ENG_NM, CD_DESC, ATTR1, DISP_ORD, USE_YN, REG_ID)
VALUES ('KMS_DOC_TYPE', 'DOC_SEMINAR', '세미나/교육', 'Seminar & Training', '기술 세미나 및 사내 직무 교육 교안', 'MudBlazor.Icons.Material.Filled.School', 5, 'Y', 'SYSTEM');

INSERT INTO TB_COMM_CD (GRP_CD, CD_ID, CD_NM, CD_ENG_NM, CD_DESC, ATTR1, DISP_ORD, USE_YN, REG_ID)
VALUES ('KMS_DOC_TYPE', 'DOC_TEMPLATE', '표준 템플릿', 'Standard Template', '프로젝트 산출물 표준 서식', 'MudBlazor.Icons.Material.Filled.Article', 6, 'Y', 'SYSTEM');

-- 문서 상태
INSERT INTO TB_COMM_CD (GRP_CD, CD_ID, CD_NM, CD_ENG_NM, CD_DESC, ATTR1, DISP_ORD, USE_YN, REG_ID)
VALUES ('KMS_DOC_STATUS', 'ST_DRAFT', '임시저장', 'Draft', '작성 중인 상태로 작성자만 조회 가능', '#9E9E9E', 1, 'Y', 'SYSTEM');

INSERT INTO TB_COMM_CD (GRP_CD, CD_ID, CD_NM, CD_ENG_NM, CD_DESC, ATTR1, DISP_ORD, USE_YN, REG_ID)
VALUES ('KMS_DOC_STATUS', 'ST_REQUEST', '승인요청', 'Requested', '지식 관리자에게 검토 및 승인 요청 상태', '#FF9800', 2, 'Y', 'SYSTEM');

INSERT INTO TB_COMM_CD (GRP_CD, CD_ID, CD_NM, CD_ENG_NM, CD_DESC, ATTR1, DISP_ORD, USE_YN, REG_ID)
VALUES ('KMS_DOC_STATUS', 'ST_PUBLISHED', '게시완료', 'Published', '승인 완료되어 사내 임직원 열람 가능', '#4CAF50', 3, 'Y', 'SYSTEM');

INSERT INTO TB_COMM_CD (GRP_CD, CD_ID, CD_NM, CD_ENG_NM, CD_DESC, ATTR1, DISP_ORD, USE_YN, REG_ID)
VALUES ('KMS_DOC_STATUS', 'ST_REJECTED', '반려', 'Rejected', '보완 사유로 인해 반려된 상태', '#F44336', 4, 'Y', 'SYSTEM');

INSERT INTO TB_COMM_CD (GRP_CD, CD_ID, CD_NM, CD_ENG_NM, CD_DESC, ATTR1, DISP_ORD, USE_YN, REG_ID)
VALUES ('KMS_DOC_STATUS', 'ST_DEPRECATED', '폐기/만료', 'Deprecated', '유효기간 만료 또는 사용 중단된 지식', '#607D8B', 5, 'Y', 'SYSTEM');

-- 보안 등급
INSERT INTO TB_COMM_CD (GRP_CD, CD_ID, CD_NM, CD_ENG_NM, CD_DESC, ATTR1, DISP_ORD, USE_YN, REG_ID)
VALUES ('KMS_SEC_GRADE', 'SEC_NORMAL', '일반공개', 'Normal', '전 임직원 열람 가능', 'info', 1, 'Y', 'SYSTEM');

INSERT INTO TB_COMM_CD (GRP_CD, CD_ID, CD_NM, CD_ENG_NM, CD_DESC, ATTR1, DISP_ORD, USE_YN, REG_ID)
VALUES ('KMS_SEC_GRADE', 'SEC_INTERNAL', '사내한', 'Internal Only', '사내 네트워크 및 인증 임직원 열람', 'warning', 2, 'Y', 'SYSTEM');

INSERT INTO TB_COMM_CD (GRP_CD, CD_ID, CD_NM, CD_ENG_NM, CD_DESC, ATTR1, DISP_ORD, USE_YN, REG_ID)
VALUES ('KMS_SEC_GRADE', 'SEC_CONFIDENTIAL', '대외비', 'Confidential', '지정된 부서 또는 관리자만 열람 허용', 'error', 3, 'Y', 'SYSTEM');

-- 사용자 권한
INSERT INTO TB_COMM_CD (GRP_CD, CD_ID, CD_NM, CD_ENG_NM, CD_DESC, ATTR1, DISP_ORD, USE_YN, REG_ID)
VALUES ('USER_ROLE', 'ROLE_ADMIN', '시스템 관리자', 'System Admin', '시스템 전반 환경 설정 및 전권', '#E91E63', 1, 'Y', 'SYSTEM');

INSERT INTO TB_COMM_CD (GRP_CD, CD_ID, CD_NM, CD_ENG_NM, CD_DESC, ATTR1, DISP_ORD, USE_YN, REG_ID)
VALUES ('USER_ROLE', 'ROLE_MANAGER', '지식 관리자', 'Knowledge Manager', '지식 승인, 카테고리 및 코드 관리', '#9C27B0', 2, 'Y', 'SYSTEM');

INSERT INTO TB_COMM_CD (GRP_CD, CD_ID, CD_NM, CD_ENG_NM, CD_DESC, ATTR1, DISP_ORD, USE_YN, REG_ID)
VALUES ('USER_ROLE', 'ROLE_USER', '일반 사원', 'Regular User', '지식 조회, 등록, 댓글, Q&A 활동', '#2196F3', 3, 'Y', 'SYSTEM');

-- 사용자 상태
INSERT INTO TB_COMM_CD (GRP_CD, CD_ID, CD_NM, CD_ENG_NM, CD_DESC, ATTR1, DISP_ORD, USE_YN, REG_ID)
VALUES ('USER_STATUS', 'ACTIVE', '정상', 'Active', '정상 로그인 및 서비스 이용 가능', '#4CAF50', 1, 'Y', 'SYSTEM');

INSERT INTO TB_COMM_CD (GRP_CD, CD_ID, CD_NM, CD_ENG_NM, CD_DESC, ATTR1, DISP_ORD, USE_YN, REG_ID)
VALUES ('USER_STATUS', 'INACTIVE', '휴직/중지', 'Inactive', '로그인 일시 제한', '#9E9E9E', 2, 'Y', 'SYSTEM');

INSERT INTO TB_COMM_CD (GRP_CD, CD_ID, CD_NM, CD_ENG_NM, CD_DESC, ATTR1, DISP_ORD, USE_YN, REG_ID)
VALUES ('USER_STATUS', 'LOCKED', '잠김', 'Locked', '비밀번호 5회 오류 등으로 인한 계정 잠금', '#F44336', 3, 'Y', 'SYSTEM');

-- Q&A 상태
INSERT INTO TB_COMM_CD (GRP_CD, CD_ID, CD_NM, CD_ENG_NM, CD_DESC, ATTR1, DISP_ORD, USE_YN, REG_ID)
VALUES ('QA_STATUS', 'QA_OPEN', '답변대기', 'Open', '질문 등록 후 최적 답변 채택 대기 상태', '#FF9800', 1, 'Y', 'SYSTEM');

INSERT INTO TB_COMM_CD (GRP_CD, CD_ID, CD_NM, CD_ENG_NM, CD_DESC, ATTR1, DISP_ORD, USE_YN, REG_ID)
VALUES ('QA_STATUS', 'QA_SOLVED', '해결완료', 'Solved', '답변이 채택되어 지식으로 축적된 상태', '#4CAF50', 2, 'Y', 'SYSTEM');

-- ----------------------------------------------------------------------------
-- 3. 부서 / 조직 (TB_DEPT)
-- ----------------------------------------------------------------------------
INSERT INTO TB_DEPT (DEPT_ID, DEPT_NM, UPPER_DEPT_ID, DEPT_LVL, DISP_ORD, USE_YN, REG_ID)
VALUES ('DEPT_HQ', '(주)엔터프라이즈 테크놀로지', NULL, 1, 1, 'Y', 'SYSTEM');

INSERT INTO TB_DEPT (DEPT_ID, DEPT_NM, UPPER_DEPT_ID, DEPT_LVL, DISP_ORD, USE_YN, REG_ID)
VALUES ('DEPT_DIGITAL', '디지털플랫폼본부', 'DEPT_HQ', 2, 1, 'Y', 'SYSTEM');

INSERT INTO TB_DEPT (DEPT_ID, DEPT_NM, UPPER_DEPT_ID, DEPT_LVL, DISP_ORD, USE_YN, REG_ID)
VALUES ('DEPT_DEV1', '클라우드개발팀', 'DEPT_DIGITAL', 3, 1, 'Y', 'SYSTEM');

INSERT INTO TB_DEPT (DEPT_ID, DEPT_NM, UPPER_DEPT_ID, DEPT_LVL, DISP_ORD, USE_YN, REG_ID)
VALUES ('DEPT_DEV2', '플랫폼솔루션팀', 'DEPT_DIGITAL', 3, 2, 'Y', 'SYSTEM');

INSERT INTO TB_DEPT (DEPT_ID, DEPT_NM, UPPER_DEPT_ID, DEPT_LVL, DISP_ORD, USE_YN, REG_ID)
VALUES ('DEPT_INFRA', '인프라/DB운영팀', 'DEPT_DIGITAL', 3, 3, 'Y', 'SYSTEM');

INSERT INTO TB_DEPT (DEPT_ID, DEPT_NM, UPPER_DEPT_ID, DEPT_LVL, DISP_ORD, USE_YN, REG_ID)
VALUES ('DEPT_QA', '품질혁신팀 (QA)', 'DEPT_DIGITAL', 3, 4, 'Y', 'SYSTEM');

INSERT INTO TB_DEPT (DEPT_ID, DEPT_NM, UPPER_DEPT_ID, DEPT_LVL, DISP_ORD, USE_YN, REG_ID)
VALUES ('DEPT_BIZ', '사업기획본부', 'DEPT_HQ', 2, 2, 'Y', 'SYSTEM');

INSERT INTO TB_DEPT (DEPT_ID, DEPT_NM, UPPER_DEPT_ID, DEPT_LVL, DISP_ORD, USE_YN, REG_ID)
VALUES ('DEPT_MGNT', '경영지원본부', 'DEPT_HQ', 2, 3, 'Y', 'SYSTEM');

-- ----------------------------------------------------------------------------
-- 4. 사용자 계정 (TB_USER)
-- ----------------------------------------------------------------------------
-- 비밀번호: 초기 해시값 (실환경에서는 BCrypt / Argon2 적용)
INSERT INTO TB_USER (USER_ID, USER_NM, USER_PWD, EMAIL, PHONE, DEPT_ID, POSITION, ROLE_CD, STATUS_CD, PROFILE_IMG_URL, LAST_LOGIN_DT, USE_YN, REG_ID)
VALUES ('admin', '시스템 관리자', 'e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855', 'admin@kms.local', '010-1000-0001', 'DEPT_INFRA', '총괄이사', 'ROLE_ADMIN', 'ACTIVE', '/avatars/admin.png', SYSDATE, 'Y', 'SYSTEM');

INSERT INTO TB_USER (USER_ID, USER_NM, USER_PWD, EMAIL, PHONE, DEPT_ID, POSITION, ROLE_CD, STATUS_CD, PROFILE_IMG_URL, LAST_LOGIN_DT, USE_YN, REG_ID)
VALUES ('user22', '지식 운영자', 'e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855', 'user22@kms.local', '010-2222-2222', 'DEPT_DEV1', '수석연구원', 'ROLE_MANAGER', 'ACTIVE', '/avatars/user22.png', SYSDATE, 'Y', 'SYSTEM');

INSERT INTO TB_USER (USER_ID, USER_NM, USER_PWD, EMAIL, PHONE, DEPT_ID, POSITION, ROLE_CD, STATUS_CD, PROFILE_IMG_URL, LAST_LOGIN_DT, USE_YN, REG_ID)
VALUES ('dev_kim', '김철수', 'e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855', 'kim.cs@kms.local', '010-3333-1111', 'DEPT_DEV1', '책임연구원', 'ROLE_USER', 'ACTIVE', '/avatars/kim.png', SYSDATE - 1, 'Y', 'SYSTEM');

INSERT INTO TB_USER (USER_ID, USER_NM, USER_PWD, EMAIL, PHONE, DEPT_ID, POSITION, ROLE_CD, STATUS_CD, PROFILE_IMG_URL, LAST_LOGIN_DT, USE_YN, REG_ID)
VALUES ('dev_lee', '이영희', 'e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855', 'lee.yh@kms.local', '010-3333-2222', 'DEPT_DEV2', '선임연구원', 'ROLE_USER', 'ACTIVE', '/avatars/lee.png', SYSDATE - 2, 'Y', 'SYSTEM');

INSERT INTO TB_USER (USER_ID, USER_NM, USER_PWD, EMAIL, PHONE, DEPT_ID, POSITION, ROLE_CD, STATUS_CD, PROFILE_IMG_URL, LAST_LOGIN_DT, USE_YN, REG_ID)
VALUES ('dba_park', '박서준', 'e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855', 'park.sj@kms.local', '010-4444-1111', 'DEPT_INFRA', '수석 DBA', 'ROLE_MANAGER', 'ACTIVE', '/avatars/park.png', SYSDATE, 'Y', 'SYSTEM');

INSERT INTO TB_USER (USER_ID, USER_NM, USER_PWD, EMAIL, PHONE, DEPT_ID, POSITION, ROLE_CD, STATUS_CD, PROFILE_IMG_URL, LAST_LOGIN_DT, USE_YN, REG_ID)
VALUES ('plan_choi', '최유진', 'e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855', 'choi.yj@kms.local', '010-5555-1111', 'DEPT_BIZ', '팀장', 'ROLE_USER', 'ACTIVE', '/avatars/choi.png', SYSDATE - 3, 'Y', 'SYSTEM');

-- ----------------------------------------------------------------------------
-- 5. 지식 카테고리 (TB_KMS_CATEGORY)
-- ----------------------------------------------------------------------------
-- 대분류 1: 소프트웨어 개발 및 아키텍처
INSERT INTO TB_KMS_CATEGORY (CAT_ID, UPPER_CAT_ID, CAT_NM, CAT_DESC, CAT_LVL, ICON_NM, COLOR_HEX, DISP_ORD, USE_YN, REG_ID)
VALUES (1, NULL, '개발 및 아키텍처', '웹/앱 프론트엔드, 백엔드 프레임워크 및 시스템 설계 표준', 1, 'Code', '#594AE2', 1, 'Y', 'SYSTEM');

-- 중분류 1-1, 1-2, 1-3
INSERT INTO TB_KMS_CATEGORY (CAT_ID, UPPER_CAT_ID, CAT_NM, CAT_DESC, CAT_LVL, ICON_NM, COLOR_HEX, DISP_ORD, USE_YN, REG_ID)
VALUES (2, 1, 'Blazor & MudBlazor', 'C# 기반 Blazor WebAssembly 컴포넌트 개발 및 MudBlazor UI 라이브러리 가이드', 2, 'Devices', '#7E6FFF', 1, 'Y', 'SYSTEM');

INSERT INTO TB_KMS_CATEGORY (CAT_ID, UPPER_CAT_ID, CAT_NM, CAT_DESC, CAT_LVL, ICON_NM, COLOR_HEX, DISP_ORD, USE_YN, REG_ID)
VALUES (3, 1, 'ASP.NET Core & Web API', '.NET 10 기반 RESTful Web API 구축, 미들웨어 및 비동기 처리', 2, 'Http', '#009688', 2, 'Y', 'SYSTEM');

INSERT INTO TB_KMS_CATEGORY (CAT_ID, UPPER_CAT_ID, CAT_NM, CAT_DESC, CAT_LVL, ICON_NM, COLOR_HEX, DISP_ORD, USE_YN, REG_ID)
VALUES (4, 1, 'Database & EF Core 10', 'Oracle 21c XE 연동, Entity Framework Core 10 매핑 및 쿼리 튜닝', 2, 'Storage', '#F4511E', 3, 'Y', 'SYSTEM');

-- 대분류 2: 인프라 및 클라우드 운영
INSERT INTO TB_KMS_CATEGORY (CAT_ID, UPPER_CAT_ID, CAT_NM, CAT_DESC, CAT_LVL, ICON_NM, COLOR_HEX, DISP_ORD, USE_YN, REG_ID)
VALUES (5, NULL, '인프라 및 서버 운영', '운영체제, 네트워크, 컨테이너 및 데이터베이스 인프라 구성 지식', 1, 'CloudDone', '#0288D1', 2, 'Y', 'SYSTEM');

INSERT INTO TB_KMS_CATEGORY (CAT_ID, UPPER_CAT_ID, CAT_NM, CAT_DESC, CAT_LVL, ICON_NM, COLOR_HEX, DISP_ORD, USE_YN, REG_ID)
VALUES (6, 5, 'Oracle Database 21c 인프라', 'Oracle XE 21c PDB 구성, 리스너 설정, tnsnames 및 백업 정책', 2, 'DeveloperBoard', '#E65100', 1, 'Y', 'SYSTEM');

INSERT INTO TB_KMS_CATEGORY (CAT_ID, UPPER_CAT_ID, CAT_NM, CAT_DESC, CAT_LVL, ICON_NM, COLOR_HEX, DISP_ORD, USE_YN, REG_ID)
VALUES (7, 5, '네트워크 및 보안 가이드', '사내 망분리, 방화벽 포트(1521 등), CORS 및 TLS 인증서 관리', 2, 'Security', '#388E3C', 2, 'Y', 'SYSTEM');

-- 대분류 3: 업무 표준 및 프로세스
INSERT INTO TB_KMS_CATEGORY (CAT_ID, UPPER_CAT_ID, CAT_NM, CAT_DESC, CAT_LVL, ICON_NM, COLOR_HEX, DISP_ORD, USE_YN, REG_ID)
VALUES (8, NULL, '업무 표준 및 매뉴얼', 'KMS 지식관리 시스템 운영 규칙, 공통코드 거버넌스 및 협업 표준', 1, 'Assignment', '#8E24AA', 3, 'Y', 'SYSTEM');

INSERT INTO TB_KMS_CATEGORY (CAT_ID, UPPER_CAT_ID, CAT_NM, CAT_DESC, CAT_LVL, ICON_NM, COLOR_HEX, DISP_ORD, USE_YN, REG_ID)
VALUES (9, 8, '공통코드 및 표준규칙', '시스템 공통코드 관리 정책 및 개발 규칙 (rules.md 준수 방안)', 2, 'Rule', '#AB47BC', 1, 'Y', 'SYSTEM');

-- ----------------------------------------------------------------------------
-- 6. 태그 마스터 (TB_KMS_TAG)
-- ----------------------------------------------------------------------------
INSERT INTO TB_KMS_TAG (TAG_ID, TAG_NM, TAG_COLOR, USAGE_CNT) VALUES (1, 'Blazor', '#594AE2', 4);
INSERT INTO TB_KMS_TAG (TAG_ID, TAG_NM, TAG_COLOR, USAGE_CNT) VALUES (2, 'MudBlazor', '#7E6FFF', 3);
INSERT INTO TB_KMS_TAG (TAG_ID, TAG_NM, TAG_COLOR, USAGE_CNT) VALUES (3, 'DotNet10', '#512BD4', 5);
INSERT INTO TB_KMS_TAG (TAG_ID, TAG_NM, TAG_COLOR, USAGE_CNT) VALUES (4, 'EFCore10', '#6C3483', 4);
INSERT INTO TB_KMS_TAG (TAG_ID, TAG_NM, TAG_COLOR, USAGE_CNT) VALUES (5, 'Oracle21c', '#F44336', 5);
INSERT INTO TB_KMS_TAG (TAG_ID, TAG_NM, TAG_COLOR, USAGE_CNT) VALUES (6, 'XEPDB1', '#E65100', 3);
INSERT INTO TB_KMS_TAG (TAG_ID, TAG_NM, TAG_COLOR, USAGE_CNT) VALUES (7, 'WebAPI', '#009688', 3);
INSERT INTO TB_KMS_TAG (TAG_ID, TAG_NM, TAG_COLOR, USAGE_CNT) VALUES (8, '공통코드', '#AB47BC', 2);
INSERT INTO TB_KMS_TAG (TAG_ID, TAG_NM, TAG_COLOR, USAGE_CNT) VALUES (9, '트러블슈팅', '#FF5722', 2);
INSERT INTO TB_KMS_TAG (TAG_ID, TAG_NM, TAG_COLOR, USAGE_CNT) VALUES (10, '아키텍처', '#1976D2', 4);

-- ----------------------------------------------------------------------------
-- 7. 지식 문서 마스터 (TB_KMS_DOC)
-- ----------------------------------------------------------------------------

-- 문서 1: Blazor WebAssembly + MudBlazor 개발 가이드
INSERT INTO TB_KMS_DOC (
    DOC_ID, DOC_NO, CAT_ID, DOC_TYPE_CD, TITLE, SUMMARY, 
    CONTENT, CONTENT_TEXT, SEC_GRADE_CD, STATUS_CD, VERSION_NO, 
    VIEW_CNT, LIKE_CNT, BOOKMARK_CNT, COMMENT_CNT, 
    WRITER_ID, WRITER_DEPT_ID, APPROVER_ID, APPROVE_DT, APPROVE_COMMENT, DEL_YN, REG_ID, REG_DT
) VALUES (
    1, 'KMS-2026-0001', 2, 'DOC_TECH', 
    '[개발표준] .NET 10 Blazor WebAssembly + MudBlazor 연동 표준 아키텍처',
    'Blazor WebAssembly 클라이언트에서 MudBlazor v8/v9 컴포넌트를 구성하고 상단 풀다운 메뉴 레이아웃 및 API 통신 서비스 분리 패턴을 제시합니다.',
    '# .NET 10 Blazor WebAssembly + MudBlazor 개발 가이드

## 1. 개요
본 문서는 KMS(지식관리 시스템) 프론트엔드를 구성하는 **Blazor WebAssembly** 및 **MudBlazor** 표준 컴포넌트 개발 아키텍처를 안내합니다.

## 2. 필수 레이아웃 Provider 구성
MudBlazor를 올바르게 작동시키기 위해 `App.razor` 또는 `Routes.razor` 상단에 반드시 아래 4대 Provider를 선언해야 합니다:
```razor
<MudThemeProvider />
<MudPopoverProvider />
<MudDialogProvider />
<MudSnackbarProvider />
```

## 3. 상단 풀다운 메뉴 레이아웃 패턴
규칙 문서(`rules.md`)에 따라 사이드바 내비게이션 대신 **상단 풀다운 메뉴(Top Pull-down Menu)** 구조를 기본 적용합니다:
- `MudAppBar` 내부에 `MudMenu`를 배치하여 마우스 클릭/호버 시 드롭다운 표출
- 우측 영역에 테마 토글(Dark/Light) 및 로그인 사용자 프로필 배치

```razor
<MudAppBar Elevation="1" Color="Color.Surface">
    <MudText Typo="Typo.h6" Class="mr-6 font-weight-bold">KMS 지식관리</MudText>
    
    <MudMenu Label="지식 탐색" EndIcon="@Icons.Material.Filled.KeyboardArrowDown">
        <MudMenuItem Href="/kms/documents">지식 문서 목록</MudMenuItem>
        <MudMenuItem Href="/kms/categories">카테고리 분류</MudMenuItem>
        <MudMenuItem Href="/kms/tags">인기 해시태그</MudMenuItem>
    </MudMenu>

    <MudMenu Label="지식 문답" EndIcon="@Icons.Material.Filled.KeyboardArrowDown">
        <MudMenuItem Href="/kms/qa">Q&A 질문 게시판</MudMenuItem>
        <MudMenuItem Href="/kms/qa/my">내 답변/질문</MudMenuItem>
    </MudMenu>

    <MudSpacer />
    <MudIconButton Icon="@Icons.Material.Filled.Brightness4" OnClick="@ToggleDarkMode" />
</MudAppBar>
```

## 4. API 서비스 호출 수칙
1. Razor 컴포넌트 내부에서 직접 `new HttpClient()`를 호출하지 마십시오.
2. `ICommonCodeClientService` 또는 `IKmsDocumentClientService` 인터페이스를 주입받아 사용합니다.
3. 초기 데이터 적재는 `OnInitializedAsync()`에서 수행합니다.
',
    '.NET 10 Blazor WebAssembly MudBlazor 연동 표준 아키텍처 필수 레이아웃 Provider 상단 풀다운 메뉴 API 서비스 분리',
    'SEC_NORMAL', 'ST_PUBLISHED', '1.1',
    158, 24, 18, 2,
    'dev_kim', 'DEPT_DEV1', 'user22', SYSDATE - 5, '표준 아키텍처 지침으로 승인 완료합니다.', 'N', 'dev_kim', SYSDATE - 10
);

-- 문서 2: Oracle 21c XE & EF Core 10 대소문자 매핑 가이드
INSERT INTO TB_KMS_DOC (
    DOC_ID, DOC_NO, CAT_ID, DOC_TYPE_CD, TITLE, SUMMARY, 
    CONTENT, CONTENT_TEXT, SEC_GRADE_CD, STATUS_CD, VERSION_NO, 
    VIEW_CNT, LIKE_CNT, BOOKMARK_CNT, COMMENT_CNT, 
    WRITER_ID, WRITER_DEPT_ID, APPROVER_ID, APPROVE_DT, APPROVE_COMMENT, DEL_YN, REG_ID, REG_DT
) VALUES (
    2, 'KMS-2026-0002', 4, 'DOC_TECH',
    '[DB가이드] Oracle 21c XE & EF Core 10 Fluent API 대소문자 매핑 및 ORA-00942 방지 방안',
    'Oracle의 기본 대문자 식별자 정책과 C# PascalCase 간 불일치로 발생하는 ORA-00942 오류를 예방하는 DbContext Fluent API 설정 수칙입니다.',
    '# Oracle 21c XE & EF Core 10 매핑 핵심 가이드

## 1. 배경 및 문제점
Oracle Database는 따옴표가 없는 모든 테이블/컬럼명을 기본적으로 **대문자(UPPERCASE)**로 저장하고 처리합니다.
반면 EF Core는 C# 모델 클래스명(`TbCommGrp`, `TbKmsDoc`)을 그대로 따옴표로 감싸 쿼리(`"TbCommGrp"`)를 생성하는 경우가 있어, 이로 인해 치명적인 `ORA-00942: 테이블 또는 뷰가 존재하지 않습니다` 오류가 빈번히 발생합니다.

## 2. 해결 수칙: Fluent API 명시적 대문자 매핑
모든 엔티티에 대해 `OnModelCreating`에서 테이블명과 컬럼명을 명시적으로 지정해야 합니다:

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    // 공통 상세 코드 매핑 예시
    modelBuilder.Entity<TbCommCd>(entity =>
    {
        entity.ToTable("TB_COMM_CD");
        entity.HasKey(e => new { e.GrpCd, e.CdId }).HasName("PK_TB_COMM_CD");

        entity.Property(e => e.GrpCd).HasColumnName("GRP_CD").HasMaxLength(50).IsUnicode(true);
        entity.Property(e => e.CdId).HasColumnName("CD_ID").HasMaxLength(50).IsUnicode(true);
        entity.Property(e => e.CdNm).HasColumnName("CD_NM").HasMaxLength(100).IsUnicode(true);
        entity.Property(e => e.DispOrd).HasColumnName("DISP_ORD").HasDefaultValue(0);
        entity.Property(e => e.UseYn).HasColumnName("USE_YN").HasMaxLength(1).HasDefaultValue("Y");
    });
}
```

## 3. Oracle 21c XE 자동증가 컬럼 수칙
Oracle 12c부터 지원되는 `IDENTITY` 문법을 사용합니다:
- DDL: `NUMBER(12) GENERATED BY DEFAULT ON NULL AS IDENTITY`
- EF Core: `.ValueGeneratedOnAdd()`

## 4. 접속 문자열 구성 (Service Name 방식)
```text
User Id=USER22;Password=******;Data Source=192.168.45.2:1521/XEPDB1;
```
SID 방식(`:XE`)이 아닌 Pluggable Database 서비스명인 `/XEPDB1`을 정확히 지정해야 합니다.
',
    'Oracle 21c XE EF Core 10 Fluent API 대소문자 매핑 ORA-00942 방지 XEPDB1 IDENTITY',
    'SEC_NORMAL', 'ST_PUBLISHED', '1.0',
    242, 38, 31, 3,
    'dba_park', 'DEPT_INFRA', 'user22', SYSDATE - 3, 'DB 표준 가이드로 승인합니다.', 'N', 'dba_park', SYSDATE - 8
);

-- 문서 3: 트러블슈팅 - Blazor WebAssembly CORS 오류 분석
INSERT INTO TB_KMS_DOC (
    DOC_ID, DOC_NO, CAT_ID, DOC_TYPE_CD, TITLE, SUMMARY, 
    CONTENT, CONTENT_TEXT, SEC_GRADE_CD, STATUS_CD, VERSION_NO, 
    VIEW_CNT, LIKE_CNT, BOOKMARK_CNT, COMMENT_CNT, 
    WRITER_ID, WRITER_DEPT_ID, APPROVER_ID, APPROVE_DT, APPROVE_COMMENT, DEL_YN, REG_ID, REG_DT
) VALUES (
    3, 'KMS-2026-0003', 3, 'DOC_TROUBLE',
    '[트러블슈팅] Blazor WebAssembly CORS 차단 원인 분석 및 Web API 해결 정책',
    '브라우저에서 실행되는 Blazor WebAssembly가 Web API 호출 시 발생하는 Cross-Origin Request Blocked 에러 해결 절차입니다.',
    '# Blazor WebAssembly CORS 이슈 트러블슈팅

## 1. 증상
브라우저 개발자 도구(F12) 콘솔 창에 다음 오류 발생:
> `Access to fetch at ''https://api.kms.local/api/commoncodes'' from origin ''https://app.kms.local'' has been blocked by CORS policy.`

## 2. 발생 원인
- Blazor WebAssembly는 클라이언트 브라우저 런타임에서 실행되므로 API 호출 시 CORS(Cross-Origin Resource Sharing) 보안 정책의 적용을 받습니다.
- ASP.NET Core 백엔드에 Blazor 클라이언트의 Origin 포트(또는 주소)가 허용 목록에 등록되지 않았을 때 발생합니다.

## 3. 백엔드 해결책 (Program.cs)
```csharp
var builder = WebApplication.CreateBuilder(args);

// CORS 정책 등록
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazorOrigin", policy =>
    {
        policy.WithOrigins("https://localhost:7123", "http://localhost:5123")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();

// 반드시 UseRouting() 이후, UseAuthorization() 이전에 호출
app.UseCors("AllowBlazorOrigin");
```
',
    'Blazor WebAssembly CORS 차단 ASP.NET Core Web API 해결 정책 Program.cs UseCors',
    'SEC_INTERNAL', 'ST_PUBLISHED', '1.0',
    95, 14, 9, 1,
    'dev_lee', 'DEPT_DEV2', 'user22', SYSDATE - 2, 'CORS 해결 매뉴얼 승인.', 'N', 'dev_lee', SYSDATE - 4
);

-- 문서 4: KMS 공통코드 및 rules.md 준수 지침
INSERT INTO TB_KMS_DOC (
    DOC_ID, DOC_NO, CAT_ID, DOC_TYPE_CD, TITLE, SUMMARY, 
    CONTENT, CONTENT_TEXT, SEC_GRADE_CD, STATUS_CD, VERSION_NO, 
    VIEW_CNT, LIKE_CNT, BOOKMARK_CNT, COMMENT_CNT, 
    WRITER_ID, WRITER_DEPT_ID, APPROVER_ID, APPROVE_DT, APPROVE_COMMENT, DEL_YN, REG_ID, REG_DT
) VALUES (
    4, 'KMS-2026-0004', 9, 'DOC_MANUAL',
    '[운영매뉴얼] KMS 지식관리 공통코드 거버넌스 및 rules.md 코딩 룰셋 준수 지침',
    '테이블 접두사 TB_, 공통코드 TB_COMM_ 규칙, DTO 분리 원칙 및 3-Tier 아키텍처 준수 수칙을 안내합니다.',
    '# KMS 공통코드 거버넌스 및 바이브 코딩 수칙

## 1. 테이블 및 객체 명명 규칙
- 모든 테이블은 반드시 `TB_` 접두사를 포함해야 합니다.
- 공통코드 관련 테이블은 반드시 `TB_COMM_` 접두사를 포함해야 합니다:
  - `TB_COMM_GRP`: 공통 코드 그룹
  - `TB_COMM_CD`: 공통 상세 코드
- 컬럼명은 영문 대문자와 언더스코어(`_`)를 조합하여 의미를 명확히 표현합니다.

## 2. 3-Tier 프로젝트 분리 원칙
1. `Kms.Client`: Razor Component, ViewServices (DB 직접 접근 절대 금지)
2. `Kms.Server`: Web API Controller, Services, DbContext
3. `Kms.Shared`: 공통 DTO, ResponseWrapper, Enums
',
    'KMS 지식관리 공통코드 거버넌스 rules.md TB_ TB_COMM_ 3-Tier DTO',
    'SEC_NORMAL', 'ST_PUBLISHED', '1.0',
    110, 19, 15, 0,
    'user22', 'DEPT_DEV1', 'admin', SYSDATE - 1, '전사 개발팀 준수 지침으로 배포 승인.', 'N', 'user22', SYSDATE - 2
);

-- 문서 5: Oracle Database 21c XE 리스너 및 1521 포트 점검 매뉴얼
INSERT INTO TB_KMS_DOC (
    DOC_ID, DOC_NO, CAT_ID, DOC_TYPE_CD, TITLE, SUMMARY, 
    CONTENT, CONTENT_TEXT, SEC_GRADE_CD, STATUS_CD, VERSION_NO, 
    VIEW_CNT, LIKE_CNT, BOOKMARK_CNT, COMMENT_CNT, 
    WRITER_ID, WRITER_DEPT_ID, APPROVER_ID, APPROVE_DT, APPROVE_COMMENT, DEL_YN, REG_ID, REG_DT
) VALUES (
    5, 'KMS-2026-0005', 6, 'DOC_TECH',
    '[인프라가이드] Oracle 21c XE PDB 리스너 상태 점검 및 네트워크 연결 확인',
    'Oracle 21c XE 기본 인스턴스에서 XEPDB1 서비스 등록 확인 및 1521 포트 원격 연결 진단 명령어 모음입니다.',
    '# Oracle 21c XE 리스너 및 네트워크 연결 점검

## 1. 리스너 상태 확인
서버 터미널에서 아래 명령을 실행하여 `XEPDB1` 서비스가 `READY` 상태인지 확인합니다:
```bash
lsnrctl status
```
정상 상태 예시:
> `Service "xepdb1" has 1 instance(s). Instance "XE", status READY, has 1 handler(s) for this service...`

## 2. 클라이언트 원격 포트 진단 (PowerShell)
```powershell
Test-NetConnection -ComputerName 192.168.45.2 -Port 1521
```
`TcpTestSucceeded : True`가 반환되어야 정상 통신 가능 상태입니다.
',
    'Oracle 21c XE PDB 리스너 lsnrctl status 1521 포트 Test-NetConnection XEPDB1',
    'SEC_INTERNAL', 'ST_PUBLISHED', '1.0',
    75, 12, 8, 1,
    'dba_park', 'DEPT_INFRA', 'admin', SYSDATE, '인프라 점검 매뉴얼 승인.', 'N', 'dba_park', SYSDATE - 1
);

-- ----------------------------------------------------------------------------
-- 8. 문서 버전 이력 (TB_KMS_DOC_HIST)
-- ----------------------------------------------------------------------------
INSERT INTO TB_KMS_DOC_HIST (HIST_ID, DOC_ID, VERSION_NO, TITLE, SUMMARY, CONTENT, CHANGE_REASON, REG_ID, REG_DT)
VALUES (
    1, 1, '1.0', 
    '[개발표준] .NET 10 Blazor WebAssembly + MudBlazor 연동 가이드 초안',
    'MudBlazor 기본 설정 및 초기 컴포넌트 구조 설명',
    '# 초안 내용: 기본 Provider 추가 및 테마 등록 가이드',
    '최초 지식 등록',
    'dev_kim', SYSDATE - 10
);

INSERT INTO TB_KMS_DOC_HIST (HIST_ID, DOC_ID, VERSION_NO, TITLE, SUMMARY, CONTENT, CHANGE_REASON, REG_ID, REG_DT)
VALUES (
    2, 1, '1.1', 
    '[개발표준] .NET 10 Blazor WebAssembly + MudBlazor 연동 표준 아키텍처',
    '상단 풀다운 메뉴 레이아웃 패턴 및 Client Service 분리 패턴 보강',
    '# 개정 내용: 상단 풀다운 메뉴 MudMenu 예시 코드 및 서비스 DI 주입 규칙 추가',
    'rules.md 4.2장 상단 풀다운 메뉴 요구사항 반영 개정',
    'dev_kim', SYSDATE - 5
);

-- ----------------------------------------------------------------------------
-- 9. 문서 - 태그 매핑 (TB_KMS_DOC_TAG)
-- ----------------------------------------------------------------------------
-- 문서 1: Blazor, MudBlazor, DotNet10, 아키텍처
INSERT INTO TB_KMS_DOC_TAG (DOC_ID, TAG_ID, REG_DT) VALUES (1, 1, SYSDATE);
INSERT INTO TB_KMS_DOC_TAG (DOC_ID, TAG_ID, REG_DT) VALUES (1, 2, SYSDATE);
INSERT INTO TB_KMS_DOC_TAG (DOC_ID, TAG_ID, REG_DT) VALUES (1, 3, SYSDATE);
INSERT INTO TB_KMS_DOC_TAG (DOC_ID, TAG_ID, REG_DT) VALUES (1, 10, SYSDATE);

-- 문서 2: Oracle21c, EFCore10, XEPDB1, DotNet10, 아키텍처
INSERT INTO TB_KMS_DOC_TAG (DOC_ID, TAG_ID, REG_DT) VALUES (2, 3, SYSDATE);
INSERT INTO TB_KMS_DOC_TAG (DOC_ID, TAG_ID, REG_DT) VALUES (2, 4, SYSDATE);
INSERT INTO TB_KMS_DOC_TAG (DOC_ID, TAG_ID, REG_DT) VALUES (2, 5, SYSDATE);
INSERT INTO TB_KMS_DOC_TAG (DOC_ID, TAG_ID, REG_DT) VALUES (2, 6, SYSDATE);
INSERT INTO TB_KMS_DOC_TAG (DOC_ID, TAG_ID, REG_DT) VALUES (2, 10, SYSDATE);

-- 문서 3: Blazor, WebAPI, 트러블슈팅
INSERT INTO TB_KMS_DOC_TAG (DOC_ID, TAG_ID, REG_DT) VALUES (3, 1, SYSDATE);
INSERT INTO TB_KMS_DOC_TAG (DOC_ID, TAG_ID, REG_DT) VALUES (3, 7, SYSDATE);
INSERT INTO TB_KMS_DOC_TAG (DOC_ID, TAG_ID, REG_DT) VALUES (3, 9, SYSDATE);

-- 문서 4: 공통코드, 아키텍처
INSERT INTO TB_KMS_DOC_TAG (DOC_ID, TAG_ID, REG_DT) VALUES (4, 8, SYSDATE);
INSERT INTO TB_KMS_DOC_TAG (DOC_ID, TAG_ID, REG_DT) VALUES (4, 10, SYSDATE);

-- 문서 5: Oracle21c, XEPDB1, 트러블슈팅
INSERT INTO TB_KMS_DOC_TAG (DOC_ID, TAG_ID, REG_DT) VALUES (5, 5, SYSDATE);
INSERT INTO TB_KMS_DOC_TAG (DOC_ID, TAG_ID, REG_DT) VALUES (5, 6, SYSDATE);
INSERT INTO TB_KMS_DOC_TAG (DOC_ID, TAG_ID, REG_DT) VALUES (5, 9, SYSDATE);

-- ----------------------------------------------------------------------------
-- 10. 첨부파일 (TB_KMS_ATTACH_FILE)
-- ----------------------------------------------------------------------------
INSERT INTO TB_KMS_ATTACH_FILE (FILE_ID, DOC_ID, FILE_NAME, STORED_NAME, FILE_PATH, FILE_EXT, FILE_SIZE, MIME_TYPE, DOWN_CNT, DEL_YN, REG_ID, REG_DT)
VALUES (1, 1, 'Blazor_Architecture_Diagram_2026.png', 'a1f893e2-8b4e-4f11-9a7c-bc7d891e4f11.png', '/uploads/kms/2026/10/', 'png', 345600, 'image/png', 42, 'N', 'dev_kim', SYSDATE - 5);

INSERT INTO TB_KMS_ATTACH_FILE (FILE_ID, DOC_ID, FILE_NAME, STORED_NAME, FILE_PATH, FILE_EXT, FILE_SIZE, MIME_TYPE, DOWN_CNT, DEL_YN, REG_ID, REG_DT)
VALUES (2, 2, 'Oracle21c_EFCore10_Mapping_Sheet.pdf', 'c8273611-31ba-48e2-b13c-ff1100223344.pdf', '/uploads/kms/2026/10/', 'pdf', 1284500, 'application/pdf', 68, 'N', 'dba_park', SYSDATE - 3);

-- ----------------------------------------------------------------------------
-- 11. 문서 댓글 (TB_KMS_COMMENT)
-- ----------------------------------------------------------------------------
INSERT INTO TB_KMS_COMMENT (COMMENT_ID, DOC_ID, UPPER_COMMENT_ID, WRITER_ID, CONTENT, DEL_YN, REG_DT)
VALUES (1, 1, NULL, 'dev_lee', 'MudBlazor 상단 메뉴 구성 예시가 매우 명확하여 신규 프로젝트 UI 구성 시 큰 도움이 되었습니다! 감사드립니다.', 'N', SYSDATE - 4);

INSERT INTO TB_KMS_COMMENT (COMMENT_ID, DOC_ID, UPPER_COMMENT_ID, WRITER_ID, CONTENT, DEL_YN, REG_DT)
VALUES (2, 1, 1, 'dev_kim', '감사합니다 이영희 책임님. 모바일 대응 드로어 연동 팁도 차기 버전에 추가하겠습니다.', 'N', SYSDATE - 3);

INSERT INTO TB_KMS_COMMENT (COMMENT_ID, DOC_ID, UPPER_COMMENT_ID, WRITER_ID, CONTENT, DEL_YN, REG_DT)
VALUES (3, 2, NULL, 'dev_kim', 'ORA-00942 오류 때문에 고생했었는데, Fluent API ToTable 명시적 대문자 설정으로 완벽히 해결되었습니다.', 'N', SYSDATE - 2);

-- ----------------------------------------------------------------------------
-- 12. 문서 추천/좋아요 (TB_KMS_LIKE)
-- ----------------------------------------------------------------------------
INSERT INTO TB_KMS_LIKE (DOC_ID, USER_ID, REG_DT) VALUES (1, 'user22', SYSDATE - 4);
INSERT INTO TB_KMS_LIKE (DOC_ID, USER_ID, REG_DT) VALUES (1, 'dev_lee', SYSDATE - 4);
INSERT INTO TB_KMS_LIKE (DOC_ID, USER_ID, REG_DT) VALUES (1, 'dba_park', SYSDATE - 3);
INSERT INTO TB_KMS_LIKE (DOC_ID, USER_ID, REG_DT) VALUES (2, 'user22', SYSDATE - 2);
INSERT INTO TB_KMS_LIKE (DOC_ID, USER_ID, REG_DT) VALUES (2, 'dev_kim', SYSDATE - 2);
INSERT INTO TB_KMS_LIKE (DOC_ID, USER_ID, REG_DT) VALUES (2, 'dev_lee', SYSDATE - 1);
INSERT INTO TB_KMS_LIKE (DOC_ID, USER_ID, REG_DT) VALUES (3, 'dev_kim', SYSDATE - 1);

-- ----------------------------------------------------------------------------
-- 13. 북마크 (TB_KMS_BOOKMARK)
-- ----------------------------------------------------------------------------
INSERT INTO TB_KMS_BOOKMARK (USER_ID, DOC_ID, MEMO, REG_DT)
VALUES ('user22', 1, 'MudBlazor 메뉴 템플릿 참조용', SYSDATE - 4);

INSERT INTO TB_KMS_BOOKMARK (USER_ID, DOC_ID, MEMO, REG_DT)
VALUES ('user22', 2, 'EF Core Oracle 매핑 필수 가이드', SYSDATE - 2);

INSERT INTO TB_KMS_BOOKMARK (USER_ID, DOC_ID, MEMO, REG_DT)
VALUES ('dev_kim', 2, 'DB 스키마 변경 시 컬럼명 매핑 확인', SYSDATE - 2);

-- ----------------------------------------------------------------------------
-- 14. 지식 Q&A 질문 (TB_KMS_QA)
-- ----------------------------------------------------------------------------
INSERT INTO TB_KMS_QA (QA_ID, CAT_ID, TITLE, CONTENT, STATUS_CD, ACCEPTED_ANS_ID, VIEW_CNT, ANSWER_CNT, WRITER_ID, DEL_YN, REG_DT)
VALUES (
    1, 4,
    'Oracle 21c XE 접속 시 ORA-12514 리스너 서비스 오류가 발생합니다. 원인이 무엇인가요?',
    '로컬 개발 PC에서 Web API를 실행하면 `ORA-12514: TNS:listener does not currently know of service requested in connect descriptor` 오류가 발생합니다. 연결 문자열에는 `Data Source=192.168.45.2:1521:XE` 로 적었습니다. 어떻게 해결해야 하나요?',
    'QA_SOLVED', 1, 88, 1, 'dev_lee', 'N', SYSDATE - 3
);

INSERT INTO TB_KMS_QA (QA_ID, CAT_ID, TITLE, CONTENT, STATUS_CD, ACCEPTED_ANS_ID, VIEW_CNT, ANSWER_CNT, WRITER_ID, DEL_YN, REG_DT)
VALUES (
    2, 2,
    'MudBlazor DataGrid에서 서버 측 페이징(ServerData) 구현 시 TotalItems 갱신 방법 문의',
    'MudDataGrid의 `ServerData` 델리게이트를 사용할 때 비동기 Web API로부터 전체 레코드 수(`TotalCount`)와 현재 페이지 데이터를 받아 그리드에 전달하는 표준 구현 패턴이 궁금합니다.',
    'QA_OPEN', NULL, 45, 0, 'dev_kim', 'N', SYSDATE - 1
);

-- ----------------------------------------------------------------------------
-- 15. 지식 Q&A 답변 (TB_KMS_QA_ANS)
-- ----------------------------------------------------------------------------
INSERT INTO TB_KMS_QA_ANS (ANS_ID, QA_ID, CONTENT, IS_ACCEPTED, LIKE_CNT, WRITER_ID, DEL_YN, REG_DT)
VALUES (
    1, 1,
    'Oracle 21c Express Edition(XE)은 멀티테넌트 CDB/PDB 구조입니다.
연결 문자열에서 콜론(`:XE`)은 전통적인 SID 접속 방식이며, 21c XE의 사용자 테이블스페이스는 플러그어블 DB인 `XEPDB1`에 존재합니다.

따라서 슬래시(`/`) 기반의 서비스명(SERVICE_NAME) 방식을 사용하셔야 합니다:
```text
Data Source=192.168.45.2:1521/XEPDB1;User Id=USER22;Password=******;
```
이렇게 수정하시면 `ORA-12514` 오류가 깔끔하게 해결됩니다.',
    'Y', 12, 'dba_park', 'N', SYSDATE - 2
);

-- ----------------------------------------------------------------------------
-- 16. 지식 열람 로그 (TB_KMS_VIEW_LOG)
-- ----------------------------------------------------------------------------
INSERT INTO TB_KMS_VIEW_LOG (DOC_ID, USER_ID, CLIENT_IP, USER_AGENT, VIEW_DT)
VALUES (1, 'user22', '192.168.45.10', 'Mozilla/5.0 (Windows NT 10.0; Win64; x64)', SYSDATE - 4);

INSERT INTO TB_KMS_VIEW_LOG (DOC_ID, USER_ID, CLIENT_IP, USER_AGENT, VIEW_DT)
VALUES (1, 'dev_lee', '192.168.45.11', 'Mozilla/5.0 (Windows NT 10.0; Win64; x64)', SYSDATE - 3);

INSERT INTO TB_KMS_VIEW_LOG (DOC_ID, USER_ID, CLIENT_IP, USER_AGENT, VIEW_DT)
VALUES (2, 'user22', '192.168.45.10', 'Mozilla/5.0 (Windows NT 10.0; Win64; x64)', SYSDATE - 2);

INSERT INTO TB_KMS_VIEW_LOG (DOC_ID, USER_ID, CLIENT_IP, USER_AGENT, VIEW_DT)
VALUES (2, 'dev_kim', '192.168.45.12', 'Mozilla/5.0 (Windows NT 10.0; Win64; x64)', SYSDATE - 1);

INSERT INTO TB_KMS_VIEW_LOG (DOC_ID, USER_ID, CLIENT_IP, USER_AGENT, VIEW_DT)
VALUES (4, 'admin', '192.168.45.2', 'Mozilla/5.0 (Windows NT 10.0; Win64; x64)', SYSDATE);

COMMIT;
