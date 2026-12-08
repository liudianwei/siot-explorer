using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Newtonsoft.Json;

namespace ProtocalManagement;

public class ProtocalManagementHelper
{
	private string BaseFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ProtocalConfigs");

	private Dictionary<string, ProtocalModel> dicProtocals = new Dictionary<string, ProtocalModel>();

	public const string Default = "通用";

	private static ProtocalManagementHelper _instance;

	private static object _objLock = new object();

	public static ProtocalManagementHelper Instance
	{
		get
		{
			if (_instance == null)
			{
				lock (_objLock)
				{
					if (_instance == null)
					{
						_instance = new ProtocalManagementHelper();
					}
				}
			}
			return _instance;
		}
	}

	private ProtocalManagementHelper()
	{
		InitProtocal();
	}

	public void ReloadProtocal()
	{
		dicProtocals.Clear();
		InitProtocal();
	}

	private void InitProtocal()
	{
		if (!Directory.Exists(BaseFilePath))
		{
			return;
		}
		FileSystemInfo[] files = new DirectoryInfo(BaseFilePath).GetFiles();
		files = files;
		for (int i = 0; i < files.Length; i++)
		{
			ProtocalModel protocal = JsonConvert.DeserializeObject<ProtocalModel>(File.ReadAllText(files[i].FullName));
			if (protocal != null)
			{
				if (dicProtocals.ContainsKey(protocal.protocalKey))
				{
					dicProtocals.Remove(protocal.protocalKey);
				}
				dicProtocals.Add(protocal.protocalKey, protocal);
			}
		}
	}

	public List<ProtocalModel> GetAllProtocal()
	{
		List<ProtocalModel> list = new List<ProtocalModel>();
		foreach (KeyValuePair<string, ProtocalModel> dicProtocal in dicProtocals)
		{
			list.Add(dicProtocal.Value);
		}
		return list;
	}

	public ProtocalModel GetProtocalModelByKey(string key, bool deepCopy = true)
	{
		object obj;
		if (dicProtocals.ContainsKey(key))
		{
			obj = (deepCopy ? JsonConvert.DeserializeObject<ProtocalModel>(JsonConvert.SerializeObject(dicProtocals[key])) : dicProtocals[key]);
		}
		else
		{
			obj = null;
		}
		if (obj != null)
		{
			((ProtocalModel)obj).ProcessBefore();
			return (ProtocalModel)obj;
		}
		return (ProtocalModel)obj;
	}

	public ProtocalSuppiler GetDefaultSuppiler()
	{
		return new ProtocalSuppiler
		{
			key = "通用",
			name = "通用",
			model = new List<SuppilerModel>
			{
				new SuppilerModel
				{
					key = "通用",
					name = "通用"
				}
			}
		};
	}

	public SuppilerModel GetDefaultSuppilerModel()
	{
		return new SuppilerModel
		{
			key = "通用",
			name = "通用"
		};
	}

	public bool IsShowScanParam(string protocal)
	{
		return (GetProtocalModelByKey(protocal, deepCopy: false)?.protocalScanParam).Value;
	}

	public string GetProtocalType(string protocal)
	{
		return GetProtocalModelByKey(protocal, deepCopy: false)?.protocalType;
	}

	public bool IsProtocalAddressValidate(string protocal, string address)
	{
		ProtocalModel config = GetProtocalModelByKey(protocal, deepCopy: false);
		if (config == null)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(config.protocalAddressRule))
		{
			try
			{
				if (!Regex.IsMatch(address, config.protocalAddressRule))
				{
					return false;
				}
			}
			catch (Exception)
			{
				return false;
			}
		}
		return true;
	}

	public List<ViewTreeItem> GetProtocalTree()
	{
		List<ViewTreeItem> list = new List<ViewTreeItem>();
		foreach (ProtocalModel protocal in dicProtocals.Values)
		{
			ViewTreeItem rootItem = new ViewTreeItem
			{
				ID = protocal.protocalDeviceType,
				Name = protocal.protocalDeviceType,
				Tag = protocal.protocalDeviceType,
				ItemType = ProtocalNodeType.DeviceType,
				ParentID = "root"
			};
			list.Add(rootItem);
			foreach (ProtocalSuppiler suppiler in protocal.protocalSuppiler)
			{
				ViewTreeItem suppilerItem = new ViewTreeItem
				{
					ID = suppiler.key,
					Name = suppiler.name,
					Tag = suppiler.key,
					ItemType = ProtocalNodeType.Suppiler,
					ParentID = rootItem.ID
				};
				list.Add(suppilerItem);
				foreach (SuppilerModel model in suppiler.model)
				{
					ViewTreeItem modelItem = new ViewTreeItem
					{
						ID = model.key,
						Name = model.name,
						Tag = model.key,
						ItemType = ProtocalNodeType.Model,
						ParentID = suppilerItem.ID
					};
					ViewTreeItem protocalItem = new ViewTreeItem
					{
						ID = protocal.protocalKey,
						Name = protocal.protocalName,
						Tag = protocal.protocalKey,
						IsShow = protocal.IsShowProtocalName,
						ItemType = ProtocalNodeType.Protocal,
						ParentID = modelItem.ID
					};
					list.Add(modelItem);
					list.Add(protocalItem);
				}
			}
		}
		ViewTreeItem standard = list.FirstOrDefault((ViewTreeItem p) => p.Name == "标准协议" && p.ParentID == "root");
		if (standard != null)
		{
			list.Remove(standard);
			list.Add(standard);
		}
		return list;
	}

	public List<string> GetAllProtocalKey()
	{
		return dicProtocals.Select((KeyValuePair<string, ProtocalModel> p) => p.Key).ToList();
	}

	public List<string> GetDataTypes(string key, string argModel)
	{
		ProtocalModel model = (dicProtocals.ContainsKey(key) ? dicProtocals[key] : null);
		if (model != null)
		{
			ProtocalDatatype dateType = model.protocalDataType.FirstOrDefault((ProtocalDatatype p) => p.dependon == argModel);
			if (dateType == null)
			{
				dateType = model.protocalDataType.FirstOrDefault((ProtocalDatatype p) => p.dependon == "*");
			}
			return dateType?.type;
		}
		return null;
	}
}
