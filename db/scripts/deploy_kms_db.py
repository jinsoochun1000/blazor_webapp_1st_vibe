import os
import re
import sys
import oracledb

DB_USER = os.environ.get("KMS_DB_USER")
DB_PASS = os.environ.get("KMS_DB_PASSWORD")
DB_DSN = os.environ.get("KMS_DB_DSN")
if not (DB_USER and DB_PASS and DB_DSN):
    sys.exit("Set KMS_DB_USER, KMS_DB_PASSWORD and KMS_DB_DSN environment variables first.")

def split_sql_statements(sql_text):
    """
    Split SQL script into individual executable statements.
    Accurately handles single-line comments, block comments, string literals with escaped quotes,
    and semicolons.
    """
    statements = []
    cur = []
    i = 0
    n = len(sql_text)
    in_quote = False
    in_line_comment = False
    in_block_comment = False

    while i < n:
        c = sql_text[i]

        if not in_quote:
            if in_line_comment:
                if c == '\n':
                    in_line_comment = False
                cur.append(c)
                i += 1
                continue
            elif in_block_comment:
                if c == '*' and i + 1 < n and sql_text[i + 1] == '/':
                    cur.append('*/')
                    i += 2
                    in_block_comment = False
                    continue
                cur.append(c)
                i += 1
                continue
            else:
                if c == '-' and i + 1 < n and sql_text[i + 1] == '-':
                    in_line_comment = True
                    cur.append('--')
                    i += 2
                    continue
                elif c == '/' and i + 1 < n and sql_text[i + 1] == '*':
                    in_block_comment = True
                    cur.append('/*')
                    i += 2
                    continue

        if c == "'":
            if not in_quote:
                in_quote = True
                cur.append(c)
                i += 1
            else:
                if i + 1 < n and sql_text[i + 1] == "'":
                    cur.append("''")
                    i += 2
                else:
                    in_quote = False
                    cur.append(c)
                    i += 1
            continue

        if c == ';' and not in_quote and not in_line_comment and not in_block_comment:
            stmt = ''.join(cur).strip()
            if stmt:
                statements.append(stmt)
            cur = []
            i += 1
            continue

        cur.append(c)
        i += 1

    stmt = ''.join(cur).strip()
    if stmt:
        statements.append(stmt)

    # Filter out empty or pure comment statements
    cleaned = []
    for s in statements:
        s_clean = s.strip()
        # Remove trailing slash if any
        if s_clean.endswith('/'):
            s_clean = s_clean[:-1].strip()
        if s_clean:
            cleaned.append(s_clean)
    return cleaned


def main():
    print(f"[*] Connecting to Oracle Database at {DB_DSN} as {DB_USER}...")
    try:
        conn = oracledb.connect(user=DB_USER, password=DB_PASS, dsn=DB_DSN)
        print(f"[+] Connected! Oracle Version: {conn.version}")
    except Exception as e:
        print(f"[-] Connection failed: {e}")
        sys.exit(1)

    cur = conn.cursor()

    # Step 1: Drop existing tables if any
    print("\n[*] Step 1: Dropping existing tables if any...")
    cur.execute("SELECT table_name FROM user_tables")
    tables = [row[0] for row in cur.fetchall()]
    print(f"[*] Found {len(tables)} existing tables: {tables}")

    drop_order = [
        "TB_KMS_VIEW_LOG", "TB_KMS_QA_ANS", "TB_KMS_QA", "TB_KMS_BOOKMARK",
        "TB_KMS_LIKE", "TB_KMS_COMMENT", "TB_KMS_ATTACH_FILE", "TB_KMS_DOC_TAG",
        "TB_KMS_TAG", "TB_KMS_DOC_HIST", "TB_KMS_DOC", "TB_KMS_CATEGORY",
        "TB_USER", "TB_DEPT", "TB_COMM_CD", "TB_COMM_GRP"
    ]
    # Also drop any table in tables not in drop_order
    for t in tables:
        if t not in drop_order:
            drop_order.append(t)

    for tbl in drop_order:
        if tbl in tables:
            try:
                cur.execute(f"DROP TABLE {tbl} CASCADE CONSTRAINTS PURGE")
                print(f"  [-] Dropped table {tbl}")
            except Exception as e:
                print(f"  [!] Failed to drop {tbl}: {e}")

    # Step 2: Execute 01_CREATE_TABLES_KMS.sql
    print("\n[*] Step 2: Executing 01_CREATE_TABLES_KMS.sql...")
    with open(r"c:\Users\jinso\source\devexpress\blazor\db\antigravity\sql\01_CREATE_TABLES_KMS.sql", "r", encoding="utf-8") as f:
        ddl_text = f.read()

    ddl_stmts = split_sql_statements(ddl_text)
    print(f"[*] Total DDL statements to execute: {len(ddl_stmts)}")
    for idx, stmt in enumerate(ddl_stmts, 1):
        try:
            cur.execute(stmt)
            # Preview first line of statement
            first_line = stmt.strip().splitlines()[0]
            print(f"  [{idx}/{len(ddl_stmts)}] Success: {first_line[:70]}")
        except Exception as e:
            print(f"  [{idx}/{len(ddl_stmts)}] ERROR in statement: {stmt[:100]}...\n  -> {e}")
            raise

    # Step 3: Execute 02_INSERT_SAMPLE_DATA_KMS.sql
    print("\n[*] Step 3: Executing 02_INSERT_SAMPLE_DATA_KMS.sql...")
    with open(r"c:\Users\jinso\source\devexpress\blazor\db\antigravity\sql\02_INSERT_SAMPLE_DATA_KMS.sql", "r", encoding="utf-8") as f:
        dml_text = f.read()

    dml_stmts = split_sql_statements(dml_text)
    print(f"[*] Total DML statements to execute: {len(dml_stmts)}")
    for idx, stmt in enumerate(dml_stmts, 1):
        try:
            if stmt.strip().upper() == "COMMIT":
                conn.commit()
                print(f"  [{idx}/{len(dml_stmts)}] COMMIT")
            else:
                cur.execute(stmt)
                first_line = stmt.strip().splitlines()[0]
                print(f"  [{idx}/{len(dml_stmts)}] Success: {first_line[:70]}")
        except Exception as e:
            print(f"  [{idx}/{len(dml_stmts)}] ERROR in statement: {stmt[:100]}...\n  -> {e}")
            conn.rollback()
            raise

    conn.commit()
    print("[+] All sample data committed successfully!")

    # Step 4: Verification
    print("\n[*] Step 4: Verification of Created Tables and Record Counts...")
    cur.execute("SELECT table_name FROM user_tables ORDER BY table_name")
    created_tables = [r[0] for r in cur.fetchall()]
    print(f"[+] Total created tables in USER22 schema: {len(created_tables)}")
    
    for tbl in created_tables:
        cur.execute(f"SELECT COUNT(*) FROM {tbl}")
        cnt = cur.fetchone()[0]
        cur.execute(f"SELECT comments FROM user_tab_comments WHERE table_name = '{tbl}'")
        comment_row = cur.fetchone()
        comment = comment_row[0] if comment_row else ""
        print(f"  - {tbl:<20} : {cnt:>4} rows | {comment}")

    conn.close()
    print("\n[+] KMS Database Deployment Completed Successfully!")

if __name__ == "__main__":
    main()
