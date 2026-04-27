create or replace PACKAGE                                              PROVIDERS_UTILITIES AS
/******************************************************************************
   NAME:       PROVIDERS_UTILITIES
   PURPOSE:

   REVISIONS:
   Ver        Date        Author           Description
   ---------  ----------  ---------------  ------------------------------------
   1.0        11/24/2008             1. Created this package.
******************************************************************************/

  TYPE PROVIDERSRECORDS IS RECORD
  (
  providers_key V_PROVIDERS.PRV_KEY%TYPE,
  providers_code V_PROVIDERS.PRV_CODE%TYPE,
  providers_desc V_PROVIDERS.PRV_DESCRIPTION%TYPE,
  providers_loc V_PROVIDERS.PRV_LOCATION%TYPE,
  providers_poc V_PROVIDERS.PRV_CONTACT%TYPE,
  providers_notes V_PROVIDERS.PRV_NOTES%TYPE,
  providers_modby V_PROVIDERS.PRV_MODIFIEDBY%TYPE,
  providers_modified V_PROVIDERS.PRV_MODIFIED%TYPE,
  providers_sh_modified V_PROVIDERS.PRV_MODIFIED%TYPE,
  providers_phone V_PROVIDERS.PRV_PHONE%TYPE,
  providers_email V_PROVIDERS.PRV_EMAIL%TYPE,
  providers_addr1 V_PROVIDERS.PRV_ADDR1%TYPE,
  providers_addr2 V_PROVIDERS.PRV_ADDR2%TYPE,
  providers_state V_PROVIDERS.PRV_STATE%TYPE,
  providers_city V_PROVIDERS.PRV_CITY%TYPE,
  providers_zip V_PROVIDERS.PRV_ZIP%TYPE,
  providers_key_type V_PROVIDERS.VLL_KEY_TYPE%TYPE,
  providers_type V_PROVIDERS.PRV_TYPE%TYPE,
  PRVDETL VARCHAR2(50),
  providers_contact_key  V_PROVIDERS.PRV_CONTACT_KEY%TYPE,
  PRV_CRS_COUNT NUMBER,
  PRV_EMP_COUNT NUMBER
  );

  TYPE PROVIDERSCURSOR IS REF CURSOR RETURN PROVIDERSRECORDS;

  PROCEDURE GET_PROVIDERSRECORDS(cvPROVIDERS OUT PROVIDERSCURSOR);
  
  PROCEDURE GET_PROVIDERSRECORDS(cvPROVIDERS OUT PROVIDERSCURSOR, searchKey IN VARCHAR2, sortColumn IN VARCHAR2, sortDirection IN VARCHAR2, pageIndex IN NUMBER, pageSize IN NUMBER,
  codes IN VARCHAR2, names IN VARCHAR2, locations IN VARCHAR2, contacts IN VARCHAR2, phones IN VARCHAR2, emails IN VARCHAR2, types IN VARCHAR2, totalRecord OUT NUMBER);
  
  TYPE ProviderFilter IS REF CURSOR;
  PROCEDURE GET_PROVIDER_FILTER(cvProviderFilter OUT ProviderFilter); 
  
/*** GET_PROVIDERSR_BY_ID START ******************************************************/
 PROCEDURE GET_PROVIDERSR_BY_ID(cvPROVIDERS OUT PROVIDERSCURSOR,prvKey IN VARCHAR2);
/*** GET_PROVIDERSR_BY_ID START ******************************************************/

/*** GET_PROVIDERSR_BY_CODE START ******************************************************/
 PROCEDURE GET_PROVIDERSR_BY_CODE(cvPROVIDERS OUT PROVIDERSCURSOR,prvCode IN VARCHAR2);
/*** GET_PROVIDERSR_BY_CODE END******************************************************/
--updating providers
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
                                PrvContactKey IN VARCHAR);

--inserting new providers    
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
                           PrvContactKey IN VARCHAR);

--deleting providers
PROCEDURE DELETE_PROVIDERS(prvKey IN VARCHAR2);



