using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ManufacturingInformationSystem.Entities.Model;
using Repository.Pattern.Repositories;
using Repository.Pattern.UnitOfWork;
using Repository.Pattern.Infrastructure.Core;
using ManufacturingInformationSystem.Entities.DTOModel;
using System.Data.Entity.Infrastructure;

namespace Service.Pattern.Service.AndonStationBulb
{
    public class AndOnStationBulbService : IAndOnStationBulbService
    {
        #region Initialization
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IAndOnStationBulbRepository _andOnStationbulbRepository;
        private readonly IAndOnStationRepository _andOnStationRepository;
        private readonly IUnitOfWorkAsync _unitOfWork;
        #endregion
        #region AndOnStationBulb
        public AndOnStationBulbService(IUnitOfWorkAsync unitOfWork,
            IAuthenticationHelper authenticationHelper,
            IAndOnStationRepository andOnStationRepository,
            IAndOnStationBulbRepository andOnStationBulbRepository
            )
        {
            this._andOnStationbulbRepository = andOnStationBulbRepository;
            this._authenticationHelper = authenticationHelper;
            _andOnStationRepository = andOnStationRepository;
            this._unitOfWork = unitOfWork;
        }
        #endregion
        public IQueryable<AndOnStation> GetAllAndOnStationId()
        {
            return _andOnStationRepository.TableAsNoTracking;
        }
        public IQueryable<AndOnStationBulbDTO> GetAll()
        {
            try
            {
                var data = _andOnStationbulbRepository.TableAsNoTracking.Select(q => new AndOnStationBulbDTO()
                {
                    Id = q.Id,
                    AndOnStationId = q.AndOnStationId,
                    AndOnStationName = q.AndOnStation.Code,
                    UserName = q.UserName,
                    IP = q.IP,
                    BulbId = q.BulbId,
                    CreatedById = q.CreatedById,
                    CreatedDate = q.CreatedDate,
                    ModifiedById = q.ModifiedById,
                    ModifiedDate = q.ModifiedDate
                });
                return data;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public ValidationDTO CreateAndOnStationBulb(AndOnStationBulb entity)
        {
            var result = new ValidationDTO();
            try
            {
                var stationBulbData = GetAll();
                int stationRowCount = stationBulbData.Where(x => x.AndOnStationId == entity.AndOnStationId).Count();
                if (stationRowCount > 0)
                {
                    result.Output = false;
                    result.Message = "This station data is already exist";
                    return result;
                }
                result = ValidateAndOnStationBulb(entity);
                if (result.Output)
                {
                    var loggedInUser = _authenticationHelper.LoggedInUserID;
                    entity.Id = Guid.NewGuid();
                    entity.CreatedById = loggedInUser;
                    entity.CreatedDate = DateTime.Now;

                    _andOnStationbulbRepository.Insert(entity);

                    result.Output = _unitOfWork.Commit();
                    result.Message = "Station bulb Successfully Created";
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

        public ValidationDTO UpdateAndOnStationBulb(AndOnStationBulb entity)
        {
            var result = new ValidationDTO();
            try
            {
                var stationBulbData = GetAll();
                int stationRowCount = stationBulbData.Where(x => x.AndOnStationId == entity.AndOnStationId && x.Id != entity.Id).Count();
                result = ValidateAndOnStationBulb(entity);
                if (stationRowCount > 0)
                {
                    result.Output = false;
                    result.Message = "This station data is already exist";
                    return result;
                }
                if (result.Output)
                {
                    var loggedInUser = _authenticationHelper.LoggedInUserID;
                    entity.ModifiedDate = DateTime.Now;
                    entity.ModifiedById = loggedInUser;
                    _andOnStationbulbRepository.Update(entity);

                    result.Output = _unitOfWork.Commit();
                    result.Message = "Station bulb Successfully Updated";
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

        private ValidationDTO ValidateAndOnStationBulb(AndOnStationBulb entity)
        {
            var res = new ValidationDTO();
            if (string.IsNullOrEmpty(entity.IP))
            {
                res.Output = false;
                res.Message = "Ip field is required";
                return res;
            }

            if (string.IsNullOrEmpty(entity.BulbId.ToString()))
            {
                res.Output = false;
                res.Message = "Bulb Id field is required";
                return res;
            }
            if (string.IsNullOrEmpty(entity.AndOnStationId.ToString()))
            {
                res.Output = false;
                res.Message = "Station field is required";
                return res;
            }
            if (string.IsNullOrEmpty(entity.UserName.ToString()))
            {
                res.Output = false;
                res.Message = "User Name field is required";
                return res;
            }
            res.Output = true;
            return res;
        }


        public ValidationDTO DeleteAndOnStationBulb(Guid id)
        {
            var ok = new ValidationDTO();
            try
            {
                _andOnStationbulbRepository.Delete(id);
                ok.Output = _unitOfWork.Commit();
                return ok;
            }
            catch (DbUpdateException ex)
            {
                ok.Output = false;
                ok.Message = "Cannot delete this station because of dependencies.";
                return ok;
            }
            catch (Exception ex)
            {
                ok.Output = false;
                ok.Message = ex.Message;
                return ok;
            }
        }


        public AndOnStationBulb GetById(Guid id)
        {
            return _andOnStationbulbRepository.Find(id);
        }
    }
}
