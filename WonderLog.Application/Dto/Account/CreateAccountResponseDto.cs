using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WonderLog.Application.Dto
{
     public class CreateAccountResponseDto
        {
            public bool Exist { get; set; }
            public AccountDto? Account { get; set; }
            public bool IsSuccess { get; set; }
            public string? Message { get; set; }
        }
  
}
