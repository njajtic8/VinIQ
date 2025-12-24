using System;
using System.Collections.Generic;
using System.Linq;
using MailKit.Net.Smtp;
using System.Text;
using System.Threading.Tasks;
using MimeKit;
namespace BusinessLogicLayer
{
    public class MailClient
    {
        public Task sendMail(string text, string email)
        {
            var emailToSend = new MimeMessage();
            emailToSend.From.Add(MailboxAddress.Parse("nikolajajtic8@gmail.com"));
            emailToSend.To.Add(MailboxAddress.Parse(email));
            emailToSend.Subject = "Promijena statusa narudžbe";
            emailToSend.Body = new TextPart(MimeKit.Text.TextFormat.Text)
            {
                Text = text
            };
            using(var emailClient = new SmtpClient())
            {
                emailClient.Connect("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
                emailClient.Authenticate("nikolajajtic8@gmail.com", "jkct wokx qymp ateh\r\n");
                emailClient.Send(emailToSend);
                emailClient.Disconnect(true);
            }

            return Task.CompletedTask;
 
        }
    }
}
