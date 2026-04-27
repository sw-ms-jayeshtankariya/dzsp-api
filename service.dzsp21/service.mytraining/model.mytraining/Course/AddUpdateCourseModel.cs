namespace model.mytraining
{
    public class AddUpdateCourseRequestModel
    {
        public string Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Frequency { get; set; }
        public string Classification { get; set; }
        public string Attachment { get; set; }
        public AddMaterialRequestModel AcknowledgementForm { get; set; }
        public string[] Providers { get; set; }
        public string Provider { get; set; }
        public string Details { get; set; }
        public string[] AlternateCourses { get; set; }
        public string Department { get; set; }
        public string[] JobPositions { get; set; }
        public string Type { get; set; }
        public string Status { get; set; }
        public AddMaterialRequestModel[] TrainingMaterials { get; set; }
    }

    public class AddUpdateCourseResponseModel
    {
        public bool Success { get; set; }
        public string CourseId { get; set; }
    }
}
