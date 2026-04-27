create or replace PACKAGE BODY  PROVIDERS_UTILITIES AS
/******************************************************************************
   NAME:       PROVIDERS_UTILITIES
   PURPOSE:

   REVISIONS:
   Ver        Date        Author           Description
   ---------  ----------  ---------------  ------------------------------------
   1.0        11/25/2008             1. Created this package body.
******************************************************************************/

--GET PROVIDERS LISTING
PROCEDURE GET_PROVIDER_FILTER(cvProviderFilter OUT ProviderFilter)
IS 
BEGIN
   OPEN cvProviderFilter FOR          
          SELECT DISTINCT PRV_DESCRIPTION AS Id, TRIM(PRV_DESCRIPTION) AS Value,'NAME' As Type FROM TRACKING.V_PROVIDERS WHERE PRV_DESCRIPTION IS NOT NULL 
            UNION     
          SELECT DISTINCT PRV_CODE AS Id, TRIM(PRV_CODE) AS Value,'CODE' As Type FROM TRACKING.V_PROVIDERS WHERE PRV_CODE IS NOT NULL        
            UNION     
          SELECT DISTINCT PRV_CONTACT AS Id, TRIM(PRV_CONTACT) AS Value,'CONTACT' As Type FROM TRACKING.V_PROVIDERS WHERE PRV_CONTACT IS NOT NULL 
            UNION     
          SELECT DISTINCT PRV_EMAIL AS Id, TRIM(PRV_EMAIL) AS Value,'EMAIL' As Type FROM TRACKING.V_PROVIDERS WHERE PRV_EMAIL IS NOT NULL   
            UNION     
          SELECT DISTINCT PRV_PHONE AS Id, TRIM(PRV_PHONE) AS Value,'PHONE' As Type FROM TRACKING.V_PROVIDERS WHERE PRV_PHONE IS NOT NULL
            UNION     
          SELECT DISTINCT PRV_LOCATION AS Id, TRIM(PRV_LOCATION) AS Value,'LOCATION' As Type FROM TRACKING.V_PROVIDERS WHERE PRV_LOCATION IS NOT NULL
            UNION     
          SELECT VLL_KEY AS Id, VLL_TYPE AS Value, VLL_LISTNAME AS Type FROM TRACKING.VALUELIST WHERE VLL_LISTNAME = 'TYPE'
        ORDER BY Type;                      
END GET_PROVIDER_FILTER;

PROCEDURE GET_PROVIDERSRECORDS(cvPROVIDERS OUT PROVIDERSCURSOR, searchKey IN VARCHAR2, sortColumn IN VARCHAR2, sortDirection IN VARCHAR2, pageIndex IN NUMBER, pageSize IN NUMBER,
  codes IN VARCHAR2, names IN VARCHAR2, locations IN VARCHAR2, contacts IN VARCHAR2, phones IN VARCHAR2, emails IN VARCHAR2, types IN VARCHAR2, totalRecord OUT NUMBER)
