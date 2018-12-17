using ManufacturingInformationSystem.Entities.Model;
using ManufacturingInformationSystem.Entities.DTOModel;
using Repository.Identity;
using Repository.Pattern.Infrastructure.Core;
using Repository.Pattern.Repositories;
using Repository.Pattern.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Reflection;
using System.Dynamic;

namespace Service.Pattern.Service
{
   
    public class QAPicklistService : IQAPicklistService
    {
        #region Initialization

        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly IQAPicklistRepository _qaPicklistRepository;

        public QAPicklistService(
            IUnitOfWorkAsync unitOfWork,
            IAuthenticationHelper authenticationHelper,
            IQAPicklistRepository qaPicklistRepository
            )
        {
            this._authenticationHelper = authenticationHelper;
            this._unitOfWork = unitOfWork;
            this._qaPicklistRepository = qaPicklistRepository;
        }

        #endregion

        #region TruckModel
        public IQueryable<QAPicklist> GetAllQAPicklist()
        {
            return _qaPicklistRepository.TableAsNoTracking;
        }

        public QAPicklist GetById(Guid id)
        {
            return _qaPicklistRepository.Find(id);
        }
        public ValidationDTO Create(QAPicklist entity)
        {
            var result = new ValidationDTO();
            try
            {
                result = ValidateQAPicklist(entity);
                if (result.Output)
                {
                    var allData = _qaPicklistRepository.GetAllQueryable().Where(c=>c.PicklistTypeId == entity.PicklistTypeId);
                    var maxDisplayOrder = allData.Any() ? allData.Max(s => s.DisplayOrder) : 0; 

                    var loggedInUser = _authenticationHelper.LoggedInUserID;
                    entity.Id = Guid.NewGuid();
                    entity.DisplayOrder = maxDisplayOrder + 1;
                    entity.CreatedBy = loggedInUser;
                    entity.CreatedDate = DateTime.Now;
                    entity.ModifiedDate = DateTime.Now;
                    entity.ModifiedBy = loggedInUser;

                    _qaPicklistRepository.Insert(entity);

                    result.Output = _unitOfWork.Commit();
                    result.Message = "QA Picklist Successfully Created";
                }

                return result;
            }
            catch (Exception ex)
            {
                result.Output = false;
                result.Message = ex.Message;
                return result;
            }
        }

        public ValidationDTO Edit(QAPicklist entity)
        {
            var result = new ValidationDTO();
            try
            {
                result = ValidateQAPicklist(entity);
                if (result.Output)
                {
                    var model = _qaPicklistRepository.GetAllQueryable().Where(q => q.Id == entity.Id).FirstOrDefault();
                    model.ModifiedDate = DateTime.Now;
                    model.ModifiedBy = _authenticationHelper.LoggedInUserID;
                    model.Name = entity.Name;
                    model.IsActive = entity.IsActive;

                    _qaPicklistRepository.Update(model);
                    result.Output = _unitOfWork.Commit();
                    result.Message = "QA Picklist Successfully Updated";
                }

                return result;
            }
            catch (Exception ex)
            {
                result.Output = false;
                result.Message = ex.Message;
                return result;
            }
        }

        private ValidationDTO ValidateQAPicklist(QAPicklist entity)
        {
            var res = new ValidationDTO();
            //if(string.IsNullOrEmpty(entity.Caption))
            //{
            //    res.Output = false;
            //    res.Message = "Caption field is required";
            //    return res;
            //}

            if (string.IsNullOrEmpty(entity.Name))
            {
                res.Output = false;
                res.Message = "Name field is required..";
                return res;
            }

            //if (_qaPicklistRepository.TableAsNoTracking.Where(q => q.Id != entity.Id && q.Name == entity.Name).Any())
            if (_qaPicklistRepository.TableAsNoTracking.Where(q => q.Id != entity.Id && q.Name == entity.Name && q.PicklistTypeId == entity.PicklistTypeId).Any())
            {
                res.Output = false;
                res.Message = "Name cannot be duplicate";
                return res;
            }

            res.Output = true;
            return res;
        }
        public ValidationDTO Delete(Guid id)
        {
            var ok = new ValidationDTO();
            try
            {
                _qaPicklistRepository.Delete(id);
                ok.Output = _unitOfWork.Commit();
                return ok;
            }
            catch (Exception ex)
            {
                ok.Output = false;
                ok.Message = ex.Message;
                return ok;
            }
        }

 
        public ValidationDTO EditReorder(PickListItemsDTO entity)
        {        
            var result = new ValidationDTO();
            try
            {
                testList ted = new testList();
                ted.testItems = new List<test>();
               
                var one  = entity.Items.Select(e => new { e.Type }).Distinct(); //listing distinct Types

                foreach (var a in one)
                {
                    test ts = new test();
                    ts.Type = a.Type;
                    ts.count = 0;
                    ted.testItems.Add(ts);
                }


                foreach (var distType in ted.testItems)
                {
                    for (int i = 0; i < entity.Items.Count; i++)
                    {
                        if (entity.Items[i].Type == distType.Type)
                        {
                            distType.count++;
                            string varName = entity.Items[i].Name.ToString();
                            var model = _qaPicklistRepository.GetAllQueryable().Where(q => q.Name == varName).FirstOrDefault();
                            model.DisplayOrder = distType.count;
                            _qaPicklistRepository.Update(model);
                        }                      
                    }

                }

                result.Output = _unitOfWork.Commit();
                result.Message = "Reordering of QAPickList Successfully Updated";
                return result;

            }
            catch (Exception ex)
            {
                result.Output = false;
                result.Message = ex.Message;
                return result;
            }
        }

        public ValidationDTO EditReorder(string[] entity)
        {
            throw new NotImplementedException();
        }


        public class testList
        {
            public List<test> testItems { get; set; }
        }

        public class test
        {
            public string Type { get; set; }
            public int count { get; set; }
        }

        #endregion


    }

   

}
