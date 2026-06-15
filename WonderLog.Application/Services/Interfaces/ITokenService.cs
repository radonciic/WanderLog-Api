using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Application.Dto;

namespace WonderLog.Application.Services.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(AccountDto user);
    }
}
