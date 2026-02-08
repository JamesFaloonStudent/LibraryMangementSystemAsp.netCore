using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace jf_assigment_1.Services
{
    public class UserSession : IUserSession
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserSession(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public void ClearSession()
        {
            _httpContextAccessor.HttpContext?.Session.Clear();
        }

        public string? GetSessionKeyValue(string key)
        {
            var value = _httpContextAccessor.HttpContext?.Session.GetString(key);
            return value;
        }

        public void SetSessionKey(string key, string value)
        {
            _httpContextAccessor.HttpContext?.Session.SetString(key, value);
        }

        
    }
}
