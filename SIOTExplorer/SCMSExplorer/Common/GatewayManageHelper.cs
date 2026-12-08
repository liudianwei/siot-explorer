using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Threading.Tasks;
using BaseDataBase;
using Microsoft.Practices.ObjectBuilder2;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using SCMSExplorer.ItemUserControl;
using SCMSExplorer.Model;
using SCMSExplorer.Pages.Puppages;
using SCMSExplorer.Pages.TabPages;
using SIOTExplorer.NodeDb;
using SIOTExplorer.NodeDb.Entity;
using SIOTGatewayAPI;
using SIOTGatewayAPI.Model;
using SYC.Common;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.Common;

public static class GatewayManageHelper
{
	public static bool DeleteNodeDbFile(Guid id)
	{
		string text = "";
		try
		{
			NodeDbContext.EnqueueFileDelete(id);
			return true;
		}
		catch (Exception exception)
		{
			SYCLog.Error("删除节点数据库文件 " + text + " 失败!", exception);
			return false;
		}
	}

	public static List<scmsTree> GetAllTreeItemFromGatewayNode(Guid gatewayId)
	{
		List<scmsTree> list = new List<scmsTree>();
		using BaseDbContext baseDbContext = new BaseDbContext();
		scmsTree scmsTree2 = baseDbContext.scmsTree.AsNoTracking().FirstOrDefault((scmsTree f) => f.nodeId == gatewayId);
		if (scmsTree2 == null)
		{
			return list;
		}
		GetAllTreeItemFromGatewayNode(baseDbContext, gatewayId, list);
		list.Insert(0, scmsTree2);
		return list;
	}

	private static void GetAllTreeItemFromGatewayNode(BaseDbContext db, Guid gatewayId, List<scmsTree> ret)
	{
		scmsTree[] array = (from o in db.scmsTree.AsNoTracking()
			where o.nodeFatherId == gatewayId
			orderby o.createTime
			select o).ToArray();
		foreach (scmsTree scmsTree2 in array)
		{
			ret.Add(scmsTree2);
			GetAllTreeItemFromGatewayNode(db, scmsTree2.nodeId, ret);
		}
	}

