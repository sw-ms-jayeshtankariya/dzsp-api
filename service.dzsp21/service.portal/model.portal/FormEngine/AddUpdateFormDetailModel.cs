using System.ComponentModel.DataAnnotations;

namespace model.portal
{
    public class AddUpdateFormDetailRequestModel
    {

        public string FormKey { get; set; }
        [Required]
        public string FormNumber { get; set; }
        public string FormName { get; set; }
        public int FormType { get; set; }
        public int AppId { get; set; }
        [Required]
        public bool IsVersionChange { get; set; }

    }
    public class AddUpdateFormDetailResponseModel
    {
        public bool Success { get; set; }
        public string FormKey { get; set; }
    }
}
