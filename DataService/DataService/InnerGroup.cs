using System.Collections.Generic;
using System.Threading;

namespace DataService;

public class InnerGroup
{
	public static List<InnerTag> _innerlist = new List<InnerTag>();

	private bool _isActive;

	public bool IsActive
	{
		get
		{
			return _isActive;
		}
		set
		{
			_isActive = value;
			if (value)
			{
				int _updateRate = 100;
				object[] paras = new object[1] { _updateRate };
				Thread thread = new Thread(RefleshRedisInnerData);
				thread.IsBackground = true;
				thread.Start(paras);
			}
		}
	}

	public bool AddItems(List<InnerTag> items)
	{
		Dictionary<string, object> pList = new Dictionary<string, object>();
		foreach (InnerTag item in items)
		{
			object value = null;
			switch (item.DataType)
			{
			case DataType.BOOL:
				value = false;
				break;
			case DataType.SBYTE:
				value = 0;
				break;
			case DataType.BYTE:
				value = 0;
				break;
			case DataType.INT16:
				value = 0;
				break;
			case DataType.UINT16:
				value = 0;
				break;
			case DataType.INT32:
				value = 0;
				break;
			case DataType.UINT32:
				value = 0;
				break;
			case DataType.FLOAT:
				value = 0;
				break;
			case DataType.STR:
				value = "";
				break;
			case DataType.DOUBLE:
				value = 0;
				break;
			case DataType.CHARAS:
				value = "";
				break;
			case DataType.DATE:
				value = "";
				break;
			}
			if (!pList.ContainsKey(item.Name))
			{
				pList.Add(item.Name, value);
			}
			else
			{
				pList[item.Name] = value;
			}
		}
		return true;
	}

	private void RefleshRedisInnerData(object para)
	{
		using ManualResetEvent mre = new ManualResetEvent(initialState: false);
		int CycleTime = (int)((object[])para)[0];
		while (true)
		{
			for (int i = 0; i < _innerlist.Count; i++)
			{
				_ = _innerlist[i].Name;
			}
			mre.WaitOne(CycleTime);
		}
	}
}