	public static GatewayTreeItemDetail SaveConfigToDb(BaseDbContext baseDb, NodeDbContext nodeDb, ViewGatewayNodeViewModel node)
	{
		DateTime dateTime = DateTime.Now;
		string nIP = node.nIP;
		int nPort = node.nPort;
		global::SIOTGatewayAPI.SIOTGatewayAPI sIOTGatewayAPI = new global::SIOTGatewayAPI.SIOTGatewayAPI(nIP, nPort, 30000);
		GatewayDeviceConfig deviceConfig = sIOTGatewayAPI.GetDeviceConfig();
		GatewayIOTDAConfig iOTDAConfig = sIOTGatewayAPI.GetIOTDAConfig();
		GatewayMQTTConfig mQTTConfig = sIOTGatewayAPI.GetMQTTConfig();
		GatewayInnerVarConfig innerVarConfig = sIOTGatewayAPI.GetInnerVarConfig();
		GatewayRemoteConfig remoteConfig = sIOTGatewayAPI.GetRemoteConfig();
		OpcUaConfigModel opcUaConfigModel = sIOTGatewayAPI.OpcUaConfigRead();
		BaseInfoModel baseInfoModel = sIOTGatewayAPI.BasicinfoRead();
		GatewayIntefaceConfig intefaceConfig = sIOTGatewayAPI.GetIntefaceConfig();
		GatewayAlarmLockConfig alarmLockConfig = sIOTGatewayAPI.GetAlarmLockConfig();
		GetAllTreeItemFromGatewayNode(node.nId).ForEach((scmsTree f) =>
		{
			baseDb.Entry(f).State = EntityState.Deleted;
		});
		baseDb.SaveChanges();
		SafeDeleteTable(nodeDb, "scmsInnerVariableArray");
		SafeDeleteTable(nodeDb, "scmsInnerVariable");
		SafeDeleteTable(nodeDb, "scmsPLC");
		SafeDeleteTable(nodeDb, "scmsPLCInfo");
		SafeDeleteTable(nodeDb, "scmsPLCMonitor");
		SafeDeleteTable(nodeDb, "scmsVariableArray");
		SafeDeleteTable(nodeDb, "scmsVariable");
		SafeDeleteTable(nodeDb, "scmsRemote");
		SafeDeleteTable(nodeDb, "scmsMqtt");
		SafeDeleteTable(nodeDb, "scmsCloudDevice");
		SafeDeleteTable(nodeDb, "scmsCloudVariable");
		SafeDeleteTable(nodeDb, "ScmsIntefaceGroup");
		SafeDeleteTable(nodeDb, "ScmsInteface");
		SafeDeleteTable(nodeDb, "ScmsIntefaceConfig");
		SafeDeleteTable(nodeDb, "ScmsIntefaceTag");
		SafeDeleteTable(nodeDb, "scmsAlarmLock");
		nodeDb.SaveChanges();
		scmsGateway scmsGateway2 = baseDb.scmsGateway.AsNoTracking().First((scmsGateway f) => f.Id == node.nId);
		if (scmsGateway2 != null)
		{
			scmsGateway2.ModifyTime = dateTime;
			baseDb.Entry(scmsGateway2).State = EntityState.Modified;
		}
		List<scmsTree> list = NewTreeItemForGatewayNode(scmsGateway2).ToList();
		if (deviceConfig?.device_params != null)
		{
			scmsTree scmsTree2 = list.First((scmsTree f) => f.nodeType == "protocal");
			foreach (GatewayDeviceConfigItem device_param in deviceConfig.device_params)
			{
				scmsPLC scmsPLC2 = new scmsPLC
				{
					pId = device_param.pId,
					pName = device_param.pName,
					pProtocal = device_param.proName,
					pModel = device_param.pModel,
					pSupplier = device_param.pSupplier
				};
				scmsTree scmsTree3 = new scmsTree
				{
					nodeId = scmsPLC2.pId,
					nodeFatherId = scmsTree2.nodeId,
					nodeName = scmsPLC2.pName,
					nodeType = "array"
				};
				dateTime = (scmsTree3.createTime = dateTime.AddMilliseconds(1.0));
				scmsTree scmsTree4 = scmsTree3;
				list.Add(scmsTree4);
				nodeDb.scmsPLC.Add(scmsPLC2);
				nodeDb.scmsPLCMonitor.Add(new scmsPLCMonitor
				{
					Id = Guid.NewGuid(),
					PLCId = scmsPLC2.pId,
					Enable = (device_param.heartBeatEnable != 0),
					HeartbeatPeriod = device_param.heartBeatPeriod,
					HeartbeatTag = device_param.heartBeatVariable
				});
				if (device_param.pars != null && device_param.pars.HasValues)
				{
					short num = 1;
					foreach (KeyValuePair<string, JToken> par in device_param.pars)
					{
						nodeDb.scmsPLCInfo.Add(new scmsPLCInfo
						{
							iId = Guid.NewGuid(),
							pParamSort = num,
							pId = scmsPLC2.pId,
							pParam = par.Key?.ToString(),
							pParamChinese = par.Key?.ToString(),
							pParamValue = par.Value?.ToString()
						});
						num++;
					}
				}
				if (device_param.variables == null)
				{
					continue;
				}
				foreach (IGrouping<string, GatewayDeviceVariable> item4 in from g in device_param.variables
					group g by g.vArrayName)
				{
					Guid groupId = item4.FirstOrDefault().vArrayId;
					scmsVariableArray arrayItem = new scmsVariableArray
					{
						pId = scmsPLC2.pId,
						vArrayId = groupId,
						vArrayName = item4.Key,
						pSite = item4.FirstOrDefault()?.pSite,
						isUseRoundInterval = (item4.FirstOrDefault()?.isUseRoundInterval ?? false)
					};
					nodeDb.scmsVariableArray.Add(arrayItem);
					scmsTree scmsTree5 = new scmsTree
					{
						nodeId = groupId,
						nodeFatherId = scmsTree4.nodeId,
						nodeName = item4.Key,
						nodeType = "variablelist"
					};
					dateTime = (scmsTree5.createTime = dateTime.AddMilliseconds(1.0));
					scmsTree scmsTree6 = scmsTree5;
					if (!string.IsNullOrEmpty(arrayItem.pSite))
					{
						scmsTree scmsTree7 = list.FirstOrDefault((scmsTree p) => p.nodeName == arrayItem.pSite && p.nodeType == "site");
						if (scmsTree7 == null)
						{
							scmsTree scmsTree8 = new scmsTree
							{
								nodeId = Guid.NewGuid(),
								nodeFatherId = scmsTree4.nodeId,
								nodeName = arrayItem.pSite,
								nodeType = "site"
							};
							dateTime = (scmsTree8.createTime = dateTime.AddMilliseconds(1.0));
							scmsTree7 = scmsTree8;
							scmsTree6.nodeFatherId = scmsTree7.nodeId;
							list.Add(scmsTree7);
						}
						else
						{
							scmsTree6.nodeFatherId = scmsTree7.nodeId;
						}
					}
					list.Add(scmsTree6);
					ConcurrentBag<scmsVariable> concurrentBag = new ConcurrentBag<scmsVariable>();
					(from gatewayDeviceVariable in item4.AsParallel()
						select new scmsVariable
						{
							vId = gatewayDeviceVariable.vId,
							vName = gatewayDeviceVariable.vName,
							vDesc = gatewayDeviceVariable.vDesc,
							vDataType = gatewayDeviceVariable.vDataType,
							vAddress = gatewayDeviceVariable.vAddress,
							vStringLength = gatewayDeviceVariable.vStringLength,
							vZoom = gatewayDeviceVariable.vZoom,
							vDigit = gatewayDeviceVariable.vDigit,
							vRule = gatewayDeviceVariable.vRule,
							vArrayId = groupId,
							vAddTime = gatewayDeviceVariable.vAddTime,
							vMode = gatewayDeviceVariable.vMode,
							vInterval = gatewayDeviceVariable.vInterval
						}).ForAll((scmsVariable e) =>
					{
						concurrentBag.Add(e);
					});
					nodeDb.scmsVariable.AddRange(concurrentBag);
					nodeDb.SaveChanges();
				}
			}
		}
		if (iOTDAConfig != null)
		{
			scmsTree scmsTree9 = list.First((scmsTree f) => f.nodeType == "UpCloudConfig");
			if (iOTDAConfig.scmsclouddevice != null)
			{
				foreach (GatewayCloudDevice item5 in iOTDAConfig.scmsclouddevice)
				{
					scmsCloudDevice scmsCloudDevice2 = new scmsCloudDevice
					{
						dId = Guid.NewGuid(),
						sId = item5.sId,
						Name = item5.Name,
						ServerName = item5.ServerName,
						Port = item5.Port,
						PushType = item5.PushType,
						TimingPeriod = item5.TimingPeriod,
						OriginalSecret = item5.OriginalSecret,
						ChangingPeriod = item5.ChangingPeriod,
						CloudDeviceId = item5.CloudDeviceId
					};
					nodeDb.scmsCloudDevice.Add(scmsCloudDevice2);
					scmsTree scmsTree10 = new scmsTree
					{
						nodeId = scmsCloudDevice2.dId,
						nodeFatherId = scmsTree9.nodeId,
						nodeName = scmsCloudDevice2.CloudDeviceId,
						nodeType = "UpCloudDevice"
					};
					dateTime = (scmsTree10.createTime = dateTime.AddMilliseconds(1.0));
					scmsTree item = scmsTree10;
					list.Add(item);
					if (item5?.scmscloudvariables == null)
					{
						continue;
					}
					foreach (GatewayCloudVariable scmscloudvariable in item5.scmscloudvariables)
					{
						nodeDb.scmsCloudVariable.Add(new scmsCloudVariable
						{
							vId = Guid.NewGuid(),
							dId = scmsCloudDevice2.dId,
							VariableName = scmscloudvariable.VariableName,
							CloudVariableName = scmscloudvariable.CloudVariableName,
							AddTime = scmscloudvariable.AddTime
						});
					}
				}
			}
		}
		if (mQTTConfig?.scmsmqtt != null)
		{
			nodeDb.scmsMqtt.Add(new scmsMqtt
			{
				sId = scmsGateway2.Id,
				ServerName = mQTTConfig.scmsmqtt.ServerName,
				TimingPeriod = mQTTConfig.scmsmqtt.TimingPeriod,
				ChangingPeriod = mQTTConfig.scmsmqtt.ChangingPeriod,
				PushType = mQTTConfig.scmsmqtt.PushType,
				ClientId = mQTTConfig.scmsmqtt.ClientId,
				Name = mQTTConfig.scmsmqtt.Name,
				Password = mQTTConfig.scmsmqtt.Password,
				Port = mQTTConfig.scmsmqtt.Port,
				Qos = mQTTConfig.scmsmqtt.Qos,
				Username = mQTTConfig.scmsmqtt.UserName,
				AddTime = dateTime
			});
		}
		if (innerVarConfig?.innerVariables != null)
		{
			scmsTree scmsTree11 = list.First((scmsTree f) => f.nodeType == "InnerVariable");
			scmsTree scmsTree12 = list.First((scmsTree f) => f.nodeType == "SystemVariableArray");
			list.Remove(scmsTree12);
			foreach (IGrouping<string, GatewayInnerVarConfigItem> item6 in from g in innerVarConfig.innerVariables
				group g by g.vArrayName)
			{
				Guid vArrayId = item6.FirstOrDefault().vArrayId;
				nodeDb.scmsInnerVariableArray.Add(new scmsInnerVariableArray
				{
					vArrayId = vArrayId,
					vArrayName = item6.Key
				});
				scmsTree item2 = new scmsTree
				{
					nodeId = vArrayId,
					nodeFatherId = scmsTree11.nodeId,
					nodeName = item6.Key,
					nodeType = ((scmsTree12.nodeName == item6.Key) ? "SystemVariableArray" : "innerVariableList"),
					createTime = ((scmsTree12.nodeName == item6.Key) ? scmsTree12.createTime : (dateTime = dateTime.AddMilliseconds(1.0)))
				};
				list.Add(item2);
				foreach (GatewayInnerVarConfigItem item7 in item6)
				{
					nodeDb.scmsInnerVariable.Add(new scmsInnerVariable
					{
						vId = item7.vId,
						vName = item7.vName,
						vDesc = item7.vDesc,
						vDataType = item7.vDataType,
						vMax = item7.vMax,
						vMin = item7.vMin,
						vInitType = item7.vInitType,
						vArrayId = vArrayId,
						vSettingValue = item7.vSettingValue,
						vAddTime = item7.vAddTime
					});
				}
			}
		}
		if (remoteConfig?.scmsremote != null)
		{
			nodeDb.scmsRemote.RemoveRange(nodeDb.scmsRemote.ToArray());
			nodeDb.scmsRemote.Add(new scmsRemote
			{
				NodeId = remoteConfig.scmsremote.NodeId,
				Server = remoteConfig.scmsremote.Server,
				NodeName = remoteConfig.scmsremote.NodeName,
				VerifCode = remoteConfig.scmsremote.VerifyCode,
				UseCompress = remoteConfig.scmsremote.UseCompress,
				UseEncry = remoteConfig.scmsremote.UseEncry,
				IsEnabled = remoteConfig.scmsremote.IsEnabled,
				Adapter = remoteConfig.scmsremote.NetworkCard
			});
		}
		nodeDb.ScmsOpcUaConfigs.RemoveRange(nodeDb.ScmsOpcUaConfigs.ToArray());
		nodeDb.ScmsOpcuaServerUsers.RemoveRange(nodeDb.ScmsOpcuaServerUsers.ToArray());
		nodeDb.ScmsOpcuaServerVariables.RemoveRange(nodeDb.ScmsOpcuaServerVariables.ToArray());
		if (opcUaConfigModel?.scmsopcuaserver != null && !string.IsNullOrEmpty(opcUaConfigModel.scmsopcuaserver.Name))
		{
			scmsOpcUaConfig entity = new scmsOpcUaConfig
			{
				Name = opcUaConfigModel.scmsopcuaserver.Name,
				Port = opcUaConfigModel.scmsopcuaserver.Port,
				IsEnable = opcUaConfigModel.scmsopcuaserver.IsEnable,
				AnonymousIsEnable = opcUaConfigModel.scmsopcuaserver.AnonymousIsEnable,
				Basic128Rsa15 = opcUaConfigModel.scmsopcuaserver.Basic128Rsa15,
				Basic128Rsa15Mode = opcUaConfigModel.scmsopcuaserver.Basic128Rsa15Mode,
				Basic256 = opcUaConfigModel.scmsopcuaserver.Basic256,
				Basic256Mode = opcUaConfigModel.scmsopcuaserver.Basic256Mode,
				Basic256Sha256 = opcUaConfigModel.scmsopcuaserver.Basic256Sha256,
				Basic256Sha256Mode = opcUaConfigModel.scmsopcuaserver.Basic256Sha256Mode,
				None = opcUaConfigModel.scmsopcuaserver.None,
				oId = opcUaConfigModel.scmsopcuaserver.oId
			};
			nodeDb.ScmsOpcUaConfigs.Add(entity);
			if (opcUaConfigModel.scmsopcuaserver.users != null && opcUaConfigModel.scmsopcuaserver.users.Count > 0)
			{
				foreach (User user in opcUaConfigModel.scmsopcuaserver.users)
				{
					nodeDb.ScmsOpcuaServerUsers.Add(new ScmsOpcuaServerUser
					{
						uId = Guid.NewGuid(),
						Note = user.Note,
						Password = user.Password,
						UserName = user.UserName
					});
				}
			}
			if (opcUaConfigModel.scmsopcuaserver.variables != null && opcUaConfigModel.scmsopcuaserver.variables.Count > 0)
			{
				ConcurrentBag<ScmsOpcuaServerVariable> concurrentBag2 = new ConcurrentBag<ScmsOpcuaServerVariable>();
				Parallel.ForEach(opcUaConfigModel.scmsopcuaserver.variables, (SIOTGatewayAPI.Model.Variable variable2) =>
				{
					concurrentBag2.Add(new ScmsOpcuaServerVariable
					{
						vName = variable2.vName,
						vReadEnable = variable2.vReadEnable,
						vWriteEnable = variable2.vWriteEnable
					});
				});
				nodeDb.ScmsOpcuaServerVariables.AddRange(concurrentBag2);
			}
		}
		nodeDb.ScmsBasicConfigs.RemoveRange(nodeDb.ScmsBasicConfigs.ToArray());
		nodeDb.ScmsBasicConfigInfos.RemoveRange(nodeDb.ScmsBasicConfigInfos.ToArray());
		if (baseInfoModel?.scmsbasicinfo != null)
		{
			foreach (Scmsbasicinfo item8 in baseInfoModel.scmsbasicinfo)
			{
				scmsBasicConfig scmsBasicConfig2 = new scmsBasicConfig
				{
					pId = Guid.NewGuid(),
					ModuleName = item8.ModuleName
				};
				nodeDb.ScmsBasicConfigs.Add(scmsBasicConfig2);
				if (item8.configs == null)
				{
					continue;
				}
				foreach (KeyValuePair<string, string> config in item8.configs)
				{
					nodeDb.ScmsBasicConfigInfos.Add(new scmsBasicConfigInfo
					{
						pId = scmsBasicConfig2.pId,
						iId = Guid.NewGuid(),
						Key = config.Key,
						Value = config.Value
					});
				}
			}
		}
		IntefaceConfigImportExportHelper.Import(new ScmsIntefaceComplete(intefaceConfig), node.nId, nodeDb, out var newGroups, isGateWay: true);
		scmsTree scmsTree13 = list.First((scmsTree f) => f.nodeType == "Inteface");
		foreach (ScmsIntefaceGroup item9 in newGroups)
		{
			scmsTree item3 = new scmsTree
			{
				nodeId = item9.Id,
				nodeFatherId = scmsTree13.nodeId,
				nodeName = item9.Name,
				nodeType = "IntefaceGroup",
				createTime = dateTime.AddMilliseconds(1.0)
			};
			list.Add(item3);
		}
		if (alarmLockConfig?.scmsalarmlock != null && alarmLockConfig != null && alarmLockConfig.scmsalarmlock.Count > 0)
		{
			foreach (GatewayAlarmLock item10 in alarmLockConfig.scmsalarmlock)
			{
				ScmsAlarmLock entity2 = new ScmsAlarmLock
				{
					Id = item10.Id,
					Number = item10.Number,
					IsEnable = item10.IsEnable,
					HeartEvent = item10.HeartEvent,
					HeartBeatVar = item10.HeartBeatVar,
					HeartPeriod = item10.HeartPeriod,
					WriteType = item10.WriteType,
					WriteValue = item10.WriteValue,
					StopCondition = item10.StopCondition,
					AddTime = (long)item10.AddTime
				};
				nodeDb.ScmsAlarmLocks.Add(entity2);
			}
		}
		baseDb.scmsTree.AddRange(list);
		return new GatewayTreeItemDetail
		{
			Gateway = scmsGateway2,
			GatewayNode = node,
			TreeList = list
		};
	}

