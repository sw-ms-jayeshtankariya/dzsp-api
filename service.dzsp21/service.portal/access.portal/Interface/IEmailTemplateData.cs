using model.portal;

using System.Threading.Tasks;

namespace access.portal.Interface
{
    public interface IEmailTemplateData
    {
        /// <summary>
        /// Get Template detail by Name
        /// </summary>
        /// <param name="templateName"></param>
        /// <returns></returns>
        Task<ViewEmailTemplateModel> GetEmailTemplateByName(string templateName);
    }
}
