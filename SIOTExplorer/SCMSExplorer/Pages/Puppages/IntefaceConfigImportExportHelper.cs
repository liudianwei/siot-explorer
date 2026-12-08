using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using SCMSExplorer.Common;
using SCMSExplorer.Pages.Puppages.Inteface;
using SIOTExplorer.NodeDb;
using SYC.CustomMessageBox;
using SYC.DBConnectionHelper;
using SYC.LogToFile;

namespace SCMSExplorer.Pages.Puppages;

public class IntefaceConfigImportExportHelper
{
	public static bool Export(IEnumerable<ScmsIntefaceGroup> entities, Guid nodeId)
	{
		try
		{
			entities = entities ?? BusinessSession.Instance(nodeId).ScmsIntefaceGroupLogic.GetAll();
			string defaultFileName = (entities.Any() ? (entities.First()?.Name + ((entities.Count() > 1) ? "(s)" : "")) : "");
			if (UIUtils.CheckExport("Inteface files(*.inteface)|*.inteface", defaultFileName, out var filePath) && PopupProgressWindow.ShowProgress((PopupProgressWindow window) =>
			{
				window.UpdateMessage("导出中");
				Export(entities.Select((ScmsIntefaceGroup e) => e.Id).ToList(), filePath, nodeId);
			}))
			{
				SYCMessageBox.Show("导出成功！");
				return true;
			}
		}
		catch (Exception message)
		{
			SYCLog.Error(message);
			SYCMessageBox.Show("导出失败！");
		}
		return false;
	}

	public static bool Import(Guid nodeId, out List<ScmsIntefaceGroup> newGroups)
	{
		newGroups = new List<ScmsIntefaceGroup>();
		try
		{
			List<ScmsIntefaceGroup> tmpNewGroups = null;
			if (UIUtils.CheckImport("Inteface files(*.inteface)|*.inteface|All files (*.*)|*.*", out var filePath) && PopupProgressWindow.ShowProgress((PopupProgressWindow window) =>
			{
				window.UpdateMessage("导入中");
				Import(filePath, nodeId, out tmpNewGroups);
			}))
			{
				newGroups = tmpNewGroups;
				SYCMessageBox.Show("导入成功！");
				return true;
			}
		}
		catch (Exception message)
		{
			SYCLog.Error(message);
			SYCMessageBox.Show("导入失败！");
		}
		return false;
	}

	private static void Export(List<Guid> groupIds, string filePath, Guid nodeId)
	{
		IEnumerable<ScmsIntefaceGroup> byIds = BusinessSession.Instance(nodeId).ScmsIntefaceGroupLogic.GetByIds(groupIds);
		IEnumerable<ScmsIntefaceHttp> enumerable = BusinessSession.Instance(nodeId).ScmsIntefaceHttpLogic.Where((ScmsIntefaceHttp e) => groupIds.Contains(e.GroupId), simple: false);
		List<ScmsIntefaceHttp> list = enumerable.Where((ScmsIntefaceHttp e) => e.TriggerType == 3).ToList();
		IEnumerable<Guid> ids = from e in list
			where e.TriggerConfigurationLinkIntefaceObj?.IntefaceGroupId.HasValue ?? false
			select e.TriggerConfigurationLinkIntefaceObj.IntefaceGroupId.Value;
		IEnumerable<ScmsIntefaceGroup> byIds2 = BusinessSession.Instance(nodeId).ScmsIntefaceGroupLogic.GetByIds(ids);
		IEnumerable<Guid> ids2 = from e in list
			where e.TriggerConfigurationLinkIntefaceObj?.IntefaceId.HasValue ?? false
			select e.TriggerConfigurationLinkIntefaceObj.IntefaceId.Value;
		IEnumerable<ScmsIntefaceHttp> byIds3 = BusinessSession.Instance(nodeId).ScmsIntefaceHttpLogic.GetByIds(ids2);
		foreach (ScmsIntefaceHttp item in list)
		{
			item.TriggerConfiguration = JsonConvert.SerializeObject(new IntefaceTriggerConfig_LinkIntefaceExport
			{
				IntefaceGroupName = byIds2.FirstOrDefault((ScmsIntefaceGroup e) =>
				{
					Guid id = e.Id;
					Guid? intefaceGroupId = item.TriggerConfigurationLinkIntefaceObj.IntefaceGroupId;
					return id == intefaceGroupId;
				})?.Name,
				IntefaceName = byIds3.FirstOrDefault((ScmsIntefaceHttp e) =>
				{
					Guid id = e.Id;
					Guid? intefaceId = item.TriggerConfigurationLinkIntefaceObj.IntefaceId;
					return id == intefaceId;
				})?.Name
			});
		}
		Guid[] intefaceHttpIds = enumerable.Select((ScmsIntefaceHttp e) => e.Id).ToArray();
		IEnumerable<ScmsIntefaceHttpConfig> scmsIntefaceHttpConfigs = BusinessSession.Instance(nodeId).ScmsIntefaceHttpConfigLogic.Where((ScmsIntefaceHttpConfig e) => intefaceHttpIds.Contains(e.IntefaceId));
		IEnumerable<ScmsIntefaceTag> scmsIntefaceTags = BusinessSession.Instance(nodeId).ScmsIntefaceTagLogic.Where((ScmsIntefaceTag e) => intefaceHttpIds.Contains(e.IntefaceId));
		File.WriteAllText(filePath, JsonConvert.SerializeObject(new ScmsIntefaceComplete
		{
			ScmsIntefaceGroups = byIds,
			ScmsIntefaceHttps = enumerable,
			ScmsIntefaceHttpConfigs = scmsIntefaceHttpConfigs,
			ScmsIntefaceTags = scmsIntefaceTags
		}));
	}

