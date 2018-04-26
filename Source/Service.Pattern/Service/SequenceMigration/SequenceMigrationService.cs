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
using System.Data.Entity.Infrastructure;
using System.Data.Entity;
using Newtonsoft.Json;

namespace Service.Pattern.Service
{
    public class SequenceMigrationService : ISequenceMigrationService
    {
        private readonly ISequenceMigrationRepository _sequenceMigrationRepo;
        #region Initialization

        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly IProjectSheetRepository _projectSheetRepository;
        private readonly IProcessingStageRepository _processStageRepo;

        public SequenceMigrationService(
            IUnitOfWorkAsync unitOfWork,
            IAuthenticationHelper authenticationHelper,
            IProjectSheetRepository projectSheetRepository,
            IProcessingStageRepository processStageRepo,
            ISequenceMigrationRepository sequenceMigrationRepo
            )
        {
            this._authenticationHelper = authenticationHelper;
            this._unitOfWork = unitOfWork;
            _projectSheetRepository = projectSheetRepository;
            this._processStageRepo = processStageRepo;

            this._sequenceMigrationRepo = sequenceMigrationRepo;
        }

        #endregion

        public bool CheckSequenceMigrationExist()
        {
            var query = _sequenceMigrationRepo.GetAllQueryable()
                .Where(q => q.MigrationDoneDate.Year == DateTime.Now.Year).Any();
            if(query)
            {
                return true;
            }
            return false;
        }

        public ValidationDTO Resequence(SequenceMigration model)
        {
            var result = new ValidationDTO();
            try
            {
                var loggedInUser = _authenticationHelper.LoggedInUserID;
                var _lastStage = _processStageRepo.GetAllQueryable().OrderByDescending(x => x.SequenceNumber).FirstOrDefault();

                var closedProjects = _projectSheetRepository.GetAllQueryable().Where(q => q.CurrentStation.ProcessingStageId == _lastStage.Id && q.SequenceNumber != 0).ToList();
                var hvProjects = _projectSheetRepository.GetAllQueryable().Where(q => q.CurrentStation.ProcessingStageId != _lastStage.Id && q.TruckModel.TruckModelCategory.Name == "hvline" && q.SequenceNumber != 0).OrderBy(q => q.SequenceNumber).ToList();
                var lvProjects = _projectSheetRepository.GetAllQueryable().Where(q => q.CurrentStation.ProcessingStageId != _lastStage.Id && q.TruckModel.TruckModelCategory.Name == "lvline" && q.SequenceNumber != 0).OrderBy(q => q.SequenceNumber).ToList();
                var class3Projects = _projectSheetRepository.GetAllQueryable().Where(q => q.CurrentStation.ProcessingStageId != _lastStage.Id && q.TruckModel.TruckModelCategory.Name == "class3line" && q.SequenceNumber != 0).OrderBy(q => q.SequenceNumber).ToList();

                //var hvProjects = _projectSheetRepository.GetAllQueryable().Where(q => q.CurrentStation.ProcessingStageId != _lastStage.Id && q.TruckModel.TruckModelCategory.Name == "hvline" && q.SequenceNumber != 0).OrderBy(q => q.SequenceNumber).ToList();
                //var lvProjects = _projectSheetRepository.GetAllQueryable().Where(q => q.CurrentStation.ProcessingStageId != _lastStage.Id && q.TruckModel.TruckModelCategory.Name == "lvline" && q.SequenceNumber != 0).OrderBy(q => q.SequenceNumber).ToList();
                //var class3Projects = _projectSheetRepository.GetAllQueryable().Where(q => q.CurrentStation.ProcessingStageId != _lastStage.Id && q.TruckModel.TruckModelCategory.Name == "class3line" && q.SequenceNumber != 0).OrderBy(q => q.SequenceNumber).ToList();

                int seqNum = 0;
                foreach(var item in hvProjects)
                {
                    int newSeqNum = seqNum;
                    var hvProject = item;
                    hvProject.SequenceNumber = ++seqNum;
                    hvProject.ModifiedDate = DateTime.Now;
                    hvProject.ModifiedBy = loggedInUser;
                    //item.SequenceNumber = ++seqNum;
                    //item.ModifiedDate = DateTime.Now;
                    //item.ModifiedBy = loggedInUser;

                    _projectSheetRepository.Update(hvProject);

                }
                seqNum = 0;
                foreach (var item in lvProjects)
                {
                    int newSeqNum = seqNum;
                    var lvProject = item;
                    lvProject.SequenceNumber = ++seqNum;
                    lvProject.ModifiedDate = DateTime.Now;
                    lvProject.ModifiedBy = loggedInUser;

                    _projectSheetRepository.Update(lvProject);
                }
                seqNum = 0;
                foreach (var item in class3Projects)
                {
                    int newSeqNum = seqNum;
                    var class3Project = item;
                    class3Project.SequenceNumber = ++seqNum;
                    class3Project.ModifiedDate = DateTime.Now;
                    class3Project.ModifiedBy = loggedInUser;

                    _projectSheetRepository.Update(class3Project);
                }

                foreach (var item in closedProjects)
                {
                    var closedProject = item;
                    closedProject.SequenceNumber = 0;
                    closedProject.ModifiedDate = DateTime.Now;
                    closedProject.ModifiedBy = loggedInUser;

                    _projectSheetRepository.Update(closedProject);
                }

                _sequenceMigrationRepo.Insert(model);

                result.Output = _unitOfWork.Commit();
                if (result.Output)
                {
                    result.Message = "Sequence Number Migration completed successfully..";
                }
                else
                {
                    result.Message = "Sequence Number Migration failed to complete.";
                }
                return result;
            }
            catch(Exception ex)
            {
                result.Output = false;
                return result;
            }
            //this._sequenceMigrationRepo.Insert(model);
        }
    }
}
