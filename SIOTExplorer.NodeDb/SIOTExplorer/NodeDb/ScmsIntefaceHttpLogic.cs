using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using Newtonsoft.Json;
using SYC.DBConnectionHelper;

namespace SIOTExplorer.NodeDb;

public class ScmsIntefaceHttpLogic : LogicBaseNodeLogic<ScmsIntefaceHttp, Guid>
{
	protected override Expression<Func<ScmsIntefaceHttp, Guid>> IdSelector => (ScmsIntefaceHttp e) => e.Id;

	protected override Func<ScmsIntefaceHttp, object> OrderBySelector => (ScmsIntefaceHttp e) => e.InsertTime;

	public ScmsIntefaceHttpLogic(Guid siotId)
		: base(siotId)
	{
	}

	public override bool IsUnique(ScmsIntefaceHttp entity, DbContext dbContext = null)
	{
		return FirstOrDefault((ScmsIntefaceHttp e) => e.Id != entity.Id && e.GroupId == entity.GroupId && e.Name.Trim() == entity.Name.Trim(), simple: true, dbContext) == null;
	}

	public override void PostProcessing(IEnumerable<ScmsIntefaceHttp> entities)
	{
		foreach (ScmsIntefaceHttp item in entities)
		{
			try
			{
				int? triggerType = item.TriggerType;
				if (!triggerType.HasValue)
				{
					continue;
				}
				switch (triggerType.GetValueOrDefault())
				{
				case 1:
					item.TriggerConfigurationPeriodObj = JsonConvert.DeserializeObject<IntefaceTriggerConfig_Period>(item.TriggerConfiguration);
					break;
				case 2:
					item.TriggerConfigurationDataChangeObj = JsonConvert.DeserializeObject<IntefaceTriggerConfig_DataChange>(item.TriggerConfiguration);
					break;
				case 3:
					item.TriggerConfigurationLinkIntefaceObj = JsonConvert.DeserializeObject<IntefaceTriggerConfig_LinkInteface>(item.TriggerConfiguration);
					if (item.TriggerConfigurationLinkIntefaceObj != null)
					{
						item.TriggerConfigurationLinkIntefaceObj.ScmsIntefaceHttp = item;
					}
					break;
				}
			}
			catch
			{
			}
		}
	}

	public override void Save(IEnumerable<ScmsIntefaceHttp> entities, DbContext dbContext = null)
	{
		if (entities == null)
		{
			return;
		}
		Guid[] intefaceIdAs = (from e in entities
			where e.Configs != null
			select e.Id).ToArray();
		List<ScmsIntefaceHttpConfig> saves = entities.Where((ScmsIntefaceHttp e) => e.Configs != null).SelectMany((ScmsIntefaceHttp e) => e.Configs).ToList();
		Guid[] intefaceIdBs = (from e in entities
			where e.ScmsIntefaceTag != null
			select e.Id).ToArray();
		List<ScmsIntefaceTag> saveTags = (from e in entities
			where e.ScmsIntefaceTag != null
			select e.ScmsIntefaceTag).ToList();
		using (new SQLiteConnectionEx(ref dbContext, DbContext))
		{
			base.Save(entities, dbContext);
			if (intefaceIdAs.Any())
			{
				BusinessSession.ScmsIntefaceHttpConfigLogic.Delete((ScmsIntefaceHttpConfig e) => intefaceIdAs.Contains(e.IntefaceId), dbContext);
			}
			if (intefaceIdBs.Any())
			{
				BusinessSession.ScmsIntefaceTagLogic.Delete((ScmsIntefaceTag e) => intefaceIdBs.Contains(e.IntefaceId), dbContext);
			}
			foreach (ScmsIntefaceHttpConfig item in saves)
			{
				item.IsNew = true;
			}
			foreach (ScmsIntefaceTag item2 in saveTags)
			{
				item2.IsNew = true;
			}
			BusinessSession.ScmsIntefaceHttpConfigLogic.Save(saves, dbContext);
			BusinessSession.ScmsIntefaceTagLogic.Save(saveTags, dbContext);
		}
	}

	public override void Delete(IEnumerable<ScmsIntefaceHttp> entities, DbContext dbContext = null)
	{
		using (new SQLiteConnectionEx(ref dbContext, DbContext))
		{
			Guid[] intefaceIds = entities.Select((ScmsIntefaceHttp e) => e.Id).ToArray();
			if (intefaceIds.Any())
			{
				BusinessSession.ScmsIntefaceHttpConfigLogic.Delete((ScmsIntefaceHttpConfig e) => intefaceIds.Contains(e.IntefaceId), dbContext);
				BusinessSession.ScmsIntefaceTagLogic.Delete((ScmsIntefaceTag e) => intefaceIds.Contains(e.IntefaceId), dbContext);
			}
			base.Delete(entities, dbContext);
		}
	}
}