IS
totalPageSize NUMBER;
BEGIN
     SELECT COUNT(*) INTO totalRecord  FROM V_PROVIDERS             
     WHERE (searchKey IS NULL OR searchKey = '' OR (LOWER(PRV_CODE) LIKE LOWER('%' || searchKey || '%')) OR (LOWER(PRV_DESCRIPTION) LIKE LOWER('%' || searchKey || '%')) OR (LOWER(PRV_LOCATION) LIKE LOWER('%' || searchKey || '%')))
            AND (codes IS NULL OR codes = '' OR  LOWER(PRV_CODE) IN (SELECT LOWER(COLUMN_VALUE) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(codes))))
            AND (names IS NULL OR  names = '' OR LOWER(PRV_DESCRIPTION) IN (SELECT  LOWER(COLUMN_VALUE) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(names))))
            AND (locations IS NULL OR locations = '' OR LOWER(PRV_LOCATION) IN (SELECT LOWER(COLUMN_VALUE) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(locations))))
            AND (contacts IS NULL OR contacts = '' OR LOWER(PRV_CONTACT) IN (SELECT LOWER(COLUMN_VALUE) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(contacts))))
            AND (phones IS NULL OR phones = '' OR LOWER(PRV_PHONE) IN (SELECT LOWER(COLUMN_VALUE) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(phones))))
            AND (emails IS NULL OR emails = '' OR LOWER(PRV_EMAIL) IN (SELECT LOWER(COLUMN_VALUE) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(emails))))
            AND (types IS NULL OR types = '' OR LOWER(PRV_TYPE) IN (SELECT LOWER(COLUMN_VALUE) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(types))));
            
    IF pagesize=0 THEN
        totalPageSize:= totalRecord;
    ELSE
        totalPageSize:= pageSize;
    END IF;   


   OPEN cvPROVIDERS FOR
      SELECT A.PRV_KEY, A.PRV_CODE, A.PRV_DESCRIPTION, A.PRV_CODE||'-'||A.PRV_DESCRIPTION PRV_DETAIL, A.PRV_LOCATION, A.PRV_CONTACT, A.PRV_NOTES, A.PRV_MODIFIEDBY, A.PRV_MODIFIED, TRUNC(A.PRV_MODIFIED) AS PRV_SH_DATE,
             A.PRV_PHONE, A.PRV_EMAIL, A.PRV_ADDR1, A.PRV_ADDR2, A.PRV_STATE, A.PRV_CITY, A.PRV_ZIP, A.VLL_KEY_TYPE, A.PRV_TYPE, A.PRV_CONTACT_KEY, 0 as  PRV_EMP_COUNT, (SELECT COUNT(*) FROM COURSES where PRV_KEY= A.PRV_KEY ) as PRV_CRS_COUNT
      FROM V_PROVIDERS A
      WHERE (searchKey IS NULL OR searchKey = '' OR (LOWER(PRV_CODE) LIKE LOWER('%' || searchKey || '%')) OR (LOWER(PRV_DESCRIPTION) LIKE LOWER('%' || searchKey || '%')) OR (LOWER(PRV_LOCATION) LIKE LOWER('%' || searchKey || '%')))
            AND (codes IS NULL OR codes = '' OR  LOWER(PRV_CODE) IN (SELECT LOWER(COLUMN_VALUE) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(codes))))
            AND (names IS NULL OR  names = '' OR LOWER(PRV_DESCRIPTION) IN (SELECT  LOWER(COLUMN_VALUE) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(names))))
            AND (locations IS NULL OR locations = '' OR LOWER(PRV_LOCATION) IN (SELECT LOWER(COLUMN_VALUE) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(locations))))
            AND (contacts IS NULL OR contacts = '' OR LOWER(PRV_CONTACT) IN (SELECT LOWER(COLUMN_VALUE) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(contacts))))
            AND (phones IS NULL OR phones = '' OR LOWER(PRV_PHONE) IN (SELECT LOWER(COLUMN_VALUE) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(phones))))
            AND (emails IS NULL OR emails = '' OR LOWER(PRV_EMAIL) IN (SELECT LOWER(COLUMN_VALUE) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(emails))))
            AND (types IS NULL OR types = '' OR LOWER(PRV_TYPE) IN (SELECT LOWER(COLUMN_VALUE) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(types))))
      ORDER BY CASE WHEN sortDirection = 'asc' THEN
                     CASE WHEN sortColumn = 'code' THEN LOWER(NVL(TRIM(PRV_CODE), ' ')) WHEN sortColumn = 'name' THEN LOWER(NVL(TRIM(PRV_DESCRIPTION), ' ')) ELSE LOWER(NVL(TRIM(PRV_CODE), ' ')) END
               END ASC,
               CASE WHEN sortDirection = 'desc' THEN
                     CASE WHEN sortColumn = 'code' THEN LOWER(NVL(TRIM(PRV_CODE), ' ')) WHEN sortColumn = 'name' THEN LOWER(NVL(TRIM(PRV_DESCRIPTION), ' ')) END
               END DESC
     OFFSET (pageindex * totalPageSize) ROWS FETCH NEXT totalPageSize ROWS ONLY;
         
END GET_PROVIDERSRECORDS;

