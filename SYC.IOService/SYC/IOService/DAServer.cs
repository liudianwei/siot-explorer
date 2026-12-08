using System;
using System.Collections.Generic;
using System.Configuration;
using System.Threading;
using ClientDriver;
using DataService;
using DatabaseLib;

namespace SYC.IOService;

public class DAServer : IDataServer, IDisposable, IHDAServer
{
	private int CYCLE = 10000;

	private const char SPLITCHAR = '.';

	private const string SERVICELOGSOURCE = "ClientService";

	private const string SERVICELOGNAME = "ClientService";

	public static Dictionary<string, TagMetaData> TagItems = new Dictionary<string, TagMetaData>();

	private List<TagMetaData> _list;

	private object _syncRoot;

	private Timer timer;

	private Dictionary<string, ITag> _mapping;

	private List<Scaling> _scales;

	private ClientReader reader;

	private ClientGroup group;

	private ExpressionEval reval;

	private object _asyncAlarm = new object();

	private string[] itemList;

	public ITag this[Guid id]
	{
		get
		{
			int index = GetItemProperties(id);
			if (index >= 0)
			{
				return this[_list[index].Name];
			}
			return null;
		}
	}

	public ITag this[string name]
	{
		get
		{
			if (string.IsNullOrEmpty(name))
			{
				return null;
			}
			_mapping.TryGetValue(name.ToUpper(), out var dataItem);
			return dataItem;
		}
	}

	public IList<TagMetaData> MetaDataList => _list;

	public IList<Scaling> ScalingList => _scales;

	public object SyncRoot
	{
		get
		{
			if (_syncRoot == null)
			{
				Interlocked.CompareExchange(ref _syncRoot, new object(), null);
			}
			return _syncRoot;
		}
	}

	public IEnumerable<IDriver> Drivers
	{
		get
		{
			yield return reader;
		}
	}

	public ExpressionEval Eval => reval;

	public DAServer()
	{
		_scales = new List<Scaling>();
		reval = new ExpressionEval(this);
		InitClient();
		InitServerBySQLite();
		InitConnection();
	}

	public int Write(string name, string value)
	{
		return this[name]?.Write(value) ?? (-1);
	}

	public int Write(Guid id, string value)
	{
		return this[id]?.Write(value) ?? (-1);
	}

	public bool Update(string name)
	{
		return this[name].Refresh();
	}

	public bool Update(Guid id)
	{
		return this[id].Refresh();
	}

	private void InitClient()
	{
		string sLine = ConfigurationManager.AppSettings["ServerName"];
		IDriver driver = AddDriver(default, "Client2", null, null, null, null);
		driver.ServerName = (string.IsNullOrEmpty(sLine) ? Environment.MachineName : sLine);
		driver.TimeOut = 20000;
		driver.Connect();
	}

	private void InitConnection()
	{
		reader.OnError += reader_OnClose;
		if (reader.IsClosed)
		{
			reader.Connect();
		}
		if (group != null)
		{
			group.IsActive = true;
			timer = new Timer(OnTimer, null, CYCLE, CYCLE);
		}
	}

	private void OnTimer(object o)
	{
		if (reader != null && reader.IsClosed)
		{
			reader.Connect();
		}
		if (group != null)
		{
			group.IsActive = true;
		}
	}

	private void InitServerBySQLite()
	{
	}

	public HistoryData[] BatchRead(DataSource source, bool sync, params ITag[] itemArray)
	{
		if (group == null)
		{
			return null;
		}
		return group.BatchRead(source, sync, itemArray);
	}

	public int BatchWrite(Dictionary<string, object> tags, bool sync)
	{
		if (group == null)
		{
			return -1;
		}
		SortedDictionary<ITag, object> dict = new SortedDictionary<ITag, object>();
		foreach (KeyValuePair<string, object> item in tags)
		{
			ITag tag = this[item.Key];
			if (tag != null)
			{
				dict.Add(tag, item.Value);
			}
		}
		return group.BatchWrite(dict, sync);
	}

	public IDriver AddDriver(Guid id, string name, string supplier, string model, string assembly, string className)
	{
		if (reader == null)
		{
			reader = new ClientReader(this, id, name);
		}
		return reader;
	}

	public bool RemoveDriver(IDriver device)
	{
		lock (SyncRoot)
		{
			if (device == reader)
			{
				device?.Dispose();
				device = null;
				return true;
			}
			return false;
		}
	}

	private void reader_OnClose(object sender, IOErrorEventArgs e)
	{
	}

	public bool AddItemIndex(string key, ITag value)
	{
		key = key.ToUpper();
		if (_mapping.ContainsKey(key))
		{
			return false;
		}
		_mapping.Add(key, value);
		return true;
	}

	public bool RemoveItemIndex(string key)
	{
		return _mapping.Remove(key.ToUpper());
	}

	private void cond_AckAlarm(object sender, EventArgs e)
	{
	}

