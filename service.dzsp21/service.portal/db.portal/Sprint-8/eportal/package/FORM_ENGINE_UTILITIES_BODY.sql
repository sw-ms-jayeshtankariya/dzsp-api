create or replace PACKAGE BODY   FORM_ENGINE_UTILITIES AS
/******************************************************************************
   NAME:       FORM_ENGINE_UTILITIES
   PURPOSE:

   REVISIONS:
   Ver        Date        Author           Description
   ---------  ----------  ---------------  ------------------------------------
   1.0        08/22/2023                   1. Created this package.
******************************************************************************/

/****** GET_FORM_ENGINE PAGINATION,SORTING,FILTER START **********************************************************/
PROCEDURE GET_FORM_ENGINE(cvFormData OUT FORMENGINECURSOR,searchkey IN VARCHAR2,sortcolumn IN VARCHAR2,sortdirection IN VARCHAR2,pageindex IN NUMBER,pagesize IN NUMBER,totalrecord OUT NUMBER)
IS 
totalpagesize NUMBER;
BEGIN

     SELECT COUNT(*) INTO totalrecord
        FROM EPORTAL.FORM_ENGINE FE
        JOIN APPLICATION A ON A.APP_ID = FE.APP_ID
        WHERE IS_PUBLIC = 1 
        AND ((searchkey IS NULL OR LENGTH(searchkey) = 0) 
        OR UPPER(FE.FORM_NAME) LIKE '%'||UPPER(searchkey)||'%' 
        OR UPPER(FE.FORM_NUMBER) LIKE '%'||UPPER(searchkey)||'%'
        OR UPPER(A.APP_NAME) LIKE '%'||UPPER(searchkey)||'%'
        );

            IF pagesize=0 THEN
                totalpagesize:=totalrecord;
            ELSE
                 totalpagesize:=pagesize;
            END IF;    

     OPEN cvFormData FOR
      SELECT FORM_KEY, FORM_NAME, FORM_NUMBER, APP_ID,FORM_TYPE, MIS_ID, IS_PUBLIC, VERSION,CREATED_BY, CREATED_DATE, MODIFIED_BY, MODIFIED_DATE, APP_NAME, PENDING_REQUEST
              FROM(SELECT FE.FORM_KEY, FE.FORM_NAME, FE.FORM_NUMBER, FE.APP_ID, FE.FORM_TYPE, FE.MIS_ID, FE.IS_PUBLIC, NVL(FE.VERSION,0) VERSION, FE.CREATED_BY, FE.CREATED_DATE, FE.MODIFIED_BY, FE.MODIFIED_DATE, A.APP_NAME , 1 AS PENDING_REQUEST                   
              FROM FORM_ENGINE FE
              JOIN APPLICATION A ON A.APP_ID = FE.APP_ID
              WHERE IS_PUBLIC = 1 
              AND ((searchkey IS NULL OR LENGTH(searchkey) = 0) 
              OR UPPER(FE.FORM_NAME) LIKE '%'||UPPER(searchkey)||'%'
              OR UPPER(FE.FORM_NUMBER) LIKE '%'||UPPER(searchkey)||'%'
              OR UPPER(A.APP_NAME) LIKE '%'||UPPER(searchkey)||'%'
              )
           )
           ORDER BY  CASE 
        WHEN sortdirection = 'asc' THEN
            DECODE(sortcolumn, 
                   'formName', FORM_NAME,
                   'appName', APP_NAME,               
                   'formNumber', FORM_NUMBER,
                   'pendingRequests', PENDING_REQUEST
                   ) 
        ELSE NULL
    END ASC,
    CASE 
        WHEN sortdirection = 'desc' THEN
            DECODE(sortcolumn, 
                   'formName', FORM_NAME,
                   'appName', APP_NAME,               
                   'formNumber', FORM_NUMBER,
                   'pendingRequests', PENDING_REQUEST
                   ) 
        ELSE NULL
    END DESC
            OFFSET (pageindex * totalpagesize) ROWS FETCH NEXT totalpagesize ROWS ONLY;


