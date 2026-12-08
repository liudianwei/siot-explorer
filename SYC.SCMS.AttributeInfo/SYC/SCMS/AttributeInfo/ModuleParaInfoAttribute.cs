using System;

namespace SYC.SCMS.AttributeInfo;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
public class ModuleParaInfoAttribute : Attribute
{
	protected string m_moduleName;

	protected Guid m_moduleID;

	protected Guid m_paraID;

	protected string m_paraType;

	protected string m_paraName;

	protected string m_defalutValue;

	public string ModuleName => m_moduleName;

	public Guid ModuleID => m_moduleID;

	public Guid ParaID => m_paraID;

	public string ParaType => m_paraType;

	public string ParaName => m_paraName;

	public string DefalutValue => m_defalutValue;

	public ModuleParaInfoAttribute(string argModuleName, string argModuleID, string argParaID, string argParaType, string argParaName, string argDefalutValue)
	{
		m_moduleName = argModuleName;
		m_moduleID = new Guid(argModuleID);
		m_paraID = new Guid(argParaID);
		m_paraType = argParaType;
		m_paraName = argParaName;
		m_defalutValue = argDefalutValue;
	}
}
