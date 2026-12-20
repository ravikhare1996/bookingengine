using System;
using System.Collections.ObjectModel;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Runtime.CompilerServices;
using System.Text;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Net.Security;

namespace ALNASA.PORTAL.Common
{
    public class Email
    {
        private MailAddress @from = new MailAddress("info@admirabletechno.com", "ALNASA ERP APPLICATION");

        //private const string Host = "outlook.office365.com";
        private const string Host = "webmail.admirabletechno.com";

        private const string Username = "info@admirabletechno.com";

        private const string Password = "Khan#1w2123456";

        private const bool EnableSsl = false;

        private const int Port = 25;

        private int delay = 0;

        public int Delay
        {
            get
            {
                return this.delay;
            }
            set
            {
                this.delay = value;
            }
        }

        public MailAddress From
        {
            get
            {
                return this.@from;
            }
            set
            {
                this.@from = value;
            }
        }

        public string Greetings
        {
            get;
            set;
        }

        public string Message
        {
            get;
            set;
        }

        public string WithRegards
        {
            get;
            set;
        }

        public string Name
        {
            get;
            set;
        }

        public string Subject
        {
            get;
            set;
        }

        public bool HasAttachment
        {
            get;
            set;
        }

        public string AttachmentFile
        {
            get;
            set;
        }

        public List<MailAddress> To
        {
            get;
            set;
        }

        public List<MailAddress> CC
        {
            get;
            set;
        }

        public Email()
        {
            Message = "";
            Greetings = "";
            WithRegards = "";
        }

        public static string Send(Email email)
        {
            string str;
            MailMessage mailMessage = new MailMessage()
            {
                From = email.From
            };

            //To
            foreach (MailAddress address in email.To) {
                mailMessage.To.Add(address);
            }

            //CC
            if (email.CC != null)
                foreach (MailAddress address in email.CC)
                {
                    mailMessage.CC.Add(address);
                }

            mailMessage.Subject = email.Subject;
            mailMessage.SubjectEncoding = Encoding.UTF8;
            mailMessage.BodyEncoding = Encoding.UTF8;
            mailMessage.Priority = MailPriority.High;
            mailMessage.IsBodyHtml = true;
            if (email.HasAttachment)
            {
                mailMessage.Attachments.Add(new Attachment(email.AttachmentFile));
            }

            email.Message = string.Concat("<body>", email.Greetings, "<br><br>", email.Message, "<br><br>", email.WithRegards, "</body></html>");

            string htmlMessage = "<html>";
            htmlMessage += "<head></head>";
            htmlMessage += "<body>"+ email.Message + "</body";
            htmlMessage += "</html>";
            htmlMessage = email.Message;

             ContentType contentType = new ContentType("text/html");
            AlternateView alternateView = AlternateView.CreateAlternateViewFromString(htmlMessage, contentType);
            mailMessage.AlternateViews.Add(alternateView);
            mailMessage.Body = htmlMessage;
            SmtpClient smtpClient = new SmtpClient()
            {
                UseDefaultCredentials = false,
                EnableSsl = false,
                Credentials = new NetworkCredential(Username, Password),
                Port = Convert.ToInt32(Port),
                Host = Host
            };

            try
            {
                Resolve_CertificateValidation();
                smtpClient.Timeout = 1000000;
                smtpClient.Send(mailMessage);
                return "OK";
            }
            catch (Exception exception)
            {
                str = "ERR:"+ exception.Message;
            }
            return str;
        }

        public static void Resolve_CertificateValidation()
        {
            ServicePointManager.ServerCertificateValidationCallback =
                delegate (
                    object s,
                    X509Certificate certificate,
                    X509Chain chain,
                    SslPolicyErrors sslPolicyErrors
                ) {
                    return true;
                };
        }
    }
}
