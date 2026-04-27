namespace component.common.model.Struct.MyTraining.Database
{
    public struct Material
    {
        public class Parameters
        {
            public const string PCRS_ID = "PCRSKEY";

            public const string ID = "matkey";
            public const string NAME = "pMATName";
            public const string TYPE = "pMATType";
            public const string SIZE = "pMATSize";
            public const string DESCRIPTION = "pdesc";
            public const string OBJ_ID = "POBJKEY";
            public const string PATH = "pMATPath";
            public const string URL = "purl";
            public const string CREATED_BY = "MAT_CREATEDBY";
            public const string CREATED = "MAT_CREATED";
            public const string MODIFIED_BY = "MAT_MODIFIEDBY";
            public const string MODIFIED = "MAT_MODIFIED";
            public const string PLC_ONLY = "pmatPlc";

            public const string MATERIAL_REF_CURSOR = "PTRAINMATERIAL";
        }
        public class Columns
        {
            public const string FILE_ID = "MAT_KEY";
            public const string FILE_NAME = "MAT_NAME";
            public const string FILE_TYPE = "MAT_TYPE";
            public const string FILE_SIZE = "MAT_SIZE";
            public const string DESCRIPTION = "MAT_DESCRIPTION";
            public const string OBJ_ID = "ObjId";
            public const string FILE_PATH = "MAT_PATH";
            public const string FILE_URL = "MAT_URL";
            public const string CREATED_BY = "MAT_CREATEDBY";
            public const string CREATED = "MAT_CREATED";
            public const string MODIFIED_BY = "MAT_MODIFIEDBY";
            public const string MODIFIED = "MAT_MODIFIED";
            public const string PLC_ONLY = "MAT_PLC";
        }
        public class Fields
        {
            public const string DESCRIPTION = "Description";
            public const string COURSE_ID = "CourseId";
            public const string FILE_URL = "FileUrl";
            public const string CREATED_BY = "CreatedBy";
            public const string CREATED = "Created";
            public const string MODIFIED_BY = "ModifiedBy";
            public const string MODIFIED = "Modified";
            public const string PLC_ONLY = "PLCOnly";
        }

        public struct StoredProcedures
        {
            public const string SP_INSERT_MATERIAL = "tracking.Course_Utilities.insert_trainmaterial";//(POBJKEY IN VARCHAR2,pMATName IN VARCHAR2, pMATSize IN NUMBER, pMATType IN VARCHAR2, pMATPath IN VARCHAR2, pdesc in varchar2, purl in varchar2, pnewMATPath OUT VARCHAR2)
            public const string SP_GET_MATERIALS = "tracking.Course_Utilities.get_trainmaterial";//(PCRSKEY IN VARCHAR2, PTRAINMATERIAL OUT PTRAINMATERIALCURSOR)            
            public const string SP_GET_MATERIAL_BY_ID = "tracking.Course_Utilities.get_trainmaterial_by_id";//(MATKEY IN VARCHAR2, PTRAINMATERIAL OUT PTRAINMATERIALCURSOR)            
        }
    }
}
