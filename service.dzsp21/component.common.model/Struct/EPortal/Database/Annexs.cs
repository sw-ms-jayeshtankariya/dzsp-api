namespace component.common.model.Struct.EPortal.Database
{
    public struct Annexs
    {
        public class Parameters
        {
            public const string ANX_REF_CURSOR = "cvANX";
        }
        public class SearchKeys
        {

        }
        public class DBColumns
        {
            public const string ANX_KEY = "ANX_KEY";
            public const string ANX_NO = "ANX_NO";
            public const string ANX_DESCRIPTION = "ANX_DESCRIPTION";
            public const string ANNEXS = "ANNEXS";
        }

        public class Field
        {
            public const string ANNEXID = "AnnexId";
        }

        public struct StoredProcedures
        {
            public const string GET_ANNEXES = "EPORTAL.ANNEX_UTILITIES.GET_ANNEXES";
        }
    }
}
