namespace access.mytraining.Interface
{
    public interface IAppSettingData
    {
        //Task<GetAppSettingResponseModel> GetAllAsync(GetAppSettingRequestModel model);
        string GetValue(string appSettingKey);
    }
}