PROCEDURE GET_PROVIDERSRECORDS(cvPROVIDERS OUT PROVIDERSCURSOR)
IS BEGIN
   OPEN cvPROVIDERS FOR
                          SELECT A.PRV_KEY,
                                 A.PRV_CODE,
                              A.PRV_DESCRIPTION,
                              A.PRV_CODE||'-'||A.PRV_DESCRIPTION PRV_DETAIL,
                              A.PRV_LOCATION,
                              A.PRV_CONTACT,
                              A.PRV_NOTES,
                              A.PRV_MODIFIEDBY,
                              A.PRV_MODIFIED,
                              TRUNC(A.PRV_MODIFIED) AS PRV_SH_DATE,
                              A.PRV_PHONE,
                              A.PRV_EMAIL,
                              A.PRV_ADDR1,
                              A.PRV_ADDR2,
                              A.PRV_STATE,
                              A.PRV_CITY,
                              A.PRV_ZIP,
                              A.VLL_KEY_TYPE,
                              A.PRV_TYPE,
                              A.PRV_CONTACT_KEY,
                              0 as  PRV_EMP_COUNT,
                              (select count(*) from COURSES where PRV_KEY= A.PRV_KEY ) as PRV_CRS_COUNT
                       FROM V_PROVIDERS A
                       ORDER BY A.PRV_CODE ASC;
END GET_PROVIDERSRECORDS;

PROCEDURE GET_PROVIDERSR_BY_ID(cvPROVIDERS OUT PROVIDERSCURSOR,prvKey IN VARCHAR2)
IS BEGIN
   OPEN cvPROVIDERS FOR
                          SELECT A.PRV_KEY,
                                 A.PRV_CODE,
                              A.PRV_DESCRIPTION,
                              A.PRV_CODE||'-'||A.PRV_DESCRIPTION PRV_DETAIL,
                              A.PRV_LOCATION,
                              A.PRV_CONTACT,
                              A.PRV_NOTES,
                              --NVL(E.FIRST_NAME ||' '||E.LAST_NAME,A.PRV_MODIFIEDBY) As PRV_MODIFIEDBY,
                              A.PRV_MODIFIEDBY,
                              A.PRV_MODIFIED,
                              TRUNC(A.PRV_MODIFIED) AS PRV_SH_DATE,
                              A.PRV_PHONE,
                              A.PRV_EMAIL,
                              A.PRV_ADDR1,
                              A.PRV_ADDR2,
                              A.PRV_STATE,
                              A.PRV_CITY,
                              A.PRV_ZIP,
                              A.VLL_KEY_TYPE,
                              A.PRV_TYPE,
                              A.PRV_CONTACT_KEY,
                              (select count(*) from PROVIDERS_EMPLOYEES where PRV_KEY = A.PRV_KEY) as  PRV_EMP_COUNT,
                              (select count(*) from COURSES where PRV_KEY= A.PRV_KEY ) as PRV_CRS_COUNT
                       FROM TRACKING.V_PROVIDERS A                       
                       WHERE A.PRV_KEY=prvKey;
END GET_PROVIDERSR_BY_ID;


PROCEDURE GET_PROVIDERSR_BY_CODE(cvPROVIDERS OUT PROVIDERSCURSOR,prvCode IN VARCHAR2)
IS BEGIN
   OPEN cvPROVIDERS FOR
                          SELECT A.PRV_KEY,
                                 A.PRV_CODE,
                              A.PRV_DESCRIPTION,
                              A.PRV_CODE||'-'||A.PRV_DESCRIPTION PRV_DETAIL,
                              A.PRV_LOCATION,
                              A.PRV_CONTACT,
                              A.PRV_NOTES,
                              A.PRV_MODIFIEDBY,
                              A.PRV_MODIFIED,
                              TRUNC(A.PRV_MODIFIED) AS PRV_SH_DATE,
                              A.PRV_PHONE,
                              A.PRV_EMAIL,
                              A.PRV_ADDR1,
                              A.PRV_ADDR2,
                              A.PRV_STATE,
                              A.PRV_CITY,
                              A.PRV_ZIP,
                              A.VLL_KEY_TYPE,
                              A.PRV_TYPE,
                              A.PRV_CONTACT_KEY,
                              0 as  PRV_EMP_COUNT,
                              0 as PRV_CRS_COUNT
                       FROM V_PROVIDERS A
                       WHERE lower(A.PRV_CODE)=lower(prvCode);
