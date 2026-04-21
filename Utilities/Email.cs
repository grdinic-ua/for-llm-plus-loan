using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;
using PlusLoanCreditCheckAuth.Models.TableModels;

namespace PlusLoanCreditCheckAuth.Utilities
{
    public class Email
    {
        private SmtpClient client;

        private string smtpHost
        {
            get { return ConfigurationManager.AppSettings.Get("SMTPHost"); }
        }

        private string smtpUser
        {
            get { return ConfigurationManager.AppSettings.Get("SMTPUser"); }
        }

        private string smtpPassword
        {
            get { return ConfigurationManager.AppSettings.Get("SMTPPassword"); }
        }

        private int port
        {
            get { return int.Parse(ConfigurationManager.AppSettings.Get("SMTPPort")); }
        }

        public Email()
        {
            client = new SmtpClient(smtpHost, port);
            client.Credentials = new NetworkCredential(ConfigurationManager.AppSettings["SMTPUser"], ConfigurationManager.AppSettings["SMTPPassword"]);
            client.EnableSsl = true;
        }

        public bool SendEmail(string from, string type, string to, string subject, string body,
            string cc = default(string), string bcc = default(string))
        {
            var mailMsg = CreateEmailMessage(from, type, to, subject, body, cc, bcc);
            
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            client.Send(mailMsg);
            return true;
        }

        public bool SendEmail(string from, string type, string to, string subject, string body, ref Stream attachment,
            string attachFilename, string cc = default(string), string bcc = default(string))
        {
            try
            {
                var mailMsg = CreateEmailMessage(from, type, to, subject, body, cc, bcc);
                mailMsg.Attachments.Add(new Attachment(attachment, attachFilename, "application/pdf"));

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                client.Send(mailMsg);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private MailMessage CreateEmailMessage(string from, string type, string to, string subject, string body,
            string cc = default(string), string bcc = default(string))
        {
            var msgmail = new MailMessage
            { From = new MailAddress(@from, type) };

            var workEmailTo = GetEmailAddress(to).Split(',');
            foreach (var s in workEmailTo)
            {
                msgmail.To.Add(new MailAddress(s.Trim()));
            }

            if (cc != null)
            {
                var workCCTo = GetEmailAddress(cc).Split(',');
                foreach (var s in workCCTo)
                {
                    msgmail.CC.Add(new MailAddress(s.Trim()));
                }
            }

            if (bcc != null)
            {
                var workBCCTo = GetEmailAddress(bcc).Split(',');
                foreach (var s in workBCCTo)
                {
                    msgmail.Bcc.Add(new MailAddress(s.Trim()));
                }
            }

            msgmail.Subject = subject;
            msgmail.Body = body;
            msgmail.IsBodyHtml = true;
            return msgmail;
        }

        private string GetEmailAddress(string email)
        {
            var emailAdd = email;
            if (ConfigurationManager.AppSettings.AllKeys.Contains("DebugEmail"))
            {
                if (ConfigurationManager.AppSettings.Get("DebugEmail") != "")
                {
                    emailAdd = ConfigurationManager.AppSettings.Get("DebugEmail");
                }
            }
            return emailAdd;
        }

        public void LogEmail(DataAccessLayer.PlusLoanCreditCheckAuth.PlusLoanCreditCheckAuthDbContext db,
            bool emailStatus, string to, int authorizationFormId, string netId, int emailType)
        {
            var logEntry = new EmailLogs
            {
                AuthorizationFormId = authorizationFormId,
                EmailStatus = emailStatus,
                EmailTypeId = emailType,
                ToAddress = to,
                SenderNetId = netId,
                DateSent = DateTime.Now
            };

            db.EmailLogs.Add(logEntry);
            db.SaveChanges();

        }


    }
}