using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using SCMSExplorer.Common;
using SCMSExplorer.ItemUserControl;
using SCMSExplorer.Model;
using SIOTGatewayAPI;
using SIOTGatewayAPI.Model;
using SYC.Common;
using SYC.CustomMessageBox;
using SYC.LogToFile;

namespace SCMSExplorer.Pages.Puppages;

public class AuthManagerViewModel : AutoScreen
{
	private readonly bool defaultTrial;

	public DataGridRowCollection<GatewayDetailInfoRow> GatewayDetails { get; } = new DataGridRowCollection<GatewayDetailInfoRow>();

	public List<ViewGatewayNodeViewModel> NodeCollection { get; }

	public AuthManagerViewModel(List<ViewGatewayNodeViewModel> nodeCollection, bool defaultTrial = false)
	{
		NodeCollection = nodeCollection;
		this.defaultTrial = defaultTrial;
	}

	protected override void OnClose()
	{
		base.OnClose();
	}

	protected override void OnInitialActivate()
	{
		GenDisplayGateway();
		base.OnInitialActivate();
	}

	public void CopySn(string sn)
	{
		Clipboard.SetText(sn);
	}

	public void ImportAuth(GatewayDetailInfoRow row)
	{
		if (row.Data.nState != ViewGatewayNodeViewModel.GatewayNode_State.Online)
		{
			SYCMessageBox.Show("网关离线，无法导入！");
			return;
		}
		string text = FileHelper.OpenFileDialog("授权文件(*.lic)|*.lic");
		if (!string.IsNullOrWhiteSpace(text))
		{
			string message;
			if (!File.Exists(text))
			{
				SYCMessageBox.Show("授权文件不存在！");
			}
			else if (TryCheckAndSendAuthToSiot(row.Data, text, out message))
			{
				row.AuthStateText = GetAuthTipFromNode(row.Data);
				row.RefreshAuth();
				SYCMessageBox.Show("授权成功！");
			}
			else
			{
				SYCMessageBox.Show(message);
			}
		}
	}