	public static IEnumerable<scmsTree> NewTreeItemForGatewayNode(scmsGateway gateway)
	{
		yield return new scmsTree
		{
			nodeId = gateway.Id,
			nodeName = gateway.Name,
			nodeType = "GatewayNode",
			nodeFatherId = gateway.FatherId,
			createTime = gateway.CreateTime
		};
		DateTime createTime = gateway.CreateTime;
		_ = Guid.Empty;
		_ = Guid.Empty;
		scmsTree scmsTree2 = new scmsTree();
		Guid nodeId = Guid.NewGuid();
		scmsTree2.nodeId = nodeId;
		scmsTree2.nodeName = "基本设置";
		scmsTree2.nodeType = "BaseConfiguration";
		scmsTree2.nodeFatherId = gateway.Id;
		DateTime createTime2;
		createTime = (createTime2 = createTime.AddMilliseconds(1.0));
		scmsTree2.createTime = createTime2;
		yield return scmsTree2;
		scmsTree scmsTree3 = new scmsTree();
		Guid fatherId1 = (nodeId = Guid.NewGuid());
		scmsTree3.nodeId = nodeId;
		scmsTree3.nodeName = "变量管理";
		scmsTree3.nodeType = "Default";
		scmsTree3.nodeFatherId = gateway.Id;
		createTime = (createTime2 = createTime.AddMilliseconds(1.0));
		scmsTree3.createTime = createTime2;
		yield return scmsTree3;
		scmsTree scmsTree4 = new scmsTree();
		Guid fatherId2 = (nodeId = Guid.NewGuid());
		scmsTree4.nodeId = nodeId;
		scmsTree4.nodeName = "内部变量";
		scmsTree4.nodeType = "InnerVariable";
		scmsTree4.nodeFatherId = fatherId1;
		createTime = (createTime2 = createTime.AddMilliseconds(1.0));
		scmsTree4.createTime = createTime2;
		yield return scmsTree4;
		scmsTree scmsTree5 = new scmsTree
		{
			nodeId = Guid.NewGuid(),
			nodeName = "系统变量",
			nodeType = "SystemVariableArray",
			nodeFatherId = fatherId2
		};
		createTime = (createTime2 = createTime.AddMilliseconds(1.0));
		scmsTree5.createTime = createTime2;
		yield return scmsTree5;
		scmsTree scmsTree6 = new scmsTree();
		nodeId = Guid.NewGuid();
		scmsTree6.nodeId = nodeId;
		scmsTree6.nodeName = "IO变量";
		scmsTree6.nodeType = "protocal";
		scmsTree6.nodeFatherId = fatherId1;
		createTime = (createTime2 = createTime.AddMilliseconds(1.0));
		scmsTree6.createTime = createTime2;
		yield return scmsTree6;
		scmsTree scmsTree7 = new scmsTree
		{
			nodeId = Guid.NewGuid(),
			nodeName = "心跳监测配置",
			nodeType = "AlarmLock",
			nodeFatherId = gateway.Id
		};
		createTime = (createTime2 = createTime.AddMilliseconds(1.0));
		scmsTree7.createTime = createTime2;
		yield return scmsTree7;
		scmsTree scmsTree8 = new scmsTree
		{
			nodeId = Guid.NewGuid(),
			nodeName = "OPC UA Server",
			nodeType = "OPC UA Server",
			nodeFatherId = gateway.Id
		};
		createTime = (createTime2 = createTime.AddMilliseconds(1.0));
		scmsTree8.createTime = createTime2;
		yield return scmsTree8;
		scmsTree scmsTree9 = new scmsTree
		{
			nodeId = Guid.NewGuid(),
			nodeName = "接口互联",
			nodeType = "Inteface",
			nodeFatherId = gateway.Id
		};
		createTime = (createTime2 = createTime.AddMilliseconds(1.0));
		scmsTree9.createTime = createTime2;
		yield return scmsTree9;
		scmsTree scmsTree10 = new scmsTree
		{
			nodeId = Guid.NewGuid(),
			nodeName = "MQTT标准配置",
			nodeType = "MqttConfig",
			nodeFatherId = gateway.Id
		};
		createTime = (createTime2 = createTime.AddMilliseconds(1.0));
		scmsTree10.createTime = createTime2;
		yield return scmsTree10;
		scmsTree scmsTree11 = new scmsTree
		{
			nodeId = Guid.NewGuid(),
			nodeName = "IOTDA上云配置",
			nodeType = "UpCloudConfig",
			nodeFatherId = gateway.Id
		};
		createTime = (createTime2 = createTime.AddMilliseconds(1.0));
		scmsTree11.createTime = createTime2;
		yield return scmsTree11;
		scmsTree scmsTree12 = new scmsTree
		{
			nodeId = Guid.NewGuid(),
			nodeName = "远程运维",
			nodeType = "Remote",
			nodeFatherId = gateway.Id
		};
		createTime2 = createTime.AddMilliseconds(1.0);
		scmsTree12.createTime = createTime2;
		yield return scmsTree12;
	}

	public static GatewayTreeItemDetail ImportGatewayConfig(BaseDbContext baseDb, NodeDbContext srcDb, NodeDbContext destDb, scmsGateway gateway)
	{
		GetAllTreeItemFromGatewayNode(destDb.NodeId).ForEach((scmsTree f) =>
		{
			baseDb.Entry(f).State = EntityState.Deleted;
		});
		baseDb.SaveChanges();
		List<scmsTree> newTreeList = (from s in srcDb.scmsTreeNode.AsNoTracking()
			select new scmsTree
			{
				nodeId = s.nodeId,
				nodeName = s.nodeName,
				nodeType = s.nodeType,
				nodeFatherId = s.nodeFatherId,
				createTime = s.createTime
			}).ToList();
		return CloneGatewayNode(baseDb, srcDb, destDb, gateway, newTreeList);
	}

	private static bool SafeDeleteTable(NodeDbContext db, string tableName)
	{
		return db.Database.ExecuteSqlCommand("DELETE FROM " + tableName) > 0;
	}

