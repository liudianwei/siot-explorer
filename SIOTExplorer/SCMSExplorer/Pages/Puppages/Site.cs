using System.Collections.Generic;
using System.Dynamic;
using System.Reflection;
using ProtocalManagement;
using SIOTExplorer.NodeDb;

namespace SCMSExplorer.Pages.Puppages;

public class Site
{
	public string Name { get; set; }

	public string Name_Bak { get; set; }

	public string Number { get; set; }

	public string Number_Bak { get; set; }

	public bool IsNew { get; set; }

	public IEnumerable<scmsInnerVariable> GetInnerVars(string protocal, string port, string number = null)
	{
		number = number ?? Number;
		List<scmsInnerVariable> list = new List<scmsInnerVariable>();
		ProtocalModel protocalModelByKey = ProtocalManagementHelper.Instance.GetProtocalModelByKey(protocal, deepCopy: false);
		if (protocalModelByKey?.siteParam?.innerVariables != null)
		{
			foreach (ExpandoObject innerVariable in protocalModelByKey.siteParam.innerVariables)
			{
				scmsInnerVariable scmsInnerVariable2 = new scmsInnerVariable();
				PropertyInfo[] properties = scmsInnerVariable2.GetType().GetProperties();
				foreach (PropertyInfo propertyInfo in properties)
				{
					if (((IDictionary<string, object>)innerVariable).ContainsKey(propertyInfo.Name))
					{
						if (propertyInfo.Name == "vName")
						{
							string value = string.Format(((IDictionary<string, object>)innerVariable)[propertyInfo.Name].ToString(), port, number);
							propertyInfo.SetValue(scmsInnerVariable2, value);
						}
						else
						{
							propertyInfo.SetValue(scmsInnerVariable2, ((IDictionary<string, object>)innerVariable)[propertyInfo.Name]);
						}
					}
				}
				list.Add(scmsInnerVariable2);
			}
		}
		return list;
	}

	private IEnumerable<scmsInnerVariable> GetModbusSerialInnerVars(string port, string number = null)
	{
		return new List<scmsInnerVariable>
		{
			new scmsInnerVariable
			{
				vName = port + "_Busy_" + number,
				vDesc = "正在执行",
				vDataType = "二进制变量",
				vInitType = "系统默认值"
			},
			new scmsInnerVariable
			{
				vName = port + "_Error_" + number,
				vDesc = "发生错误",
				vDataType = "二进制变量",
				vInitType = "系统默认值"
			},
			new scmsInnerVariable
			{
				vName = port + "_Code_" + number,
				vDesc = "错误代码",
				vDataType = "无符号16位整型",
				vInitType = "系统默认值",
				vMin = "0",
				vMax = "65535"
			},
			new scmsInnerVariable
			{
				vName = port + "_Text_" + number,
				vDesc = "错误内容",
				vDataType = "字符串",
				vInitType = "系统默认值"
			}
		};
	}

	private IEnumerable<scmsInnerVariable> GetHostLinkInnerVars(string port, string number = null)
	{
		return GetOnlyCommStatusInnerVars(port, number);
	}

	private IEnumerable<scmsInnerVariable> GetMewtocolInnerVars(string port, string number = null)
	{
		return GetOnlyCommStatusInnerVars(port, number);
	}

	private IEnumerable<scmsInnerVariable> GetOnlyCommStatusInnerVars(string port, string number = null)
	{
		return new List<scmsInnerVariable>
		{
			new scmsInnerVariable
			{
				vName = port + "_" + number,
				vDesc = "通讯状态",
				vDataType = "二进制变量",
				vInitType = "系统默认值"
			}
		};
	}

	public static bool IsSameType(string nameA, string nameB)
	{
		if (nameA?.Split('_').Length == nameB?.Split('_').Length)
		{
			return ((nameA != null) ? nameA.Split('_')[1] : null) == ((nameB != null) ? nameB.Split('_')[1] : null);
		}
		return false;
	}
}