	public IEnumerable<string> BrowseItems(BrowseType browseType, string tagName, DataType dataType)
	{
		lock (SyncRoot)
		{
			if (_list.Count == 0)
			{
				yield break;
			}
			int len = _list.Count;
			if (itemList == null)
			{
				itemList = new string[len];
				for (int i = 0; i < len; i++)
				{
					itemList[i] = _list[i].Name;
				}
				Array.Sort(itemList);
			}
			int ii = 0;
			bool hasTag = !string.IsNullOrEmpty(tagName);
			bool first = true;
			string str = (hasTag ? (tagName + ".") : string.Empty);
			if (hasTag)
			{
				ii = Array.BinarySearch(itemList, tagName);
				if (ii < 0)
				{
					first = false;
				}
				ii = Array.BinarySearch(itemList, str);
				if (ii < 0)
				{
					ii = ~ii;
				}
			}
			int num;
			do
			{
				if (first & hasTag)
				{
					first = false;
					yield return tagName;
				}
				string temp = itemList[ii];
				if (hasTag && !temp.StartsWith(str, StringComparison.Ordinal))
				{
					break;
				}
				if (dataType == DataType.NONE || _mapping[temp].Address.VarType == dataType)
				{
					bool b3 = true;
					if (browseType != BrowseType.Flat)
					{
						string curr = temp + ".";
						int index = Array.BinarySearch(itemList, ii, len - ii, curr);
						if (index < 0)
						{
							index = ~index;
						}
						b3 = itemList[index].StartsWith(curr, StringComparison.Ordinal);
						if (browseType == BrowseType.Leaf)
						{
							b3 = !b3;
						}
					}
					if (b3)
					{
						yield return temp;
					}
				}
				num = ii + 1;
				ii = num;
			}
			while (num < len);
		}
	}

	public int GetScaleByID(Guid Id)
	{
		if (_scales == null || _scales.Count == 0)
		{
			return -1;
		}
		return _scales.BinarySearch(new Scaling
		{
			ID = Id
		});
	}

	public IGroup GetGroupByName(string name)
	{
		return group;
	}

	public void ActiveItem(bool active, params ITag[] items)
	{
		Dictionary<IGroup, List<Guid>> dict = new Dictionary<IGroup, List<Guid>>();
		for (int i = 0; i < items.Length; i++)
		{
			List<Guid> list = null;
			ITag item = items[i];
			dict.TryGetValue(item.Parent, out list);
			if (list != null)
			{
				list.Add(item.ID);
				continue;
			}
			dict.Add(item.Parent, new List<Guid> { item.ID });
		}
		foreach (KeyValuePair<IGroup, List<Guid>> grp in dict)
		{
			grp.Key.SetActiveState(active, grp.Value.ToArray());
		}
	}

	public int GetItemProperties(Guid id)
	{
		return _list.BinarySearch(new TagMetaData
		{
			ID = id
		});
	}

	public IEnumerable<HistoryData> ReadAtTime(params DateTime[] timeStamps)
	{
		return null;
	}

	public IEnumerable<HistoryData> ReadAtTime(short ID, params DateTime[] timeStamps)
	{
		return null;
	}

	public IEnumerable<HistoryData> ReadRaw(DateTime start, DateTime end)
	{
		if (end < start)
		{
			return null;
		}
		try
		{
			if (HDAIOHelper.FindFile(end) && DateTime.Today > end.Date)
			{
				return ReadFromFile(start, end);
			}
			return group.SendHdaRequest(start, end);
		}
		catch (Exception)
		{
			return null;
		}
	}

	public IEnumerable<HistoryData> ReadRaw(DateTime start, DateTime end, Guid ID)
	{
		if (end < start)
		{
			return null;
		}
		try
		{
			if (HDAIOHelper.FindFile(end) && DateTime.Today > end.Date)
			{
				return ReadFromFile(start, end, ID);
			}
			return group.SendHdaRequest(start, end, ID);
		}
		catch (Exception)
		{
			return null;
		}
	}

	private IEnumerable<HistoryData> ReadFromFile(DateTime start, DateTime end, Guid ID)
	{
		int eyear = end.Year;
		int syear = start.Year;
		int emonth = end.Month;
		int smonth = start.Month;
		for (int year = syear; year <= eyear; year++)
		{
			for (int month = ((year != syear) ? 1 : smonth); month <= ((year == eyear) ? emonth : 12); month++)
			{
				IEnumerable<HistoryData> result = HDAIOHelper.LoadFromFile((year == syear && month == smonth) ? start : new DateTime(year, month, 1), (year == eyear && month == emonth) ? end : new DateTime(year, month, 1).AddMonths(1).AddMilliseconds(-2.0), ID);
				if (result == null)
				{
					continue;
				}
				foreach (HistoryData item in result)
				{
					yield return item;
				}
			}
		}
	}

	private IEnumerable<HistoryData> ReadFromFile(DateTime start, DateTime end)
	{
		int eyear = end.Year;
		int syear = start.Year;
		int emonth = end.Month;
		int smonth = start.Month;
		for (int year = syear; year <= eyear; year++)
		{
			for (int month = ((year != syear) ? 1 : smonth); month <= ((year == eyear) ? emonth : 12); month++)
			{
				IEnumerable<HistoryData> result = HDAIOHelper.LoadFromFile((year == syear && month == smonth) ? start : new DateTime(year, month, 1), (year == eyear && month == emonth) ? end : new DateTime(year, month, 1).AddMonths(1).AddMilliseconds(-2.0));
				if (result == null)
				{
					continue;
				}
				foreach (HistoryData item in result)
				{
					yield return item;
				}
			}
		}
	}

	public void Dispose()
	{
		lock (this)
		{
			if (timer != null)
			{
				timer.Dispose();
			}
			if (group != null)
			{
				group.SendResetRequest();
			}
			if (reader != null)
			{
				reader.OnError -= reader_OnClose;
				reader.Dispose();
			}
			if (reval != null)
			{
				reval.Dispose();
			}
		}
	}

	public void DataChangeFunc(TimeOldData data)
	{
	}
}
