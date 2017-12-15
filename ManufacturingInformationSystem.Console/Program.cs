using ManufacturingInformationSystem.Entities.DTOModel;
using Service.Pattern.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Console
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Bootstrapper.Run();

            System.Console.WriteLine("Initiate Migration");
            System.Console.WriteLine("Complete Migration");

            try
            {
                using (var container = Bootstrapper.container.BeginLifetimeScope())
                {
                    if (System.Configuration.ConfigurationManager.AppSettings["AppSetting"] == "StartShift")
                    {
                        var _commonService = Bootstrapper.Resolve<ICommonService>();
                        _commonService.StartShiftSchedular();
                    }
                    else if (System.Configuration.ConfigurationManager.AppSettings["AppSetting"] == "EndShift")
                    {
                        var _commonService = Bootstrapper.Resolve<ICommonService>();
                        _commonService.EndShiftSchedular();
                    }
                    else
                    {
                        var _projectSheetService = Bootstrapper.Resolve<IProjectSheetService>();
                        var importProject = _projectSheetService.ImportProjectFromBAAN();
                        if (importProject.Output)
                        {
                            System.Console.WriteLine("Complete Migration");
                        }
                        else
                        {
                            var emailTemplate = new EmailTemplate();
                            //send mail logic
                            var _emailService = Bootstrapper.Resolve<ISendEmailService>();
                            string mailBody = "";

                            mailBody += "<p>Hi,</p>";
                            mailBody += "<p>" + importProject.Message + "</p><br>";

                            mailBody += "<p>Thank you,</p>";
                            mailBody += "<p>Webmaster</p>";

                            var subject = "Project Import Failures";
                            _emailService.SenEmailWhenImportFails(mailBody, subject);
                            System.Console.WriteLine("Complete Migration");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Console.WriteLine("Error running scheduler." + ex.ToString());
            }
        }
    }
}
