import os
import sys
import oracledb

# Ensure UTF-8 stdout
sys.stdout.reconfigure(encoding='utf-8')

DB_USER = os.environ.get("KMS_DB_USER")
DB_PASS = os.environ.get("KMS_DB_PASSWORD")
DB_DSN = os.environ.get("KMS_DB_DSN")
if not (DB_USER and DB_PASS and DB_DSN):
    sys.exit("Set KMS_DB_USER, KMS_DB_PASSWORD and KMS_DB_DSN environment variables first.")

conn = oracledb.connect(user=DB_USER, password=DB_PASS, dsn=DB_DSN)
cur = conn.cursor()

print("=" * 80)
print("1. TB_COMM_GRP (공통코드 그룹) 확인")
print("=" * 80)
cur.execute("SELECT GRP_CD, GRP_NM, DISP_ORD, USE_YN FROM TB_COMM_GRP ORDER BY DISP_ORD")
for row in cur.fetchall():
    print(f"[{row[0]}] {row[1]} (순서: {row[2]}, 사용: {row[3]})")

print("\n" + "=" * 80)
print("2. TB_COMM_CD (공통 상세 코드 샘플) 확인")
print("=" * 80)
cur.execute("SELECT GRP_CD, CD_ID, CD_NM, CD_ENG_NM, ATTR1 FROM TB_COMM_CD ORDER BY GRP_CD, DISP_ORD")
for row in cur.fetchall():
    print(f"[{row[0]}] {row[1]} -> {row[2]} ({row[3]}) | 속성: {row[4]}")

print("\n" + "=" * 80)
print("3. TB_DEPT (부서 목록) 확인")
print("=" * 80)
cur.execute("SELECT DEPT_ID, DEPT_NM, UPPER_DEPT_ID, DEPT_LVL FROM TB_DEPT ORDER BY DEPT_LVL, DISP_ORD")
for row in cur.fetchall():
    print(f"[{row[0]}] {row[1]} (상위부서: {row[2]}, 레벨: {row[3]})")

print("\n" + "=" * 80)
print("4. TB_USER (사용자 목록) 확인")
print("=" * 80)
cur.execute("SELECT USER_ID, USER_NM, EMAIL, DEPT_ID, POSITION, ROLE_CD FROM TB_USER ORDER BY USER_ID")
for row in cur.fetchall():
    print(f"[{row[0]}] {row[1]} ({row[4]}) | {row[2]} | 소속: {row[3]} | 권한: {row[5]}")

print("\n" + "=" * 80)
print("5. TB_KMS_CATEGORY (지식 카테고리 트리) 확인")
print("=" * 80)
cur.execute("SELECT CAT_ID, UPPER_CAT_ID, CAT_NM, CAT_LVL, ICON_NM, COLOR_HEX FROM TB_KMS_CATEGORY ORDER BY CAT_ID")
for row in cur.fetchall():
    indent = "  " * (row[3] - 1)
    print(f"{indent}- [{row[0]}] {row[2]} (상위: {row[1]}, 레벨: {row[3]}, 아이콘: {row[4]}, 색상: {row[5]})")

print("\n" + "=" * 80)
print("6. TB_KMS_DOC (지식 문서 목록) 확인")
print("=" * 80)
cur.execute("""
    SELECT d.DOC_ID, d.DOC_NO, d.TITLE, c.CAT_NM, d.DOC_TYPE_CD, d.STATUS_CD, u.USER_NM, d.VIEW_CNT, d.LIKE_CNT
    FROM TB_KMS_DOC d
    JOIN TB_KMS_CATEGORY c ON d.CAT_ID = c.CAT_ID
    JOIN TB_USER u ON d.WRITER_ID = u.USER_ID
    ORDER BY d.DOC_ID
""")
for row in cur.fetchall():
    print(f"[{row[1]}] {row[2]}")
    print(f"    카테고리: {row[3]} | 유형: {row[4]} | 상태: {row[5]} | 작성자: {row[6]} | 조회: {row[7]} | 추천: {row[8]}")

print("\n" + "=" * 80)
print("7. 지식 문서 태그 연결 (TB_KMS_DOC_TAG & TB_KMS_TAG) 확인")
print("=" * 80)
cur.execute("""
    SELECT d.DOC_NO, LISTAGG(t.TAG_NM, ', ') WITHIN GROUP (ORDER BY t.TAG_ID) AS TAGS
    FROM TB_KMS_DOC d
    JOIN TB_KMS_DOC_TAG dt ON d.DOC_ID = dt.DOC_ID
    JOIN TB_KMS_TAG t ON dt.TAG_ID = t.TAG_ID
    GROUP BY d.DOC_NO
    ORDER BY d.DOC_NO
""")
for row in cur.fetchall():
    print(f"[{row[0]}] 태그: {row[1]}")

conn.close()
