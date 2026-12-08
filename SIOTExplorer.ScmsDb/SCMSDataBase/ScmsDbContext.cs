using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.IO;
using SYC.DBConnectionHelper;

namespace SCMSDataBase;

public class ScmsDbContext : DbContext
{
	public static string Path = string.Empty;

	public virtual DbSet<SCMSChartSetting> SCMSChartSetting { get; set; }

	public virtual DbSet<SCMSCpkDevTree> SCMSCpkDevTree { get; set; }

	public virtual DbSet<SCMSCpkHistory> SCMSCpkHistory { get; set; }

	public virtual DbSet<SCMSCpkInspectionProject> SCMSCpkInspectionProject { get; set; }

	public virtual DbSet<SCMSCpkProjectLineReation> SCMSCpkProjectLineReation { get; set; }

	public virtual DbSet<SCMSCpkProjectWorkshopReation> SCMSCpkProjectWorkshopReation { get; set; }

	public virtual DbSet<SCMSCpkRule> SCMSCpkRule { get; set; }

	public virtual DbSet<SCMSCpkSample> SCMSCpkSample { get; set; }

	public virtual DbSet<SCMSCpkSampleRelation> SCMSCpkSampleRelation { get; set; }

	public virtual DbSet<SCMSEquipmentAccount> SCMSEquipmentAccount { get; set; }

	public virtual DbSet<SCMSEquipmentAccountNode> SCMSEquipmentAccountNode { get; set; }

	public virtual DbSet<SCMSEquipmentAccountRecord> SCMSEquipmentAccountRecord { get; set; }

	public virtual DbSet<SCMSFileManageDeviceData> SCMSFileManageDeviceData { get; set; }

	public virtual DbSet<SCMSFileManageSOP> SCMSFileManageSOP { get; set; }

	public virtual DbSet<SCMSFormula> SCMSFormula { get; set; }

	public virtual DbSet<SCMSFormulaContent> SCMSFormulaContent { get; set; }

	public virtual DbSet<SCMSFormulaTemplate> SCMSFormulaTemplate { get; set; }

	public virtual DbSet<SCMSFormulaTemplateProject> SCMSFormulaTemplateProject { get; set; }

	public virtual DbSet<SCMSModel> SCMSModel { get; set; }

	public virtual DbSet<SCMSChildMenu> SCMSChildMenu { get; set; }

	public virtual DbSet<SCMSRealtimeAlarm> SCMSRealtimeAlarm { get; set; }

	public virtual DbSet<SCMSHistoryAlarm> SCMSHistoryAlarm { get; set; }

	public virtual DbSet<SCMSLoginRecord> SCMSLoginRecord { get; set; }

	public virtual DbSet<SCMSMaintainRecord> SCMSMaintainRecord { get; set; }

	public virtual DbSet<SCMSMainMenu> SCMSMainMenu { get; set; }

	public virtual DbSet<SCMSMaintenancePlan> SCMSMaintenancePlan { get; set; }

	public virtual DbSet<SCMSMaintenanceTask> SCMSMaintenanceTask { get; set; }

	public virtual DbSet<SCMSModulePara> SCMSModulePara { get; set; }

	public virtual DbSet<SCMSModuleParaEume> SCMSModuleParaEume { get; set; }

	public virtual DbSet<SCMSNewSeries> SCMSNewSeries { get; set; }

	public virtual DbSet<SCMSNewSeriesGroup> SCMSNewSeriesGroup { get; set; }

	public virtual DbSet<SCMSOperateRecord> SCMSOperateRecord { get; set; }

	public virtual DbSet<SCMSOrderMessage> SCMSOrderMessage { get; set; }

	public virtual DbSet<SCMSPointInspectionPlan> SCMSPointInspectionPlan { get; set; }

	public virtual DbSet<SCMSPointInspectionPlanDeviceStandard> SCMSPointInspectionPlanDeviceStandard { get; set; }

	public virtual DbSet<SCMSPointInspectionStandard> SCMSPointInspectionStandard { get; set; }

	public virtual DbSet<SCMSPointInspectionStandardDevice> SCMSPointInspectionStandardDevice { get; set; }

	public virtual DbSet<SCMSPointInspectionStandardProject> SCMSPointInspectionStandardProject { get; set; }

	public virtual DbSet<SCMSPointInspectionTask> SCMSPointInspectionTask { get; set; }

	public virtual DbSet<SCMSPointInspectionTaskDevice> SCMSPointInspectionTaskDevice { get; set; }

	public virtual DbSet<SCMSPointInspectionTaskProject> SCMSPointInspectionTaskProject { get; set; }

	public virtual DbSet<SCMSRepairManagePlan> SCMSRepairManagePlan { get; set; }

	public virtual DbSet<SCMSRepairManageTask> SCMSRepairManageTask { get; set; }

	public virtual DbSet<SCMSRight> SCMSRight { get; set; }

	public virtual DbSet<SCMSRole> SCMSRole { get; set; }

	public virtual DbSet<SCMSRoleRight> SCMSRoleRight { get; set; }

	public virtual DbSet<SCMSSparePartAccount> SCMSSparePartAccount { get; set; }

	public virtual DbSet<SCMSSparePartAccountNode> SCMSSparePartAccountNode { get; set; }

	public virtual DbSet<SCMSSparePartAccountRecord> SCMSSparePartAccountRecord { get; set; }

	public virtual DbSet<SCMSTimeStatisticsData> SCMSTimeStatisticsData { get; set; }

	public virtual DbSet<SCMSUnQualitiedReasonBool> SCMSUnQualitiedReasonBool { get; set; }

	public virtual DbSet<SCMSUnQualitiedReasonInt> SCMSUnQualitiedReasonInt { get; set; }

	public virtual DbSet<SCMSUser> SCMSUser { get; set; }

	public virtual DbSet<SCMSUserRight> SCMSUserRight { get; set; }

	public virtual DbSet<SCMSVulnerablePart> SCMSVulnerablePart { get; set; }

	public virtual DbSet<SCMSVulnerablePartRecord> SCMSVulnerablePartRecord { get; set; }

	public virtual DbSet<SCMSWorkProject1> SCMSWorkProject1 { get; set; }

	public virtual DbSet<SCMSWorkSection1> SCMSWorkSection1 { get; set; }

	public virtual DbSet<SCMSWorkStep1> SCMSWorkStep1 { get; set; }

	public virtual DbSet<SCMSClass> SCMSClass { get; set; }

	public virtual DbSet<SCMSShifts> SCMSShifts { get; set; }

	public virtual DbSet<SCMSSystemTime> SCMSSystemTimes { get; set; }

	public virtual DbSet<SCMSScheduleRecord> SCMSScheduleRecord { get; set; }

	public virtual DbSet<SCMSScheduleFontSetting> SCMSScheduleFontSetting { get; set; }

	public static string GetDbFilePath()
	{
		return System.IO.Path.Combine(Path, "datasource\\scms.db");
	}

	public ScmsDbContext()
		: base(EFHelper.GetSQLiteConnection(GetDbFilePath()), contextOwnsConnection: true)
	{
	}

	protected override void OnModelCreating(DbModelBuilder modelBuilder)
	{
		modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();
		modelBuilder.Conventions.Remove<OneToManyCascadeDeleteConvention>();
		modelBuilder.Conventions.Remove<ManyToManyCascadeDeleteConvention>();
		modelBuilder.Configurations.AddFromAssembly(typeof(ScmsDbContext).Assembly);
		Database.SetInitializer(new ScmsDbInitializer(modelBuilder));
	}
}
