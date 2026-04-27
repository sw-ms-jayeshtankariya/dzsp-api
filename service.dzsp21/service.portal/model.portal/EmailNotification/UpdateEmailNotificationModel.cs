using System;

namespace model.portal
{
    public class UpdateEmailNotificationModel
    {
        public int Id { get; set; }
        public bool IsSent { get; set; }
        public string Error { get; set; }
        public DateTime? SendDateTime { get; set; }
    }
}
