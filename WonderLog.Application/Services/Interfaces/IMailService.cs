using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WonderLog.Application.Dto;

namespace WonderLog.Application
{
    public interface IMailService
    {
        Task SendEmailAsync(MailDto mail);
    }
}
