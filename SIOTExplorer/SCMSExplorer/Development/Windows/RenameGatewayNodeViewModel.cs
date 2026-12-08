using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using BaseDataBase;
using SCMSExplorer.ItemUserControl;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.Development.Windows;

public class RenameGatewayNodeViewModel : AutoScreen
{
	public ViewGatewayNodeViewModel GatewayNode
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("GatewayNode");
			}
		}
	}

	public string GatewayName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("GatewayName");
			}
		}
	}

	public RenameGatewayNodeViewModel(ViewGatewayNodeViewModel node)
	{
		GatewayNode = node;
		GatewayName = node.nName;
	}

	public async void Save()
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
				GatewayName = GatewayName?.Trim();
				if (string.IsNullOrEmpty(GatewayName))
				{
					IsBusy = false;
					SYCMessageBox.Show("请输入网关名称！");
				}
				else if (GatewayName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
				{
					IsBusy = false;
					SYCMessageBox.Show("网关名称中不能包含下列任何字符：\n\\/:*?\"<>|");
				}
				else
				{
					using (BaseDbContext baseDbContext = new BaseDbContext())
					{
						scmsGateway scmsGateway2 = baseDbContext.scmsGateway.FirstOrDefault((scmsGateway w) => w.Id == GatewayNode.nId);
						if (scmsGateway2 == null)
						{
							IsBusy = false;
							SYCMessageBox.Show("网关已经不存在！");
							RequestClose(false);
							return;
						}
						if (baseDbContext.scmsGateway.AsNoTracking().Any((scmsGateway w) => w.Name == GatewayName && w.Id != GatewayNode.nId))
						{
							IsBusy = false;
							SYCMessageBox.Show("网关名称：【" + GatewayName + "】已经存在，请重新输入！");
							return;
						}
						scmsGateway2.Name = GatewayName;
						scmsGateway2.ModifyTime = DateTime.Now;
						baseDbContext.scmsTree.First((scmsTree w) => w.nodeId == GatewayNode.nId).nodeName = scmsGateway2.Name;
						baseDbContext.SaveChanges();
					}
					RequestClose(true);
				}
			});
		}
		catch (Exception exception)
		{
			IsBusy = false;
			SYCMessageBox.Show("网关重命名失败！");
			SYCLog.Error("网关重命名失败！", exception);
		}
		finally
		{
			IsBusy = false;
		}
	}
}
