using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace TournamentTracker_LIB
{
    public static class EmailLogic
    {

        public static void SendEmail(string to, string subject, string body)
        {
            SendEmail(new List<string> { to }, new List<string>(), subject, body);
        }

        public static void SendEmail(List<string> to, List<string> bcc, string subject, string body)
        {
            try
            {
                MailAddress fromMailAddress = new MailAddress(GlobalConfig.AppKeyLookup("senderEmail"), GlobalConfig.AppKeyLookup("senderName"));

                MailMessage mail = new MailMessage();
                foreach (string email in to)
                {
                    mail.To.Add(email);
                }

                foreach (string email in bcc)
                {
                    mail.Bcc.Add(email);
                }
                mail.From = fromMailAddress;
                mail.Subject = subject;
                mail.Body = body;
                mail.IsBodyHtml = true;

                //SmtpClient client = new SmtpClient();

                SmtpClient client = new SmtpClient(GlobalConfig.AppKeyLookup("host"), int.Parse(GlobalConfig.AppKeyLookup("port")));
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                client.EnableSsl = false;
                client.UseDefaultCredentials = false; //userName password
                client.Credentials = new System.Net.NetworkCredential(GlobalConfig.AppKeyLookup("userName"), GlobalConfig.AppKeyLookup("password"));
                //client.Send(mail);

                client.Send(mail);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending email: {ex.Message}");
            }


        }
    }
}

