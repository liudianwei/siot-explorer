using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using SYC.Common;

namespace SIOTExplorer.NodeDb;

[Table("ScmsInteface")]
public class ScmsIntefaceHttp : EntityBase
{
	public const string IntefaceHttpType_Get = "GET";

	public const string IntefaceHttpType_Post = "POST";

	public const string IntefaceMQTTType_Subscribe = "Subscribe";

	public const string IntefaceMQTTType_Publish = "Publish";

	private int _sequence;

	private string _name;

	private string _requestType;

	private bool? _isDisabledTrigger;

	private string _url;

	private bool _isLive;

	private string _description;

	private int? _triggerType;

	private IntefaceTriggerConfig_Period _triggerConfigurationPeriodObj;

	private IntefaceTriggerConfig_DataChange _triggerConfigurationDataChangeObj;

	private IntefaceTriggerConfig_LinkInteface _triggerConfigurationLinkIntefaceObj;

	private List<ScmsIntefaceHttpConfig> _modifiedConfigs;

	protected override bool AutoDetectStatus => true;

	[NotMapped]
	[JsonIgnore]
	public int Sequence
	{
		get
		{
			return _sequence;
		}
		set
		{
			_sequence = value;
			OnPropertyChanged("Sequence", monitor: false);
		}
	}

	[Key]
	public Guid Id { get; set; }

	[Required]
	public Guid GroupId { get; set; }

