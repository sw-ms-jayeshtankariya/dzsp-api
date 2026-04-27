namespace model.mytraining
{
    public class AddUpdateProviderRequestModel
    {
        public string Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string ContactId { get; set; }
        public string Contact { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }
        public string Location { get; set; }
        public string Notes { get; set; }
        public bool CreateDefaultEmployee { get; set; }
        public bool DeleteProviderEmployees { get; set; }
    }
    public class AddUpdateProviderResponseModel
    {
        public bool Success { get; set; }
    }
}
