using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;
using Newtonsoft.Json;
using SYC.Common;

namespace SIOTExplorer.NodeDb;

public class ScmsIntefaceGroup : EntityBase
{
	public const string InterfaceTypeHttp = "HTTP";

	public const string InterfaceTypeMqtt = "MQTT";

	private string _type;

	private IntefaceGroupHttpConfiguration _httpConfigurationObj;

	private IntefaceGroupMQTTConfiguration _mqttConfigurationObj;

	protected override bool AutoDetectStatus => true;

	[JsonIgnore]
	[NotMapped]
	public bool IsMQTT => Type == "MQTT";

	[Key]
	public Guid Id { get; set; }

	[Required]
	public string Name { get; set; }

	[Required]
	public string Type
	{
		get
		{
			return _type;
		}
		set
		{
			_type = value;
			OnPropertyChanged("Type");
		}
	}

	[Required]
	public string Configuration { get; set; }

	[JsonIgnore]
	[NotMapped]
	public IntefaceGroupHttpConfiguration HttpConfigurationObj
	{
		get
		{
			if (_httpConfigurationObj == null)
			{
				_httpConfigurationObj = new IntefaceGroupHttpConfiguration();
			}
			return _httpConfigurationObj;
		}
		set
		{
			_httpConfigurationObj = value;
		}
	}

	[JsonIgnore]
	[NotMapped]
	public IntefaceGroupMQTTConfiguration MqttConfigurationObj
	{
		get
		{
			if (_mqttConfigurationObj == null)
			{
				_mqttConfigurationObj = new IntefaceGroupMQTTConfiguration
				{
					ClientId = Guid.NewGuid().ToString()
				};
			}
			return _mqttConfigurationObj;
		}
		set
		{
			_mqttConfigurationObj = value;
		}
	}

	public long InsertTime { get; set; }

	public bool Validate(Guid nodeId, out string error, IEnumerable<ScmsIntefaceHttp> currentIntefaces = null, bool isImport = false, DbContext dbContext = null)
	{
		if (string.IsNullOrWhiteSpace(Name))
		{
			error = "分组名称不能为空";
			return false;
		}
		if (!BusinessSession.Instance(nodeId).ScmsIntefaceGroupLogic.IsUnique(this, dbContext))
		{
			error = "分组名称已存在";
			return false;
		}
		if (IsMQTT)
		{
			if (!MqttConfigurationObj.Validate(out error))
			{
				return false;
			}
			currentIntefaces = (currentIntefaces ?? BusinessSession.Instance(nodeId).ScmsIntefaceHttpLogic.Where((ScmsIntefaceHttp e) => e.GroupId == Id, simple: true, dbContext)).Where((ScmsIntefaceHttp e) => e.RequestType != "Publish");
		}
		else
		{
			if (!HttpConfigurationObj.Validate(out error))
			{
				return false;
			}
			currentIntefaces = currentIntefaces ?? BusinessSession.Instance(nodeId).ScmsIntefaceHttpLogic.Where((ScmsIntefaceHttp e) => e.GroupId == Id, simple: true, dbContext);
		}
		Lazy<Dictionary<string, string>> otherURLs = GetOtherUrls(nodeId, dbContext);
		foreach (ScmsIntefaceHttp currentInteface in currentIntefaces)
		{
			if (!currentInteface.Validate(out error, this, currentIntefaces, otherURLs, isImport))
			{
				return false;
			}
		}
		return true;
	}

	public Lazy<Dictionary<string, string>> GetOtherUrls(Guid nodeId, DbContext dbContext = null)
	{
		return new Lazy<Dictionary<string, string>>(() =>
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			IEnumerable<ScmsIntefaceGroup> enumerable = from e in BusinessSession.Instance(nodeId).ScmsIntefaceGroupLogic.Where((ScmsIntefaceGroup e) => e.Id != Id && e.Type == Type, simple: false, dbContext)
				where e.IsMQTT || (e.HttpConfigurationObj?.IsLocal ?? false)
				select e;
			Guid[] otherIntefaceGroupIds = enumerable.Select((ScmsIntefaceGroup e) => e.Id).ToArray();
			IEnumerable<ScmsIntefaceHttp> source = BusinessSession.Instance(nodeId).ScmsIntefaceHttpLogic.Where((ScmsIntefaceHttp e) => otherIntefaceGroupIds.Contains(e.GroupId) && e.RequestType != "Publish", simple: true, dbContext);
			foreach (ScmsIntefaceGroup otherIntefaceGroup in enumerable)
			{
				foreach (ScmsIntefaceHttp current in source.Where((ScmsIntefaceHttp e) => e.GroupId == otherIntefaceGroup.Id))
				{
					string key = ((otherIntefaceGroup.Type == "MQTT") ? otherIntefaceGroup.MqttConfigurationObj.Host : otherIntefaceGroup.HttpConfigurationObj.Host) + current.URL;
					dictionary[key] = otherIntefaceGroup.Name;
				}
			}
			return dictionary;
		});
	}
}
