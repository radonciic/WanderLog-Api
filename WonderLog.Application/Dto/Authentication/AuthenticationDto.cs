using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WonderLog.Application.Dto
{
    public class AuthenticationDto
    {
        public bool IsSuccessful { get; set; }
        public string? ErrorMessage { get; set; }
        public string? AccessToken { get; set; }
        public string? RefreshToken { get; set; }
        public string? AccountId { get; set; }
        public string? CompanyId { get; set; }
        public string? UserInfo { get; set; }

    }
}
