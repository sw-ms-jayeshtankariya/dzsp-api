namespace component.common.model.Struct.MyTraining.Database
{
    public struct Providers
    {
        public class Filters
        {
            public const string CODES = "codes";
            public const string NAMES = "names";
            public const string LOCATIONS = "locations";
            public const string CONTACTS = "contacts";
            public const string PHONES = "phones";
            public const string EMAILS = "emails";
            public const string TYPES = "types";
        }
        public class Parameters
        {
            public const string ID = "prvKey";
            public const string CODE = "prvCode";
            public const string NAME = "prvDescription";
            public const string CONTACT_ID = "PrvContactKey";
            public const string CONTACT = "prvContact";
            public const string PHONE = "prvPhone";
            public const string EMAIL = "prvEmail";
            public const string TYPE = "prvType";
            public const string ADDRESS_LINE_1 = "prvAddr1";
            public const string ADDRESS_LINE_2 = "prvAddr2";
            public const string CITY = "prvCity";
            public const string STATE = "prvState";
            public const string ZIP_CODE = "prvZip";
            public const string LOCATION = "prvLocation";
            public const string NOTES = "prvNotes";
            public const string CREATED_BY = "prvCreatedBy";
            public const string MODIFIED_BY = "prvModifiedBy";

            public const string PROVIDERS_REF_CURSOR = "cvPROVIDERS";
            public const string PROVIDERS_FILTERS_REF_CURSOR = "cvProviderFilter";
            public const string COURSES_REF_CURSOR = "cvCrsList";
            public const string PROVIDER_EMPLOYEES_REF_CURSOR = "cvProviderEmployees";

            public const string EMPLOYEE_ID = "emplID";
            public const string EMPLOYEE_CREATED_BY = "createdBy";
            public const string EMPLOYEE_CREATED = "created";
        }
        public class Columns
        {
            public const string ID = "PRV_KEY";
            public const string CODE = "PRV_CODE";
            public const string NAME = "PRV_DESCRIPTION";
            public const string CONTACT_ID = "PRV_CONTACT_KEY";
            public const string CONTACT = "PRV_CONTACT";
            public const string PHONE = "PRV_PHONE";
            public const string EMAIL = "PRV_EMAIL";
            public const string TYPE_ID = "VLL_KEY_TYPE";
            public const string TYPE = "PRV_TYPE";
            public const string ADDRESS_LINE_1 = "PRV_ADDR1";
            public const string ADDRESS_LINE_2 = "PRV_ADDR2";
            public const string CITY = "PRV_CITY";
            public const string STATE = "PRV_STATE";
            public const string ZIP_CODE = "PRV_ZIP";
            public const string LOCATION = "PRV_LOCATION";
            public const string COURSES = "PRV_CRS_COUNT";
            public const string EMPLOYEES = "PRV_EMP_COUNT";
            public const string LAST_MODIFIED_BY = "PRV_MODIFIEDBY";
            public const string LAST_MODIFIED_ON = "PRV_MODIFIED";
            public const string NOTES = "PRV_NOTES";

            public const string PROVIDER_ID = "PRV_KEY";
            public const string EMPLOYEE_ID = "EMPL_ID";
            public const string EMPLOYEE_FIRST_NAME = "FIRST_NAME";
            public const string EMPLOYEE_LAST_NAME = "LAST_NAME";
            public const string EMPLOYEE_EMAIL = "EMAIL";
            public const string EMPLOYEE_PHONE = "PHONE_NUMBER";
            public const string EMPLOYEE_ANNEX = "ANNEX";
            public const string EMPLOYEE_ANNEX_DESC = "ANNEXDESC";
            public const string EMPLOYEE_DEPARTMENT = "DEPARTMENT";
            public const string EMPLOYEE_PLC = "PLC_DESCRIPTION";
            public const string EMPLOYEE_STATUS = "STATUS";
        }
        public class Fields
        {

            public const string ID = "Id";
            public const string CODE = "Code";
            public const string NAME = "Name";
            public const string CONTACT = "Contact";
            public const string PHONE = "Phone";
            public const string EMAIL = "Email";
            public const string TYPE = "Type";
            public const string ADDRESS_LINE_1 = "AddressLine1";
            public const string ADDRESS_LINE_2 = "AddressLine2";
            public const string CITY = "City";
            public const string STATE = "State";
            public const string ZIP_CODE = "ZipCode";
            public const string LOCATION = "Location";
            public const string COURCES = "Cources";
            public const string EMPLOYEES = "Employees";
            public const string LAST_MODIFIED_BY = "LastModifiedBy";
            public const string LAST_MODIFIED_ON = "LastModifiedOn";
            public const string NOTES = "Notes";

            public const string PROVIDER_EMPLOYEE_ID = "ProviderEmployeeId";
            public const string PROVIDER_ID = "ProviderId";
            public const string EMPLOYEE_ID = "EmployeeId";

            public const string FIRST_NAME = "FirstName";
            public const string LAST_NAME = "LastName";
        }
        public struct StoredProcedures
        {
            public const string SP_CREATE_PROVIDER = "Tracking.PROVIDERS_UTILITIES.INSERT_PROVIDERS";
            public const string SP_UPDATE_PROVIDER = "Tracking.PROVIDERS_UTILITIES.UPDATE_PROVIDERS_DETL";
            public const string SP_GET_PROVIDERS = "Tracking.PROVIDERS_UTILITIES.GET_PROVIDERSRECORDS";
            public const string SP_GET_PROVIDER_BY_ID = "TRACKING.PROVIDERS_UTILITIES.GET_PROVIDERSR_BY_ID";
            public const string SP_GET_PROVIDER_BY_CODE = "TRACKING.PROVIDERS_UTILITIES.GET_PROVIDERSR_BY_CODE";
            public const string SP_DELETE_PROVIDER = "Tracking.PROVIDERS_UTILITIES.DELETE_PROVIDERS";
            public const string SP_GET_PROVIDER_COURSES = "Tracking.PROVIDERS_UTILITIES.GET_COURSES";
            public const string SP_CREATE_PROVIDER_EMPLOYEE = "Tracking.PROVIDERS_UTILITIES.insert_EmployeeToProvider";//(prvKey IN VARCHAR2, emplID IN VARCHAR2)
            public const string SP_GET_PROVIDER_EMPLOYEES = "Tracking.PROVIDERS_UTILITIES.get_ProviderEmployees";
            public const string SP_DELETE_PROVIDER_EMPLOYEES = "Tracking.PROVIDERS_UTILITIES.delete_EmployeeFromProvider";//(prvKey IN VARCHAR2, emplID IN VARCHAR2)
            public const string SP_GET_EMPLOYEE_FOR_PROVIDER = "Tracking.PROVIDERS_UTILITIES.get_EmployeeForProvider";
            public const string SP_GET_PROVIDERS_FILTERS = "Tracking.PROVIDERS_UTILITIES.GET_PROVIDER_FILTER";
        }
    }
}