TYPE CrsListRecord IS RECORD(
fcrsKey     TRACKING.V_COURSES.CRS_KEY%TYPE,
fcrsCode TRACKING.V_COURSES.CRS_CODE%TYPE,
fcrsDesc TRACKING.V_COURSES.CRS_DESCRIPTION%TYPE,
fcrs     VARCHAR2(250),
fcrsDetl TRACKING.V_COURSES.CRS_DETAILS%TYPE,
fanxKey    TRACKING.V_COURSES.ANX_KEY%TYPE,
fanxNo     TRACKING.V_COURSES.ANX_NO%TYPE,
fdepKey  TRACKING.V_COURSES.DEP_KEY%TYPE,
fdepDesc TRACKING.V_COURSES.DEP_DESCRIPTION%TYPE,
fanxDep  VARCHAR2(200),
fprvKey     TRACKING.V_COURSES.PRV_KEY%TYPE,
fprvDesc TRACKING.V_COURSES.PRV_DESCRIPTION%TYPE,
fvalFreq TRACKING.V_COURSES.VLL_KEY_FREQ%TYPE,
fcrsFreq TRACKING.V_COURSES.CRS_FREQUENCY%TYPE,
fvalClassKey TRACKING.V_COURSES.VLL_KEY_CLASSIFICATION%TYPE,
fcrsClassification TRACKING.V_COURSES.CRS_CLASSIFICATION%TYPE,
fcrsArch TRACKING.V_COURSES.CRS_ARCHIVE%TYPE,
fcrsAtt     TRACKING.V_COURSES.CRS_ATTACHMENTS%TYPE,
fprvInt     TRACKING.V_COURSES.PRV_TYPE%TYPE,
ffilKey  TRACKING.V_COURSES.FIL_KEY%TYPE,
fcontact TRACKING.V_COURSES.PRV_CONTACT%TYPE,
fphone TRACKING.V_COURSES.PRV_PHONE%TYPE,
femail TRACKING.V_COURSES.PRV_EMAIL%TYPE,
floc TRACKING.V_COURSES.PRV_LOCATION%TYPE,
faddr1 TRACKING.V_COURSES.PRV_ADDR1%TYPE,
faddr2 TRACKING.V_COURSES.PRV_ADDR2%TYPE,
fcity TRACKING.V_COURSES.PRV_CITY%TYPE,
fstate TRACKING.V_COURSES.PRV_STATE%TYPE,
fzip TRACKING.V_COURSES.PRV_ZIP%TYPE,
fparent TRACKING.V_COURSES.CRS_ALTERNATES%TYPE,
fackmaterialid TRACKING.V_COURSES.ACK_MATERIAL_ID%TYPE
);

TYPE ListCrsCursor IS REF CURSOR RETURN CrsListRecord;
PROCEDURE GET_COURSES(prvKey IN VARCHAR2, cvCrsList OUT ListCrsCursor);

TYPE TRNPROVCURSOR IS REF CURSOR;
PROCEDURE GET_TRAINING_PROVIDER(PTRNPROVCURSOR OUT TRNPROVCURSOR, PCRSKEY IN VARCHAR2);
PROCEDURE INSERT_TRAIN_PROVIDER(PTRNKEY IN VARCHAR2, PPRVKEY IN VARCHAR2);

PROCEDURE DELETE_ARCHIVE_TRN_PROV(PTRNKEY IN VARCHAR2, PPRVKEY IN VARCHAR2, PMSG OUT VARCHAR2);

 
 -------------------------------PROVIDER EMPLOYEES PROCEDURE STRAT------------------------------------------------
 
TYPE ProviderEmployeesRecord IS RECORD(
    prvKey  TRACKING.PROVIDERS_EMPLOYEES.PRV_KEY%TYPE,
    emplId  TRACKING.PROVIDERS_EMPLOYEES.EMPL_ID%TYPE,
    fname   EPORTAL.EMPLOYEES.FIRST_NAME%TYPE,
    lname   EPORTAL.EMPLOYEES.LAST_NAME%TYPE,
    email   EPORTAL.EMPLOYEES.EMAIL%TYPE,
    phoneno EPORTAL.EMPLOYEES.PHONE_NUMBER%TYPE,
    annxkey EPORTAL.EMPLOYEES.ANNEX_KEY%TYPE,
    depkey  EPORTAL.EMPLOYEES.DEP_KEY%TYPE,
    annex VARCHAR2(100),
    department  VARCHAR2(100),
    annexdesc  VARCHAR2(200),
    plcKey  TRACKING.PLC.PLC_KEY%TYPE,
    plcName TRACKING.PLC.PLC_DESCRIPTION%TYPE,
    status EPORTAL.EMPLOYEES.STATUS%TYPE,
    Created   PROVIDERS_EMPLOYEES.CREATED%TYPE,
    CreatedBy   PROVIDERS_EMPLOYEES.CREATEDBY%TYPE
);

TYPE providerEmployeeCursor IS REF CURSOR RETURN ProviderEmployeesRecord;

PROCEDURE get_EmployeeForProvider(emplId IN VARCHAR2, cvProviderEmployees OUT providerEmployeeCursor);
PROCEDURE get_ProviderEmployees(prvKey IN VARCHAR2, cvProviderEmployees OUT providerEmployeeCursor);
PROCEDURE get_ProviderEmployees(prvKey IN VARCHAR2, emplID IN VARCHAR2, cvProviderEmployees OUT providerEmployeeCursor);
PROCEDURE insert_EmployeeToProvider(prvKey IN VARCHAR2, emplID IN VARCHAR2, createdBy IN VARCHAR2, created IN DATE);
PROCEDURE delete_EmployeeFromProvider(prvKey IN VARCHAR2);
PROCEDURE delete_EmployeeFromProvider(prvKey IN VARCHAR2, emplId IN VARCHAR2);
 
 --------------------------------PROVIDER EMPLOYEES PROCEDURE END--------------------------------------------

END PROVIDERS_UTILITIES;