using ManufacturingInformationSystem.Entities.DTOModel;
using Repository.Pattern.Repositories;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace Service.Pattern.Service
{
    public class SendEmailService : ISendEmailService
    {
        private readonly IStoredProcedureRepository _storedProcedureRepository;
        public SendEmailService(
            IStoredProcedureRepository storedProcedureRepository
            )
        {
            this._storedProcedureRepository = storedProcedureRepository;
        }
        
        public void SendEmailWhenUserCreated(string email, string body)
        {
            var mail = new MailMessage();
            var client = new SmtpClient();
            string message = "";
            var mailTo = email;
            //var mailTo = ConfigurationManager.AppSettings["EmailRecipient"];
            int smtpPort = Convert.ToInt32(ConfigurationManager.AppSettings["SMTPPort"]);
            var mailToCC = ConfigurationManager.AppSettings["EmailToCC"].Split(',');
            if (!string.IsNullOrEmpty(mailTo))
            {
                try
                {
                    if (Int32.Parse(ConfigurationManager.AppSettings["IsProductionEnvironment"]) == 1)
                    {
                        mail.From = new MailAddress(ConfigurationManager.AppSettings["DefaultEmail"]);
                        mail.To.Add(mailTo);
                        foreach(var item in mailToCC)
                        {
                            if (!string.IsNullOrWhiteSpace(item))
                            {
                                mail.Bcc.Add(item);
                            }
                        }
                        mail.Subject = "MIS Account Information";
                        mail.Body = body;
                        mail.IsBodyHtml = true;
                        client.Port = smtpPort;
                        client.DeliveryMethod = SmtpDeliveryMethod.Network;
                        var credential = new NetworkCredential
                        {
                            UserName = ConfigurationManager.AppSettings["MailUsername"],
                            Password = ConfigurationManager.AppSettings["MailPassword"]
                        };

                        client.UseDefaultCredentials = false;
                        client.EnableSsl = true;
                        client.Credentials = credential;
                        client.Host = ConfigurationManager.AppSettings["DefaultGateway"];
                    }
                    else
                    {
                        mailTo = ConfigurationManager.AppSettings["EmailRecipient"];
                        mail.From = new MailAddress(ConfigurationManager.AppSettings["DefaultEmail"]);
                        mail.To.Add(mailTo);
                        foreach (var item in mailToCC)
                        {
                            if (!string.IsNullOrWhiteSpace(item))
                            {
                                mail.CC.Add(item);
                            }
                        }
                        mail.Subject = "MIS Account Information";
                        mail.Body = body;
                        mail.IsBodyHtml = true;
                        client.Port = smtpPort;
                        client.DeliveryMethod = SmtpDeliveryMethod.Network;
                        var credential = new NetworkCredential
                        {
                            UserName = ConfigurationManager.AppSettings["MailUsername"],
                            Password = ConfigurationManager.AppSettings["MailPassword"]
                        };
                        client.UseDefaultCredentials = false;
                        client.EnableSsl = true;
                        client.Credentials = credential;
                        client.Host = ConfigurationManager.AppSettings["DefaultGateway"];
                    }

                    client.Send(mail);
                }
                catch (Exception ex)
                {
                    message = ex.Message;
                }
            }
            else
            {
                message = "Email is not defined.";
            }
        }

        public void SendEmailWhenECRSentToReview(string email, string body, string subject)
        {
            var mail = new MailMessage();
            var client = new SmtpClient();
            string message = "";
            var mailTo = email;
            int smtpPort = Convert.ToInt32(ConfigurationManager.AppSettings["SMTPPort"]);
            var mailToCC = ConfigurationManager.AppSettings["EmailToCC"].Split(','); ;
            if (!string.IsNullOrEmpty(mailTo))
            {
                try
                {
                    if (Int32.Parse(ConfigurationManager.AppSettings["IsProductionEnvironment"]) == 1)
                    {
                        mail.From = new MailAddress(ConfigurationManager.AppSettings["DefaultEmail"]);
                        mail.To.Add(mailTo);
                        foreach (var item in mailToCC)
                        {
                            if (!string.IsNullOrWhiteSpace(item))
                            {
                                mail.Bcc.Add(item);
                            }
                        }
                        mail.Subject = subject;
                        mail.Body = body;
                        mail.IsBodyHtml = true;
                        client.Port = smtpPort;
                        client.DeliveryMethod = SmtpDeliveryMethod.Network;
                        var credential = new NetworkCredential
                        {
                            UserName = ConfigurationManager.AppSettings["MailUsername"],
                            Password = ConfigurationManager.AppSettings["MailPassword"]
                        };

                        client.UseDefaultCredentials = false;
                        client.EnableSsl = true;
                        client.Credentials = credential;
                        client.Host = ConfigurationManager.AppSettings["DefaultGateway"];
                    }
                    else
                    {
                        mailTo = ConfigurationManager.AppSettings["EmailRecipient"];
                        mail.From = new MailAddress(ConfigurationManager.AppSettings["DefaultEmail"]);
                        mail.To.Add(mailTo);
                        foreach (var item in mailToCC)
                        {
                            if (!string.IsNullOrWhiteSpace(item))
                            {
                                mail.CC.Add(item);
                            }
                        }
                        mail.Subject = subject;
                        mail.Body = body;
                        mail.IsBodyHtml = true;
                        client.Port = smtpPort;
                        client.DeliveryMethod = SmtpDeliveryMethod.Network;
                        var credential = new NetworkCredential
                        {
                            UserName = ConfigurationManager.AppSettings["MailUsername"],
                            Password = ConfigurationManager.AppSettings["MailPassword"]
                        };
                        client.UseDefaultCredentials = false;
                        client.EnableSsl = true;
                        client.Credentials = credential;
                        client.Host = ConfigurationManager.AppSettings["DefaultGateway"];
                    }

                    client.Send(mail);
                }
                catch (Exception ex)
                {
                    message = ex.Message;
                }
            }
            else
            {
                message = "Email is not defined.";
            }
        }

        public void SenEmailWhenImportFails(string body, string subject)
        {
            var mail = new MailMessage();
            var client = new SmtpClient();
            string message = "";
            var mailTo = ConfigurationManager.AppSettings["DefaultEmail"];
            int smtpPort = Convert.ToInt32(ConfigurationManager.AppSettings["SMTPPort"]);
            if (!string.IsNullOrEmpty(mailTo))
            {
                try
                {
                    if (Int32.Parse(ConfigurationManager.AppSettings["IsProductionEnvironment"]) == 1)
                    {
                        mail.From = new MailAddress(ConfigurationManager.AppSettings["DefaultEmail"]);
                        mail.To.Add(mailTo);
                        mail.Subject = subject;
                        mail.Body = body;
                        mail.IsBodyHtml = true;
                        client.Port = smtpPort;
                        client.DeliveryMethod = SmtpDeliveryMethod.Network;
                        var credential = new NetworkCredential
                        {
                            UserName = ConfigurationManager.AppSettings["MailUsername"],
                            Password = ConfigurationManager.AppSettings["MailPassword"]
                        };

                        client.UseDefaultCredentials = false;
                        client.EnableSsl = true;
                        client.Credentials = credential;
                        client.Host = ConfigurationManager.AppSettings["DefaultGateway"];
                    }
                    else
                    {
                        mailTo = ConfigurationManager.AppSettings["EmailRecipient"];
                        mail.From = new MailAddress(ConfigurationManager.AppSettings["DefaultEmail"]);
                        mail.To.Add(mailTo);
                        mail.Subject = subject;
                        mail.Body = body;
                        mail.IsBodyHtml = true;
                        client.Port = smtpPort;
                        client.DeliveryMethod = SmtpDeliveryMethod.Network;
                        var credential = new NetworkCredential
                        {
                            UserName = ConfigurationManager.AppSettings["MailUsername"],
                            Password = ConfigurationManager.AppSettings["MailPassword"]
                        };
                        client.UseDefaultCredentials = false;
                        client.EnableSsl = true;
                        client.Credentials = credential;
                        client.Host = ConfigurationManager.AppSettings["DefaultGateway"];
                    }

                    client.Send(mail);
                }
                catch (Exception ex)
                {
                    message = ex.Message;
                }
            }
            else
            {
                message = "Email is not defined.";
            }
        }

        public void SendEmailWhenIssueEncoutered(string subject, string body, List<UserNotificationMatrixDTO> userList)
        {
            var mail = new MailMessage();
            var client = new SmtpClient();
            string message = "";
            var mailTo = ConfigurationManager.AppSettings["DefaultEmail"];
            int smtpPort = Convert.ToInt32(ConfigurationManager.AppSettings["SMTPPort"]);
            if (!string.IsNullOrEmpty(mailTo))
            {
                try
                {
                    if (Int32.Parse(ConfigurationManager.AppSettings["IsProductionEnvironment"]) == 1)
                    {
                        mail.From = new MailAddress(ConfigurationManager.AppSettings["DefaultEmail"]);
                        mail.To.Add(mailTo);
                        mail.Subject = subject;
                        mail.Body = body;
                        mail.IsBodyHtml = true;
                        client.Port = smtpPort;
                        client.DeliveryMethod = SmtpDeliveryMethod.Network;
                        var credential = new NetworkCredential
                        {
                            UserName = ConfigurationManager.AppSettings["MailUsername"],
                            Password = ConfigurationManager.AppSettings["MailPassword"]
                        };

                        client.UseDefaultCredentials = false;
                        client.EnableSsl = true;
                        client.Credentials = credential;
                        client.Host = ConfigurationManager.AppSettings["DefaultGateway"];
                    }
                    else
                    {
                        foreach (var item in userList)
                        {
                            mailTo = "richa@amniltech.com";
                            mail.From = new MailAddress(ConfigurationManager.AppSettings["DefaultEmail"]);
                            mail.To.Add(mailTo);
                            mail.Subject = subject;
                            mail.Body = body;
                            mail.IsBodyHtml = true;
                            client.Port = smtpPort;
                            client.DeliveryMethod = SmtpDeliveryMethod.Network;
                            var credential = new NetworkCredential
                            {
                                UserName = ConfigurationManager.AppSettings["MailUsername"],
                                Password = ConfigurationManager.AppSettings["MailPassword"]
                            };
                            client.UseDefaultCredentials = false;
                            client.EnableSsl = true;
                            client.Credentials = credential;
                            client.Host = ConfigurationManager.AppSettings["DefaultGateway"];
                        }

                        client.Send(mail);
                    }
                }
                catch (Exception ex)
                {
                    message = ex.Message;
                }
            }
            else
            {
                message = "Email is not defined.";
            }
        }

        public void SendSMS(string subject, string body, List<UserNotificationMatrixDTO> userList)
        {
            var mail = new MailMessage();
            var client = new SmtpClient();
            string message = "";
            var mailTo = ConfigurationManager.AppSettings["DefaultEmail"];
            int smtpPort = Convert.ToInt32(ConfigurationManager.AppSettings["SMTPPort"]);
            if (!string.IsNullOrEmpty(mailTo))
            {
                try
                {
                    if (Int32.Parse(ConfigurationManager.AppSettings["IsProductionEnvironment"]) == 1)
                    {
                        mail.From = new MailAddress(ConfigurationManager.AppSettings["DefaultEmail"]);
                        mail.To.Add(mailTo);
                        mail.Subject = subject;
                        mail.Body = body;
                        mail.IsBodyHtml = true;
                        client.Port = smtpPort;
                        client.DeliveryMethod = SmtpDeliveryMethod.Network;
                        var credential = new NetworkCredential
                        {
                            UserName = ConfigurationManager.AppSettings["MailUsername"],
                            Password = ConfigurationManager.AppSettings["MailPassword"]
                        };

                        client.UseDefaultCredentials = false;
                        client.EnableSsl = true;
                        client.Credentials = credential;
                        client.Host = ConfigurationManager.AppSettings["DefaultGateway"];
                    }
                    else
                    {
                        foreach (var item in userList)
                        {
                            mailTo = "richa@amniltech.com";
                            mail.From = new MailAddress(ConfigurationManager.AppSettings["DefaultEmail"]);
                            mail.To.Add(mailTo);
                            mail.Subject = subject;
                            mail.Body = body;
                            mail.IsBodyHtml = true;
                            client.Port = smtpPort;
                            client.DeliveryMethod = SmtpDeliveryMethod.Network;
                            var credential = new NetworkCredential
                            {
                                UserName = ConfigurationManager.AppSettings["MailUsername"],
                                Password = ConfigurationManager.AppSettings["MailPassword"]
                            };
                            client.UseDefaultCredentials = false;
                            client.EnableSsl = true;
                            client.Credentials = credential;
                            client.Host = ConfigurationManager.AppSettings["DefaultGateway"];
                        }

                        client.Send(mail);
                    }
                }
                catch (Exception ex)
                {
                    message = ex.Message;
                }
            }
            else
            {
                message = "Email is not defined.";
            }
        }
    }
}