END GET_FORM_ENGINE;
/****** GET_FORM_ENGINE PAGINATION,SORTING,FILTER START **********************************************************/

PROCEDURE GET_FORM_ENGINE_DETAIL_BY_ID(cvFormData OUT FORMENGINECURSOR, formKey IN VARCHAR2,formNumber IN VARCHAR2)
IS 
BEGIN
     OPEN cvFormData FOR
              SELECT FE.FORM_KEY, FE.FORM_NAME,FORM_NUMBER, FE.APP_ID, 
              FE.FORM_TYPE, FE.MIS_ID, 
              FE.IS_PUBLIC, NVL(FE.VERSION,0) VERSION, 
              FE.CREATED_BY, FE.CREATED_DATE, FE.MODIFIED_BY, 
              FE.MODIFIED_DATE, A.APP_NAME , 1 AS PENDING_REQUEST   

          FROM FORM_ENGINE FE
          JOIN APPLICATION A ON A.APP_ID = FE.APP_ID
          WHERE IS_PUBLIC = 1 
          AND (formKey IS NULL OR FORM_KEY = formKey)
          AND (formNumber IS NULL OR UPPER(FORM_NUMBER) = UPPER(formNumber))
        ;

END GET_FORM_ENGINE_DETAIL_BY_ID;

PROCEDURE GET_FORM_CONTENT_BY_ID(cvFormContent OUT FORMCONTENTCURSOR, formKey IN VARCHAR2)
IS 
BEGIN
    OPEN cvFormContent FOR
    SELECT * FROM FORM_CONTENT FC WHERE FC.FORM_KEY = formKey ;

END GET_FORM_CONTENT_BY_ID;


PROCEDURE GET_FORM_APPROVERS_BY_ID(cvFormApprovers OUT FORMAPPROVERSCURSOR, MIS_Id OUT VARCHAR2, formKey IN VARCHAR2)
IS 
BEGIN
    OPEN cvFormApprovers FOR
    SELECT FA.ID, FA.FORM_KEY, FA.GRP_KEY, G.GRP_NAME, FA.CREATED_BY, FA.CREATED_DATE, FA.MODIFIED_BY, FA.MODIFIED_DATE 
    FROM FORM_APPROVERS FA
    JOIN GROUPS G ON G.GRP_KEY = FA.GRP_KEY
    WHERE FA.FORM_KEY = formKey ;

    SELECT FE.MIS_ID INTO MIS_Id FROM FORM_ENGINE FE WHERE FE.FORM_KEY = formKey ;

    EXCEPTION 
    WHEN NO_DATA_FOUND THEN
    MIS_Id:= '';

END GET_FORM_APPROVERS_BY_ID;


PROCEDURE UPSERT_FORM_DETAILS(formKey IN VARCHAR2, formName IN VARCHAR2,formNumber IN VARCHAR2, appid IN NUMBER, formType IN NUMBER, userID IN VARCHAR2, p_return_id OUT VARCHAR2)
IS 
BEGIN

IF formKey IS NULL THEN
    INSERT INTO EPORTAL.FORM_ENGINE (FORM_NAME, FORM_NUMBER, APP_ID, FORM_TYPE, IS_PUBLIC, CREATED_DATE, CREATED_BY) 
    VALUES (formName, formNumber, appId, formType, 0, CURRENT_TIMESTAMP, userID)
    RETURNING FORM_KEY into p_return_id ;
ELSE

   SELECT formKey INTO p_return_id FROM EPORTAL.FORM_ENGINE WHERE FORM_KEY = formKey;

    UPDATE EPORTAL.FORM_ENGINE SET
    FORM_NUMBER = formNumber
    ,MODIFIED_BY = userID
    ,MODIFIED_DATE = CURRENT_TIMESTAMP
WHERE FORM_KEY = formKey;

END IF;

COMMIT;  


END UPSERT_FORM_DETAILS;

PROCEDURE UPSERT_FORM_CONTENT(formKey IN VARCHAR2, formData IN CLOB, userID IN VARCHAR2)
IS 
BEGIN

IF formKey IS NULL THEN
    INSERT INTO EPORTAL.FORM_CONTENT (FORM_KEY, FORM_DATA) VALUES (formKey, formData);
