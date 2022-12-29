using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using Repository.Pattern.Repositories;
using Service.Pattern.Utilities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using Twilio;
using Twilio.Rest.Api.V2010.Account;

namespace Service.Pattern.Service
{
    public class SendEmailService : ISendEmailService
    {
        private readonly IStoredProcedureRepository _storedProcedureRepository;
        private readonly ICellProviderRepository _cellProviderRepository;
        public SendEmailService(IStoredProcedureRepository storedProcedureRepository, ICellProviderRepository cellProviderRepository)
        {
            this._storedProcedureRepository = storedProcedureRepository;
            _cellProviderRepository = cellProviderRepository;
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
                        foreach (var item in mailToCC)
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
                        client.EnableSsl = bool.Parse(ConfigurationManager.AppSettings["EnableSsl"]);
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
                        client.EnableSsl = bool.Parse(ConfigurationManager.AppSettings["EnableSsl"]);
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
                        client.EnableSsl = bool.Parse(ConfigurationManager.AppSettings["EnableSsl"]);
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
                        client.EnableSsl = bool.Parse(ConfigurationManager.AppSettings["EnableSsl"]);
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
                        client.EnableSsl = bool.Parse(ConfigurationManager.AppSettings["EnableSsl"]);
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
                        client.EnableSsl = bool.Parse(ConfigurationManager.AppSettings["EnableSsl"]);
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
                        foreach (var item in userList)
                        {
                            mail.From = new MailAddress(ConfigurationManager.AppSettings["DefaultEmail"]);
                            mail.To.Add(item.Email);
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
                            client.EnableSsl = bool.Parse(ConfigurationManager.AppSettings["EnableSsl"]);
                            client.Credentials = credential;
                            client.Host = ConfigurationManager.AppSettings["DefaultGateway"];
                            client.Send(mail);
                        }
                    }
                    else
                    {
                        foreach (var item in userList)
                        {
                            var mailToList = ConfigurationManager.AppSettings["EmailRecipient"].ToString().Split(',');
                            mail.From = new MailAddress(ConfigurationManager.AppSettings["DefaultEmail"]);
                            foreach (var mailRecepient in mailToList)
                            {
                                mail.To.Add(mailRecepient);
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
                            client.EnableSsl = bool.Parse(ConfigurationManager.AppSettings["EnableSsl"]);
                            client.Credentials = credential;
                            client.Host = ConfigurationManager.AppSettings["DefaultGateway"];
                            client.Send(mail);
                        }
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



        public void SendSMS(string subject, string body, string phoneNumber, string cellProvider)
        {
            var sms = new MailMessage();
            var client = new SmtpClient();
            string message = "";
            var smsTo = ConfigurationManager.AppSettings["DefaultEmail"];
            int smtpPort = Convert.ToInt32(ConfigurationManager.AppSettings["SMTPPort"]);
            if (!string.IsNullOrEmpty(smsTo))
            {
                try
                {
                    if (Int32.Parse(ConfigurationManager.AppSettings["IsProductionEnvironment"]) == 1)
                    {
                        smsTo = phoneNumber + cellProvider;
                        sms.From = new MailAddress(ConfigurationManager.AppSettings["DefaultEmail"]);
                        sms.To.Add(smsTo);
                        //sms.Subject = subject;
                        sms.Body = body;
                        sms.IsBodyHtml = true;
                        client.Port = smtpPort;
                        client.DeliveryMethod = SmtpDeliveryMethod.Network;
                        var credential = new NetworkCredential
                        {
                            UserName = ConfigurationManager.AppSettings["MailUsername"],
                            Password = ConfigurationManager.AppSettings["MailPassword"]
                        };
                        client.UseDefaultCredentials = false;
                        client.EnableSsl = bool.Parse(ConfigurationManager.AppSettings["EnableSsl"]);
                        client.Credentials = credential;
                        client.Host = ConfigurationManager.AppSettings["DefaultGateway"];

                        client.Send(sms);
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(ConfigurationManager.AppSettings["SmsTestReceipient"]))
                        {
                            smsTo = ConfigurationManager.AppSettings["SmsTestReceipient"];
                            sms.From = new MailAddress(ConfigurationManager.AppSettings["DefaultEmail"]);
                            sms.To.Add(smsTo);
                            //sms.Subject = subject;
                            sms.Body = body;
                            sms.IsBodyHtml = true;
                            client.Port = smtpPort;
                            client.DeliveryMethod = SmtpDeliveryMethod.Network;
                            var credential = new NetworkCredential
                            {
                                UserName = ConfigurationManager.AppSettings["MailUsername"],
                                Password = ConfigurationManager.AppSettings["MailPassword"]
                            };
                            client.UseDefaultCredentials = false;
                            client.EnableSsl = bool.Parse(ConfigurationManager.AppSettings["EnableSsl"]);
                            client.Credentials = credential;
                            client.Host = ConfigurationManager.AppSettings["DefaultGateway"];

                            client.Send(sms);
                        }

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
        public void SendSMSFromTwilio(string body, string phoneNumber, bool sendRealSMSInNonProductionMode = false)
        {
            var SmsTestReceipient = ConfigurationManager.AppSettings["SmsTestReceipient"];
            try
            {
                var accountSid = ConfigurationManager.AppSettings["AccountSID"];
                var authToken = ConfigurationManager.AppSettings["AuthToken"];
                var twilioTypePhoneNumber = ConfigurationManager.AppSettings["TwilioTypePhoneNumber"];
                TwilioClient.Init(accountSid, authToken);
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;


                if (Int32.Parse(ConfigurationManager.AppSettings["IsProductionEnvironment"]) == 1)
                {
                    Log.Info($"Sending SMS From Twilio to {phoneNumber} and the message is {body}");
                    var message = MessageResource.Create(
                        to: phoneNumber
                        , from: twilioTypePhoneNumber
                        , body: body);
                    Log.Info($"Sent SMS From Twilio to {phoneNumber} and the message is {body}");
                }
                else
                {
                    if (sendRealSMSInNonProductionMode && !string.IsNullOrEmpty(SmsTestReceipient))
                    {
                        Log.Info($"Sending SMS From Twilio to test number {SmsTestReceipient} and the message is {body}");
                        var message = MessageResource.Create(
                       to: ConfigurationManager.AppSettings["SmsTestReceipient"]
                       , from: twilioTypePhoneNumber
                       , body: body);
                        Log.Info($"Sent SMS From Twilio to test number {SmsTestReceipient} and the message is {body}");
                    }
                    else
                    {
                        Log.Info($"Simulating SMS From Twilio to {phoneNumber} and the message is {body}");
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error($" Failed To Send Sms From Twilio to test number {SmsTestReceipient} and the message is {body} \n  Exception :: {ex.Message}");
            }
        }

        public void SendEmail(string to, string subject, string message)
        {
            try
            {
                var mail = new MailMessage();
                var client = new SmtpClient();

                int smtpPort = Convert.ToInt32(ConfigurationManager.AppSettings["SMTPPort"]);
                mail.From = new MailAddress(ConfigurationManager.AppSettings["DefaultEmail"]);
                var mailToList = ConfigurationManager.AppSettings["EmailRecipient"].ToString().Split(',');

                if (Int32.Parse(ConfigurationManager.AppSettings["IsProductionEnvironment"]) == 1)
                {
                    mail.To.Add(to);
                }
                else
                {
                    foreach (var mailRecepient in mailToList)
                    {
                        mail.To.Add(mailRecepient);
                    }
                }
                mail.Subject = subject;
                mail.Body = message;
                mail.IsBodyHtml = true;
                client.Port = smtpPort;
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                var credential = new NetworkCredential
                {
                    UserName = ConfigurationManager.AppSettings["MailUsername"],
                    Password = ConfigurationManager.AppSettings["MailPassword"]
                };

                client.UseDefaultCredentials = false;
                client.EnableSsl = bool.Parse(ConfigurationManager.AppSettings["EnableSsl"]);
                client.Credentials = credential;
                client.Host = ConfigurationManager.AppSettings["DefaultGateway"];
                client.Send(mail);

            }
            catch (Exception ex)
            {

            }
        }
    }
}
