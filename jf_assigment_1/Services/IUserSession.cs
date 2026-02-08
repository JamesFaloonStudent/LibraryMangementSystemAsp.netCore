using Microsoft.AspNetCore.Http;

/*
 * Learned about user session in ASP.NET Core though this link 
 * https://www.c-sharpcorner.com/article/session-in-asp-net-core-mvc-net-8/
 */



namespace jf_assigment_1.Services
{
    public interface IUserSession
    {

        public void SetSessionKey(string key, string value);

        public string? GetSessionKeyValue(string key);

        public void ClearSession();


    }
}


