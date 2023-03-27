using ManufacturingInformationSystem.Entities.DTOModel;
using Repository.Pattern.Ef6;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using Microsoft.AspNet.Identity.EntityFramework;
using Repository.Identity;
using System.Data.Entity.ModelConfiguration.Conventions;
using ManufacturingInformationSystem.Entities.Model;

namespace ManufacturingInformationSystem.Data
{
    public class ApplicationDBContext : DataContext
    {
        static ApplicationDBContext()
        {
            //Database.SetInitializer<ApplicationDBContext>(null);
        }

        public ApplicationDBContext()
            : base("Name=ApplicationContext")
        {
            Configuration.LazyLoadingEnabled = true;
            Configuration.ProxyCreationEnabled = true;
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Conventions.Remove<OneToManyCascadeDeleteConvention>();
            modelBuilder.Entity<ApplicationUser>().ToTable("ApplicationUser");
            modelBuilder.Entity<ApplicationRole>().ToTable("ApplicationRole");
            modelBuilder.Entity<ApplicationUserRole>().ToTable("ApplicationUserRole");
            modelBuilder.Entity<ApplicationUserLogin>().ToTable("ApplicationUserLogin");
            modelBuilder.Entity<ApplicationUserClaim>().ToTable("ApplicationUserClaim");

            modelBuilder.Entity<ProjectSheetQualityModuleDetail>()
                .Property(p => p.InputValue)
                .HasPrecision(20, 6);
            modelBuilder.Entity<ProjectSheetQualityModuleDetail>()
                .Property(p => p.FailedValue)
                .HasPrecision(20, 6);

            modelBuilder.Entity<TruckFamilyQualityModuleQuestionRange>()
                .Property(p => p.UpperLimit)
                .HasPrecision(20, 6);
            modelBuilder.Entity<TruckFamilyQualityModuleQuestionRange>()
                .Property(p => p.LowerLimit)
                .HasPrecision(20, 6);
        }

        public static ApplicationDBContext Create()
        {
            return new ApplicationDBContext();
        }

        public DbSet<ApplicationUserRole> ApplicationUserRole { get; set; }
        public virtual DbSet<ApplicationModule> ApplicationModule { get; set; }
        public virtual DbSet<ApplicationRoleModule> ApplicationRoleModule { get; set; }
        public virtual DbSet<ApplicationUserModule> ApplicationUserModule { get; set; }


        public virtual DbSet<UserType> UserType { get; set; }
        public virtual DbSet<ApplicationUserType> ApplicationUserType { get; set; }



        public virtual DbSet<TruckModel> TruckModel { get; set; }        

        public virtual DbSet<Station> ECRType { get; set; }
        public virtual DbSet<ECRStatus> ECRStatus { get; set; }
        public virtual DbSet<BlacklistPasscode> BlacklistPasscode { get; set; }

        public System.Data.Entity.DbSet<ManufacturingInformationSystem.Entities.Model.ProcessingStage> ProcessingStages { get; set; }
        public DbSet<ProjectSheet> ProjectSheet { get; set; }
        public DbSet<ProductionOrdersStatus> ProductionOrdersStatus { get; set; }
        public DbSet<JobCard> JobCard { get; set; }

        public DbSet<ProjectSheetStationScanLog> ProjectSheetStationScanLog { get; set; }

        public DbSet<Reason> Reason { get; set; }
        public DbSet<ProjectSheetScanLogComment> ProjectSheetScanLogComment { get; set; }
        public DbSet<ProjectSheetScanLogCommentReason> ProjectSheetScanLogCommentReason { get; set; }
        public DbSet<ProjectSheetSchedule> ProjectSheetSchedule { get; set; }
        public DbSet<ProjectSheetStationScanSnapShot> ProjectSheetStationScanSnapShot { get; set; }
        public DbSet<ScanStatus> ScanStatus { get; set; }
        public DbSet<ApplicationConfig> ConfigurationNumberOfDays { get; set; }
        public DbSet<MISImport> MISImport { get; set; }
        public DbSet<AndOnCategory> AndOnCategory { get; set; }
        public DbSet<AndOnLocation> AndOnLocation { get; set; }
        public DbSet<AndOnIssueLevel> AndOnIssueLevel { get; set; }
        public DbSet<UserNotificationMatrix> UserNotificationMatrix { get; set; }
        public DbSet<AndOnStation> AndOnStation { get; set; }
        public DbSet<CellProvider> CellProvider { get; set; }
        public DbSet<AndOnStationStatus> AndOnStationStatus { get; set; }
        public DbSet<AndOnEvent> AndOnEvent { get; set; }
        public DbSet<MISShiftEvent> MISShiftEvent { get; set; }
        public DbSet<AndOnStationBulb> AndOnStationBulb { get; set; }
        public DbSet<AndOnEventStoppage> AndOnEventStoppage { get; set; }

