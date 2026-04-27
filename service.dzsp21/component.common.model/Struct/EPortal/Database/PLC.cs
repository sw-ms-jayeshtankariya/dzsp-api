namespace component.common.model.Struct.EPortal.Database
{
    public struct PLC
    {
        public class Parameters
        {
            public const string PLC_REF_CURSOR = "cvPLC";
        }
        public class SearchKeys
        {

        }
        public class DBColumns
        {
            public const string ID = "PLC_KEY";
            public const string CODE = "PLC_CODE";
            public const string NAME = "PLC_DESCRIPTION";
            public const string JOB_DESCRIPTION = "JOB_DESCRIPTION";
            public const string ANNEX_ID = "ANX_KEY";
            public const string ANNEX_NO = "ANX_NO";
            public const string ANNEX_NAME = "ANX_DESCRIPTION";
            public const string DEPARTMENT_ID = "DEP_KEY";
            public const string DEPARTMENT_NAME = "DEP_DESCRIPTION";
        }

        public class FIELD
        {
            public const string PLC_ID = "PLCId";
        }

        public struct StoredProcedures
        {
            public const string SP_GET_PLCS = "eportal.PLC_UTILITIES.GET_PLC";
            public const string SP_GET_PLCS_BY_DEPT = "eportal.PLC_UTILITIES.GET_PLC";
        }
    }
}
