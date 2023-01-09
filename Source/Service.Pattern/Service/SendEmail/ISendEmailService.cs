using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ManufacturingInformationSystem.Entities.DTOModel;

namespace Service.Pattern.Service
{
    public interface ISendEmailService
    {
        void SendEmailWhenUserCreated(string email, string body);
        void SendEmailWhenECRSentToReview(string email, string body, string subject);
        void SenEmailWhenImportFails(string body, string subject);
        void SendEmailWhenIssueEncoutered(string subject, string body, List<UserNotificationMatrixDTO> userList);
        void SendSMS(string subject, string body, string phoneNumber, string cellProvider);

        void SendSMSFromTwilio(string body, string phoneNumber, bool sendRealSMSInNonProductionMode = false);

        void SendEmail(string to, string subject, string message);
    }
}
