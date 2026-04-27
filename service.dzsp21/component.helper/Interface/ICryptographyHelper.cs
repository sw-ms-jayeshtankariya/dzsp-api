namespace component.helper.Interface
{
    public interface ICryptographyHelper
    {
        string Encrypt(string data, string cryptoKey);

        string Decrypt(string data, string cryptoKey);
    }
}