	private static void Import(string filePath, Guid nodeId, out List<ScmsIntefaceGroup> newGroups)
	{
		newGroups = new List<ScmsIntefaceGroup>();
		Import(JsonConvert.DeserializeObject<ScmsIntefaceComplete>(File.ReadAllText(filePath)), nodeId, null, out newGroups);
	}

	public static void Import(ScmsIntefaceComplete complete, Guid nodeId, DbContext dbContext, out List<ScmsIntefaceGroup> newGroups, bool isGateWay = false)
	{
		newGroups = new List<ScmsIntefaceGroup>();
		if (complete == null || complete.ScmsIntefaceGroups == null || !complete.ScmsIntefaceGroups.Any())
		{
			return;
		}
		if (!isGateWay)
		{
			complete.UpdateID();
		}
		BusinessSession.Instance(nodeId).ScmsIntefaceGroupLogic.PostProcessing(complete.ScmsIntefaceGroups);
		List<ScmsIntefaceHttp> deleteHttps = new List<ScmsIntefaceHttp>();
		string[] groupNames = complete.ScmsIntefaceGroups.Select((ScmsIntefaceGroup e) => e.Name).ToArray();
		IEnumerable<ScmsIntefaceGroup> source = BusinessSession.Instance(nodeId).ScmsIntefaceGroupLogic.Where((ScmsIntefaceGroup e) => groupNames.Contains(e.Name), simple: false, dbContext);
		Guid[] dbIntefaceGroupIds = source.Select((ScmsIntefaceGroup e) => e.Id).ToArray();
		IEnumerable<ScmsIntefaceHttp> source2 = BusinessSession.Instance(nodeId).ScmsIntefaceHttpLogic.Where((ScmsIntefaceHttp e) => dbIntefaceGroupIds.Contains(e.GroupId), simple: true, dbContext);
		foreach (ScmsIntefaceGroup scmsIntefaceGroup in complete.ScmsIntefaceGroups)
		{
			ScmsIntefaceGroup scmsIntefaceGroup2 = source.FirstOrDefault((ScmsIntefaceGroup e) => string.Compare(e.Name, scmsIntefaceGroup.Name, ignoreCase: true) == 0);
			if (scmsIntefaceGroup2 != null)
			{
				bool flag = scmsIntefaceGroup.Type != scmsIntefaceGroup2.Type || scmsIntefaceGroup.HttpConfigurationObj.IsLocal != scmsIntefaceGroup2.HttpConfigurationObj.IsLocal;
				Guid originalGroudId = scmsIntefaceGroup.Id;
				scmsIntefaceGroup.Id = scmsIntefaceGroup2.Id;
				scmsIntefaceGroup.IsDirty = true;
				foreach (ScmsIntefaceHttp item in complete.ScmsIntefaceHttps.Where((ScmsIntefaceHttp e) => e.GroupId == originalGroudId))
				{
					item.IsNew = true;
					item.GroupId = scmsIntefaceGroup.Id;
					if (!flag)
					{
						ScmsIntefaceHttp scmsIntefaceHttp = source2.FirstOrDefault((ScmsIntefaceHttp e) => e.GroupId == item.GroupId && string.Compare(e.Name, item.Name, ignoreCase: true) == 0);
						if (scmsIntefaceHttp != null)
						{
							deleteHttps.Add(scmsIntefaceHttp);
						}
					}
				}
				if (flag)
				{
					deleteHttps.AddRange(source2.Where((ScmsIntefaceHttp e) => e.GroupId == scmsIntefaceGroup.Id));
				}
			}
			else
			{
				newGroups.Add(scmsIntefaceGroup);
			}
		}
		foreach (ScmsIntefaceHttpConfig scmsIntefaceHttpConfig in complete.ScmsIntefaceHttpConfigs)
		{
			scmsIntefaceHttpConfig.IsNew = true;
		}
		foreach (ScmsIntefaceTag scmsIntefaceTag in complete.ScmsIntefaceTags)
		{
			scmsIntefaceTag.IsNew = true;
		}
		using (new SQLiteConnectionEx(ref dbContext, new NodeDbContext(nodeId)))
		{
			BusinessSession.Instance(nodeId).ScmsIntefaceHttpLogic.Delete(deleteHttps, dbContext);
			foreach (ScmsIntefaceGroup item2 in complete.ScmsIntefaceGroups)
			{
				List<ScmsIntefaceHttp> list = complete.ScmsIntefaceHttps.Where((ScmsIntefaceHttp e) => e.GroupId == item2.Id).Concat(source2.Where((ScmsIntefaceHttp e) => !deleteHttps.Contains(e) && e.GroupId == item2.Id)).ToList();
				if (!item2.Validate(nodeId, out var error, list, isImport: true, dbContext))
				{
					throw new Exception(error);
				}
				BusinessSession.Instance(nodeId).ScmsIntefaceGroupLogic.Save(item2, dbContext);
				BusinessSession.Instance(nodeId).ScmsIntefaceHttpLogic.Save(list, dbContext);
			}
			if (!isGateWay)
			{
				List<ScmsIntefaceHttp> list2 = complete.ScmsIntefaceHttps.Where((ScmsIntefaceHttp e) => e.TriggerType == 3).ToList();
				foreach (ScmsIntefaceHttp item3 in list2)
				{
					item3.TriggerConfigurationLinkIntefaceObjExport = JsonConvert.DeserializeObject<IntefaceTriggerConfig_LinkIntefaceExport>(item3.TriggerConfiguration);
				}
				List<string> linkIntefaceGroupNames = list2.Select((ScmsIntefaceHttp e) => e.TriggerConfigurationLinkIntefaceObjExport?.IntefaceGroupName).Distinct().ToList();
				List<string> linkIntefaceNames = list2.Select((ScmsIntefaceHttp e) => e.TriggerConfigurationLinkIntefaceObjExport?.IntefaceName).Distinct().ToList();
				IEnumerable<ScmsIntefaceGroup> source3 = BusinessSession.Instance(nodeId).ScmsIntefaceGroupLogic.Where((ScmsIntefaceGroup e) => linkIntefaceGroupNames.Contains(e.Name), simple: true, dbContext);
				IEnumerable<ScmsIntefaceHttp> source4 = BusinessSession.Instance(nodeId).ScmsIntefaceHttpLogic.Where((ScmsIntefaceHttp e) => linkIntefaceNames.Contains(e.Name), simple: true, dbContext);
				foreach (ScmsIntefaceHttp inteface in list2)
				{
					IntefaceTriggerConfig_LinkInteface so = new IntefaceTriggerConfig_LinkInteface
					{
						IntefaceGroupId = source3.FirstOrDefault((ScmsIntefaceGroup e) => e.Name == inteface.TriggerConfigurationLinkIntefaceObjExport.IntefaceGroupName)?.Id
					};
					if (so.IntefaceGroupId.HasValue)
					{
						so.IntefaceId = source4.FirstOrDefault((ScmsIntefaceHttp e) =>
						{
							Guid groupId = e.GroupId;
							Guid? intefaceGroupId = so.IntefaceGroupId;
							return groupId == intefaceGroupId && e.Name == inteface.TriggerConfigurationLinkIntefaceObjExport.IntefaceName;
						})?.Id;
					}
					inteface.TriggerConfiguration = JsonConvert.SerializeObject(so);
				}
				BusinessSession.Instance(nodeId).ScmsIntefaceHttpLogic.Save(list2, dbContext);
			}
			BusinessSession.Instance(nodeId).ScmsIntefaceHttpConfigLogic.Save(complete.ScmsIntefaceHttpConfigs, dbContext);
			BusinessSession.Instance(nodeId).ScmsIntefaceTagLogic.Save(complete.ScmsIntefaceTags, dbContext);
		}
	}
}
