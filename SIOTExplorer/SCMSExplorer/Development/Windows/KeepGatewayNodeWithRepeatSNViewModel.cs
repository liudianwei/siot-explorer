using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseDataBase;
using SCMSExplorer.Common;
using SCMSExplorer.ItemUserControl;
using SCMSExplorer.Model;
using SCMSExplorer.Pages.TabPages;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.Development.Windows;

public class KeepGatewayNodeWithRepeatSNViewModel : AutoScreen
{
	private bool _isCanClosed;

	public List<ViewGatewayNodeRow> GatewayCollection { get; }

	public KeepGatewayNodeWithRepeatSNViewModel(IEnumerable<ViewGatewayNodeViewModel> collection)
	{
		foreach (ViewGatewayNodeViewModel item in collection)
		{
			item.SetIsMustCheckState(isMustCheckState: true);
		}
		GatewayCollection = collection.Select((ViewGatewayNodeViewModel s) => new ViewGatewayNodeRow
		{
			Data = s,
			Static_SN = s.nSN
		}).ToList();
	}

	public async void Save()
	{
		if (!GatewayCollection.Any((ViewGatewayNodeRow a) => a.IsSelected))
		{
			SYCMessageBox.Show("请选择需要保留的网关节点！");
		}
		else
		{
			if (IsBusy)
			{
				return;
			}
			IsBusy = true;
			try
			{
				await Task.Run(() =>
				{
					List<ViewGatewayNodeViewModel> removeNodeList = new List<ViewGatewayNodeViewModel>();
					List<List<scmsTree>> removeTreeList = new List<List<scmsTree>>();
					using (BaseDbContext baseDbContext = new BaseDbContext())
					{
						ViewGatewayNodeRow[] array = GatewayCollection.Where((ViewGatewayNodeRow w) => !w.IsSelected).ToArray();
						foreach (ViewGatewayNodeRow item in array)
						{
							ViewGatewayNodeViewModel node = GatewayManageViewModel.StaticNodeCollection.FirstOrDefault((ViewGatewayNodeViewModel a) => a.nId == item.Data.nId);
							if (node != null)
							{
								node.BusyText = "正在删除...";
								node.IsBusy = true;
								try
								{
									scmsGateway scmsGateway2 = baseDbContext.scmsGateway.FirstOrDefault((scmsGateway f) => f.Id == node.nId);
									if (scmsGateway2 != null)
									{
										scmsTree[] array2 = baseDbContext.scmsTree.Where((scmsTree w) => w.nodeId == node.nId).ToArray();
										List<scmsTree> list = new List<scmsTree>();
										scmsTree[] array3 = array2;
										foreach (scmsTree tree in array3)
										{
											GatewayManageViewModel.StaticInstence.RemoveTree(baseDbContext, tree, list);
										}
										baseDbContext.scmsGateway.Remove(scmsGateway2);
										removeTreeList.Add(list);
										removeNodeList.Add(node);
									}
								}
								catch (Exception ex)
								{
									throw ex;
								}
								finally
								{
									node.IsBusy = false;
								}
							}
						}
						baseDbContext.SaveChanges();
					}
					Execute.OnUIThread(() =>
					{
						int i = 0;
						while (i < removeNodeList.Count)
						{
							StyletEnv.Instance.EventAggregator.Publish(new UpdateTabPages
							{
								Mark = GatewayManageViewModel.Mark_RemoveGatewayNodeCompleted,
								Value = removeTreeList[i].Select((scmsTree s) => s.nodeId).ToList()
							}, GatewayManageViewModel.MessageChannelId);
							GatewayManageHelper.DeleteNodeDbFile(removeNodeList[i].nId);
							removeNodeList[i].Dispose();
							GatewayManageViewModel.StaticNodeCollection.Remove(removeNodeList[i]);
							if (GatewayManageViewModel.StaticInstence.TreeItem != null && GatewayManageViewModel.StaticInstence.TreeItem.Childern != null)
							{
								GatewayManageViewModel.StaticInstence.TreeItem.Childern.Remove(GatewayManageViewModel.StaticInstence.TreeItem.Childern.FirstOrDefault((TreeItem f) => f.ID == removeNodeList[i].nId));
							}
							int num3 = i + 1;
							i = num3;
						}
						_isCanClosed = true;
						RequestClose(true);
					});
				});
			}
			catch (Exception exception)
			{
				IsBusy = false;
				SYCLog.Error("操作失败！", exception);
				SYCMessageBox.Show("操作失败！");
				_isCanClosed = true;
				RequestClose(true);
			}
			finally
			{
				IsBusy = false;
			}
		}
	}

	protected override void OnClose()
	{
		if (GatewayCollection == null)
		{
			return;
		}
		foreach (ViewGatewayNodeRow item in GatewayCollection)
		{
			item.Data.SetIsMustCheckState(isMustCheckState: false);
		}
		GatewayCollection.Clear();
	}

	public override Task<bool> CanCloseAsync()
	{
		return Task.FromResult(_isCanClosed);
	}
}
