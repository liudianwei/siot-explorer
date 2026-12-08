using System;
using System.Collections.Generic;
using System.Linq;
using SIOTExplorer.NodeDb;
using SIOTGatewayAPI.Model;

namespace SCMSExplorer.Pages.Puppages;

public class ScmsIntefaceComplete
{
	public IEnumerable<ScmsIntefaceGroup> ScmsIntefaceGroups { get; set; }

	public IEnumerable<ScmsIntefaceHttp> ScmsIntefaceHttps { get; set; }

	public IEnumerable<ScmsIntefaceHttpConfig> ScmsIntefaceHttpConfigs { get; set; }

	public IEnumerable<ScmsIntefaceTag> ScmsIntefaceTags { get; set; }

	public ScmsIntefaceComplete()
	{
	}

	public ScmsIntefaceComplete(GatewayIntefaceConfig gatewayIntefaceConfig)
	{
		long timeStamp = WholeImportHelper.GetTimeStamp();
		List<ScmsIntefaceGroup> list = new List<ScmsIntefaceGroup>();
		List<ScmsIntefaceHttp> list2 = new List<ScmsIntefaceHttp>();
		List<ScmsIntefaceHttpConfig> list3 = new List<ScmsIntefaceHttpConfig>();
		List<ScmsIntefaceTag> list4 = new List<ScmsIntefaceTag>();
		if (gatewayIntefaceConfig != null && gatewayIntefaceConfig.apiRuleChain != null)
		{
			foreach (ApiRuleChainItem apiRuleChainItem in gatewayIntefaceConfig.apiRuleChain)
			{
				if (!list.Any((ScmsIntefaceGroup e) => e.Id.ToString() == apiRuleChainItem.apiAttribute.groupId))
				{
					list.Add(new ScmsIntefaceGroup
					{
						Id = Guid.Parse(apiRuleChainItem.apiAttribute.groupId),
						Name = apiRuleChainItem.apiAttribute.groupName,
						Type = apiRuleChainItem.apiAttribute.type,
						Configuration = apiRuleChainItem.apiAttribute.groupConfiguration,
						InsertTime = timeStamp++
					});
				}
				list2.Add(new ScmsIntefaceHttp
				{
					Id = Guid.Parse(apiRuleChainItem.apiAttribute.id),
					GroupId = Guid.Parse(apiRuleChainItem.apiAttribute.groupId),
					Name = apiRuleChainItem.apiAttribute.name,
					RequestType = apiRuleChainItem.apiAttribute.requestType,
					URL = apiRuleChainItem.apiAttribute.url,
					IsLive = (apiRuleChainItem.apiAttribute.isLive == 1),
					Description = apiRuleChainItem.apiAttribute.desc,
					TriggerType = apiRuleChainItem.apiAttribute.triggerType,
					TriggerConfiguration = apiRuleChainItem.apiAttribute.triggerConfiguration,
					InsertTime = timeStamp++
				});
				if (apiRuleChainItem.apiNodeConfig != null)
				{
					foreach (ApiNodeConfigItem item in apiRuleChainItem.apiNodeConfig)
					{
						list3.Add(new ScmsIntefaceHttpConfig
						{
							Id = Guid.Parse(item.id),
							Type = item.type,
							IntefaceId = Guid.Parse(item.interfaceId),
							Key = item.key,
							IsRequired = (item.isRequired == 1),
							Description = item.desc,
							Action = item.action,
							NodeType = item.nodeType,
							NodeProperty = item.nodeProperty,
							ParentId = (string.IsNullOrEmpty(item.parentId) ? ((Guid?)null) : new Guid?(Guid.Parse(item.parentId))),
							ValueType = item.valueType,
							Value = item.value,
							SortOrder = item.sortOrder,
							SystemType = item.systemType
						});
					}
				}
				if (apiRuleChainItem.apiTags == null)
				{
					continue;
				}
				foreach (ApiTagsItem apiTag in apiRuleChainItem.apiTags)
				{
					list4.Add(new ScmsIntefaceTag
					{
						Id = Guid.Parse(apiTag.id),
						IntefaceId = Guid.Parse(apiTag.interfaceId),
						Tags = apiTag.tags
					});
				}
			}
		}
		ScmsIntefaceGroups = list;
		ScmsIntefaceHttps = list2;
		ScmsIntefaceHttpConfigs = list3;
		ScmsIntefaceTags = list4;
	}