END GET_PROVIDERSR_BY_CODE;


--UPDATE PROVICDERS DETAILS
PROCEDURE UPDATE_PROVIDERS_DETL(prvKey IN VARCHAR2,
                                  prvCode IN VARCHAR2,
                                prvDescription IN VARCHAR2,
                                prvLocation IN VARCHAR2,
                                prvAddr1 IN VARCHAR2,
                                prvAddr2 IN VARCHAR2,
                                prvCity IN VARCHAR2,
                                prvState IN VARCHAR2,
                                prvZip IN VARCHAR2,
                                prvPhone IN VARCHAR2,
                                prvContact IN VARCHAR2,
                                prvNotes IN VARCHAR2,
                                prvEmail IN VARCHAR2,
                                prvType IN VARCHAR2,
                                prvModifiedBy IN VARCHAR2,
                                PrvContactKey IN VARCHAR)
IS BEGIN

   UPDATE PROVIDERS
   SET PRV_CODE = prvCode,
          PRV_DESCRIPTION = prvDescription,
       PRV_LOCATION = prvLocation,
       PRV_ADDR1 = prvAddr1,
       PRV_ADDR2 = prvAddr2,
       PRV_CITY = prvCity,
       PRV_STATE = prvState,
       PRV_ZIP = prvZip,
       PRV_PHONE = prvPhone,
       PRV_CONTACT = prvContact,
       PRV_NOTES = prvNotes,
       PRV_EMAIL = prvEmail,
       PRV_TYPE = prvType,
       PRV_MODIFIEDBY = prvModifiedBy,
      PRV_CONTACT_KEY =PrvContactKey
   WHERE PRV_KEY = prvKey;
   COMMIT;

END UPDATE_PROVIDERS_DETL; 

PROCEDURE INSERT_PROVIDERS(prvCode IN VARCHAR2,
                                prvDescription IN VARCHAR2,
                                prvLocation IN VARCHAR2,
                                prvAddr1 IN VARCHAR2,
                                prvAddr2 IN VARCHAR2,
                                prvCity IN VARCHAR2,
                                prvState IN VARCHAR2,
                                prvZip IN VARCHAR2,
                                prvPhone IN VARCHAR2,
                                prvContact IN VARCHAR2,
                                prvNotes IN VARCHAR2,                                
                                prvEmail IN VARCHAR2,
                                prvType IN VARCHAR2,
                                prvCreatedBy IN VARCHAR2,
                                PrvContactKey IN VARCHAR)
IS BEGIN

   INSERT INTO PROVIDERS(PRV_CODE       
   ,PRV_DESCRIPTION
   ,PRV_LOCATION   
   ,PRV_ADDR1      
   ,PRV_ADDR2      
   ,PRV_CITY       
   ,PRV_STATE      
   ,PRV_ZIP        
   ,PRV_PHONE      
   ,PRV_CONTACT    
   ,PRV_NOTES  
   ,PRV_EMAIL
   ,PRV_TYPE
   ,PRV_CREATEDBY
   ,PRV_MODIFIEDBY
   ,PRV_CONTACT_KEY
   )
   VALUES(
   prvCode,
   prvDescription,
   prvLocation,
   prvAddr1,
   prvAddr2,
   prvCity,
   prvState,
   prvZip,
   prvPhone,
   prvContact,
   prvNotes,   
   prvEmail,
   prvType,
   prvCreatedBy,
   prvCreatedBy,
   PrvContactKey
   );   
   COMMIT;

END INSERT_PROVIDERS;

PROCEDURE DELETE_PROVIDERS(prvKey IN VARCHAR2)

