namespace component.common.model.Struct.MyTraining.ApiRoute
{
    public struct MaterialApiRoute
    {
        public struct Name
        {
            public const string List = "material.list";
            public const string AddFile = "material.addfile";
            public const string DeleteFile = "material.deletefile";
            public const string UploadFile = "material.uploadfile";
            public const string DownloadFile = "material.downloadfile";
            public const string VerifyFiles = "material.verifyfiles";
            public const string ValidFiles = "material.validfiles";
        }
        public struct Route
        {
            public const string Global = "api/material";
            public const string List = "";
            public const string AddFile = "addfile";
            public const string DeleteFile = "deletefile";
            public const string UploadFile = "uploadfile";
            public const string DownloadFile = "downloadfile";
            public const string VerifyFiles = "verifyfiles";
            public const string ValidFiles = "validfiles";
        }
        public struct Error
        {

        }
    }
}