	public static GatewayTreeItemDetail CloneGatewayNode(BaseDbContext baseDb, NodeDbContext oldDb, NodeDbContext newDb, scmsGateway gateway, List<scmsTree> newTreeList = null, bool isSaveRemoteConfig = true)
	{
		if (!baseDb.scmsGateway.AsNoTracking().Any((scmsGateway a) => a.Id == gateway.Id))
		{
			baseDb.scmsGateway.Add(gateway);
		}
		else
		{
			gateway.ModifyTime = DateTime.Now;
			baseDb.Entry(gateway).State = EntityState.Modified;
		}
		bool flag = oldDb.NodeId == newDb.NodeId;
		List<scmsTree> list = ((newTreeList == null) ? GetAllTreeItemFromGatewayNode(oldDb.NodeId) : newTreeList);
		DateTime dateTime = gateway.ModifyTime;
		foreach (scmsTree item in list.OrderBy((scmsTree o) => o.createTime))
		{
			item.oldNodeId = item.nodeId;
			dateTime = (item.createTime = dateTime.AddMilliseconds(1.0));
			if (!flag)
			{
				item.nodeId = Guid.NewGuid();
			}
		}
		scmsTree scmsTree2 = list.FirstOrDefault((scmsTree f) => f.oldNodeId == oldDb.NodeId);
		if (scmsTree2 != null)
		{
			scmsTree2.nodeId = newDb.NodeId;
			scmsTree2.nodeName = gateway.Name;
			scmsTree2.nodeFatherId = gateway.FatherId;
		}
		foreach (scmsTree tree in list)
		{
			scmsTree scmsTree3 = list.FirstOrDefault((scmsTree f) => f.oldNodeId == tree.nodeFatherId);
			if (scmsTree3 != null)
			{
				tree.nodeFatherId = scmsTree3.nodeId;
			}
		}
		if (newTreeList != null)
		{
			SafeDeleteTable(newDb, "scmsInnerVariableArray");
			SafeDeleteTable(newDb, "scmsInnerVariable");
			SafeDeleteTable(newDb, "scmsPLC");
			SafeDeleteTable(newDb, "scmsPLCInfo");
			SafeDeleteTable(newDb, "scmsVariableArray");
			SafeDeleteTable(newDb, "scmsVariable");
			SafeDeleteTable(newDb, "scmsRemote");
			SafeDeleteTable(newDb, "scmsMqtt");
			SafeDeleteTable(newDb, "scmsCloudDevice");
			SafeDeleteTable(newDb, "scmsCloudVariable");
			SafeDeleteTable(newDb, "ScmsIntefaceGroup");
			SafeDeleteTable(newDb, "ScmsInteface");
			SafeDeleteTable(newDb, "ScmsIntefaceConfig");
			SafeDeleteTable(newDb, "ScmsIntefaceTag");
			SafeDeleteTable(newDb, "scmsAlarmLock");
			newDb.SaveChanges();
		}
		Dictionary<Guid, Guid> dictionary = new Dictionary<Guid, Guid>();
		scmsPLC[] array = oldDb.scmsPLC.AsNoTracking().ToArray();
		foreach (scmsPLC plc in array)
		{
			scmsTree tree2 = list.FirstOrDefault((scmsTree f) => f.oldNodeId == plc.pId);
			if (tree2 == null)
			{
				continue;
			}
			plc.pId = tree2.nodeId;
			scmsPLCInfo[] array2 = (from w in oldDb.scmsPLCInfo.AsNoTracking()
				where w.pId == tree2.oldNodeId
				select w).ToArray();
			foreach (scmsPLCInfo scmsPLCInfo2 in array2)
			{
				if (!flag)
				{
					scmsPLCInfo2.iId = Guid.NewGuid();
				}
				scmsPLCInfo2.pId = plc.pId;
				newDb.scmsPLCInfo.Add(scmsPLCInfo2);
			}
			scmsVariableArray[] array3 = (from w in oldDb.scmsVariableArray.AsNoTracking()
				where w.pId == tree2.oldNodeId
				select w).ToArray();
			foreach (scmsVariableArray varArray in array3)
			{
				scmsTree tree3 = list.FirstOrDefault((scmsTree f) => f.oldNodeId == varArray.vArrayId);
				if (tree3 == null)
				{
					continue;
				}
				varArray.pId = plc.pId;
				varArray.vArrayId = tree3.nodeId;
				long num3 = WholeImportHelper.GetTimeStamp();
				scmsVariable[] array4 = (from o in oldDb.scmsVariable.AsNoTracking()
					where o.vArrayId == tree3.oldNodeId
					orderby o.vAddTime
					select o).ToArray();
				foreach (scmsVariable scmsVariable2 in array4)
				{
					num3++;
					if (!flag)
					{
						scmsVariable2.vId = Guid.NewGuid();
					}
					scmsVariable2.vAddTime = num3;
					scmsVariable2.vArrayId = varArray.vArrayId;
					newDb.scmsVariable.Add(scmsVariable2);
				}
				newDb.scmsVariableArray.Add(varArray);
			}
			newDb.scmsPLC.Add(plc);
			dictionary[tree2.oldNodeId] = tree2.nodeId;
		}
		scmsInnerVariableArray[] array5 = oldDb.scmsInnerVariableArray.AsNoTracking().ToArray();
		foreach (scmsInnerVariableArray innerVarArray in array5)
		{
			scmsTree tree4 = list.FirstOrDefault((scmsTree f) => f.oldNodeId == innerVarArray.vArrayId);
			if (tree4 == null)
			{
				continue;
			}
			innerVarArray.vArrayId = tree4.nodeId;
			long num5 = WholeImportHelper.GetTimeStamp();
			scmsInnerVariable[] array6 = (from o in oldDb.scmsInnerVariable.AsNoTracking()
				where o.vArrayId == tree4.oldNodeId
				orderby o.vAddTime
				select o).ToArray();
			foreach (scmsInnerVariable scmsInnerVariable2 in array6)
			{
				num5++;
				if (!flag)
				{
					if (dictionary.TryGetValue(scmsInnerVariable2.vId, out var value))
					{
						scmsInnerVariable2.vId = value;
					}
					else
					{
						scmsInnerVariable2.vId = Guid.NewGuid();
					}
				}
				scmsInnerVariable2.vArrayId = innerVarArray.vArrayId;
				scmsInnerVariable2.vAddTime = num5;
				newDb.scmsInnerVariable.Add(scmsInnerVariable2);
			}
			newDb.scmsInnerVariableArray.Add(innerVarArray);
		}
		if (isSaveRemoteConfig)
		{
			scmsRemote[] array7 = oldDb.scmsRemote.AsNoTracking().ToArray();
			foreach (scmsRemote entity in array7)
			{
				newDb.scmsRemote.Add(entity);
			}
		}
		scmsMqtt[] array8 = oldDb.scmsMqtt.AsNoTracking().ToArray();
		foreach (scmsMqtt scmsMqtt2 in array8)
		{
			scmsMqtt2.sId = gateway.Id;
			scmsMqtt2.ClientId = $"siot_{Guid.NewGuid()}";
			dateTime = (scmsMqtt2.AddTime = dateTime.AddMilliseconds(1.0));
			newDb.scmsMqtt.Add(scmsMqtt2);
		}
		scmsCloudDevice[] array9 = oldDb.scmsCloudDevice.AsNoTracking().ToArray();
		foreach (scmsCloudDevice cloudDevice in array9)
		{
			scmsTree tree5 = list.FirstOrDefault((scmsTree f) => f.oldNodeId == cloudDevice.dId);
			if (tree5 == null)
			{
				continue;
			}
			cloudDevice.dId = tree5.nodeId;
			cloudDevice.sId = gateway.Id;
			long num6 = WholeImportHelper.GetTimeStamp();
			scmsCloudVariable[] array10 = (from o in oldDb.scmsCloudVariable.AsNoTracking()
				where o.dId == tree5.oldNodeId
				orderby o.AddTime
				select o).ToArray();
			foreach (scmsCloudVariable scmsCloudVariable2 in array10)
			{
				num6++;
				if (!flag)
				{
					scmsCloudVariable2.vId = Guid.NewGuid();
				}
				scmsCloudVariable2.dId = cloudDevice.dId;
				scmsCloudVariable2.AddTime = num6;
				newDb.scmsCloudVariable.Add(scmsCloudVariable2);
			}
			newDb.scmsCloudDevice.Add(cloudDevice);
		}
		ScmsIntefaceGroup[] array11 = oldDb.ScmsIntefaceGroups.AsNoTracking().ToArray();
		foreach (ScmsIntefaceGroup scmsIntefaceGroup in array11)
		{
			scmsTree scmsTree4 = list.FirstOrDefault((scmsTree f) => f.oldNodeId == scmsIntefaceGroup.Id);
			if (scmsTree4 != null)
			{
				scmsIntefaceGroup.Id = scmsTree4.nodeId;
				newDb.ScmsIntefaceGroups.Add(scmsIntefaceGroup);
			}
		}
		ScmsIntefaceHttp[] array12 = oldDb.ScmsIntefaceHttps.AsNoTracking().ToArray();
		foreach (ScmsIntefaceHttp scmsIntefaceHttp in array12)
		{
			scmsTree scmsTree5 = list.FirstOrDefault((scmsTree f) => f.oldNodeId == scmsIntefaceHttp.GroupId);
			if (scmsTree5 != null)
			{
				scmsIntefaceHttp.GroupId = scmsTree5.nodeId;
				newDb.ScmsIntefaceHttps.Add(scmsIntefaceHttp);
			}
		}
		ScmsIntefaceHttpConfig[] array13 = oldDb.ScmsIntefaceHttpConfigs.AsNoTracking().ToArray();
		foreach (ScmsIntefaceHttpConfig entity2 in array13)
		{
			newDb.ScmsIntefaceHttpConfigs.Add(entity2);
		}
		ScmsIntefaceTag[] array14 = oldDb.ScmsIntefaceTags.AsNoTracking().ToArray();
		foreach (ScmsIntefaceTag entity3 in array14)
		{
			newDb.ScmsIntefaceTags.Add(entity3);
		}
		ScmsAlarmLock[] array15 = oldDb.ScmsAlarmLocks.AsNoTracking().ToArray();
		foreach (ScmsAlarmLock scmsAlarmLock in array15)
		{
			scmsAlarmLock.Id = Guid.NewGuid();
			scmsAlarmLock.AddTime = WholeImportHelper.GetTimeStamp();
			newDb.ScmsAlarmLocks.Add(scmsAlarmLock);
		}
		baseDb.scmsTree.AddRange(list);
		ViewGatewayNodeViewModel viewGatewayNodeViewModel = new ViewGatewayNodeViewModel
		{
			nId = gateway.Id,
			nIP = gateway.IP,
			nName = gateway.Name,
			nFatherId = gateway.FatherId,
			nSN = gateway.SN
		};
		viewGatewayNodeViewModel.InitApiClient();
		return new GatewayTreeItemDetail
		{
			Gateway = gateway,
			TreeList = list,
			GatewayNode = viewGatewayNodeViewModel
		};
	}

