using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Quartz;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace elmon1606301406.Jobs.Mail
{
    public class EmailSender : IJob
    {
        public async Task Execute(IJobExecutionContext context)
        {
            using (MailMessage message = new MailMessage("vladislav.sage@yandex.ru", "disp01.elmon@gmail.com"))
            {
                message.To.Add("chemist.crew@gmail.com");
                message.Subject = "Авария";
                message.Body = "Авария в бункере таком-то.";
                using (SmtpClient client = new SmtpClient
                {
                    EnableSsl = true,
                    Host = "smtp.yandex.ru",
                    Port = 25,
                    Credentials = new NetworkCredential("vladislav.sage@yandex.ru", "zigazagacrew282***")
                })
                {
                    client.Send(message);
                }
            }
            await Task.Delay(1);
        }

    }
}