using System;
namespace component.common.model.EPortal.Entity
{
    public class EmailNotification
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

        public static EmailNotification Create(EmailTemplateModel emailTemplate)
        {
            return new EmailNotification()
            {
                Id = 0,
                CreatedDate = DateTime.Now,
                EmailTemplateId = emailTemplate.Id,
                Message = emailTemplate.Message,
                Subject = emailTemplate.Subject,
                IsSent = false
            };
        }
    }
}