	public static GatewayTreeItemDetail NewTreeItemDetail(BaseDbContext baseDb, NodeDbContext nodeDb, scmsGateway gateway)
	{
		if (!baseDb.scmsGateway.AsNoTracking().Any((scmsGateway a) => a.Id == gateway.Id))
		{
			baseDb.scmsGateway.Add(gateway);
		}
		List<scmsTree> list = NewTreeItemForGatewayNode(gateway).ToList();
		baseDb.scmsTree.AddRange(list);
		nodeDb.scmsInnerVariableArray.AddRange(NewDefaultSystemVariableArray(list.First((scmsTree f) => f.nodeType == "SystemVariableArray")));
		nodeDb.scmsInnerVariable.AddRange(NewDefaultSystemVariable(list.First((scmsTree f) => f.nodeType == "SystemVariableArray")));
		ViewGatewayNodeViewModel viewGatewayNodeViewModel = new ViewGatewayNodeViewModel
		{
			nId = gateway.Id,
			nIP = gateway.IP,
			nName = gateway.Name,
			nFatherId = gateway.FatherId,
			nSN = gateway.SN
		};
		viewGatewayNodeViewModel.InitApiClient();
		return new GatewayTreeItemDetail
		{
			Gateway = gateway,
			TreeList = list,
			GatewayNode = viewGatewayNodeViewModel
		};
	}

	public static IEnumerable<scmsInnerVariable> NewDefaultSystemVariable(scmsTree tree)
	{
		long now = WholeImportHelper.GetTimeStamp();
		yield return new scmsInnerVariable
		{
			vId = Guid.NewGuid(),
			vName = "$Date",
			vDesc = "当前系统日期",
			vDataType = "日期",
			vArrayId = tree.nodeId,
			vAddTime = now++
		};
		yield return new scmsInnerVariable
		{
			vId = Guid.NewGuid(),
			vName = "$Time",
			vDesc = "当前系统时间",
			vDataType = "时间",
			vArrayId = tree.nodeId,
			vAddTime = now++
		};
		yield return new scmsInnerVariable
		{
			vId = Guid.NewGuid(),
			vName = "$DateTime",
			vDesc = "当前系统日期时间",
			vDataType = "日期时间",
			vArrayId = tree.nodeId,
			vAddTime = now++
		};
		yield return new scmsInnerVariable
		{
			vId = Guid.NewGuid(),
			vName = "Longitude",
			vDesc = "经度",
			vDataType = "F64位浮点数IEEE754",
			vArrayId = tree.nodeId,
			vAddTime = now++
		};
		yield return new scmsInnerVariable
		{
			vId = Guid.NewGuid(),
			vName = "Latitude",
			vDesc = "纬度",
			vDataType = "F64位浮点数IEEE754",
			vArrayId = tree.nodeId,
			vAddTime = now++
		};
		yield return new scmsInnerVariable
		{
			vId = Guid.NewGuid(),
			vName = "Location",
			vDesc = "地理坐标",
			vDataType = "字符串",
			vArrayId = tree.nodeId,
			vAddTime = now++
		};
		yield return new scmsInnerVariable
		{
			vId = Guid.NewGuid(),
			vName = "Sys_CPU_Model",
			vDesc = "CPU型号",
			vDataType = "字符串",
			vArrayId = tree.nodeId,
			vAddTime = now++
		};
		yield return new scmsInnerVariable
		{
			vId = Guid.NewGuid(),
			vName = "Sys_CPU_Frequency",
			vDesc = "CPU频率",
			vDataType = "字符串",
			vArrayId = tree.nodeId,
			vAddTime = now++
		};
		yield return new scmsInnerVariable
		{
			vId = Guid.NewGuid(),
			vName = "Sys_CPU_Usage",
			vDesc = "CPU占用率（%）",
			vDataType = "无符号8位整型",
			vArrayId = tree.nodeId,
			vAddTime = now++
		};
		yield return new scmsInnerVariable
		{
			vId = Guid.NewGuid(),
			vName = "Sys_CPU_Temp",
			vDesc = "CPU温度（℃）",
			vDataType = "F64位浮点数IEEE754",
			vArrayId = tree.nodeId,
			vAddTime = now++
		};
		yield return new scmsInnerVariable
		{
			vId = Guid.NewGuid(),
			vName = "4G_Signal",
			vDesc = "4G信号强度（dbm）",
			vDataType = "有符号16位整型",
			vArrayId = tree.nodeId,
			vAddTime = now++
		};
		yield return new scmsInnerVariable
		{
			vId = Guid.NewGuid(),
			vName = "GPS_State",
			vDesc = "GPS信号状态",
			vDataType = "二进制变量",
			vArrayId = tree.nodeId,
			vAddTime = now++
		};
		yield return new scmsInnerVariable
		{
			vId = Guid.NewGuid(),
			vName = "Sys_Net_State",
			vDesc = "联网状态",
			vDataType = "二进制变量",
			vArrayId = tree.nodeId,
			vAddTime = now++
		};
		yield return new scmsInnerVariable
		{
			vId = Guid.NewGuid(),
			vName = "Sys_Ram_Total",
			vDesc = "系统内存总量（MB）",
			vDataType = "无符号16位整型",
			vArrayId = tree.nodeId,
			vAddTime = now++
		};
		yield return new scmsInnerVariable
		{
			vId = Guid.NewGuid(),
			vName = "Sys_Ram_Free",
			vDesc = "系统剩余内存（MB）",
			vDataType = "无符号16位整型",
			vArrayId = tree.nodeId,
			vAddTime = now++
		};
		yield return new scmsInnerVariable
		{
			vId = Guid.NewGuid(),
			vName = "Sys_Ram_Usage",
			vDesc = "系统内存使用率（%）",
			vDataType = "F64位浮点数IEEE754",
			vArrayId = tree.nodeId,
			vAddTime = now++
		};
		yield return new scmsInnerVariable
		{
			vId = Guid.NewGuid(),
			vName = "Sys_Rom_Total",
			vDesc = "系统存储总量（MB）",
			vDataType = "无符号16位整型",
			vArrayId = tree.nodeId,
			vAddTime = now++
		};
		yield return new scmsInnerVariable
		{
			vId = Guid.NewGuid(),
			vName = "Sys_Rom_Free",
			vDesc = "系统剩余存储（MB）",
			vDataType = "无符号16位整型",
			vArrayId = tree.nodeId,
			vAddTime = now++
		};
		yield return new scmsInnerVariable
		{
			vId = Guid.NewGuid(),
			vName = "Sys_Rom_Usage",
			vDesc = "系统存储使用率（%）",
			vDataType = "F64位浮点数IEEE754",
			vArrayId = tree.nodeId,
			vAddTime = now
		};
	}

	public static IEnumerable<scmsInnerVariableArray> NewDefaultSystemVariableArray(scmsTree tree)
	{
		yield return new scmsInnerVariableArray
		{
			vArrayId = tree.nodeId,
			vArrayName = "系统变量"
		};
	}

	private static JObject GetPlcInfo(IEnumerable<scmsPLCInfo> scmsPLCInfos)
	{
		JObject jObject = new JObject();
		foreach (scmsPLCInfo item in scmsPLCInfos.OrderBy((scmsPLCInfo o) => o.pParamSort))
		{
			jObject.Add(item.pParam, item.pParamValue);
		}
		return jObject;
	}

