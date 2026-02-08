using Microsoft.AspNetCore.Http;
namespace jf_assigment_1.Services
{
    public interface IUserSession
    {

        public void SetSessionKey(string key, string value);

        public string? GetSessionKeyValue(string key);

        public void ClearSession();


    }
}


