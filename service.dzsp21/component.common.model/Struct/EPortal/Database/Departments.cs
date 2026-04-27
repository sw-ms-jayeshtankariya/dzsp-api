namespace component.common.model.Struct.EPortal.Database
{
    public struct Departments
    {
        public class Parameters
        {
            public const string ANXDEP_REF_CURSOR = "cvAnxDep";
        }
        public class SearchKeys
        {

        }
        public class DBColumns
        {
            public const string ANX_KEY = "ANX_KEY";
            public const string ANX_NO = "ANX_NO";
            public const string ANX_DESCRIPTION = "ANX_DESCRIPTION";
            public const string DEP_KEY = "DEP_KEY";
            public const string DEP_DESCRIPTION = "DEP_DESCRIPTION";
            public const string ANX_DEP = "ANX_DEP";
            public const string DEP_ACTIVE = "ACTIVE";
            public const string DEP_CRN = "DEP_ACRN";
        }

        public class FIELD
        {
            public const string DEPARTMENT_ID = "DepartmentId";
        }

        public struct StoredProcedures
        {
            public const string GET_DEPARTMENTS = "EPORTAL.ANNEX_UTILITIES.GET_ANXDEPT";
        }
    }
}
