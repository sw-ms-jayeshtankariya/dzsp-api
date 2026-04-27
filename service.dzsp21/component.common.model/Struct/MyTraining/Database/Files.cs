
namespace component.common.model.Struct.MyTraining.Database
{
    public struct Files
    {
        public class Parameters
        {
            public const string SCHEDULE_ID = "pCSCKEY";
            public const string FILE_NAME = "pfilName";
            public const string FILE_SIZE = "pfilSize";
            public const string FILE_TYPE = "pfilType";
            public const string FILE_PATH = "pfilPath";
            public const string FILE_NEW_PATH = "pnewFilPath";

            public const string FILE_ID = "pFilKey";
            public const string FILE_CATEGORY = "pCategory";

            public const string FILE_REF_CURSOR = "pfilesCursor";
        }

        public class Columns
        {
            public const string FILE_ID = "FIL_KEY";
            public const string FILE_NAME = "FIL_NAME";
            public const string FILE_TYPE = "FIL_TYPE";
            public const string FILE_SIZE = "FIL_SIZE";
            public const string FILE_PATH = "FIL_PATH";
        }
        public class Fields
        {
            public const string FILE_ID = "FileId";
            public const string FILE_NAME = "FileName";
            public const string FILE_TYPE = "FileType";
            public const string FILE_SIZE = "FileSize";
            public const string FILE_PATH = "FilePath";
            public const string FILE_UNIQUE_NAME = "FileUniqueName";
            public const string FILE_INFO = "FileInfo";
        }
        public struct StoredProcedures
        {
            public const string SP_DELETE_MATERIAL = "tracking.Common_Utilities.delete_file";//(pFilKey IN VARCHAR2, pCategory IN VARCHAR2)
        }
    }
}