	public static GatewayDeviceConfig GetDeviceConfig(NodeDbContext db, Guid gatewayId, List<scmsTree> treeList)
	{
		GatewayDeviceConfig gatewayDeviceConfig = new GatewayDeviceConfig
		{
			device_params = new List<GatewayDeviceConfigItem>()
		};
		scmsPLC[] source = db.scmsPLC.AsNoTracking().ToArray();
		List<scmsPLC> list = new List<scmsPLC>();
		foreach (scmsTree tree in from o in treeList
			where o.nodeType == "array"
			orderby o.createTime
			select o)
		{
			scmsPLC scmsPLC2 = source.FirstOrDefault((scmsPLC f) => f.pId == tree.nodeId);
			if (scmsPLC2 != null)
			{
				list.Add(scmsPLC2);
			}
		}
		scmsPLCInfo[] source2 = db.scmsPLCInfo.AsNoTracking().ToArray();
		scmsPLCMonitor[] source3 = db.scmsPLCMonitor.AsNoTracking().ToArray();
		foreach (scmsPLC plc in list)
		{
			scmsPLCMonitor scmsPLCMonitor2 = source3.FirstOrDefault((scmsPLCMonitor p) => p.PLCId == plc.pId);
			GatewayDeviceConfigItem plcItem = new GatewayDeviceConfigItem
			{
				pId = plc.pId,
				pName = plc.pName,
				pModel = plc.pModel,
				pSupplier = plc.pSupplier,
				proName = plc.pProtocal,
				heartBeatEnable = ((scmsPLCMonitor2 != null && scmsPLCMonitor2.Enable) ? 1 : 0),
				heartBeatPeriod = (scmsPLCMonitor2?.HeartbeatPeriod ?? 0),
				heartBeatVariable = scmsPLCMonitor2?.HeartbeatTag,
				pars = GetPlcInfo(source2.Where((scmsPLCInfo w) => w.pId == plc.pId))
			};
			plcItem.variables = new List<GatewayDeviceVariable>();
			scmsVariableArray[] source4 = (from w in db.scmsVariableArray.AsNoTracking()
				where w.pId == plc.pId
				select w).ToArray();
			List<scmsVariableArray> list2 = new List<scmsVariableArray>();
			foreach (scmsTree tree2 in from o in treeList
				where o.nodeType == "variablelist"
				orderby o.createTime
				select o)
			{
				scmsVariableArray scmsVariableArray2 = source4.FirstOrDefault((scmsVariableArray f) => f.vArrayId == tree2.nodeId);
				if (scmsVariableArray2 != null)
				{
					list2.Add(scmsVariableArray2);
				}
			}
			foreach (scmsVariableArray variableArray in list2)
			{
				GatewayDeviceVariable[] collection = (from s in db.scmsVariable.AsNoTracking()
					where s.vArrayId == variableArray.vArrayId
					orderby s.vAddTime
					select new GatewayDeviceVariable
					{
						vId = s.vId,
						vName = s.vName,
						vDesc = s.vDesc,
						vDataType = s.vDataType,
						vAddress = s.vAddress,
						vStringLength = s.vStringLength,
						vZoom = s.vZoom,
						vDigit = s.vDigit,
						vRule = s.vRule,
						vArrayId = s.vArrayId,
						vArrayName = variableArray.vArrayName,
						pSite = variableArray.pSite,
						pId = plcItem.pId,
						vAddTime = s.vAddTime,
						isUseRoundInterval = variableArray.isUseRoundInterval,
						vMode = s.vMode,
						vInterval = s.vInterval
					}).ToArray();
				plcItem.variables.AddRange(collection);
			}
			if (plcItem.variables.Count < 1)
			{
				plcItem.variables = null;
			}
			gatewayDeviceConfig.device_params.Add(plcItem);
		}
		return gatewayDeviceConfig;
	}

	public static GatewayInnerVarConfig GetInnerVarConfig(NodeDbContext db, Guid gatewayId, List<scmsTree> treeList)
	{
		GatewayInnerVarConfig gatewayInnerVarConfig = new GatewayInnerVarConfig
		{
			innerVariables = new List<GatewayInnerVarConfigItem>()
		};
		scmsInnerVariableArray[] source = db.scmsInnerVariableArray.AsNoTracking().ToArray();
		List<scmsInnerVariableArray> list = new List<scmsInnerVariableArray>();
		foreach (scmsTree tree in from o in treeList
			where o.nodeType == "innerVariableList" || o.nodeType == "SystemVariableArray"
			orderby o.createTime
			select o)
		{
			scmsInnerVariableArray scmsInnerVariableArray2 = source.FirstOrDefault((scmsInnerVariableArray f) => f.vArrayId == tree.nodeId);
			if (scmsInnerVariableArray2 != null)
			{
				list.Add(scmsInnerVariableArray2);
			}
		}
		foreach (scmsInnerVariableArray variableArray in list)
		{
			GatewayInnerVarConfigItem[] collection = (from s in db.scmsInnerVariable.AsNoTracking()
				where s.vArrayId == variableArray.vArrayId
				orderby s.vAddTime
				select new GatewayInnerVarConfigItem
				{
					vId = s.vId,
					vName = s.vName,
					vDesc = s.vDesc,
					vDataType = s.vDataType,
					vInitType = s.vInitType,
					vMin = s.vMin,
					vMax = s.vMax,
					vSettingValue = s.vSettingValue,
					vArrayName = variableArray.vArrayName,
					vArrayId = s.vArrayId,
					vAddTime = s.vAddTime
				}).ToArray();
			gatewayInnerVarConfig.innerVariables.AddRange(collection);
		}
		if (gatewayInnerVarConfig.innerVariables.Count < 1)
		{
			gatewayInnerVarConfig.innerVariables = null;
		}
		return gatewayInnerVarConfig;
	}

	public static GatewayIOTDAConfig GetGatewayIOTDAConfig(NodeDbContext db, Guid gatewayId, List<scmsTree> treeList)
	{
		GatewayIOTDAConfig gatewayIOTDAConfig = new GatewayIOTDAConfig
		{
			scmsclouddevice = new List<GatewayCloudDevice>()
		};
		scmsCloudDevice[] array = db.scmsCloudDevice.AsNoTracking().ToArray();
		foreach (scmsCloudDevice device in array)
		{
			GatewayCloudDevice gatewayCloudDevice = new GatewayCloudDevice
			{
				sId = device.sId,
				ServerName = device.ServerName,
				Name = device.Name,
				Port = device.Port,
				OriginalSecret = device.OriginalSecret,
				dId = device.dId,
				CloudDeviceId = device.CloudDeviceId,
				ChangingPeriod = device.ChangingPeriod,
				PushType = device.PushType,
				TimingPeriod = device.TimingPeriod,
				scmscloudvariables = new List<GatewayCloudVariable>()
			};
			scmsCloudVariable[] array2 = (from o in db.scmsCloudVariable.AsNoTracking()
				where o.dId == device.dId
				orderby o.AddTime
				select o).ToArray();
			foreach (scmsCloudVariable scmsCloudVariable2 in array2)
			{
				gatewayCloudDevice.scmscloudvariables.Add(new GatewayCloudVariable
				{
					CloudVariableName = scmsCloudVariable2.CloudVariableName,
					dId = scmsCloudVariable2.dId,
					VariableName = scmsCloudVariable2.VariableName,
					vId = scmsCloudVariable2.vId,
					AddTime = scmsCloudVariable2.AddTime
				});
			}
			if (gatewayCloudDevice.scmscloudvariables.Count < 1)
			{
				gatewayCloudDevice.scmscloudvariables = null;
			}
			gatewayIOTDAConfig.scmsclouddevice.Add(gatewayCloudDevice);
		}
		if (gatewayIOTDAConfig.scmsclouddevice.Count < 1)
		{
			gatewayIOTDAConfig.scmsclouddevice = null;
		}
		return gatewayIOTDAConfig;
	}

	public static GatewayMQTTConfig GetGatewayMQTTConfig(NodeDbContext db, Guid gatewayId, List<scmsTree> treeList)
	{
		scmsMqtt scmsMqtt2 = (from o in db.scmsMqtt.AsNoTracking()
			orderby o.AddTime
			select o).FirstOrDefault();
		GatewayMQTTConfig gatewayMQTTConfig = new GatewayMQTTConfig();
		if (scmsMqtt2 != null)
		{
			gatewayMQTTConfig.scmsmqtt = new GatewayMQTT
			{
				sId = scmsMqtt2.sId,
				Name = scmsMqtt2.Name,
				ServerName = scmsMqtt2.ServerName,
				ClientId = scmsMqtt2.ClientId,
				UserName = scmsMqtt2.Username,
				Password = scmsMqtt2.Password,
				PushType = scmsMqtt2.PushType,
				TimingPeriod = scmsMqtt2.TimingPeriod,
				ChangingPeriod = scmsMqtt2.ChangingPeriod,
				Port = scmsMqtt2.Port,
				Qos = scmsMqtt2.Qos,
				AddTime = scmsMqtt2.AddTime.ToString("yyyyMMddHHmmss")
			};
		}
		return gatewayMQTTConfig;
	}

	public static GatewayRemoteConfig GetGatewayRemoteConfig(NodeDbContext db, Guid gatewayId, List<scmsTree> treeList)
	{
		scmsRemote scmsRemote2 = db.scmsRemote.AsNoTracking().FirstOrDefault();
		GatewayRemoteConfig gatewayRemoteConfig = new GatewayRemoteConfig();
		if (scmsRemote2 != null)
		{
			gatewayRemoteConfig.scmsremote = new GatewayRemote
			{
				Server = scmsRemote2.Server,
				NodeId = scmsRemote2.NodeId,
				NodeName = scmsRemote2.NodeName,
				VerifyCode = scmsRemote2.VerifCode,
				UseCompress = scmsRemote2.UseCompress,
				UseEncry = scmsRemote2.UseEncry,
				IsEnabled = scmsRemote2.IsEnabled,
				NetworkCard = scmsRemote2.Adapter
			};
		}
		return gatewayRemoteConfig;
	}

