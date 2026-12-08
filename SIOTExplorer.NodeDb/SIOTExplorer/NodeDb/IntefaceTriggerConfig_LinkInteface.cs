using System;
using System.Linq;
using Newtonsoft.Json;
using SYC.Common;

namespace SIOTExplorer.NodeDb;

public class IntefaceTriggerConfig_LinkInteface : NotifyPropertyChangedBase
{
	private Guid? _intefaceId;

	public Guid? IntefaceGroupId { get; set; }

	public Guid? IntefaceId
	{
		get
		{
			return _intefaceId;
		}
		set
		{
			_intefaceId = value;
			OnPropertyChanged("IntefaceId");
		}
	}

	[JsonIgnore]
	public ScmsIntefaceHttp ScmsIntefaceHttp { get; set; }

	public bool Validate(out string error)
	{
		error = null;
		if (!IntefaceGroupId.HasValue)
		{
			error = "请选择关联接口对应的分组";
			return false;
		}
		if (!IntefaceId.HasValue)
		{
			error = "请选择关联接口对应的接口";
			return false;
		}
		return true;
	}

	public string ToString(Guid siotId)
	{
		string result = null;
		if (IntefaceGroupId.HasValue && IntefaceId.HasValue)
		{
			result = (ScmsIntefaceHttp?.ScmsIntefaceHttps?.FirstOrDefault((ScmsIntefaceHttp e) =>
			{
				Guid groupId = e.GroupId;
				Guid? intefaceGroupId = IntefaceGroupId;
				if (groupId == intefaceGroupId)
				{
					groupId = e.Id;
					intefaceGroupId = IntefaceId;
					return groupId == intefaceGroupId;
				}
				return false;
			}) ?? BusinessSession.Instance(siotId).ScmsIntefaceHttpLogic.FirstOrDefault((ScmsIntefaceHttp e) => e.GroupId == IntefaceGroupId && e.Id == IntefaceId))?.Name;
		}
		return result ?? "接口缺失！";
	}
}
