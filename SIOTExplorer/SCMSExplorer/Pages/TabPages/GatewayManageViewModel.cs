using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using BaseDataBase;
using Newtonsoft.Json;
using Prism.Commands;
using SCMSExplorer.Common;
using SCMSExplorer.Development.Windows;
using SCMSExplorer.ItemUserControl;
using SCMSExplorer.Model;
using SCMSExplorer.Pages.Puppages;
using SIOTExplorer.NodeDb;
using SIOTExplorer.NodeDb.Entity;
using SYC.Common;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using SYC.ProgressBar;
using Stylet;

namespace SCMSExplorer.Pages.TabPages;

public class GatewayManageViewModel : AutoUCScreen, IHandle<UpdateTabPages>, IHandle
{
	public static readonly string MessageChannelId = Guid.NewGuid().ToString();

	public static readonly string Mark_RemoveGatewayNode = Guid.NewGuid().ToString();

	public static readonly string Mark_RemoveGatewayNodeCompleted = Guid.NewGuid().ToString();

	public static readonly string Mark_DownGatewayConfig = Guid.NewGuid().ToString();

	public static readonly string Mark_GetGatewayConfig = Guid.NewGuid().ToString();

	public static readonly string Mark_RenameGatewayNode = Guid.NewGuid().ToString();

	public static readonly string Mark_NewGatewayNote = Guid.NewGuid().ToString();

	public static readonly string Mark_NewGatewayNoteCompleted = Guid.NewGuid().ToString();

	public static readonly string Mark_UpdateGatewayNoteCompleted = Guid.NewGuid().ToString();

	public static readonly string Mark_CloneGatewayNote = Guid.NewGuid().ToString();

	public static readonly string Mark_ExportGatewayConfig = Guid.NewGuid().ToString();

	public static readonly string Mark_ShowQRCode = Guid.NewGuid().ToString();

	private ICommand _searchKeyReturnCommand;

	public static BindableCollection<ViewGatewayNodeViewModel> StaticNodeCollection { get; } = new BindableCollection<ViewGatewayNodeViewModel>();

	public static GatewayManageViewModel StaticInstence { get; private set; }

	public BindableCollection<ViewGatewayNodeViewModel> NodeCollection => StaticNodeCollection;

	public ICommand ReturnCommand
	{
		get
		{
			ICommand obj = _searchKeyReturnCommand ?? new DelegateCommand(() =>
			{
				SearchGateway();
			});
			ICommand result = obj;
			_searchKeyReturnCommand = obj;
			return result;
		}
	}