ELSE
    UPDATE EPORTAL.FORM_CONTENT SET
    FORM_DATA = formData
WHERE FORM_KEY = formKey;
END IF;
COMMIT;  
END UPSERT_FORM_CONTENT;

PROCEDURE UPSERT_FORM_APPROVERS(groupApprovers IN SYS.ODCIVARCHAR2LIST, formKey IN VARCHAR2, MIS_Id IN VARCHAR2, userID IN VARCHAR2)
IS 
grouplist VARCHAR2(4000);
totalcount NUMBER;
mis VARCHAR2(4000);
misname VARCHAR2(4000);
miscount NUMBER;
BEGIN
DECLARE select_count NUMBER;
BEGIN

SELECT COUNT(MIS_ID) into miscount FROM EPORTAL.FORM_ENGINE  WHERE FORM_KEY = formKey;



IF miscount > 0 THEN
    SELECT MIS_ID into mis FROM EPORTAL.FORM_ENGINE  WHERE FORM_KEY = formKey;

    SELECT G.GRP_NAME into misname FROM EPORTAL.FORM_ENGINE FE 
  INNER JOIN  EPORTAL.GROUPS G ON  FE.MIS_ID=G.GRP_KEY
WHERE FORM_KEY = formKey;


IF  MIS_Id <> mis  THEN
  INSERT INTO AUDIT_LOGS (app_id,empl_name,module_id,action,log_date) 
      SELECT 1,  E.FIRST_NAME, 3, E.FIRST_NAME || ' Updated MIS group from ' || misname ||' to '|| (select GRP_NAME FROM  EPORTAL.GROUPS  WHERE GRP_KEY=UPSERT_FORM_APPROVERS.MIS_Id ) || ' for ' || (select FORM_NAME FROM EPORTAL.FORM_ENGINE WHERE FORM_KEY=formKey ) , SYSTIMESTAMP
  FROM EPORTAL.FORM_ENGINE FE  
   INNER JOIN EPORTAL.EMPLOYEES E ON E.EMPL_ID=userID
  where  rownum = 1 ;
END IF;
END IF;
-- Update MIS ID in Form Engine table
UPDATE EPORTAL.FORM_ENGINE SET 
 MIS_ID = UPSERT_FORM_APPROVERS.MIS_Id
,MODIFIED_BY = userID
,MODIFIED_DATE = CURRENT_TIMESTAMP WHERE FORM_KEY = formKey;

SELECT COUNT(GRP_KEY)INTO totalcount  FROM EPORTAL.FORM_APPROVERS WHERE FORM_KEY = formKey AND GRP_KEY NOT IN (select * from table(groupApprovers));




    IF totalcount>0 THEN

    SELECT LISTAGG (GRP_NAME, ',') INTO grouplist  FROM
    (SELECT G.GRP_NAME FROM EPORTAL.FORM_APPROVERS A 
           INNER JOIN  EPORTAL.GROUPS G ON  A.GRP_KEY=G.GRP_KEY
           WHERE FORM_KEY = formKey AND A.GRP_KEY NOT IN (select * from table(groupApprovers)));

    END IF ; 


-- Delete Approvers which are removed from Approvers
DELETE FROM EPORTAL.FORM_APPROVERS WHERE FORM_KEY = formKey AND GRP_KEY NOT IN (select * from table(groupApprovers));
--

-- Insert /Update Approvers
FOR i IN 1 .. groupApprovers.COUNT
LOOP
    SELECT COUNT(E.ID) into select_count from EPORTAL.FORM_APPROVERS E where FORM_KEY = formKey AND E.GRP_KEY = groupApprovers(i);
     IF select_count > 0 THEN
        UPDATE EPORTAL.FORM_APPROVERS SET 
         MODIFIED_BY = userID
        ,MODIFIED_DATE = CURRENT_TIMESTAMP
        ,GRP_KEY = groupApprovers(i)
        WHERE FORM_KEY = formKey AND GRP_KEY = groupApprovers(i);
     ELSE
         INSERT INTO FORM_APPROVERS (FORM_KEY,GRP_KEY, CREATED_DATE, CREATED_BY)
         VALUES (
          formKey
         ,groupApprovers(i)
         ,CURRENT_TIMESTAMP
         ,userID
         );
     END IF;