	public void UpdateID()
	{
		ScmsIntefaceGroups = ScmsIntefaceGroups ?? new List<ScmsIntefaceGroup>();
		ScmsIntefaceHttps = ScmsIntefaceHttps ?? new List<ScmsIntefaceHttp>();
		ScmsIntefaceHttpConfigs = ScmsIntefaceHttpConfigs ?? new List<ScmsIntefaceHttpConfig>();
		ScmsIntefaceTags = ScmsIntefaceTags ?? new List<ScmsIntefaceTag>();
		long timeStamp = WholeImportHelper.GetTimeStamp();
		int num = 0;
		Dictionary<Guid, Guid> dictionary = new Dictionary<Guid, Guid>();
		Dictionary<Guid, Guid> dictionary2 = new Dictionary<Guid, Guid>();
		Dictionary<Guid, Guid> dictionary3 = new Dictionary<Guid, Guid>();
		foreach (ScmsIntefaceGroup scmsIntefaceGroup in ScmsIntefaceGroups)
		{
			Guid id = scmsIntefaceGroup.Id;
			scmsIntefaceGroup.Id = Guid.NewGuid();
			scmsIntefaceGroup.InsertTime = timeStamp + num++;
			dictionary[id] = scmsIntefaceGroup.Id;
		}
		foreach (ScmsIntefaceHttp scmsIntefaceHttp in ScmsIntefaceHttps)
		{
			Guid id2 = scmsIntefaceHttp.Id;
			scmsIntefaceHttp.Id = Guid.NewGuid();
			scmsIntefaceHttp.InsertTime = timeStamp + num++;
			dictionary2[id2] = scmsIntefaceHttp.Id;
		}
		foreach (ScmsIntefaceHttp scmsIntefaceHttp2 in ScmsIntefaceHttps)
		{
			if (dictionary.TryGetValue(scmsIntefaceHttp2.GroupId, out var value))
			{
				scmsIntefaceHttp2.GroupId = value;
			}
			IntefaceTriggerConfig_LinkInteface triggerConfigurationLinkIntefaceObj = scmsIntefaceHttp2.TriggerConfigurationLinkIntefaceObj;
			if (triggerConfigurationLinkIntefaceObj != null && triggerConfigurationLinkIntefaceObj.IntefaceGroupId.HasValue && dictionary.TryGetValue(scmsIntefaceHttp2.TriggerConfigurationLinkIntefaceObj.IntefaceGroupId.Value, out value))
			{
				scmsIntefaceHttp2.TriggerConfigurationLinkIntefaceObj.IntefaceGroupId = value;
			}
			IntefaceTriggerConfig_LinkInteface triggerConfigurationLinkIntefaceObj2 = scmsIntefaceHttp2.TriggerConfigurationLinkIntefaceObj;
			if (triggerConfigurationLinkIntefaceObj2 != null && triggerConfigurationLinkIntefaceObj2.IntefaceId.HasValue && dictionary2.TryGetValue(scmsIntefaceHttp2.TriggerConfigurationLinkIntefaceObj.IntefaceId.Value, out value))
			{
				scmsIntefaceHttp2.TriggerConfigurationLinkIntefaceObj.IntefaceId = value;
			}
		}
		foreach (ScmsIntefaceHttpConfig scmsIntefaceHttpConfig in ScmsIntefaceHttpConfigs)
		{
			Guid id3 = scmsIntefaceHttpConfig.Id;
			scmsIntefaceHttpConfig.Id = Guid.NewGuid();
			dictionary3[id3] = scmsIntefaceHttpConfig.Id;
			if (dictionary2.TryGetValue(scmsIntefaceHttpConfig.IntefaceId, out var value2))
			{
				scmsIntefaceHttpConfig.IntefaceId = value2;
			}
		}
		foreach (ScmsIntefaceHttpConfig scmsIntefaceHttpConfig2 in ScmsIntefaceHttpConfigs)
		{
			if (scmsIntefaceHttpConfig2.ParentId.HasValue && dictionary3.TryGetValue(scmsIntefaceHttpConfig2.ParentId.Value, out var value3))
			{
				scmsIntefaceHttpConfig2.ParentId = value3;
			}
		}
		foreach (ScmsIntefaceTag scmsIntefaceTag in ScmsIntefaceTags)
		{
			scmsIntefaceTag.Id = Guid.NewGuid();
			if (dictionary2.TryGetValue(scmsIntefaceTag.IntefaceId, out var value4))
			{
				scmsIntefaceTag.IntefaceId = value4;
			}
		}
	}
}