	public string SearchKey
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ReturnCommand");
				OnPropertyChanged("SearchKey");
			}
		}
	}

	public Guid ArrayId
	{
		get;
		[CompilerGenerated]
		private set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("ReturnCommand");
				OnPropertyChanged("ArrayId");
			}
		}
	}

	public TreeItem TreeItem
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("TreeItem");
			}
		}
	}

	public GatewayManageViewModel()
	{
		StaticInstence = this;
		StyletEnv.Instance.EventAggregator.Subscribe(this, MessageChannelId);
	}

	public void SetArrayId(Guid arrayId)
	{
		ArrayId = arrayId;
		foreach (ViewGatewayNodeViewModel item in NodeCollection)
		{
			item.Dispose();
		}
		NodeCollection.Clear();
		NodeCollection.CollectionChanged -= NodeCollection_CollectionChanged;
		using (BaseDbContext baseDbContext = new BaseDbContext())
		{
			scmsGateway[] array = (from w in baseDbContext.scmsGateway.AsNoTracking()
				where w.FatherId == arrayId
				select w).ToArray();
			foreach (scmsGateway scmsGateway2 in array)
			{
				ViewGatewayNodeViewModel viewGatewayNodeViewModel = new ViewGatewayNodeViewModel
				{
					nId = scmsGateway2.Id,
					nSN = scmsGateway2.SN,
					nIP = scmsGateway2.IP,
					nFatherId = scmsGateway2.FatherId,
					nPort = scmsGateway2.Port,
					nName = scmsGateway2.Name,
					nAuthTime = scmsGateway2.AuthTime,
					nAuthPoints = scmsGateway2.AuthPoints,
					nAuthDevices = scmsGateway2.AuthDevices,
					nIsPermanentAuth = scmsGateway2.IsPermanentAuth,
					nAuthProbation = scmsGateway2.AuthProbation,
					nVersion = scmsGateway2.Ext1
				};
				viewGatewayNodeViewModel.InitApiClient();
				NodeCollection.Add(viewGatewayNodeViewModel);
			}
		}
		NodeCollection.CollectionChanged -= NodeCollection_CollectionChanged;
		NodeCollection.CollectionChanged += NodeCollection_CollectionChanged;
	}

	private void NodeCollection_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.Action == NotifyCollectionChangedAction.Remove && e.OldItems != null)
		{
			foreach (ViewGatewayNodeViewModel oldItem in e.OldItems)
			{
				oldItem.Dispose();
			}
			return;
		}
		if (e.Action == NotifyCollectionChangedAction.Replace && e.OldItems != null)
		{
			foreach (ViewGatewayNodeViewModel oldItem2 in e.OldItems)
			{
				oldItem2.Dispose();
			}
			return;
		}
		if (e.Action != NotifyCollectionChangedAction.Reset || e.OldItems == null)
		{
			return;
		}
		foreach (ViewGatewayNodeViewModel oldItem3 in e.OldItems)
		{
			oldItem3.Dispose();
		}
	}

	public void SearchGateway()
	{
		string searchKey = SearchKey ?? "".Trim();
		SearchGatewayViewModel viewModel = new SearchGatewayViewModel(ArrayId, searchKey, NodeCollection);
		_ = StyletEnv.Instance.WindowManager.ShowDialog(viewModel) == true;
	}

	public void BatchConfigDown()
	{
		ViewGatewayNodeViewModel[] array = NodeCollection.Where((ViewGatewayNodeViewModel s) => s.nState == ViewGatewayNodeViewModel.GatewayNode_State.Online).ToArray();
		if (array.Length < 1)
		{
			SYCMessageBox.Show("暂时没有发现在线网关，请稍后再试！");
			return;
		}
		BatchGatewayConfigDownViewModel viewModel = new BatchGatewayConfigDownViewModel(array);
		_ = StyletEnv.Instance.WindowManager.ShowDialog(viewModel) == true;
	}

	public void ManageAuth()
	{
		AuthManagerViewModel viewModel = new AuthManagerViewModel(NodeCollection.Where((ViewGatewayNodeViewModel p) => p.nState == ViewGatewayNodeViewModel.GatewayNode_State.Online).ToList());
		_ = StyletEnv.Instance.WindowManager.ShowDialog(viewModel) == true;
	}

	public void NewGatewayNote(UpdateTabPages message)
	{
		NewGatewayNodeViewModel newGatewayNodeViewModel = new NewGatewayNodeViewModel(ArrayId);
		if (StyletEnv.Instance.WindowManager.ShowDialog(newGatewayNodeViewModel) == true && newGatewayNodeViewModel.GatewayNode != null)
		{
			ViewGatewayNodeViewModel gatewayNode = newGatewayNodeViewModel.GatewayNode;
			newGatewayNodeViewModel.GatewayNode = null;
			NodeCollection.Add(gatewayNode);
			StyletEnv.Instance.EventAggregator.Publish(new UpdateTabPages
			{
				Mark = Mark_NewGatewayNoteCompleted,
				Value = newGatewayNodeViewModel.GatewayTreeDetail
			}, MessageChannelId);
			SYCMessageBox.Show("添加网关成功");
		}
	}

	private scmsGateway ShowImportUpdateGatewayDialog(string name, string ip, Guid gatewayId)
	{
		scmsGateway ret = null;
		System.Windows.Application.Current.Dispatcher.Invoke(() =>
		{
			NewGatewayNodeViewModel newGatewayNodeViewModel = new NewGatewayNodeViewModel(name, ip, gatewayId);
			if (StyletEnv.Instance.WindowManager.ShowDialog(newGatewayNodeViewModel) == true)
			{
				ret = new scmsGateway
				{
					Name = newGatewayNodeViewModel.GatewayName,
					IP = newGatewayNodeViewModel.GatewayIP
				};
			}
		});
		return ret;
	}

	public void BatchImportConfig()
	{
		string srcPath = "";
		using (OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "配置文件（*.db）|*.db",
			Title = "导入网关配置",
			FilterIndex = 1,
			RestoreDirectory = true,
			CheckFileExists = true,
			CheckPathExists = true,
			Multiselect = false
		})
		{
			if (openFileDialog.ShowDialog() != DialogResult.OK)
			{
				return;
			}
			srcPath = openFileDialog.FileName;
		}
		string errMsg = "";
		Guid destNodeId = Guid.Empty;
		if (SYCProgressBar.Show(() =>
		{
			Guid srcNodeId = Guid.Empty;
			string gatewayName = "";
			string text = "";
			string sN = "";
			scmsGateway srcGateway = null;
			scmsGateway scmsGateway2 = null;
			bool flag = false;
			try
			{
				using NodeDbContext nodeDbContext = new NodeDbContext(srcPath, Guid.Empty);
				scmsConfig scmsConfig2 = nodeDbContext.scmsConfig.Single((scmsConfig f) => f.Key == "NodeDbId");
				srcNodeId = Guid.Parse(scmsConfig2.Value?.Trim());
				scmsConfig2 = nodeDbContext.scmsConfig.Single((scmsConfig f) => f.Key == "GatewayInfo");
				srcGateway = JsonConvert.DeserializeObject<scmsGateway>(scmsConfig2.Value);
				if (!NodeCollection.Any((ViewGatewayNodeViewModel a) => a.nId == srcNodeId))
				{
					destNodeId = srcNodeId;
				}
				else
				{
					destNodeId = Guid.NewGuid();
				}
				_ = srcNodeId == srcGateway.Id;
			}
			catch (Exception exception)
			{
				SYCLog.Error("选择的文件不是一个有效的网关配置文件！", exception);
				errMsg = "选择的文件不是一个有效的网关配置文件！";
				return false;
			}
			string value = Path.Combine(ConfigurationManagerHelper.Read("ProjectPath"), "datasource");
			if (srcPath.IndexOf(value, StringComparison.OrdinalIgnoreCase) > -1)
			{
				SYCMessageBox.Show("不可选择数据库目录下的文件！");
				return true;
			}
			if (string.Equals(srcPath, NodeDbContext.GetPath(srcNodeId), StringComparison.OrdinalIgnoreCase))
			{
				SYCMessageBox.Show("导入网关配置成功！");
				return true;
			}
			gatewayName = srcGateway.Name;
			text = srcGateway.IP;
			ViewGatewayNodeViewModel viewGatewayNodeViewModel = NodeCollection.FirstOrDefault((ViewGatewayNodeViewModel f) => f.nId == srcGateway.Id);
			ViewGatewayNodeViewModel snNode = ((viewGatewayNodeViewModel != null) ? viewGatewayNodeViewModel : NodeCollection.FirstOrDefault((ViewGatewayNodeViewModel f) => !string.IsNullOrWhiteSpace(f.nSN) && f.nSN == srcGateway.SN));
			if (snNode == null)
			{
				if (NodeCollection.FirstOrDefault((ViewGatewayNodeViewModel f) => f.nIP == srcGateway.IP) == null)
				{
					ViewGatewayNodeViewModel viewGatewayNodeViewModel2 = NodeCollection.FirstOrDefault((ViewGatewayNodeViewModel f) => string.Equals(f.nName, srcGateway.Name, StringComparison.OrdinalIgnoreCase));
					if (viewGatewayNodeViewModel2 != null)
					{
						SYCMessageBox.Show("网关名称：【" + viewGatewayNodeViewModel2.nName + "】已经存在，请重新设置");
						scmsGateway2 = ShowImportUpdateGatewayDialog(gatewayName, text, destNodeId);
						if (scmsGateway2 == null)
						{
							return true;
						}
						gatewayName = scmsGateway2.Name;
						text = scmsGateway2.IP;
					}
					flag = true;
					sN = srcGateway.SN;
				}
				else
				{
					if (SYCMessageBox.Show("配置文件的IP地址在列表中已存在，是否继续导入，若继续导入需修改IP地址", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
					{
						return true;
					}
					scmsGateway2 = ShowImportUpdateGatewayDialog(gatewayName, text, destNodeId);
					if (scmsGateway2 == null)
					{
						return true;
					}
					flag = true;
					gatewayName = scmsGateway2.Name;
					text = scmsGateway2.IP;
					sN = srcGateway.SN;
				}
			}
			else
			{
				destNodeId = snNode.nId;
				if (NodeCollection.FirstOrDefault((ViewGatewayNodeViewModel f) => f != snNode && f.nIP == srcGateway.IP) == null)
				{
					text = ((snNode.nState != ViewGatewayNodeViewModel.GatewayNode_State.Online) ? srcGateway.IP : snNode.nIP);
				}
				else
				{
					if (SYCMessageBox.Show("配置文件的序列号在列表中已存在，是否继续导入，若继续导入将更新为新的IP地址", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
					{
						return true;
					}
					scmsGateway2 = ShowImportUpdateGatewayDialog(gatewayName, text, destNodeId);
					if (scmsGateway2 == null)
					{
						return true;
					}
					gatewayName = scmsGateway2.Name;
					text = scmsGateway2.IP;
				}
			}
			if (!NodeCollection.Any((ViewGatewayNodeViewModel f) => f.nId == destNodeId) && !File.Exists(NodeDbContext.GetPath(destNodeId)))
			{
				File.Copy(srcPath, NodeDbContext.GetPath(destNodeId), overwrite: true);
			}
			using (BaseDbContext baseDbContext = new BaseDbContext())
			{
				using NodeDbContext srcDb = new NodeDbContext(srcPath, srcNodeId);
				using NodeDbContext nodeDbContext2 = new NodeDbContext(destNodeId);
				using DbContextTransaction dbContextTransaction = baseDbContext.Database.BeginTransaction();
				using DbContextTransaction dbContextTransaction2 = nodeDbContext2.Database.BeginTransaction();
				scmsGateway destGateway = (flag ? new scmsGateway() : baseDbContext.scmsGateway.AsNoTracking().First((scmsGateway w) => w.Id == destNodeId));
				if (flag)
				{
					destGateway.Id = destNodeId;
					destGateway.SN = sN;
				}
				destGateway.Name = gatewayName;
				destGateway.IP = text;
				destGateway.Port = int.Parse(ConfigurationManagerHelper.Read("SIOTHttpPort"));
				destGateway.FatherId = ArrayId;
				destGateway.CreateTime = DateTime.Now;
				destGateway.ModifyTime = DateTime.Now;
				GatewayTreeItemDetail gatewayTreeItemDetail = GatewayManageHelper.ImportGatewayConfig(baseDbContext, srcDb, nodeDbContext2, destGateway);
				nodeDbContext2.SaveChanges();
				baseDbContext.SaveChanges();
				dbContextTransaction2.Commit();
				dbContextTransaction.Commit();
				if (flag)
				{
					NodeCollection.Add(gatewayTreeItemDetail.GatewayNode);
					StyletEnv.Instance.EventAggregator.Publish(new UpdateTabPages
					{
						Mark = Mark_NewGatewayNoteCompleted,
						Value = gatewayTreeItemDetail
					}, MessageChannelId);
				}
				else
				{
					ViewGatewayNodeViewModel viewGatewayNodeViewModel3 = NodeCollection.FirstOrDefault((ViewGatewayNodeViewModel f) => f.nId == destGateway.Id);
					if (viewGatewayNodeViewModel3 != null)
					{
						viewGatewayNodeViewModel3.nName = destGateway.Name;
						viewGatewayNodeViewModel3.nIP = destGateway.IP;
						viewGatewayNodeViewModel3.nPort = destGateway.Port;
						viewGatewayNodeViewModel3.nSN = destGateway.SN;
					}
					if (TreeItem != null && TreeItem.Childern != null)
					{
						TreeItem treeItem = TreeItem.Childern.FirstOrDefault((TreeItem f) => f.ID == destGateway.Id);
						if (treeItem != null)
						{
							treeItem.Name = destGateway.Name;
						}
					}
					StyletEnv.Instance.EventAggregator.Publish(new UpdateTabPages
					{
						Mark = Mark_UpdateGatewayNoteCompleted,
						Value = gatewayTreeItemDetail
					}, MessageChannelId);
				}
			}
			Execute.OnUIThreadAsync(() =>
			{
				SYCMessageBox.Show("网关【" + gatewayName + "】导入配置成功！");
			});
			return true;
		}, "正在导入网关配置...") == false)
		{
			if (destNodeId != Guid.Empty && !NodeCollection.Any((ViewGatewayNodeViewModel a) => a.nId == destNodeId))
			{
				GatewayManageHelper.DeleteNodeDbFile(destNodeId);
			}
			SYCMessageBox.Show(string.IsNullOrEmpty(errMsg) ? "导入网关配置失败！" : errMsg);
		}
	}

	internal void RemoveTree(BaseDbContext db, scmsTree tree, List<scmsTree> removeTreeList)
	{
		db.scmsTree.Remove(tree);
		scmsTree[] array = db.scmsTree.Where((scmsTree w) => w.nodeFatherId == tree.nodeId).ToArray();
		foreach (scmsTree scmsTree2 in array)
		{
			removeTreeList.Add(scmsTree2);
			RemoveTree(db, scmsTree2, removeTreeList);
		}
	}

	public async void RemoveGatewayNode(UpdateTabPages message)
	{
		Guid nId = (Guid)message.Value;
		ViewGatewayNodeViewModel findNode = NodeCollection.FirstOrDefault((ViewGatewayNodeViewModel f) => f.nId == nId);
		if (findNode == null)
		{
			return;
		}
		if (findNode.IsBusy)
		{
			SYCMessageBox.Show("系统正在忙，请稍后再试！");
		}
		else
		{
			if (SYCMessageBox.Show("确定需要删除该网关节点？", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
			{
				return;
			}
			findNode.BusyText = "正在删除...";
			findNode.IsBusy = true;
			try
			{
				await Task.Run(() =>
				{
					List<scmsTree> list = new List<scmsTree>();
					using (BaseDbContext baseDbContext = new BaseDbContext())
					{
						scmsGateway scmsGateway2 = baseDbContext.scmsGateway.FirstOrDefault((scmsGateway f) => f.Id == nId);
						scmsTree[] array = baseDbContext.scmsTree.Where((scmsTree w) => w.nodeId == nId).ToArray();
						scmsTree[] array2 = array;
						foreach (scmsTree tree in array2)
						{
							RemoveTree(baseDbContext, tree, list);
						}
						list.AddRange(array);
						if (scmsGateway2 != null)
						{
							baseDbContext.scmsGateway.Remove(scmsGateway2);
						}
						baseDbContext.SaveChanges();
					}
					StyletEnv.Instance.EventAggregator.Publish(new UpdateTabPages
					{
						Mark = Mark_RemoveGatewayNodeCompleted,
						Value = list.Select((scmsTree s) => s.nodeId).ToList()
					}, MessageChannelId);
				});
				findNode.Dispose();
				NodeCollection.Remove(findNode);
				GatewayManageHelper.DeleteNodeDbFile(nId);
				if (TreeItem == null || TreeItem.Childern == null)
				{
					return;
				}
				TreeItem.Childern.Remove(TreeItem.Childern.FirstOrDefault((TreeItem f) => f.ID == nId));
				foreach (TreeItem item in TreeItem.Childern)
				{
					item.Refresh = !item.Refresh;
				}
			}
			catch (Exception exception)
			{
				SYCLog.Error("删除网关节点失败！", exception);
				SYCMessageBox.Show("删除网关节点失败！");
			}
			finally
			{
				findNode.IsBusy = false;
			}
		}
	}

	public void RenameGatewayNode(UpdateTabPages message)
	{
		Guid nId = (Guid)message.Value;
		ViewGatewayNodeViewModel viewGatewayNodeViewModel = NodeCollection.FirstOrDefault((ViewGatewayNodeViewModel f) => f.nId == nId);
		if (viewGatewayNodeViewModel == null)
		{
			return;
		}
		RenameGatewayNodeViewModel renameGatewayNodeViewModel = new RenameGatewayNodeViewModel(viewGatewayNodeViewModel);
		if (StyletEnv.Instance.WindowManager.ShowDialog(renameGatewayNodeViewModel) != true)
		{
			return;
		}
		string name = (viewGatewayNodeViewModel.nName = renameGatewayNodeViewModel.GatewayName);
		if (TreeItem != null && TreeItem.Childern != null)
		{
			TreeItem treeItem = TreeItem.Childern.FirstOrDefault((TreeItem f) => f.ID == nId);
			if (treeItem != null)
			{
				treeItem.Name = name;
			}
		}
		StyletEnv.Instance.EventAggregator.Publish(new UpdateTabPages
		{
			Mark = DebugViewModel.Mark_UpdateTreeNodeName,
			Value = nId
		}, MessageChannelId);
	}

	public void CloneGatewayNode(UpdateTabPages message)
	{
		Guid nId = (Guid)message.Value;
		ViewGatewayNodeViewModel viewGatewayNodeViewModel = NodeCollection.FirstOrDefault((ViewGatewayNodeViewModel f) => f.nId == nId);
		if (viewGatewayNodeViewModel == null)
		{
			return;
		}
		if (viewGatewayNodeViewModel.IsBusy)
		{
			SYCMessageBox.Show("系统正在忙，请稍后再试！");
			return;
		}
		NewGatewayNodeViewModel newGatewayNodeViewModel = new NewGatewayNodeViewModel(viewGatewayNodeViewModel, isClone: true);
		if (StyletEnv.Instance.WindowManager.ShowDialog(newGatewayNodeViewModel) == true && newGatewayNodeViewModel.GatewayNode != null)
		{
			ViewGatewayNodeViewModel gatewayNode = newGatewayNodeViewModel.GatewayNode;
			newGatewayNodeViewModel.GatewayNode = null;
			NodeCollection.Add(gatewayNode);
			StyletEnv.Instance.EventAggregator.Publish(new UpdateTabPages
			{
				Mark = Mark_NewGatewayNoteCompleted,
				Value = newGatewayNodeViewModel.GatewayTreeDetail
			}, MessageChannelId);
			SYCMessageBox.Show("创建副本完成！");
		}
	}

	public async void ExportGatewayConfig(UpdateTabPages message)
	{
		Guid nId = (Guid)message.Value;
		ViewGatewayNodeViewModel findNode = NodeCollection.FirstOrDefault((ViewGatewayNodeViewModel f) => f.nId == nId);
		if (findNode == null)
		{
			return;
		}
		if (findNode.IsBusy)
		{
			SYCMessageBox.Show("系统正在忙，请稍后再试！");
			return;
		}
		try
		{
			string destPath = "";
			using (SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Filter = "配置文件（*.db）|*.db",
				Title = "导出网关【" + findNode.nName + "】配置",
				FilterIndex = 1,
				RestoreDirectory = true,
				FileName = findNode.nName,
				CheckPathExists = true
			})
			{
				if (saveFileDialog.ShowDialog() != DialogResult.OK)
				{
					return;
				}
				destPath = saveFileDialog.FileName;
			}
			findNode.IsBusy = true;
			findNode.BusyText = "正在导出配置...";
			await Task.Run(() =>
			{
				using (NodeDbContext nodeDbContext = new NodeDbContext(nId))
				{
					nodeDbContext.Database.ExecuteSqlCommand("DELETE FROM scmsTreeNode");
					IEnumerable<scmsTreeNode> entities = from s in GatewayManageHelper.GetAllTreeItemFromGatewayNode(nId)
						select new scmsTreeNode
						{
							nodeId = s.nodeId,
							createTime = s.createTime,
							nodeFatherId = s.nodeFatherId,
							nodeName = s.nodeName,
							nodeType = s.nodeType
						};
					nodeDbContext.scmsTreeNode.AddRange(entities);
					scmsConfig scmsConfig2 = nodeDbContext.scmsConfig.FirstOrDefault((scmsConfig f) => f.Key == "GatewayInfo");
					bool flag = scmsConfig2 == null;
					if (flag)
					{
						scmsConfig2 = new scmsConfig
						{
							Id = Guid.NewGuid(),
							Key = "GatewayInfo"
						};
					}
					scmsConfig2.RecordTime = DateTime.Now;
					scmsConfig2.Value = JsonConvert.SerializeObject(new scmsGateway
					{
						Id = nId,
						Name = findNode.nName,
						IP = findNode.nIP,
						Port = findNode.nPort,
						SN = findNode.nSN
					}, Formatting.None);
					if (flag)
					{
						nodeDbContext.scmsConfig.Add(scmsConfig2);
					}
					nodeDbContext.SaveChanges();
				}
				File.Copy(NodeDbContext.GetPath(nId), destPath, overwrite: true);
			});
			findNode.IsBusy = false;
			SYCMessageBox.Show("导出网关配置完成！");
		}
		catch (Exception exception)
		{
			SYCLog.Error("导出单个网关节点配置失败！", exception);
			SYCMessageBox.Show("导出网关节点配置失败！");
		}
		finally
		{
			findNode.IsBusy = false;
		}
	}

	private void ShowQRCode(UpdateTabPages message)
	{
		QRCodeViewModel viewModel = new QRCodeViewModel(message.Value?.ToString());
		StyletEnv.Instance.WindowManager.ShowDialog(viewModel);
	}

	public void Handle(UpdateTabPages message)
	{
		if (message.Mark == Mark_NewGatewayNote)
		{
			Execute.OnUIThread(() =>
			{
				NewGatewayNote(message);
			});
		}
		else if (message.Mark == Mark_RemoveGatewayNode)
		{
			Execute.OnUIThread(() =>
			{
				RemoveGatewayNode(message);
			});
		}
		else if (message.Mark == Mark_RenameGatewayNode)
		{
			Execute.OnUIThread(() =>
			{
				RenameGatewayNode(message);
			});
		}
		else if (message.Mark == Mark_CloneGatewayNote)
		{
			Execute.OnUIThread(() =>
			{
				CloneGatewayNode(message);
			});
		}
		else if (message.Mark == Mark_ExportGatewayConfig)
		{
			Execute.OnUIThread(() =>
			{
				ExportGatewayConfig(message);
			});
		}
		else if (message.Mark == Mark_ShowQRCode)
		{
			Execute.OnUIThread(() =>
			{
				ShowQRCode(message);
			});
		}
	}
}