	public static object GetGatewayOpcUaConfig(NodeDbContext db, Guid gatewayId, List<scmsTree> treeList)
	{
		scmsOpcUaConfig scmsOpcUaConfig2 = db.ScmsOpcUaConfigs.AsNoTracking().FirstOrDefault();
		List<ScmsOpcuaServerUser> list = db.ScmsOpcuaServerUsers.AsNoTracking().ToList();
		List<ScmsOpcuaServerVariable> variables = db.ScmsOpcuaServerVariables.AsNoTracking().ToList();
		if (scmsOpcUaConfig2 == null)
		{
			return new Scmsopcuaserver();
		}
		return new
		{
			Port = scmsOpcUaConfig2.Port,
			Name = scmsOpcUaConfig2.Name,
			IsEnable = scmsOpcUaConfig2.IsEnable,
			AnonymousIsEnable = scmsOpcUaConfig2.AnonymousIsEnable,
			Basic128Rsa15 = scmsOpcUaConfig2.Basic128Rsa15,
			Basic128Rsa15Mode = scmsOpcUaConfig2.Basic128Rsa15Mode,
			Basic256 = scmsOpcUaConfig2.Basic256,
			Basic256Mode = scmsOpcUaConfig2.Basic256Mode,
			Basic256Sha256 = scmsOpcUaConfig2.Basic256Sha256,
			Basic256Sha256Mode = scmsOpcUaConfig2.Basic256Sha256Mode,
			None = scmsOpcUaConfig2.None,
			oId = scmsOpcUaConfig2.oId,
			users = list?.Select((ScmsOpcuaServerUser l) => new User
			{
				Note = l.Note,
				Password = l.Password,
				UserName = l.UserName
			}).ToList(),
			variables = variables
		};
	}