	public void ImportMultiAuth()
	{
		List<GatewayDetailInfoRow> list = GatewayDetails.Where((GatewayDetailInfoRow p) => p.IsSelected).ToList();
		if (list.Count == 0)
		{
			SYCMessageBox.Show("请在列表中勾选需要授权的网关！");
			return;
		}
		string[] array = FileHelper.OpenMultiFileDialog("授权文件(*.lic)|*.lic");
		if (array == null || array.Length == 0)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (!File.Exists(text))
			{
				continue;
			}
			string sn = SIoTAuthHelper.GetSNFromLicense(text);
			if (string.IsNullOrWhiteSpace(sn))
			{
				continue;
			}
			GatewayDetailInfoRow gatewayDetailInfoRow = list.FirstOrDefault((GatewayDetailInfoRow p) => p.Data.nSN == sn);
			if (gatewayDetailInfoRow != null)
			{
				string message;
				if (gatewayDetailInfoRow.Data.nState != ViewGatewayNodeViewModel.GatewayNode_State.Online)
				{
					num3++;
				}
				else if (TryCheckAndSendAuthToSiot(gatewayDetailInfoRow.Data, text, out message))
				{
					gatewayDetailInfoRow.AuthStateText = GetAuthTipFromNode(gatewayDetailInfoRow.Data);
					gatewayDetailInfoRow.RefreshAuth();
					num++;
				}
				else
				{
					num2++;
				}
			}
		}
		num4 = list.Count - num - num2 - num3;
		SYCMessageBox.Show($"未匹配:{num4}\n离线:{num3}\n授权成功:{num}\n授权失败:{num2}\n");
	}

	public void ExportNodeInfo()
	{
		List<GatewayDetailInfoRow> list = GatewayDetails.Where((GatewayDetailInfoRow p) => p.IsSelected).ToList();
		if (list.Count == 0)
		{
			SYCMessageBox.Show("请在列表中勾选需要导出的网关！");
			return;
		}
		string text = FileHelper.SaveFileDialog("Excel(*.xls)|*.xls");
		if (string.IsNullOrWhiteSpace(text))
		{
			return;
		}
		try
		{
			if (File.Exists(text))
			{
				File.OpenWrite(text).Close();
			}
		}
		catch
		{
			SYCMessageBox.Show("抱歉，导出失败，该文件被占用，请检查是否已打开该文件！");
			return;
		}
		try
		{
			HSSFWorkbook hSSFWorkbook = new HSSFWorkbook();
			ISheet sheet = hSSFWorkbook.CreateSheet("SIOT");
			sheet.SetColumnWidth(0, 5120);
			sheet.CreateRow(0).CreateCell(0).SetCellValue("序列号");
			GatewayDetailInfoRow[] array = list.ToArray();
			for (int num = 0; num < array.Length; num++)
			{
				sheet.CreateRow(num + 1).CreateCell(0).SetCellValue(array[num].Data.nSN);
			}
			string directoryName = Path.GetDirectoryName(text);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			FileStream fileStream = File.OpenWrite(text);
			hSSFWorkbook.Write(fileStream);
			fileStream.Close();
			SYCMessageBox.Show("导出成功");
		}
		catch (Exception exception)
		{
			SYCLog.Error("导出IO变量出错", exception);
		}
	}

	public void Confirm()
	{
		if (defaultTrial)
		{
			SendTrial();
		}
		RequestClose(true);
	}

	public void Cancel()
	{
		RequestClose(false);
	}

	public void SendTrial()
	{
		ViewGatewayNodeViewModel[] array = NodeCollection.Where((ViewGatewayNodeViewModel p) => p.nAuthState == ViewGatewayNodeViewModel.SiotAuthState.Unknown).ToArray();
		foreach (ViewGatewayNodeViewModel node in array)
		{
			TrySendTrialLicenseToSiot(node, out var _);
		}
	}

	private void GenDisplayGateway()
	{
		GatewayDetails.Clear();
		GatewayDetails.AddRange((from p in NodeCollection
			orderby p.nAuthState, p.nIsPermanentAuth ? 1 : 0, p.nAuthTime
			select p).Select((ViewGatewayNodeViewModel p) =>
		{
			GatewayDetailInfoRow gatewayDetailInfoRow = new GatewayDetailInfoRow();
			gatewayDetailInfoRow.Data = p;
			gatewayDetailInfoRow.ExistPoints = GlobalPointsClass.GetInstance(p.nId).GetPointCount();
			gatewayDetailInfoRow.ExistDevices = GlobalPointsClass.GetInstance(p.nId).GetDeviceCount();
			gatewayDetailInfoRow.AuthStateText = GetAuthTipFromNode(p);
			gatewayDetailInfoRow.RefreshAuth();
			return gatewayDetailInfoRow;
		}));
	}

	private bool TryCheckAndSendAuthToSiot(ViewGatewayNodeViewModel node, string licensePath, out string message)
	{
		CMSLicenseInfoExtend authInfoFromLicense = SIoTAuthHelper.GetAuthInfoFromLicense(licensePath);
		if (authInfoFromLicense == null)
		{
			message = "授权文件格式无效！";
			return false;
		}
		if (authInfoFromLicense.SerialNumber.Trim() != node.nSN.Trim())
		{
			message = "授权文件序列号不匹配！";
			return false;
		}
		if (!authInfoFromLicense.IsPermanent && authInfoFromLicense.ExpiredTime.Date < DateTime.Now.Date)
		{
			message = "授权文件已过期！";
			return false;
		}
		string text = File.ReadAllText(licensePath, Encoding.UTF8);
		if (string.IsNullOrWhiteSpace(text))
		{
			message = "生成网关授权失败！";
			return false;
		}
		return TrySendLicenseToSiot(node, text, out message);
	}

	private bool TrySendTrialLicenseToSiot(ViewGatewayNodeViewModel node, out string message)
	{
		string siotTrialLicense = SIoTAuthHelper.GetSiotTrialLicense(node.nSN, 2);
		return TrySendLicenseToSiot(node, siotTrialLicense, out message);
	}

	private bool TrySendLicenseToSiot(ViewGatewayNodeViewModel node, string license, out string message)
	{
		try
		{
			message = string.Empty;
			global::SIOTGatewayAPI.SIOTGatewayAPI sIOTGatewayAPI = new global::SIOTGatewayAPI.SIOTGatewayAPI(node.nIP, node.nPort);
			GatewayAuthResult gatewayAuthResult = sIOTGatewayAPI.DownAuth(license);
			if (gatewayAuthResult.code != 0)
			{
				message = $"授权失败，网关返回错误码{gatewayAuthResult.code}！";
				return false;
			}
			node.GetSN(sIOTGatewayAPI);
			message = "授权成功！";
			return true;
		}
		catch (Exception ex)
		{
			message = ex.Message;
			SYCLog.Error(ex);
			return false;
		}
	}

	private string GetAuthTipFromNode(ViewGatewayNodeViewModel node)
	{
		switch (node.nAuthState)
		{
		case ViewGatewayNodeViewModel.SiotAuthState.Unknown:
			return "未知";
		case ViewGatewayNodeViewModel.SiotAuthState.Trail:
			return "试用";
		case ViewGatewayNodeViewModel.SiotAuthState.Auth:
			if (!node.nIsPermanentAuth)
			{
				return $"{node.nAuthTime:G}到期";
			}
			return "永久授权";
		default:
			return "未知";
		}
	}
}
