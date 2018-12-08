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
    public interface IQAPicklistService
    {
        IQueryable<QAPicklist> GetAllQAPicklist();
        QAPicklist GetById(Guid id);
        ValidationDTO Edit(QAPicklist entity);
        ValidationDTO Create(QAPicklist entity);
        ValidationDTO Delete(Guid id);
        ValidationDTO EditReorder(PickListItemsDTO entity);
    }
}