END LOOP;
-- Commit the transaction





 IF totalcount>0 THEN
  INSERT INTO AUDIT_LOGS (app_id,empl_name,module_id,action,log_date) 
      SELECT 1,  E.FIRST_NAME, 3, E.FIRST_NAME || ' deleted ' || grouplist ||' group(s) as group of approvers for ' || FE.FORM_NAME , SYSTIMESTAMP
  FROM EPORTAL.FORM_APPROVERS A 
  INNER JOIN EPORTAL.EMPLOYEES E ON E.EMPL_ID=userID
  INNER JOIN EPORTAL.FORM_ENGINE FE ON FE.FORM_KEY=formKey
  where  rownum = 1;

END IF;    

  COMMIT;

END;

END UPSERT_FORM_APPROVERS;


PROCEDURE CREATE_DUPLICATE_FORM_ENGINE(formKey IN VARCHAR2, userID IN VARCHAR2, p_return_id OUT VARCHAR2)
IS 
BEGIN


INSERT INTO EPORTAL.FORM_ENGINE (FORM_NAME, FORM_NUMBER, APP_ID, FORM_TYPE, MIS_ID, VERSION, PARENT_FORM_KEY, IS_PUBLIC, CREATED_DATE, CREATED_BY) 
SELECT
 FE.FORM_NAME
,FE.FORM_NUMBER
,FE.APP_ID
,FE.FORM_TYPE
,FE.MIS_ID
,CASE WHEN FE.VERSION IS NULL THEN 1 ELSE FE.VERSION + 1 END
,formKey
,1
,CURRENT_TIMESTAMP
,userID

FROM EPORTAL.FORM_ENGINE FE WHERE FORM_KEY = formKey;

SELECT FORM_KEY INTO p_return_id FROM EPORTAL.FORM_ENGINE WHERE rownum = 1 AND PARENT_FORM_KEY = formKey ORDER BY VERSION DESC;

-- Insert data for Form Content
INSERT INTO EPORTAL.FORM_CONTENT (FORM_KEY, FORM_DATA) SELECT p_return_id, FORM_DATA FROM EPORTAL.FORM_CONTENT WHERE FORM_KEY = formKey;

-- Insert Form Approvers

INSERT INTO EPORTAL.FORM_APPROVERS (FORM_KEY,GRP_KEY, CREATED_DATE, CREATED_BY)
SELECT p_return_id, GRP_KEY, CURRENT_TIMESTAMP ,userID FROM EPORTAL.FORM_APPROVERS WHERE FORM_KEY = formKey;

UPDATE EPORTAL.FORM_ENGINE SET IS_PUBLIC = 0 WHERE FORM_KEY = formKey;

COMMIT;

END CREATE_DUPLICATE_FORM_ENGINE;

PROCEDURE GET_FORM_BY_GROUPKEY(cvFormData OUT FORMENGINECURSOR, groupKey IN VARCHAR2)
IS 
BEGIN
     OPEN cvFormData FOR
              SELECT FE.FORM_KEY, FE.FORM_NAME,FORM_NUMBER, FE.APP_ID, 
              FE.FORM_TYPE, FE.MIS_ID, 
              FE.IS_PUBLIC, NVL(FE.VERSION,0) VERSION, 
              FE.CREATED_BY, FE.CREATED_DATE, FE.MODIFIED_BY, 
              FE.MODIFIED_DATE,'' AS APP_NAME , 1 AS PENDING_REQUEST   
FROM FORM_ENGINE FE
LEFT JOIN FORM_APPROVERS FA ON FA.FORM_KEY = FE.FORM_KEY AND GRP_KEY = groupKey
WHERE IS_PUBLIC = 1 AND (GRP_KEY = groupKey OR MIS_ID = groupKey);

END GET_FORM_BY_GROUPKEY;

END FORM_ENGINE_UTILITIES;