using Azure.Identity;

using component.common.model;

using Microsoft.Graph;
using Microsoft.Graph.Models;
using Microsoft.Graph.Users.Item.SendMail;

namespace component.communication
{
    public class MSGraphEmailService : IEmailService
    {
        private const string VERIFICATION_EMAIL = "verification email";

        private readonly GraphServiceClient _graphServiceClient;
        private readonly MicrosoftGraph _microsoftGraph;
        private readonly string _mailTemplateBasePath;
        public MSGraphEmailService(AppSettings appSettings)
        {
            _microsoftGraph = appSettings.Communications.MicrosoftGraph;
            var credentials = new ClientSecretCredential(_microsoftGraph.TenantId, _microsoftGraph.ClientId, _microsoftGraph.ClientSecret, new TokenCredentialOptions { AuthorityHost = AzureAuthorityHosts.AzurePublicCloud });
            var scopes = new[] { "https://graph.microsoft.com/.default" };
            _graphServiceClient = new GraphServiceClient(credentials, scopes);
            _mailTemplateBasePath = "";
        }

        /// <summary>
        /// Send Emails
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<EmailResponseModel> SendEmailNotifications(EmailNotificationRequestModel emailNotificationRequest)
        {
            var sendGridMessage = PrepareMessage(emailNotificationRequest.Subject, emailNotificationRequest.Message, emailNotificationRequest);
            return await SendEmailMessage(sendGridMessage, emailNotificationRequest.Id);
        }

        private string GetEmailTemplate(EmailType emailType, Dictionary<string, string> personalization)
        {
            string templateContent = string.Empty;
            string templatePath = _mailTemplateBasePath;
            switch (emailType)
            {
                case EmailType.VerificationEmail:
                    templatePath += "/VerificationEmail.txt";
                    break;
                default:
                    break;
            }
            if (File.Exists(templatePath))
            {
                templateContent = File.ReadAllText(templatePath);
            }

            if (personalization != null && personalization.Count > 0)
            {
                foreach (var item in personalization)
                {
                    templateContent = templateContent.Replace(item.Key, item.Value);
                }
            }
            return templateContent;
        }
        private Message PrepareMessage(string subject, string emailBody, EmailNotificationRequestModel model)
        {
            var message = new Message
            {
                Subject = subject,
                Body = new ItemBody
                {
                    ContentType = BodyType.Text,
                    Content = emailBody
                },
                ToRecipients = model.ToEmails.Select(data => new Recipient
                {
                    EmailAddress = new EmailAddress
                    {
                        Address = data.Email,
                        Name = data.Name,
                    }
                }).ToList()
            };

            if (model.CcEmails?.Count > 0)
            {
                message.CcRecipients = model.CcEmails.Select(data => new Recipient
                {
                    EmailAddress = new EmailAddress
                    {
                        Address = data.Email,
                        Name = data.Name,
                    }
                }).ToList();
            }

            if (model.BccEmails?.Count > 0)
            {
                message.BccRecipients = model.BccEmails.Select(data => new Recipient
                {
                    EmailAddress = new EmailAddress
                    {
                        Address = data.Email,
                        Name = data.Name,
                    }
                }).ToList();
            }
            if (model.EmailAttachments?.Count > 0)
            {
                message.Attachments = new List<Attachment>();

                message.Attachments.AddRange(model.EmailAttachments.Select(data => new FileAttachment
                {
                    Name = data.Name,
                    ContentType = data.ContentType,
                    ContentBytes = data.ContentBytes,
                    Size = data.Size
                }).ToList());

            }

            return message;
        }
        private async Task<EmailResponseModel> SendEmailMessage(Message message, int Id = 0)
        {
            bool status = false;
            string error = string.Empty;
            try
            {
                SendMailPostRequestBody body = new()
                {
                    Message = message,
                    SaveToSentItems = false,
                };
                await _graphServiceClient.Users[_microsoftGraph.FromEmailId].SendMail.PostAsync(body);
                status = true;
            }
            catch (Exception e)
            {
                status = true;
                error = e.Message;
            }
            return new EmailResponseModel()
            {
                Id = Id,
                Status = status,
                Error = error
            };
        }
    }
}