        public DbSet<SequenceMigration> SequenceMigration { get; set; }
        public virtual DbSet<AdjustmentRootCause> AdjustmentRootCause { get; set; }

        public virtual DbSet<QAQuestionCategory> QAQuestionCategory { get; set; }
        public virtual DbSet<QAQuestionSeverity> QAQuestionSeverity { get; set; }
        public virtual DbSet<QAPicklist> QAPicklist { get; set; }
        public virtual DbSet<PickListType> PickListType { get; set; }


        public virtual DbSet<QuestionType> QuestionType { get; set; }
        public virtual DbSet<QualityModule> QualityModule { get; set; }
        public virtual DbSet<TruckFamilyQualityModuleQuestionSet> TruckFamilyQualityModuleQuestionSet { get; set; }
        public virtual DbSet<TruckFamilyQualityModuleQuestion> TruckFamilyQualityModuleQuestion { get; set; }
        public virtual DbSet<TruckFamilyQualityModuleQuestionRange> TruckFamilyQualityModuleQuestionRange { get; set; }
        public virtual DbSet<QualityCheckResult> QualityCheckResult { get; set; }
        public virtual DbSet<ProjectSheetQualityModule> ProjectSheetQualityModule { get; set; }
        public virtual DbSet<ProjectSheetQualityModuleReturnToAdjust>  ProjectSheetQualityModuleReturnToAdjust { get; set; }
        public virtual DbSet<ProjectSheetQualityModuleReturnToAdjustCount> ProjectSheetQualityModuleReturnToAdjustCount { get; set; }        
        public virtual DbSet<ProjectSheetQualityModuleDetail> ProjectSheetQualityModuleDetail { get; set; }   
        public virtual DbSet<ProjectSheetQualityModuleDetailPickList> ProjectSheetQualityModuleDetailPickList { get; set; }
        public virtual DbSet<QAIssueImages> QAIssueImages { get; set; }
        public virtual DbSet<AndonIssueResponseType> AndonIssueResponseType { get; set; }
        public virtual DbSet<AndonEventResponse> AndonEventResponse { get; set; }
        public virtual DbSet<AndonEventResponseFlash> AndonEventResponseFlash { get; set; }
        public virtual DbSet<TaktTime> TaktTime { get; set; }
        public virtual DbSet<ProcessSheetSubScheduleProcessingStageStatus> ProcessSheetSubScheduleProcessingStageStatus { get; set; }
        public virtual DbSet<ProcessSheetSubSchedulePicklist> ProcessSheetSubSchedulePicklist { get; set; }
        public virtual DbSet<ProcessSheetSubSchedulePicklistProcessingStage> ProcessSheetSubSchedulePicklistProcessingStage { get; set; }
        public virtual DbSet<ProcessSheetSubSchedules> ProcessSheetSubSchedules { get; set; }
        public virtual DbSet<ProcessSheetSubSchedulePicklistProcessingStageLog> ProcessSheetSubSchedulePicklistProcessingStageLog { get; set; }
        public virtual DbSet<SubScheduleProcessingStage> SubScheduleProcessingStage { get; set; }
        public virtual DbSet<ProcessSheetCTWTScheduleProcessingStageStatus> ProcessSheetCTWTScheduleProcessingStageStatus { get; set; }
        public virtual DbSet<ProcessSheetCTWTSchedulePicklist> ProcessSheetCTWTSchedulePicklist { get; set; }
        public virtual DbSet<ProcessSheetCTWTSchedulePicklistProcessingStage> ProcessSheetCTWTSchedulePicklistProcessingStage { get; set; }
        public virtual DbSet<ProcessSheetCTWTSchedules> ProcessSheetCTWTSchedules { get; set; }
        public virtual DbSet<ProcessSheetCTWTSchedulePicklistProcessingStageLog> ProcessSheetCTWTSchedulePicklistProcessingStageLog { get; set; }
        public virtual DbSet<CTWTScheduleProcessingStage> CTWTScheduleProcessingStage { get; set; }
        public virtual DbSet<ProcessSheetMaterialsProcessingStageStatus> ProcessSheetMaterialsProcessingStageStatus { get; set; }
        public virtual DbSet<ProcessSheetMaterialsProcessingStage> ProcessSheetMaterialsProcessingStage { get; set; }
        public virtual DbSet<ProcessSheetMaterials> ProcessSheetMaterials { get; set; }
        public virtual DbSet<ProcessSheetMaterialsProcessingStageLog> ProcessSheetMaterialsProcessingStageLog { get; set; }
        public virtual DbSet<MaterialsProcessingStage> MaterialsProcessingStage { get; set; }

        public virtual DbSet<TruckFamilyQualityModuleQuestionFile>  TruckFamilyQualityModuleQuestionFiles { get; set; }
    }
}
