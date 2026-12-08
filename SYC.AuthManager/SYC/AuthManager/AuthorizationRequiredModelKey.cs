namespace SYC.AuthManager;

public enum AuthorizationRequiredModelKey
{
	NewTrendChart = 3,
	SCMSExplorerBoardManage = 4,
	Formula = 5,
	ProcessConfigure = 6,
	ProcessParaReport = ProcessConfigure,
	ProcessPara = ProcessConfigure,
	QualityMain = 7,
	EquipmentAccount = 8,
	SparePartsManage = EquipmentAccount,
	VulnerablePartManage = 9,
	PointInspectionManage = VulnerablePartManage,
	MaintenanceManage = VulnerablePartManage,
	RepairManage = VulnerablePartManage,
	FileManage = VulnerablePartManage,
	OEEAnalysis = 10,
	ScheduleManage = 11,
	SCMSExplorerShiftConfig = ScheduleManage,
	SCMSExplorerWebPublish = 12,
	SCMSExplorerDataToCloud = 13,
	CSharpDevelopment = 14,
	SCMSExplorerApp = 15
}
