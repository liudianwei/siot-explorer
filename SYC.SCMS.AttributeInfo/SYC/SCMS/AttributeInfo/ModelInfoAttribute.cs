using System;

namespace SYC.SCMS.AttributeInfo;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public class ModelInfoAttribute : Attribute
{
	protected string m_viewName;

	protected string m_groupKey;

	protected string m_groupName;

	protected string m_modelKey;

	protected string m_modelName;

	protected Guid m_groupID;

	protected Guid m_modelID;

	public string ViewName => m_viewName;

	public string GroupKey => m_groupKey;

	public string GroupName => m_groupName;

	public string ModelKey => m_modelKey;

	public string ModelName => m_modelName;

	public Guid GroupID => m_groupID;

	public Guid ModelID => m_modelID;

	public ModelInfoAttribute(string argViewName, string argGroupID, string argGroupKey, string argGroupName, string argModelID, string argModelKey, string argModelName)
	{
		m_viewName = argViewName;
		m_groupID = new Guid(argGroupID);
		m_groupKey = argGroupKey;
		m_groupName = argGroupName;
		m_modelID = new Guid(argModelID);
		m_modelKey = argModelKey;
		m_modelName = argModelName;
	}
}
