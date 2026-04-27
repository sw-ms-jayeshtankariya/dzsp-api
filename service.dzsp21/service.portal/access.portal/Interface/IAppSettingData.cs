namespace access.portal.Interface
{
    public interface IAppSettingData
    {
        //Task<GetAppSettingResponseModel> GetAllAsync(GetAppSettingRequestModel model);
        string GetValue(string appSettingKey);
    }
}