IS BEGIN

   INSERT INTO REC_PROVIDERS
   (PRV_KEY        
    ,PRV_CODE       
    ,PRV_DESCRIPTION
    ,PRV_LOCATION   
    ,PRV_ADDR1      
    ,PRV_ADDR2      
    ,PRV_CITY       
    ,PRV_STATE      
    ,PRV_ZIP        
    ,PRV_PHONE      
    ,PRV_CONTACT    
    ,PRV_NOTES      
    ,PRV_CREATED    
    ,PRV_CREATEDBY  
    ,PRV_MODIFIED   
    ,PRV_MODIFIEDBY 
    ,PRV_EMAIL      
    ,PRV_TYPE)
    (SELECT PRV_KEY        
    ,PRV_CODE       
    ,PRV_DESCRIPTION
    ,PRV_LOCATION   
    ,PRV_ADDR1      
    ,PRV_ADDR2      
    ,PRV_CITY       
    ,PRV_STATE      
    ,PRV_ZIP        
    ,PRV_PHONE      
    ,PRV_CONTACT    
    ,PRV_NOTES      
    ,PRV_CREATED    
    ,PRV_CREATEDBY  
    ,PRV_MODIFIED   
    ,PRV_MODIFIEDBY 
    ,PRV_EMAIL      
    ,PRV_TYPE
   FROM PROVIDERS
   WHERE PRV_KEY=prvKey);
   COMMIT;

   DELETE FROM PROVIDERS
   WHERE PRV_KEY=prvKey;
   COMMIT;

END DELETE_PROVIDERS;  


PROCEDURE GET_COURSES(prvKey IN VARCHAR2, cvCrsList OUT ListCrsCursor)
    IS BEGIN
    OPEN cvCrsList FOR
         SELECT CRS_KEY,
                 CRS_CODE,
                CRS_DESCRIPTION,
                CRS_CODE || ' - ' || CRS_DESCRIPTION AS COURSE,
                CRS_DETAILS,
                ANX_KEY,
                ANX_NO,
                DEP_KEY,
                DEP_DESCRIPTION,
                ANX_NO || ' / ' || DEP_DESCRIPTION AS ANNEX,
                PRV_KEY,
                PRV_DESCRIPTION,
                VLL_KEY_FREQ,
                VLL_KEY_CLASSIFICATION,
                CRS_FREQUENCY,
                CRS_ARCHIVE,
                CRS_ATTACHMENTS,
                CRS_CLASSIFICATION,
                PRV_TYPE,
                FIL_KEY,
                PRV_CONTACT,
                PRV_PHONE,
                 PRV_EMAIL,
                 PRV_LOCATION,
                 PRV_ADDR1,
                 PRV_ADDR2,
                 PRV_CITY,
                 PRV_STATE,
                 PRV_ZIP,
             CRS_ALTERNATES,
             ACK_MATERIAL_ID
         FROM TRACKING.V_COURSES a
           WHERE PRV_KEY = prvKey
        -- WHERE crs_archive='N'
         ORDER BY ANX_NO, DEP_DESCRIPTION,CRS_CODE;
END get_Courses;


PROCEDURE GET_TRAINING_PROVIDER(PTRNPROVCURSOR OUT TRNPROVCURSOR, PCRSKEY IN VARCHAR2)
  IS
  BEGIN
  OPEN PTRNPROVCURSOR FOR
select p.prv_key, pt.trn_key, P.PRV_CODE, coalesce( p.prv_description,'NOT AVAILABLE')
||decode(ptr_archive, 'Y',' (ARCHIVED)', '') as  provider,
 P.PRV_CODE||'-'||P.PRV_DESCRIPTION||decode(ptr_archive, 'Y',' (ARCHIVED)', '') PRV_DETAIL, ptr_archive from providers_training pt, providers p
where p.prv_key = pt.prv_key and ptr_archive <> 'Y'
AND PT.TRN_KEY = PCRSKEY;

  END GET_TRAINING_PROVIDER;    

PROCEDURE INSERT_TRAIN_PROVIDER(PTRNKEY IN VARCHAR2, PPRVKEY IN VARCHAR2)
IS
PRVCT INT;
PROV VARCHAR2(30);
BEGIN

PROV := PPRVKEY;
IF PPRVKEY LIKE '%ADD%' THEN
SELECT SUBSTR(PPRVKEY, 0,INSTR(PPRVKEY,'-',1)-1 ) INTO PROV FROM DUAL;
END IF;

