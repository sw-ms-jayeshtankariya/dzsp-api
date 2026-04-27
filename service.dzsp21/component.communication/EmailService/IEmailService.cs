namespace component.communication
{
    public interface IEmailService
    {
        Task<EmailResponseModel> SendEmailNotifications(EmailNotificationRequestModel model);
    }
    public enum EmailType
    {
        VerificationEmail = 1,
    }
    public class UserEmail
    {
        public UserEmail()
        {
            //Name = string.Empty;
            //Email = string.Empty;
        }
        public UserEmail(string name, string email)
        {
            Name = name;
            Email = email;
        }

        public string Name { get; set; }
        public string Email { get; set; }
    }
    public class EmailAttachment
    {
        public EmailAttachment(string name, string contentType, byte[] contentBytes, int size)
        {
            Name = name;
            ContentType = contentType;
            ContentBytes = contentBytes;
            Size = size;
        }

        public string Name { get; set; }
        public string ContentType { get; set; }
        public byte[] ContentBytes { get; set; }
        public int Size { get; set; }
    }

    public class EmailResponseModel
    {
        public int Id { get; set; }
        public bool Status { get; set; }
        public string Error { get; set; }
    }
    public class EmailNotificationRequestModel
    {
        public int Id { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public string EmailType { get; set; }
        public List<UserEmail> ToEmails { get; set; }
        public List<UserEmail> CcEmails { get; set; }
        public List<UserEmail> BccEmails { get; set; }
        public List<EmailAttachment> EmailAttachments { get; set; }
    }
}