	public static BaseInfoModel GetGatewayBasicConfig(NodeDbContext db, Guid gatewayId, List<scmsTree> treeList)
	{
		DbQuery<scmsBasicConfig> dbQuery = db.ScmsBasicConfigs.AsNoTracking();
		DbQuery<scmsBasicConfigInfo> source = db.ScmsBasicConfigInfos.AsNoTracking();
		List<Scmsbasicinfo> list = new List<Scmsbasicinfo>();
		foreach (scmsBasicConfig config in (IEnumerable<scmsBasicConfig>)dbQuery)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (scmsBasicConfigInfo item in source.Where((scmsBasicConfigInfo p) => p.pId == config.pId))
			{
				dictionary.Add(item.Key, item.Value);
			}
			list.Add(new Scmsbasicinfo
			{
				pId = config.pId,
				ModuleName = config.ModuleName,
				configs = dictionary
			});
		}
		return new BaseInfoModel
		{
			scmsbasicinfo = list
		};
	}

	public static GatewayAlarmLockConfig GetGatewayAlarmLockConfig(NodeDbContext db)
	{
		ScmsAlarmLock[] array = db.ScmsAlarmLocks.AsNoTracking().ToArray();
		GatewayAlarmLockConfig gatewayAlarmLockConfig = new GatewayAlarmLockConfig();
		if (array != null)
		{
			gatewayAlarmLockConfig.scmsalarmlock = array.Select((ScmsAlarmLock p) => new GatewayAlarmLock
			{
				Number = p.Number,
				HeartBeatVar = p.HeartBeatVar,
				HeartEvent = p.HeartEvent,
				HeartPeriod = p.HeartPeriod,
				IsEnable = p.IsEnable,
				WriteType = p.WriteType,
				WriteValue = p.WriteValue,
				Id = p.Id,
				StopCondition = p.StopCondition,
				AddTime = (ulong)p.AddTime
			}).ToList();
		}
		return gatewayAlarmLockConfig;
	}

	private static void AfterDownGatewayAlarmLockConfig(NodeDbContext db)
	{
		ScmsAlarmLock[] array = db.ScmsAlarmLocks.ToArray();
		JsonSerializerSettings settings = new JsonSerializerSettings
		{
			Formatting = Formatting.None,
			ContractResolver = new CamelCasePropertyNamesContractResolver()
		};
		ScmsAlarmLock[] array2 = array;
		foreach (ScmsAlarmLock scmsAlarmLock in array2)
		{
			if (!string.IsNullOrWhiteSpace(scmsAlarmLock.StopCondition))
			{
				ConditionalSetting conditionalSetting = JsonConvert.DeserializeObject<ConditionalSetting>(scmsAlarmLock.StopCondition, settings);
				if (conditionalSetting.IsChange)
				{
					conditionalSetting.IsChange = false;
					scmsAlarmLock.StopCondition = JsonConvert.SerializeObject(conditionalSetting, settings);
				}
			}
		}
		db.SaveChanges();
	}

	private static GatewayIntefaceConfig GetGatewayIntefaceConfig(NodeDbContext db)
	{
		GatewayIntefaceConfig gatewayIntefaceConfig = new GatewayIntefaceConfig
		{
			cmd = "openapi"
		};
		gatewayIntefaceConfig.apiRuleChain = new List<ApiRuleChainItem>();
		List<ScmsIntefaceGroup> list = db.ScmsIntefaceGroups.ToList();
		List<ScmsIntefaceHttp> source = db.ScmsIntefaceHttps.ToList();
		List<ScmsIntefaceHttpConfig> source2 = db.ScmsIntefaceHttpConfigs.ToList();
		List<ScmsIntefaceTag> source3 = db.ScmsIntefaceTags.ToList();
		foreach (ScmsIntefaceGroup scmsIntefaceGroup in list)
		{
			foreach (ScmsIntefaceHttp scmsInteface in source.Where((ScmsIntefaceHttp e) => e.GroupId == scmsIntefaceGroup.Id))
			{
				ApiRuleChainItem apiRuleChainItem = new ApiRuleChainItem
				{
					apiNodeConfig = new List<ApiNodeConfigItem>(),
					apiTags = new List<ApiTagsItem>()
				};
				apiRuleChainItem.apiAttribute = new ApiAttribute
				{
					id = scmsInteface.Id.ToString(),
					type = scmsIntefaceGroup.Type,
					groupId = scmsInteface.GroupId.ToString(),
					groupName = scmsIntefaceGroup.Name,
					groupConfiguration = scmsIntefaceGroup.Configuration,
					name = scmsInteface.Name,
					requestType = scmsInteface.RequestType,
					url = scmsInteface.URL,
					isLive = (scmsInteface.IsLive ? 1 : 0),
					desc = scmsInteface.Description,
					triggerType = scmsInteface.TriggerType,
					triggerConfiguration = scmsInteface.TriggerConfiguration,
					insertTime = TimeStampHelper.TimeStampToDateTime(scmsInteface.InsertTime).ToString("yyyyMMddHHmmss")
				};
				foreach (ScmsIntefaceHttpConfig item3 in source2.Where((ScmsIntefaceHttpConfig e) => e.IntefaceId == scmsInteface.Id))
				{
					ApiNodeConfigItem item = new ApiNodeConfigItem
					{
						id = item3.Id.ToString(),
						type = item3.Type,
						interfaceId = item3.IntefaceId.ToString(),
						key = item3.Key,
						isRequired = (item3.IsRequired ? 1 : 0),
						desc = item3.Description,
						action = item3.Action,
						nodeType = item3.NodeType,
						nodeProperty = item3.NodeProperty,
						parentId = item3.ParentId?.ToString(),
						valueType = item3.ValueType,
						value = item3.Value,
						sortOrder = item3.SortOrder,
						systemType = item3.SystemType
					};
					apiRuleChainItem.apiNodeConfig.Add(item);
				}
				foreach (ScmsIntefaceTag item4 in source3.Where((ScmsIntefaceTag e) => e.IntefaceId == scmsInteface.Id))
				{
					ApiTagsItem item2 = new ApiTagsItem
					{
						id = item4.Id.ToString(),
						tags = item4.Tags,
						interfaceId = item4.IntefaceId.ToString()
					};
					apiRuleChainItem.apiTags.Add(item2);
				}
				gatewayIntefaceConfig.apiRuleChain.Add(apiRuleChainItem);
			}
		}
		return gatewayIntefaceConfig;
	}

	public static List<SIOTGatewayConfigSaveResult> BacthDownConfigs(IEnumerable<ViewGatewayNodeViewModel> gateways)
	{
		List<SIOTGatewayConfigSaveResult> list = new List<SIOTGatewayConfigSaveResult>();
		foreach (ViewGatewayNodeViewModel gateway in gateways)
		{
			int index = 0;
			gateway.IsBusy = true;
			try
			{
				gateway.BusyText = "正在检查驱动...";
				if (!PluginManagerHelper.DownloadSiotPlugins(gateway.nId) || !PluginManagerHelper.LocalPluginsInstall(new List<Guid> { gateway.nId }))
				{
					throw new CustomException(gateway.nName + "本地缺失驱动", -98);
				}
				global::SIOTGatewayAPI.SIOTGatewayAPI sIOTGatewayAPI = new global::SIOTGatewayAPI.SIOTGatewayAPI(gateway.nIP, PluginManagerHelper.SIOTPluginHttpPort, 30000);
				IEnumerable<PluginParamRoot> enumerable = PluginManagerHelper.UploadSiotPlugin(sIOTGatewayAPI, gateway.nId, gateway.nName, (IEnumerable<PluginModel> downloadPlugins) =>
				{
					List<IEnumerable<PluginParamRoot>> temp = new List<IEnumerable<PluginParamRoot>>();
					downloadPlugins?.ForEach((PluginModel p) =>
					{
						temp.Add(new List<PluginParamRoot>
						{
							new PluginParamRoot
							{
								pluginName = p.Name,
								pluginType = "driver",
								version = p.LocalVersion,
								filePath = p.PluginPath
							}
						});
					});
					return temp;
				}, (int count) =>
				{
					gateway.BusyText = $"正在更新插件({index}/{count})\n已完成{index * 100 / count}%\n请不要关闭软件";
					index++;
				});
				if (enumerable == null)
				{
					throw new CustomException($"{gateway.nIP}:{PluginManagerHelper.SIOTPluginHttpPort}下发操作已取消", -98);
				}
				if (enumerable != null && enumerable.Where((PluginParamRoot p) => p.code != 0).Count() > 0)
				{
					throw new CustomException(string.Format("{0}:{1}更新SIOT驱动{2}失败", gateway.nIP, PluginManagerHelper.SIOTPluginHttpPort, string.Join(",", enumerable.Select((PluginParamRoot p) => p.pluginName))), -1);
				}
				global::SIOTGatewayAPI.SIOTGatewayAPI sIOTGatewayAPI2 = new global::SIOTGatewayAPI.SIOTGatewayAPI(gateway.nIP, gateway.nPort, 30000);
				gateway.BusyText = "正在下发配置...";
				using (NodeDbContext db = new NodeDbContext(gateway.nId))
				{
					List<scmsTree> allTreeItemFromGatewayNode = GetAllTreeItemFromGatewayNode(gateway.nId);
					GatewayDeviceConfig deviceConfig = GetDeviceConfig(db, gateway.nId, allTreeItemFromGatewayNode);
					if (deviceConfig != null)
					{
						CodeResultBase codeResultBase = sIOTGatewayAPI2.DownDeviceConfig(deviceConfig);
						if (codeResultBase != null && codeResultBase.code != 0)
						{
							throw new CustomException($"{gateway.nIP}:{gateway.nPort}/v1/siot/base/config/write 接口返回错误码:{codeResultBase.code}", codeResultBase.code);
						}
					}
					GatewayInnerVarConfig innerVarConfig = GetInnerVarConfig(db, gateway.nId, allTreeItemFromGatewayNode);
					if (innerVarConfig != null)
					{
						CodeResultBase codeResultBase2 = sIOTGatewayAPI2.DownInnerVarConfig(innerVarConfig);
						if (codeResultBase2 != null && codeResultBase2.code != 0)
						{
							throw new CustomException($"{gateway.nIP}:{gateway.nPort}/v1/siot/base/innervariable/config/write 接口返回错误码:{codeResultBase2.code}", codeResultBase2.code);
						}
					}
					GatewayIOTDAConfig gatewayIOTDAConfig = GetGatewayIOTDAConfig(db, gateway.nId, allTreeItemFromGatewayNode);
					if (gatewayIOTDAConfig != null)
					{
						CodeResultBase codeResultBase3 = sIOTGatewayAPI2.DownIOTDAConfig(gatewayIOTDAConfig);
						if (codeResultBase3 != null && codeResultBase3.code != 0)
						{
							throw new CustomException($"{gateway.nIP}:{gateway.nPort}/v1/siot/iotda/config/write 接口返回错误码:{codeResultBase3.code}", codeResultBase3.code);
						}
					}
					GatewayMQTTConfig gatewayMQTTConfig = GetGatewayMQTTConfig(db, gateway.nId, allTreeItemFromGatewayNode);
					if (gatewayMQTTConfig != null)
					{
						CodeResultBase codeResultBase4 = sIOTGatewayAPI2.DownMQTTConfig(gatewayMQTTConfig);
						if (codeResultBase4 != null && codeResultBase4.code != 0)
						{
							throw new CustomException($"{gateway.nIP}:{gateway.nPort}/v1/siot/mqtt/config/write 接口返回错误码:{codeResultBase4.code}", codeResultBase4.code);
						}
					}
					GatewayRemoteConfig gatewayRemoteConfig = GetGatewayRemoteConfig(db, gateway.nId, allTreeItemFromGatewayNode);
					if (gatewayRemoteConfig != null)
					{
						CodeResultBase codeResultBase5 = sIOTGatewayAPI2.DownRemoteConfig(gatewayRemoteConfig);
						if (codeResultBase5 != null && codeResultBase5.code != 0)
						{
							throw new CustomException($"{gateway.nIP}:{gateway.nPort}/v1/siot/remote/config/write 接口返回错误码:{codeResultBase5.code}", codeResultBase5.code);
						}
					}
					object gatewayOpcUaConfig = GetGatewayOpcUaConfig(db, gateway.nId, allTreeItemFromGatewayNode);
					if (gatewayOpcUaConfig != null)
					{
						CodeResultBase codeResultBase6 = sIOTGatewayAPI2.OpcUaConfigWrite(gatewayOpcUaConfig);
						if (codeResultBase6 != null && codeResultBase6.code != 0)
						{
							throw new CustomException($"{gateway.nIP}:{gateway.nPort}/v1/siot/opc-ua-server/config/write 接口返回错误码:{codeResultBase6.code}", codeResultBase6.code);
						}
					}
					BaseInfoModel gatewayBasicConfig = GetGatewayBasicConfig(db, gateway.nId, allTreeItemFromGatewayNode);
					if (gatewayBasicConfig != null)
					{
						CodeResultBase codeResultBase7 = sIOTGatewayAPI2.BasicinfoWrite(gatewayBasicConfig);
						if (codeResultBase7 != null && codeResultBase7.code != 0)
						{
							throw new CustomException($"{gateway.nIP}:{gateway.nPort}/v1/siot/basicinfo/config/write 接口返回错误码:{codeResultBase7.code}", codeResultBase7.code);
						}
					}
					GatewayIntefaceConfig gatewayIntefaceConfig = GetGatewayIntefaceConfig(db);
					GatewayIntefaceConfigResponse gatewayIntefaceConfigResponse = sIOTGatewayAPI2.DownIntefaceConfig(gatewayIntefaceConfig);
					if (gatewayIntefaceConfigResponse != null && gatewayIntefaceConfigResponse.code != 0)
					{
						throw new CustomException($"{gateway.nIP}:{gateway.nPort}/v1/siot/openapi/config/write 接口返回错误码:{gatewayIntefaceConfigResponse.code}", gatewayIntefaceConfigResponse.code);
					}
					GatewayAlarmLockConfig gatewayAlarmLockConfig = GetGatewayAlarmLockConfig(db);
					if (gatewayAlarmLockConfig != null)
					{
						CodeResultBase codeResultBase8 = sIOTGatewayAPI2.DownAlarmLockConfig(gatewayAlarmLockConfig);
						if (codeResultBase8 != null && codeResultBase8.code != 0)
						{
							throw new CustomException($"{gateway.nIP}:{gateway.nPort}/v1/siot/alarmlock/config/write 接口返回错误码:{codeResultBase8.code}", codeResultBase8.code);
						}
						AfterDownGatewayAlarmLockConfig(db);
					}
					StyletEnv.Instance.EventAggregator.Publish(new UpdateTabPages
					{
						Mark = GatewayManageViewModel.Mark_DownGatewayConfig,
						Value = gateway.nId
					}, GatewayManageViewModel.MessageChannelId);
				}
				gateway.BusyText = "配置正在加载中...";
				GatewayRestartResult gatewayRestartResult = sIOTGatewayAPI.Restart();
				if (gatewayRestartResult != null && gatewayRestartResult.code != 0)
				{
					throw new CustomException($"{gateway.nIP}:{PluginManagerHelper.SIOTPluginHttpPort}网关加载接口返回错误码:{gatewayRestartResult.code}", gatewayRestartResult.code);
				}
				gateway.BusyText = "配置加载完成";
				Task.Delay(1000).Wait();
				list.Add(new SIOTGatewayConfigSaveResult
				{
					GatewayId = gateway.nId,
					IsOK = true
				});
			}
			catch (Exception ex)
			{
				if (ex is CustomException ex2)
				{
					SYCLog.Error(ex2.Message, ex);
					list.Add(new SIOTGatewayConfigSaveResult
					{
						GatewayId = gateway.nId,
						Code = ex2.Code,
						Message = ex2.Message
					});
					continue;
				}
				string message = $"网关Id:{gateway.nId} 名称:{gateway.nName} IP:{gateway.nIP} Port:{gateway.nPort} 接口调用异常";
				SYCLog.Error(message, ex);
				list.Add(new SIOTGatewayConfigSaveResult
				{
					GatewayId = gateway.nId,
					Code = -1,
					Message = message
				});
			}
			finally
			{
				gateway.IsBusy = false;
			}
		}
		return list;
	}
}
