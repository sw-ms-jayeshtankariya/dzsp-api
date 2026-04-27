using System.ComponentModel.DataAnnotations;

namespace model.portal
{
    public class AddUpdateFormContentRequestModel
    {
        [Required]
        public string FormKey { get; set; }
        public string FormData { get; set; }
    }
    public class AddUpdateFormContentResponseModel
    {
        public bool Success { get; set; }
    }
}
