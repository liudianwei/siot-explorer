using System;

namespace SYC.SCMS.AttributeInfo;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
public class RightInfoAttribute : Attribute
{
	protected int m_modelRightNo;

	protected Guid m_modelRightID;

	protected string m_modelRightName;

	protected string m_modelRightDescribe;

	public int ModeRightlNo => m_modelRightNo;

	public Guid ModelRightID => m_modelRightID;

	public string ModelRightName => m_modelRightName;

	public string ModelRightDescribe => m_modelRightDescribe;

	public RightInfoAttribute(string argModelRightID, string argModelRightName, string argModelRightDescribe, int argModelRightNo = 1)
	{
		m_modelRightID = new Guid(argModelRightID);
		m_modelRightName = argModelRightName;
		m_modelRightDescribe = argModelRightDescribe;
		m_modelRightNo = argModelRightNo;
	}
}