SELECT COUNT(*) INTO PRVCT FROM TRACKING.PROVIDERS_TRAINING WHERE
PRV_KEY =PROV AND TRN_KEY = PTRNKEY;

IF PRVCT = 0 THEN
INSERT INTO TRACKING.PROVIDERS_TRAINING(PRV_KEY, TRN_KEY)
VALUES(PROV, PTRNKEY);
END IF;

commit;

END INSERT_TRAIN_PROVIDER;   

----------------------------------
PROCEDURE DELETE_ARCHIVE_TRN_PROV(PTRNKEY IN VARCHAR2, PPRVKEY IN VARCHAR2, PMSG OUT VARCHAR2)
IS
PROV VARCHAR2(30);
TRNCT INT;
BEGIN

SELECT SUBSTR(PPRVKEY, 0,INSTR(PPRVKEY,'-',1)-1 ) INTO PROV FROM DUAL;

SELECT COUNT(*) INTO TRNCT FROM TRACKING.V_EMP_TRAINING_RECORDS WHERE PRV_KEY = PROV and CRS_KEY = PTRNKEY;

IF PPRVKEY LIKE '%DEL%' THEN
    IF TRNCT < 1 THEN 
DELETE FROM TRACKING.PROVIDERS_TRAINING WHERE
PRV_KEY = PROV AND TRN_KEY = PTRNKEY;
PMSG := 'DELETED';
ELSE
PMSG:= 'HAS RECORDS' ;
 END IF;
ELSIF PPRVKEY LIKE '%ARC%' THEN
UPDATE TRACKING.PROVIDERS_TRAINING SET PTR_ARCHIVE = 'Y', PTR_ARCHIVED = SYSDATE
WHERE PRV_KEY = PROV AND TRN_KEY = PTRNKEY;
PMSG :='ARCHIVED';
END IF;
COMMIT;

END DELETE_ARCHIVE_TRN_PROV;


-------------------------------PROVIDER EMPLOYEES PROCEDURE STRAT------------------------------------------------

PROCEDURE get_EmployeeForProvider(emplId IN VARCHAR2, cvProviderEmployees OUT providerEmployeeCursor)
IS BEGIN
   OPEN cvProviderEmployees FOR

    SELECT  
        '' AS PRV_KEY,
        E.EMPL_ID,
        E.FIRST_NAME,
        E.LAST_NAME,
        E.EMAIL,
        E.PHONE_NUMBER,
        E.ANNEX_KEY,
        E.DEP_KEY,
        A.ANX_NO || ' - ' || A.ANX_DESCRIPTION AS ANNEX,
        D.ANX_NO || ' - ' || D.DEP_DESCRIPTION AS DEPARTMENT,
        A.ANX_DESCRIPTION as ANNEXDESC,
        P.PLC_KEY,
        P.PLC_DESCRIPTION, 
        E.STATUS,
        E.REGISTRATION_DT AS CREATED,
        E.EMPL_ID AS CreatedBy
        FROM EPORTAL.EMPLOYEES E 
            INNER JOIN EPORTAL.ANNEX A ON  A.ANX_KEY = E.ANNEX_KEY
            INNER JOIN EPORTAL.ANNEX_DEPARTMENT D ON  D.DEP_KEY = E.DEP_KEY
            LEFT JOIN TRACKING.PLC P ON E.JOB_POSITION = P.PLC_KEY
        WHERE E.EMPL_ID = emplId;

END get_EmployeeForProvider;

