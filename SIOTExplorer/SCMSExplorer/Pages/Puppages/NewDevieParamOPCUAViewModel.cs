using System;
using System.Linq;
using System.Text.RegularExpressions;
using ProtocalManagement;
using SCMSExplorer.Common;
using SIOTDriverSdk;
using SYC.CustomMessageBox;
using SYC.LogToFile;

namespace SCMSExplorer.Pages.Puppages;

public class NewDevieParamOPCUAViewModel(string argProtocalName, Guid siotId, Guid? PLCID = null) : NewDeviceParamViewModel(argProtocalName, siotId, PLCID)
{
	public string UserNameRes = "*";

	public string PasswordRes = "*";

	public void TestLink()
	{
		string text = CheckConfig();
		if (text != null)
		{
			SYCMessageBox.Show(text);
			return;
		}
		try
		{
			string paramValue = PLCParas.FirstOrDefault((PLCParas p) => p.Param == "UserIdentity").ParamValue;
			string paramValue2 = PLCParas.FirstOrDefault((PLCParas p) => p.Param == "UserName").ParamValue;
			string paramValue3 = PLCParas.FirstOrDefault((PLCParas p) => p.Param == "Password").ParamValue;
			string paramValue4 = PLCParas.FirstOrDefault((PLCParas p) => p.Param == "ServerName").ParamValue;
			_ = PLCParas.FirstOrDefault((PLCParas p) => p.Param == "SessionName").ParamValue;
			string paramValue5 = PLCParas.FirstOrDefault((PLCParas p) => p.Param == "SecurityMode").ParamValue;
			string paramValue6 = PLCParas.FirstOrDefault((PLCParas p) => p.Param == "SecurityPolicy").ParamValue;
			if (new OpcuaSdkHelper(paramValue4, paramValue, paramValue2, paramValue3, paramValue5, paramValue6).Connect())
			{
				SYCMessageBox.Show("连接成功！");
			}
			else
			{
				SYCMessageBox.Show("连接失败！");
			}
		}
		catch (Exception ex)
		{
			if (ex.Message.Contains("Certificate is not trusted."))
			{
				OPCUAHelper.CreateTrustedPath();
				SYCMessageBox.Show($"服务器证书不被信任，请把服务器证书从路径【{OPCUAHelper.RejectPath}】拷贝到路径【{OPCUAHelper.TrustedPath}】！");
			}
			else
			{
				SYCLog.Error("opc ua测试连接出错", ex);
				SYCMessageBox.Show("连接失败！");
			}
		}
	}

	public override void CheckValueParam(string flagMsg, ProtocalParam param, ref string error)
	{
		_ = param.valueRule.defaultValue;
		if (PLCParas.FirstOrDefault((PLCParas p) => p.Param == "UserIdentity")?.ParamValue == "匿名" && string.IsNullOrEmpty(param.valueRule.defaultValue))
		{
			param.valueRule.defaultValue = "*";
		}
		else if (string.IsNullOrEmpty(param.valueRule.defaultValue))
		{
			error = "请输入" + param.name + "！";
		}
		else if (!string.IsNullOrEmpty(param.valueRule?.rule) && !Regex.IsMatch(param.valueRule.defaultValue, param.valueRule.rule))
		{
			error = param.name + "错误，请重新输入!";
		}
	}
}
