using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using Repository.Identity;
using System.Web;

namespace Service.Pattern.Service
{
   
        public interface IQAQuestionSeverityService
    {
            IQueryable<QAQuestionSeverity> GetAllQAQuestionSeverity();
            QAQuestionSeverity GetById(Guid id);
            ValidationDTO Edit(QAQuestionSeverity entity);
            ValidationDTO Create(QAQuestionSeverity entity);
            ValidationDTO Delete(Guid id);

        }
    
}
