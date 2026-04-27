using System;

namespace model.portal
{
    public class ViewEmailNotificationModel
    {
        public int Id { get; set; }
        public int EmailTemplateId { get; set; }
        public string ToEmailId { get; set; }
        public string CCEmailId { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public bool IsSent { get; set; }
        public string Error { get; set; }
        public DateTime? SendDateTime { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