	[Required]
	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
			OnPropertyChanged("Name");
		}
	}

	[Required]
	public string RequestType
	{
		get
		{
			return _requestType;
		}
		set
		{
			_requestType = value;
			if (_requestType == "Subscribe")
			{
				TriggerType = null;
			}
			OnPropertyChanged("RequestType");
			OnPropertyChanged("IsDisabledTrigger");
		}
	}

	[NotMapped]
	[JsonIgnore]
	public bool? IsDisabledTrigger
	{
		get
		{
			if (_isDisabledTrigger.HasValue)
			{
				return _isDisabledTrigger;
			}
			if (RequestType == "Subscribe")
			{
				return true;
			}
			return false;
		}
		set
		{
			_isDisabledTrigger = value;
			OnPropertyChanged("IsDisabledTrigger");
		}
	}

	public string URL
	{
		get
		{
			return _url;
		}
		set
		{
			_url = value;
			OnPropertyChanged("URL");
		}
	}

	[Required]
	public bool IsLive
	{
		get
		{
			return _isLive;
		}
		set
		{
			_isLive = value;
			OnPropertyChanged("IsLive");
		}
	}

	public string Description
	{
		get
		{
			return _description;
		}
		set
		{
			_description = value;
			OnPropertyChanged("Description");
		}
	}

	public int? TriggerType
	{
		get
		{
			return _triggerType;
		}
		set
		{
			if (value == -1)
			{
				return;
			}
			_triggerType = value;
			switch (_triggerType)
			{
			case 1:
				if (TriggerConfigurationPeriodObj == null)
				{
					TriggerConfigurationPeriodObj = new IntefaceTriggerConfig_Period
					{
						StartTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"),
						Interval = 100,
						Unit = "ms"
					};
				}
				break;
			case 2:
				if (TriggerConfigurationDataChangeObj == null)
				{
					TriggerConfigurationDataChangeObj = new IntefaceTriggerConfig_DataChange
					{
						Tags = new string[0]
					};
				}
				break;
			case 3:
				if (TriggerConfigurationLinkIntefaceObj == null)
				{
					TriggerConfigurationLinkIntefaceObj = new IntefaceTriggerConfig_LinkInteface();
				}
				break;
			default:
				TriggerConfigurationDataChangeObj = null;
				TriggerConfigurationPeriodObj = null;
				TriggerConfigurationLinkIntefaceObj = null;
				break;
			}
			OnPropertyChanged("TriggerType");
			OnPropertyChanged("DisplayTxtTriggerConfiguration");
		}
	}

	public string TriggerConfiguration { get; set; }

	[JsonIgnore]
	[NotMapped]
	public IntefaceTriggerConfig_Period TriggerConfigurationPeriodObj
	{
		get
		{
			return _triggerConfigurationPeriodObj;
		}
		set
		{
			_triggerConfigurationPeriodObj = value;
			OnPropertyChanged("TriggerConfigurationPeriodObj");
		}
	}

	[JsonIgnore]
	[NotMapped]
	public IntefaceTriggerConfig_DataChange TriggerConfigurationDataChangeObj
	{
		get
		{
			return _triggerConfigurationDataChangeObj;
		}
		set
		{
			_triggerConfigurationDataChangeObj = value;
			OnPropertyChanged("TriggerConfigurationDataChangeObj");
		}
	}

	[JsonIgnore]
	[NotMapped]
	public IntefaceTriggerConfig_LinkInteface TriggerConfigurationLinkIntefaceObj
	{
		get
		{
			return _triggerConfigurationLinkIntefaceObj;
		}
		set
		{
			_triggerConfigurationLinkIntefaceObj = value;
			OnPropertyChanged("TriggerConfigurationLinkIntefaceObj");
		}
	}

	[JsonIgnore]
	[NotMapped]
	public IntefaceTriggerConfig_LinkIntefaceExport TriggerConfigurationLinkIntefaceObjExport { get; set; }

	[JsonIgnore]
	[NotMapped]
	public IEnumerable<ScmsIntefaceHttp> ScmsIntefaceHttps { get; set; }

	[JsonIgnore]
	[NotMapped]
	public Guid SiotId { get; set; }

	[JsonIgnore]
	public string DisplayTxtTriggerConfiguration => TriggerType switch
	{
		2 => TriggerConfigurationDataChangeObj?.ToString(), 
		3 => TriggerConfigurationLinkIntefaceObj?.ToString(SiotId), 
		1 => TriggerConfigurationPeriodObj?.ToString(), 
		_ => "无", 
	};

	public long InsertTime { get; set; }

	[NotMapped]
	public List<ScmsIntefaceHttpConfig> Configs
	{
		get
		{
			return _modifiedConfigs;
		}
		set
		{
			_modifiedConfigs = value;
			OnPropertyChanged("Configs", monitor: false);
		}
	}

	[NotMapped]
	public ScmsIntefaceTag ScmsIntefaceTag { get; set; }

	public void Refresh()
	{
		if (TriggerType == 3)
		{
			OnPropertyChanged("DisplayTxtTriggerConfiguration", monitor: false);
		}
	}

	public void UpdateTriggerConfiguration()
	{
		switch (TriggerType)
		{
		case 1:
			TriggerConfiguration = JsonConvert.SerializeObject(TriggerConfigurationPeriodObj);
			break;
		case 2:
			TriggerConfiguration = JsonConvert.SerializeObject(TriggerConfigurationDataChangeObj);
			break;
		case 3:
			TriggerConfiguration = JsonConvert.SerializeObject(TriggerConfigurationLinkIntefaceObj);
			break;
		default:
			TriggerConfiguration = null;
			break;
		}
	}

	public bool Validate(out string error, ScmsIntefaceGroup scmsIntefaceGroup, IEnumerable<ScmsIntefaceHttp> scmsIntefaceHttps, Lazy<Dictionary<string, string>> otherURLs, bool isImport = false)
	{
		error = null;
		if (isImport)
		{
			error = "当前分组：" + scmsIntefaceGroup.Name + Environment.NewLine;
		}
		if (string.IsNullOrWhiteSpace(Name))
		{
			error += "接口名称不能为空";
			return false;
		}
		if (scmsIntefaceHttps != null && scmsIntefaceHttps.Any((ScmsIntefaceHttp e) => e.Name?.Trim() == Name?.Trim() && e.Id != Id))
		{
			error = error + "接口名称：" + Name + " 已存在！";
			return false;
		}
		if (string.IsNullOrWhiteSpace(URL))
		{
			error += "URL不能为空";
			return false;
		}
		if (Regex.IsMatch(URL, "[\\u4E00-\\u9FFF]|\\\\|\\x20"))
		{
			error += "URL不能存在中文字符、空格、\"\\\"";
			return false;
		}
		IntefaceGroupHttpConfiguration httpConfigurationObj = scmsIntefaceGroup.HttpConfigurationObj;
		string groupName;
		if (httpConfigurationObj != null && httpConfigurationObj.IsLocal)
		{
			if (scmsIntefaceHttps != null && scmsIntefaceHttps.Any((ScmsIntefaceHttp e) => e.URL?.Trim() == URL?.Trim() && e.Id != Id))
			{
				error = error + "服务环境：" + scmsIntefaceGroup.HttpConfigurationObj.Host + Environment.NewLine + "URL：" + URL + "在分组【" + scmsIntefaceGroup.Name + "】已存在！";
				return false;
			}
			string wholeUrl = scmsIntefaceGroup.HttpConfigurationObj.Host + URL;
			if (otherURLs.Value.TryGetValue(wholeUrl, out groupName))
			{
				error = error + "服务环境：" + scmsIntefaceGroup.HttpConfigurationObj.Host + Environment.NewLine + "URL：" + URL + "在分组【" + groupName + "】已存在！";
				return false;
			}
		}
		if (RequestType == "Subscribe")
		{
			if (scmsIntefaceHttps != null && scmsIntefaceHttps.Any((ScmsIntefaceHttp e) => e.URL?.Trim() == URL?.Trim() && e.Id != Id && e.RequestType == RequestType))
			{
				error = error + "服务环境：" + scmsIntefaceGroup.MqttConfigurationObj.Host + Environment.NewLine + "URL：" + URL + "在分组【" + scmsIntefaceGroup.Name + "】已存在！";
				return false;
			}
			string wholeUrl2 = scmsIntefaceGroup.MqttConfigurationObj.Host + URL;
			if (otherURLs.Value.TryGetValue(wholeUrl2, out groupName))
			{
				error = error + "服务环境：" + scmsIntefaceGroup.MqttConfigurationObj.Host + Environment.NewLine + "URL：" + URL + "在分组【" + groupName + "】已存在！";
				return false;
			}
		}
		return true;
	}

	public bool ValidateTrigger(out string error)
	{
		List<string> errors = new List<string>();
		string errorTmp;
		switch (TriggerType)
		{
		case 1:
			if (TriggerConfigurationPeriodObj != null && !TriggerConfigurationPeriodObj.Validate(out errorTmp))
			{
				errors.Add(errorTmp);
			}
			break;
		case 2:
			if (TriggerConfigurationDataChangeObj != null && !TriggerConfigurationDataChangeObj.Validate(out errorTmp))
			{
				errors.Add(errorTmp);
			}
			break;
		case 3:
			if (TriggerConfigurationLinkIntefaceObj != null && !TriggerConfigurationLinkIntefaceObj.Validate(out errorTmp))
			{
				errors.Add(errorTmp);
			}
			break;
		}
		error = string.Join(Environment.NewLine, errors);
		return string.IsNullOrEmpty(error);
	}

	public void LoadConfig(Guid nodeId)
	{
		Configs = BusinessSession.Instance(nodeId).ScmsIntefaceHttpConfigLogic.Where((ScmsIntefaceHttpConfig e) => e.IntefaceId == Id).ToList();
	}

	public void LoadTagConfig(Guid nodeId)
	{
		ScmsIntefaceTag = BusinessSession.Instance(nodeId).ScmsIntefaceTagLogic.FirstOrDefault((ScmsIntefaceTag f) => f.IntefaceId == Id);
	}
}
