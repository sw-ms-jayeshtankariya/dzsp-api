using component.common.model;

namespace model.mytraining
{
    public class GetMaterialRequestModel : GridPaginationRequestModel
    {
        public string CourseId { get; set; }
    }
    public class GetMaterialResponseModel : GridPaginationResponseModel<ViewMaterialModel>
    {
        //public ValidMaterialInfo ValidMaterialInfo { get; set; }
    }
    public class ValidFileInfo
    {
        public ValidFileInfo()
        {

        }
        public long MaxUploadChunkBytes { get; set; }
        public long MaxUploadSizeBytes { get; set; }
        public string ValidFileTypes { get; set; }
    }
}
