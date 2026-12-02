-- ============================================================================
-- Script Name: 00_DROP_TABLES_KMS.sql
-- Description: KMS 지식관리 시스템 기존 테이블 및 객체 삭제 스크립트
-- Target DBMS: Oracle Database 21c XE (XEPDB1 / USER22)
-- Encoding   : UTF-8
-- ============================================================================

DECLARE
    PROCEDURE drop_table_if_exists(p_table_name IN VARCHAR2) IS
        v_count NUMBER;
    BEGIN
        SELECT COUNT(*) INTO v_count FROM user_tables WHERE table_name = UPPER(p_table_name);
        IF v_count > 0 THEN
            EXECUTE IMMEDIATE 'DROP TABLE ' || UPPER(p_table_name) || ' CASCADE CONSTRAINTS PURGE';
            DBMS_OUTPUT.PUT_LINE('Dropped table: ' || UPPER(p_table_name));
        END IF;
    EXCEPTION
        WHEN OTHERS THEN
            DBMS_OUTPUT.PUT_LINE('Error dropping table ' || p_table_name || ': ' || SQLERRM);
    END drop_table_if_exists;
BEGIN
    -- 외래키 역순 순서로 삭제
    drop_table_if_exists('TB_KMS_VIEW_LOG');
    drop_table_if_exists('TB_KMS_QA_ANS');
    drop_table_if_exists('TB_KMS_QA');
    drop_table_if_exists('TB_KMS_BOOKMARK');
    drop_table_if_exists('TB_KMS_LIKE');
    drop_table_if_exists('TB_KMS_COMMENT');
    drop_table_if_exists('TB_KMS_ATTACH_FILE');
    drop_table_if_exists('TB_KMS_DOC_TAG');
    drop_table_if_exists('TB_KMS_TAG');
    drop_table_if_exists('TB_KMS_DOC_HIST');
    drop_table_if_exists('TB_KMS_DOC');
    drop_table_if_exists('TB_KMS_CATEGORY');
    drop_table_if_exists('TB_USER');
    drop_table_if_exists('TB_DEPT');
    drop_table_if_exists('TB_COMM_CD');
    drop_table_if_exists('TB_COMM_GRP');
    
    DBMS_OUTPUT.PUT_LINE('=== All KMS Tables Dropped Successfully ===');
END;
/
