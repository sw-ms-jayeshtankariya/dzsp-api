namespace component.common.model.EPortal.Entity
{
    public class EmailTemplateModel
    {
        public int Id { get; set; }
        public string TemplateName { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public int ApplicationType { get; set; }
        public string ReplaceTags { get; set; }
    }
}
