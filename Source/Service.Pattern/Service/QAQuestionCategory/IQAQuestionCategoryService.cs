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
   
        public interface IQAQuestionCategoryService
        {
            IQueryable<QAQuestionCategory> GetAllQAQuestionCategory();
            QAQuestionCategory GetById(Guid id);
            ValidationDTO Edit(QAQuestionCategory entity);
            ValidationDTO Create(QAQuestionCategory entity);
            ValidationDTO Delete(Guid id);

        }
    
}