PROCEDURE get_ProviderEmployees(prvKey IN VARCHAR2, cvProviderEmployees OUT providerEmployeeCursor)
IS BEGIN
   OPEN cvProviderEmployees FOR

    SELECT 
        PE.PRV_KEY,
        PE.EMPL_ID,
        E.FIRST_NAME,
        E.LAST_NAME,
        E.EMAIL,
        E.PHONE_NUMBER,
        E.ANNEX_KEY,
        E.DEP_KEY,
        A.ANX_NO || ' - ' || A.ANX_DESCRIPTION AS ANNEX,
        D.ANX_NO || ' - ' || D.DEP_DESCRIPTION AS DEPARTMENT,
        A.ANX_DESCRIPTION as ANNEXDESC,
        P.PLC_KEY,
        P.PLC_DESCRIPTION, 
        E.STATUS,
        E.REGISTRATION_DT AS CREATED,
        E.EMPL_ID AS CreatedBy
        FROM TRACKING.PROVIDERS_EMPLOYEES PE 
            INNER JOIN EPORTAL.EMPLOYEES E ON PE.EMPL_ID = E.EMPL_ID 
            INNER JOIN EPORTAL.ANNEX A ON  A.ANX_KEY = E.ANNEX_KEY
            INNER JOIN EPORTAL.ANNEX_DEPARTMENT D ON  D.DEP_KEY = E.DEP_KEY
            LEFT JOIN TRACKING.PLC P ON E.JOB_POSITION = P.PLC_KEY
        WHERE PE.PRV_KEY=prvKey;

END get_ProviderEmployees;

PROCEDURE get_ProviderEmployees(prvKey IN VARCHAR2, emplID IN VARCHAR2, cvProviderEmployees OUT providerEmployeeCursor)
IS BEGIN
   OPEN cvProviderEmployees FOR

    SELECT  
        PE.PRV_KEY,
        PE.EMPL_ID,
        E.FIRST_NAME,
        E.LAST_NAME,
        E.EMAIL,
        E.PHONE_NUMBER,
        E.ANNEX_KEY,
        E.DEP_KEY,
        A.ANX_NO || ' - ' || A.ANX_DESCRIPTION AS ANNEX,
        D.ANX_NO || ' - ' || D.DEP_DESCRIPTION AS DEPARTMENT,
        A.ANX_DESCRIPTION as ANNEXDESC,
        P.PLC_KEY,
        P.PLC_DESCRIPTION, 
        E.STATUS,
        E.REGISTRATION_DT AS CREATED,
        E.EMPL_ID AS CreatedBy
        FROM TRACKING.PROVIDERS_EMPLOYEES PE 
            INNER JOIN EPORTAL.EMPLOYEES E ON PE.EMPL_ID = E.EMPL_ID 
            INNER JOIN EPORTAL.ANNEX A ON  A.ANX_KEY = E.ANNEX_KEY
            INNER JOIN EPORTAL.ANNEX_DEPARTMENT D ON  D.DEP_KEY = E.DEP_KEY
            LEFT JOIN TRACKING.PLC P ON E.JOB_POSITION = P.PLC_KEY
    WHERE PE.PRV_KEY = prvKey and PE.EMPL_ID = emplID;

END get_ProviderEmployees;

PROCEDURE insert_EmployeeToProvider(prvKey IN VARCHAR2, emplID IN VARCHAR2, createdBy IN VARCHAR2, created IN DATE)
IS BEGIN
   INSERT INTO TRACKING.PROVIDERS_EMPLOYEES (PRV_KEY, EMPL_ID, CREATEDBY, CREATED)
   VALUES (prvKey, emplID, createdBy, created);
   COMMIT;
END insert_EmployeeToProvider;   


PROCEDURE delete_EmployeeFromProvider(prvKey IN VARCHAR2, emplId IN VARCHAR2)
IS
BEGIN
   DELETE FROM TRACKING.PROVIDERS_EMPLOYEES
   WHERE PRV_KEY = prvKey AND (emplId IS NULL OR emplId = ''  OR EMPL_ID IN (select * FROM TABLE (Common_Utilities.GET_TABLE_COMMASEPRATEDVALUE(emplId))));  
   COMMIT;
END delete_EmployeeFromProvider;

PROCEDURE delete_EmployeeFromProvider(prvKey IN VARCHAR2)
IS BEGIN
   DELETE FROM TRACKING.PROVIDERS_EMPLOYEES
   WHERE PRV_KEY = prvKey;  
   COMMIT;
END delete_EmployeeFromProvider;  


   -------------------------------COURSE_PROVIDER PROCEDURE END------------------------------------------------

END PROVIDERS_UTILITIES;