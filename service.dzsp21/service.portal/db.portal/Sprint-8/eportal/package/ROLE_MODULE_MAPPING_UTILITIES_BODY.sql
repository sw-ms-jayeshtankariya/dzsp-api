create or replace PACKAGE BODY         ROLE_MODULE_MAPPING_UTILITIES AS


PROCEDURE GET_ROLE_MODULE_MAPPING(roleid IN NUMBER, appid IN NUMBER, cvMAPPING OUT MAPPINGCURSOR)
IS BEGIN
OPEN cvMAPPING FOR 
SELECT 
         M.ID 
        ,R.ROLE_ID 
        ,'' AS ROLE_NAME
        ,M.ID AS MODULE_ID
        ,M.MODULE_NAME
        ,M.APP_ID
        ,A.APP_NAME
        ,NVL(R.IS_VIEW,0) AS IS_VIEW
        ,0 AS VIEW_DISABLED
        ,NVL(R.IS_ADD,0) AS IS_ADD
        ,(CASE WHEN M.ID IN (1,4,3) THEN 1 ELSE 0 END) AS ADD_DISABLED
        ,NVL(R.IS_EDIT,0) AS IS_EDIT
        ,(CASE WHEN M.ID IN (4,10) THEN 1 ELSE 0 END) AS EDIT_DISABLED 
        ,NVL(R.IS_DELETE,0) AS IS_DELETE
        ,(CASE WHEN M.ID IN (1,4,6,3) THEN 1 ELSE 0 END) AS DELETE_DISABLED
        ,R.CREATED_BY
        ,R.CREATED_DATE
        ,R.MODIFIED_BY
        ,R.MODIFIED_DATE
        ,M.IS_EDITABLE
    FROM EPORTAL.MODULES M
    INNER JOIN EPORTAL.APPLICATION A ON A.APP_ID = M.APP_ID
    LEFT JOIN EPORTAL.ROLE_MODULE_MAPPING R ON R.MODULE_ID = M.ID AND R.ROLE_ID = roleid
    WHERE M.APP_ID = appid 
    ;
END GET_ROLE_MODULE_MAPPING;

PROCEDURE UPSERT_ROLE_MODULE_MAPPING(mappingData IN ROLE_MODULE_TABLE_TYPE)
IS BEGIN
DECLARE select_count NUMBER;
BEGIN

FOR i IN 1 .. mappingData.COUNT
LOOP
    SELECT COUNT(E.ID) into select_count from EPORTAL.ROLE_MODULE_MAPPING E where E.ROLE_ID = mappingData(i).roleid AND E.MODULE_ID = mappingData(i).moduleid;
     IF select_count > 0 THEN
        UPDATE EPORTAL.ROLE_MODULE_MAPPING SET 
         IS_VIEW = mappingData(i).isview
        ,IS_ADD = mappingData(i).isadd
        ,IS_EDIT = mappingData(i).isedit
        ,IS_DELETE = mappingData(i).isdelete
        ,MODIFIED_BY = mappingData(i).modifiedby
        ,MODIFIED_DATE = sysdate
        WHERE ROLE_ID = mappingData(i).roleid AND MODULE_ID = mappingData(i).moduleid;
     ELSE
         INSERT INTO EPORTAL.ROLE_MODULE_MAPPING 
         (ROLE_ID,MODULE_ID,IS_VIEW,IS_ADD,IS_EDIT,IS_DELETE,CREATED_BY,CREATED_DATE,VIEW_DISABLED,ADD_DISABLED,EDIT_DISABLED,DELETE_DISABLED)
         VALUES (
          mappingData(i).roleid
         ,mappingData(i).moduleid
         ,mappingData(i).isview
         ,mappingData(i).isadd
         ,mappingData(i).isedit
         ,mappingData(i).isdelete
         ,mappingData(i).createdby
         ,CURRENT_DATE
         ,0
         ,CASE WHEN mappingData(i).moduleid = 1 THEN 1 ELSE 0 END
         ,0
         ,CASE WHEN mappingData(i).moduleid = 1 THEN 1 ELSE 0 END
         );
     END IF;
END LOOP;
-- Commit the transaction
    COMMIT;
END;
END UPSERT_ROLE_MODULE_MAPPING;

END ROLE_MODULE_MAPPING_UTILITIES;