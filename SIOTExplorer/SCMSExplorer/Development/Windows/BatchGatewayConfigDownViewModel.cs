using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using SCMSExplorer.Common;
using SCMSExplorer.ItemUserControl;
using SCMSExplorer.Model;
using SCMSExplorer.Pages.Puppages;
using SIOTExplorer.NodeDb;
using SYC.CustomMessageBox;
using SYC.LogToFile;

namespace SCMSExplorer.Development.Windows;

public class BatchGatewayConfigDownViewModel : AutoScreen
{
	public DataGridRowCollection<ViewGatewayNodeRow> GatewayCollection { get; } = new DataGridRowCollection<ViewGatewayNodeRow>();

	public BatchGatewayConfigDownViewModel(IEnumerable<ViewGatewayNodeViewModel> nodeCollection)
	{
		List<ViewGatewayNodeRow> list = new List<ViewGatewayNodeRow>(nodeCollection.Count());
		foreach (ViewGatewayNodeViewModel item in nodeCollection)
		{
			list.Add(new ViewGatewayNodeRow
			{
				Data = item,
				Foreground = "#F5F5F5"
			});
		}
		GatewayCollection.AddRange(list);
	}

	protected override void OnClose()
	{
		GatewayCollection.Clear();
	}

	public async void Save()
	{
		if (IsBusy)
		{
			return;
		}
		ViewGatewayNodeRow[] selectedArr = GatewayCollection.Where((ViewGatewayNodeRow w) => w.IsSelected).ToArray();
		if (selectedArr.Length < 1)
		{
			SYCMessageBox.Show("请选择网关！");
			return;
		}
		ViewGatewayNodeRow[] array = selectedArr.Where((ViewGatewayNodeRow w) => w.Data.nAuthState == ViewGatewayNodeViewModel.SiotAuthState.Unknown).ToArray();
		int authFailCount = 0;
		if (array.Length != 0)
		{
			if (SYCMessageBox.Show("存在未授权的网关，是否试用两小时？", "授权提示", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
			{
				new AuthManagerViewModel(array.Select((ViewGatewayNodeRow p) => p.Data).ToList(), defaultTrial: true).SendTrial();
			}
			authFailCount = array.Count((ViewGatewayNodeRow p) => p.Data.nAuthState == ViewGatewayNodeViewModel.SiotAuthState.Unknown);
			selectedArr = selectedArr.Where((ViewGatewayNodeRow p) => p.Data.nAuthState != ViewGatewayNodeViewModel.SiotAuthState.Unknown).ToArray();
		}
		ViewGatewayNodeRow[] array2 = selectedArr;
		foreach (ViewGatewayNodeRow viewGatewayNodeRow in array2)
		{
			if (viewGatewayNodeRow.Data.nAuthPoints > 0)
			{
				int num2 = 0;
				using (NodeDbContext nodeDbContext = new NodeDbContext(viewGatewayNodeRow.Data.nId))
				{
					num2 = nodeDbContext.scmsVariable.Count();
				}
				if (num2 > viewGatewayNodeRow.Data.nAuthPoints)
				{
					SYCMessageBox.Show(viewGatewayNodeRow.Data.nName + "超出点数限制，无法下发配置！");
					return;
				}
			}
		}
		IsBusy = true;
		try
		{
			await Task.Run(() =>
			{
				List<SIOTGatewayConfigSaveResult> list = GatewayManageHelper.BacthDownConfigs(selectedArr.Select((ViewGatewayNodeRow s) => s.Data).ToArray());
				for (int num3 = 0; num3 < list.Count; num3++)
				{
					if (!list[num3].IsOK)
					{
						selectedArr[num3].Foreground = "#FF0000";
					}
					else
					{
						selectedArr[num3].Foreground = "#F5F5F5";
					}
				}
				int num4 = list.Count((SIOTGatewayConfigSaveResult w) => w.IsOK);
				int num5 = list.Count - num4 + authFailCount;
				IsBusy = false;
				SYCMessageBox.Show($"下发网关配置完成！\n成功：{num4}个\n失败：{num5}个");
				if (num5 < 1)
				{
					RequestClose(true);
				}
			});
		}
		catch (Exception exception)
		{
			IsBusy = false;
			SYCLog.Error("批量下发网关配置失败！", exception);
			SYCMessageBox.Show("批量下发网关配置失败！");
		}
		finally
		{
			IsBusy = false;
		}
	}
}
