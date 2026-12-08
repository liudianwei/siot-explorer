using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using Chart.Bar.Data;
using Chart.Dashboard.Data;
using Chart.Line.Data;
using Chart.LineBar.Data;
using Chart.Model;
using Chart.Model.Datas;
using Chart.Model.Helpers;
using Chart.Model.Identity.Filter;
using Chart.Pie.Data;
using Chart.Pip;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ProductFlow.Settings;
using SCMSExplorer.Common;
using SCMSExplorerData;
using SCMSExplorerData.ControlEntities;
using SYC.Common;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using SYCCustomControl;
using SYCUserControl;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class WebPublicSettingViewModel : AutoScreen
{
	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private bool isCheck;

	public string FileName;

	public Canvas CurrentCanvas;

	public List<ImageInfo> ImageList = new List<ImageInfo>();

	public List<MediaInfo> MediaList = new List<MediaInfo>();

	public List<DataAnimationItem> DataAnimationList = new List<DataAnimationItem>();

	public List<DataStatusTextColorEffectAnimationItem> DataStatusTextColorEffectAnimationList = new List<DataStatusTextColorEffectAnimationItem>();

	public List<InputDataItem> InputDataList = new List<InputDataItem>();

	public List<RWDataItem> RWDataList = new List<RWDataItem>();

	public List<CommonButtonGroupItem> CommonButtonGroupList = new List<CommonButtonGroupItem>();

	public List<CommonButtonItem> CommonButtonList = new List<CommonButtonItem>();

	public List<PressButtonItem> PressButtonList = new List<PressButtonItem>();

	public List<TabModuleButtonParaItem> TabModuleButtonParaList = new List<TabModuleButtonParaItem>();

	public List<TabModuleButtonItem> TabModuleButtonList = new List<TabModuleButtonItem>();

	public List<PopupButtonItem> PopupButtonList = new List<PopupButtonItem>();

	public List<SwitchItem> SwitchList = new List<SwitchItem>();

	public List<StatusAnimationItem> StatusAnimationList = new List<StatusAnimationItem>();

	public List<TextAnimationItem> TextAnimationList = new List<TextAnimationItem>();

	public List<ImageAnimationItem> ImageAnimationList = new List<ImageAnimationItem>();

	public List<PieChartElement> PieChartItemList = new List<PieChartElement>();

	public List<DashboardChartElement> DashBoardChartItemList = new List<DashboardChartElement>();

	public List<LineChartElement> LineChartItemList = new List<LineChartElement>();

	public List<BarChartElement> BarChartItemList = new List<BarChartElement>();

	public List<LineBarChartElement> LineBarChartItemList = new List<LineBarChartElement>();

	public List<ScatterPlotChartDesignerItem> ScatterPlotChartItemList = new List<ScatterPlotChartDesignerItem>();

	private List<ElementItem> ElementList = new List<ElementItem>();

	public List<ProductFlowElement> ProductFlowList = new List<ProductFlowElement>();

	public List<MovableProductFlowElement> MovableProductFlowList = new List<MovableProductFlowElement>();

	public List<EventScriptItem> EventScriptList = new List<EventScriptItem>();

	public List<ParameterReportItem> ParameterReportItemtList = new List<ParameterReportItem>();

	public List<TDDesignerItem> TDDesignerItemList = new List<TDDesignerItem>();

	public List<AlarmGroupItem> AlarmGroupItemList = new List<AlarmGroupItem>();

	public List<AlarmTagItem> AlarmTagItemList = new List<AlarmTagItem>();

	public List<AssociateComboBoxItem> ComboBoxList = new List<AssociateComboBoxItem>();

	public List<AssociateDateTimePickerItem> AssociateDateTimePickerList = new List<AssociateDateTimePickerItem>();

	public List<OutputButtonItem> OutputButtonList = new List<OutputButtonItem>();

	public List<TextImportItem> TextImportList = new List<TextImportItem>();

	public List<PrintingButtonItem> PrintingButtonList = new List<PrintingButtonItem>();

	public List<QueryButtonItem> QueryButtonList = new List<QueryButtonItem>();

	public List<AssociateNumericalEntity> AssociateNumericalEntityList = new List<AssociateNumericalEntity>();

	public List<FlowPipeAnimationItem> FlowPipeAnimationList = new List<FlowPipeAnimationItem>();

	public List<TankAnimationItem> TankAnimationList = new List<TankAnimationItem>();

	public List<MatrixGridAnimationItem> MatrixGridAnimationList = new List<MatrixGridAnimationItem>();

	public List<MatrixGridSetAnimationItem> MatrixGridSetAnimationList = new List<MatrixGridSetAnimationItem>();

	public List<KeyboardControl> KeyboardControlList = new List<KeyboardControl>();

	private int CancelFlag;

	private int PublicFlag;

	private int lastProgressPercent;

	public string WebProjectPath
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("WebProjectPath");
			}
		}
	}

	public string ApiUrl
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ApiUrl");
			}
		}
	}

	public string PageUrl
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("PageUrl");
			}
		}
	}

	public string WebServicePath
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("WebServicePath");
			}
		}
	}

	public string WebServiceConfig
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("WebServiceConfig");
			}
		}
	}

	public string WebApiAppConfig
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("WebApiAppConfig");
			}
		}
	}

	public string Tip
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Tip");
			}
		}
	}

	public Visibility PublicVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("PublicVisibility");
			}
		}
	}

	public Visibility ProgressVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("ProgressVisibility");
			}
		}
	}

	public Visibility CancelVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("CancelVisibility");
			}
		}
	}

	public Visibility ErrorTipVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("ErrorTipVisibility");
			}
		}
	}

	public int OneProgressBarValue
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("OneProgressBarValue");
			}
		}
	}

	public int AllProgressBarValue
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("AllProgressBarValue");
			}
		}
	}

	public string OneText
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("OneText");
			}
		}
	}

	public string AllText
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("AllText");
			}
		}
	}

	public string OnePercent
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("OnePercent");
			}
		}
	}

	public string AllPercent
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("AllPercent");
			}
		}
	}

	private List<string> ErrorViewList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ErrorViewList");
			}
		}
	}

	public bool IsCancel => CancelFlag == 1;

	public event EventHandler<WebPublishProgressChangedEventArgs> ProcessChanged;

	public WebPublicSettingViewModel(IWindowManager WindowManager, IViewManager ViewManager, string ProjectPath, string TDPath, string serviceconfig, string appconfig)
	{
		ProgressVisibility = Visibility.Collapsed;
		ErrorTipVisibility = Visibility.Collapsed;
		AllText = "Web发布总进度：";
		OnePercent = "0%";
		AllPercent = "0%";
		ErrorViewList = new List<string>();
		this.WindowManager = WindowManager;
		this.ViewManager = ViewManager;
		Init(ProjectPath);
		WebServicePath = TDPath;
		WebServiceConfig = serviceconfig;
		WebApiAppConfig = appconfig;
	}

	public void Init(string ProjectPath)
	{
		try
		{
			WebProjectPath = ProjectPath;
			int num = WebPublicHelper.FindNextAvailableTCPPort(8802);
			string text = WebPublicHelper.GetLocalIpAddress("InterNetwork")[0];
			int num2 = WebPublicHelper.FindNextAvailableTCPPort(num + 1);
			ApiUrl = text + ":" + num;
			PageUrl = text + ":" + num2;
			IniFile iniFile = new IniFile(ShellViewModel.ProjectPath + "\\scms.ini");
			string value = iniFile.IniReadValue("scms", "webapiurl");
			string value2 = iniFile.IniReadValue("scms", "webpageurl");
			if (!string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(value2))
			{
				Tip = "*Web端工程已成功发布，请在浏览器输入访问路径查看";
			}
			else
			{
				Tip = "*当前无Web端发布内容，确认信息后，可将工程发布到网络中";
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("web发布Init(" + ProjectPath + ")初始化参数出现异常", exception);
		}
	}

	public void CancelCommand()
	{
		if (SYCMessageBox.Show("是否确定取消发布？", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
		{
			CancelFlag = 1;
			SYCLog.Info("在发布期间，用户点击取消发布");
		}
	}

	public async Task<bool> ConfirmCommand()
	{
		try
		{
			CancelFlag = 0;
			PublicFlag = 0;
			lastProgressPercent = 0;
			ErrorViewList = new List<string>();
			SetAllProgressBarInfo("Web发布总进度：", 0);
			SetOneProgressBarInfo("正在配置发布信息", 0);
			CancelVisibility = Visibility.Visible;
			ErrorTipVisibility = Visibility.Collapsed;
			SetViewVisibility(Visibility.Collapsed, Visibility.Visible);
			if (JudgeIsCancelPublic())
			{
				SetViewVisibility(Visibility.Visible, Visibility.Collapsed);
				return false;
			}
			ushort? num = GerPort(PageUrl);
			if (!num.HasValue)
			{
				SetViewVisibility(Visibility.Visible, Visibility.Collapsed);
				return false;
			}
			ushort? num2 = GerPort(ApiUrl);
			if (!num2.HasValue)
			{
				SetViewVisibility(Visibility.Visible, Visibility.Collapsed);
				return false;
			}
			if (!CheckIp(PageUrl) || !CheckIp(ApiUrl))
			{
				SetViewVisibility(Visibility.Visible, Visibility.Collapsed);
				return false;
			}
			string ipString = PageUrl.Split(':')[0];
			string ipString2 = ApiUrl.Split(':')[0];
			IPAddress.Parse(ipString);
			IPAddress.Parse(ipString2);
			if (PageUrl == ApiUrl && num == num2)
			{
				SYCMessageBox.Show("发布失败 Api端口号和Page端口号不能重复");
				SetViewVisibility(Visibility.Visible, Visibility.Collapsed);
				return false;
			}
			ushort? num3 = num;
			if (!WebPublicHelper.EditFile(138, "listen       " + num3 + ";", WebServiceConfig))
			{
				isCheck = false;
				SetViewVisibility(Visibility.Visible, Visibility.Collapsed);
				return false;
			}
			if (!WebPublicHelper.EditFile(153, "proxy_pass http://" + ApiUrl + ";", WebServiceConfig))
			{
				isCheck = false;
				SetViewVisibility(Visibility.Visible, Visibility.Collapsed);
				return false;
			}
			if (JudgeIsCancelPublic())
			{
				return false;
			}
			bool flag = WebPublicHelper.EditConfig(WebApiAppConfig, "WebUrl", "http://" + ApiUrl);
			IniFile ini = new IniFile(WebProjectPath + "\\scms.ini");
			string nodeValue = ini.IniReadValue("scms", "guid");
			bool flag2 = WebPublicHelper.EditConfig(WebApiAppConfig, "MySQLGuid", nodeValue);
			string nodeValue2 = ConfigurationManagerHelper.Read("MySQLUserID");
			bool flag3 = WebPublicHelper.EditConfig(WebApiAppConfig, "MySQLUserID", nodeValue2);
			string nodeValue3 = ConfigurationManagerHelper.Read("MySQLPassword");
			bool flag4 = WebPublicHelper.EditConfig(WebApiAppConfig, "MySQLPassword", nodeValue3);
			WebPublicHelper.EditConfig(WebApiAppConfig, "ProjectPath", ShellViewModel.ProjectPath);
			SetOneProgressBarInfo("配置发布信息完成", 100);
			SetAllProgressBarInfo("", 5);
			if (JudgeIsCancelPublic())
			{
				return false;
			}
			if (!flag3 || !flag4)
			{
				SetViewVisibility(Visibility.Visible, Visibility.Collapsed);
				isCheck = false;
				SYCLog.Error("发布失败，请检查WebApi配置文件中是否包含MySQLPassword与MySQLUserID键");
				SYCMessageBox.Show("发布失败，WebApi配置文件中数据库用户名或密码设置失败");
			}
			if (flag & flag2)
			{
				if (await ConvertJsonFile())
				{
					return false;
				}
				PublicFlag = 1;
				string text = "";
				if (ErrorViewList.Count > 0)
				{
					foreach (string item in ErrorViewList.Distinct())
					{
						text = text + item + "、";
					}
					text = text.Substring(0, text.Length - 1);
					text += "发布失败，其余界面发布成功！";
					ErrorTipVisibility = Visibility.Visible;
				}
				else
				{
					text = WebProjectPath + " 发布成功！";
				}
				SetAllProgressBarInfo(text, 100);
				CancelVisibility = Visibility.Collapsed;
				isCheck = true;
				ini.IniWriteValue("scms", "webapiurl", ApiUrl);
				ini.IniWriteValue("scms", "webpageurl", PageUrl);
				return true;
			}
			SetViewVisibility(Visibility.Visible, Visibility.Collapsed);
			isCheck = false;
			SYCLog.Error("WebApi配置文件中WebUrl或MySQLGuid键未找到或设置失败");
			SYCMessageBox.Show("发布失败，请检查WebApi配置文件是否包含WebUrl与MySQLGuid键");
			return false;
		}
		catch (Exception exception)
		{
			SYCLog.Error("web发布ConfirmCommand()确定按钮出现异常", exception);
			return false;
		}
	}

	private ushort? GerPort(string url)
	{
		string[] array = url.Split(':');
		if (array.Length != 2)
		{
			SYCMessageBox.Show("发布失败，WebApi配置文件中Url设置失败，必须是host:port格式");
			return null;
		}
		ushort result = 0;
		if (!ushort.TryParse(array[1], out result) || result == 0)
		{
			SYCMessageBox.Show("发布失败，WebApi配置文件中Url端口错误，必须是1到65535的范围");
			return null;
		}
		return result;
	}

	private bool CheckIp(string url)
	{
		string[] array = url.Split(':');
		if (array.Length != 2)
		{
			SYCMessageBox.Show("发布失败，WebApi配置文件中Url设置错误，必须是host:port格式");
			return false;
		}
		bool flag = IPAddress.TryParse(array[0], out var _);
		if (!flag)
		{
			SYCMessageBox.Show("发布失败，WebApi配置文件中Url设置错误，必须是有效的ip地址");
		}
		return flag;
	}

	public void DoEvents()
	{
		try
		{
			DispatcherFrame dispatcherFrame = new DispatcherFrame();
			Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background, (DispatcherOperationCallback)((object f) =>
			{
				((DispatcherFrame)f).Continue = false;
				return (object)null;
			}), dispatcherFrame);
			Dispatcher.PushFrame(dispatcherFrame);
		}
		catch (Exception exception)
		{
			SYCLog.Error("web发布DoEvents()刷新界面样式出现异常", exception);
		}
	}

	private void SetOneProgressBarInfo(string argText, int argProgressPercent)
	{
		try
		{
			for (int i = lastProgressPercent; i <= argProgressPercent; i++)
			{
				OnePercent = i + "%";
				OneProgressBarValue = i;
				DoEvents();
			}
			OneText = argText;
			lastProgressPercent = argProgressPercent;
			ProcessChanged?.Invoke(this, new WebPublishProgressChangedEventArgs(argText, argProgressPercent));
		}
		catch (Exception exception)
		{
			SYCLog.Error("web发布SetOneProgressBarInfo(" + argText + "," + argProgressPercent + ")设置界面一个进度条信息出现异常", exception);
		}
	}

	private void SetAllProgressBarInfo(string argText, int argProgressPercent)
	{
		try
		{
			if (!string.IsNullOrWhiteSpace(argText))
			{
				AllText = argText;
			}
			AllPercent = argProgressPercent + "%";
			AllProgressBarValue = argProgressPercent;
			DoEvents();
		}
		catch (Exception exception)
		{
			SYCLog.Error("web发布SetAllProgressBarInfo(" + argText + "," + argProgressPercent + ")设置界面总进度条信息出现异常", exception);
		}
	}

	private void SetViewVisibility(Visibility argPublic, Visibility argProgress)
	{
		PublicVisibility = argPublic;
		ProgressVisibility = argProgress;
	}

	private bool JudgeIsCancelPublic()
	{
		if (CancelFlag == 1)
		{
			SetViewVisibility(Visibility.Visible, Visibility.Collapsed);
			isCheck = false;
			return true;
		}
		return false;
	}

	public void SelectProjectPath()
	{
		try
		{
			FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
			if (folderBrowserDialog.ShowDialog() == DialogResult.OK && folderBrowserDialog.SelectedPath != string.Empty)
			{
				if (!Directory.Exists(folderBrowserDialog.SelectedPath))
				{
					SYCMessageBox.Show("请正确选择工程路径");
				}
				else
				{
					WebProjectPath = folderBrowserDialog.SelectedPath;
				}
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("web发布SelectProjectPath()选择工程路径出现异常", exception);
		}
	}

	public void CheckApiUrl()
	{
		try
		{
			if (!CheckIp(ApiUrl))
			{
				return;
			}
			ushort? num = GerPort(ApiUrl);
			if (num.HasValue)
			{
				int num2 = WebPublicHelper.FindNextAvailableTCPPort(num.Value);
				if (num == num2)
				{
					SYCMessageBox.Show("端口可用检测成功");
					return;
				}
				string text = WebPublicHelper.GetLocalIpAddress("InterNetwork")[0];
				ApiUrl = text + ":" + num2;
				SYCMessageBox.Show("端口不可用自动切换成最近可使用端口");
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("web发布CheckApiUrl()端口可用检测出现异常", exception);
		}
	}

	public void CheckPageUrl()
	{
		try
		{
			if (!CheckIp(PageUrl))
			{
				return;
			}
			ushort? num = GerPort(PageUrl);
			if (num.HasValue)
			{
				int num2 = WebPublicHelper.FindNextAvailableTCPPort(num.Value);
				if (num == num2)
				{
					SYCMessageBox.Show("端口可用检测成功");
					return;
				}
				string text = WebPublicHelper.GetLocalIpAddress("InterNetwork")[0];
				PageUrl = text + ":" + num2;
				SYCMessageBox.Show("端口不可用自动切换成最近可使用端口");
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("web发布CheckPageUrl()端口可用检测出现异常", exception);
		}
	}

	public void OpenStatusWindow()
	{
		IniFile iniFile = new IniFile(ShellViewModel.ProjectPath + "\\scms.ini");
		string value = iniFile.IniReadValue("scms", "webapiurl");
		string value2 = iniFile.IniReadValue("scms", "webpageurl");
		if (!string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(value2))
		{
			WebPublicServerViewModel viewModel = new WebPublicServerViewModel(WindowManager, ViewManager, WebServiceConfig, WebApiAppConfig);
			WindowManager.ShowDialog(viewModel);
		}
		else
		{
			SYCMessageBox.Show("请先发布成功后，再进行查看");
		}
	}

	private int LoadView(string argFilePath)
	{
		try
		{
			ZipHelper zipHelper = new ZipHelper();
			if (JudgeIsCancelPublic())
			{
				return 3;
			}
			zipHelper.Load(argFilePath);
			string path = AppDomain.CurrentDomain.BaseDirectory + "/Images";
			try
			{
				if (!Directory.Exists(path))
				{
					Directory.CreateDirectory(path);
				}
				else
				{
					Directory.Delete(path, recursive: true);
					Directory.CreateDirectory(path);
				}
			}
			catch (Exception)
			{
			}
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			using (Stream stream = zipHelper.GetData("image"))
			{
				if (stream != null)
				{
					foreach (ImageItem item2 in (List<ImageItem>)binaryFormatter.Deserialize(stream))
					{
						string path2 = AppDomain.CurrentDomain.BaseDirectory + "./Images/" + item2.FileName;
						try
						{
							File.WriteAllBytes(path2, item2.DataByte);
						}
						catch (Exception exception)
						{
							if (!File.Exists(path2))
							{
								SYCLog.Error($"复制{item2.FileName}图片到Images目录出错", exception);
								ErrorViewList.Add(FileName + ".view");
							}
						}
						string uri = "pack://siteoforigin:,,,/Images/" + item2.FileName;
						string fileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(item2.FileName);
						ImageList.Add(new ImageInfo
						{
							ImageName = fileNameWithoutExtension,
							FileName = item2.FileName,
							Uri = uri
						});
					}
				}
			}
			using (Stream stream2 = zipHelper.GetData("imagelist"))
			{
				if (stream2 != null)
				{
					foreach (string item3 in (List<string>)binaryFormatter.Deserialize(stream2))
					{
						using Stream stream3 = zipHelper.GetData(item3);
						if (stream3 == null)
						{
							continue;
						}
						ImageItem imageItem = (ImageItem)binaryFormatter.Deserialize(stream3);
						string path3 = AppDomain.CurrentDomain.BaseDirectory + "./Images/" + imageItem.FileName;
						try
						{
							File.WriteAllBytes(path3, imageItem.DataByte);
						}
						catch (Exception exception2)
						{
							if (!File.Exists(path3))
							{
								SYCLog.Error($"复制{imageItem.FileName}图片到Images目录出错", exception2);
								ErrorViewList.Add(FileName + ".view");
							}
						}
						string uri2 = "pack://siteoforigin:,,,/Images/" + imageItem.FileName;
						string fileNameWithoutExtension2 = System.IO.Path.GetFileNameWithoutExtension(imageItem.FileName);
						ImageList.Add(new ImageInfo
						{
							ImageName = fileNameWithoutExtension2,
							FileName = imageItem.FileName,
							Uri = uri2
						});
					}
				}
			}
			BinaryFormatter binaryFormatter2 = new BinaryFormatter();
			using (Stream stream4 = zipHelper.GetData("medialist"))
			{
				if (stream4 != null)
				{
					foreach (string item4 in (List<string>)binaryFormatter2.Deserialize(stream4))
					{
						string text = ShellViewModel.ProjectPath + "/Medias/" + item4;
						if (File.Exists(text))
						{
							string fileNameWithoutExtension3 = System.IO.Path.GetFileNameWithoutExtension(text);
							Bitmap thumbnail = WindowsThumbnailProvider.GetThumbnail(text);
							string text2 = AppDomain.CurrentDomain.BaseDirectory + "./Medias/" + FileName;
							if (!Directory.Exists(text2))
							{
								Directory.CreateDirectory(text2);
							}
							string filePath = text2 + "/" + fileNameWithoutExtension3 + ".png";
							try
							{
								SYCConvert.SaveBitmapIntoFile(thumbnail, filePath);
							}
							catch (Exception exception3)
							{
								if (!File.Exists(text))
								{
									SYCLog.Error($"视频【{text}】保存缩略图出错！", exception3);
									continue;
								}
							}
							string uri3 = "pack://siteoforigin:,,,/Medias/" + FileName + "/" + fileNameWithoutExtension3 + ".png";
							MediaList.Add(new MediaInfo
							{
								MediaName = fileNameWithoutExtension3,
								FileName = item4,
								Uri = uri3,
								Bitmap = thumbnail
							});
						}
						else
						{
							string fileNameWithoutExtension4 = System.IO.Path.GetFileNameWithoutExtension(item4);
							text = "pack://application:,,,/Image/MediaPlayer.png";
							BitmapImage bitmapImage = new BitmapImage();
							bitmapImage.BeginInit();
							bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
							bitmapImage.UriSource = new Uri(text);
							bitmapImage.EndInit();
							bitmapImage.Freeze();
							string filePath2 = AppDomain.CurrentDomain.BaseDirectory + "./Medias/" + FileName + "/" + fileNameWithoutExtension4 + ".png";
							try
							{
								SYCConvert.SaveBitmapImageIntoFile(bitmapImage, filePath2);
							}
							catch (Exception exception4)
							{
								SYCLog.Error($"视频【{text}】保存默认缩略图出错！", exception4);
							}
							SYCLog.Error($"加载视频【{text}】不存在，使用默认视频图片替代！");
						}
					}
				}
			}
			if (JudgeIsCancelPublic())
			{
				return 3;
			}
			BinaryFormatter binaryFormatter3 = new BinaryFormatter();
			using (Stream stream5 = zipHelper.GetData("element"))
			{
				if (stream5 != null)
				{
					ElementList = (List<ElementItem>)binaryFormatter3.Deserialize(stream5);
				}
			}
			BinaryFormatter binaryFormatter4 = new BinaryFormatter();
			using (Stream stream6 = zipHelper.GetData("productflows"))
			{
				if (stream6 != null)
				{
					ProductFlowList = (List<ProductFlowElement>)binaryFormatter4.Deserialize(stream6);
				}
			}
			BinaryFormatter binaryFormatter5 = new BinaryFormatter();
			using (Stream stream7 = zipHelper.GetData("movableproductflows"))
			{
				if (stream7 != null)
				{
					MovableProductFlowList = (List<MovableProductFlowElement>)binaryFormatter5.Deserialize(stream7);
				}
			}
			BinaryFormatter binaryFormatter6 = new BinaryFormatter();
			using (Stream stream8 = zipHelper.GetData("statusanimation"))
			{
				if (stream8 != null)
				{
					StatusAnimationList = (List<StatusAnimationItem>)binaryFormatter6.Deserialize(stream8);
				}
			}
			BinaryFormatter binaryFormatter7 = new BinaryFormatter();
			using (Stream stream9 = zipHelper.GetData("textanimation"))
			{
				if (stream9 != null)
				{
					TextAnimationList = (List<TextAnimationItem>)binaryFormatter7.Deserialize(stream9);
				}
			}
			BinaryFormatter binaryFormatter8 = new BinaryFormatter();
			using (Stream stream10 = zipHelper.GetData("imageanimation"))
			{
				if (stream10 != null)
				{
					ImageAnimationList = (List<ImageAnimationItem>)binaryFormatter8.Deserialize(stream10);
					foreach (ImageAnimationItem item in ImageAnimationList)
					{
						if (item.ImageName == "DynamicPicture")
						{
							item.ImageName = "DynamicPicture.png";
							continue;
						}
						ImageInfo imageInfo = ImageList.FirstOrDefault((ImageInfo l) => l.ImageName == item.ImageName);
						if (imageInfo != null)
						{
							item.ImageName = imageInfo.FileName;
						}
					}
				}
			}
			BinaryFormatter binaryFormatter9 = new BinaryFormatter();
			using (Stream stream11 = zipHelper.GetData("dataanimation"))
			{
				if (stream11 != null)
				{
					DataAnimationList = (List<DataAnimationItem>)binaryFormatter9.Deserialize(stream11);
				}
			}
			BinaryFormatter binaryFormatter10 = new BinaryFormatter();
			using (Stream stream12 = zipHelper.GetData("datastatustextcoloreffectanimation"))
			{
				if (stream12 != null)
				{
					DataStatusTextColorEffectAnimationList = (List<DataStatusTextColorEffectAnimationItem>)binaryFormatter10.Deserialize(stream12);
				}
			}
			BinaryFormatter binaryFormatter11 = new BinaryFormatter();
			using (Stream stream13 = zipHelper.GetData("inputdata"))
			{
				if (stream13 != null)
				{
					InputDataList = (List<InputDataItem>)binaryFormatter11.Deserialize(stream13);
				}
			}
			BinaryFormatter binaryFormatter12 = new BinaryFormatter();
			using (Stream stream14 = zipHelper.GetData("rwdata"))
			{
				if (stream14 != null)
				{
					RWDataList = (List<RWDataItem>)binaryFormatter12.Deserialize(stream14);
				}
			}
			BinaryFormatter binaryFormatter13 = new BinaryFormatter();
			using (Stream stream15 = zipHelper.GetData("commonbuttongroup"))
			{
				if (stream15 != null)
				{
					CommonButtonGroupList = (List<CommonButtonGroupItem>)binaryFormatter13.Deserialize(stream15);
				}
			}
			BinaryFormatter binaryFormatter14 = new BinaryFormatter();
			using (Stream stream16 = zipHelper.GetData("commonbutton"))
			{
				if (stream16 != null)
				{
					CommonButtonList = (List<CommonButtonItem>)binaryFormatter14.Deserialize(stream16);
				}
			}
			BinaryFormatter binaryFormatter15 = new BinaryFormatter();
			using (Stream stream17 = zipHelper.GetData("pressbutton"))
			{
				if (stream17 != null)
				{
					PressButtonList = (List<PressButtonItem>)binaryFormatter15.Deserialize(stream17);
				}
			}
			BinaryFormatter binaryFormatter16 = new BinaryFormatter();
			using (Stream stream18 = zipHelper.GetData("switch"))
			{
				if (stream18 != null)
				{
					SwitchList = (List<SwitchItem>)binaryFormatter16.Deserialize(stream18);
				}
			}
			BinaryFormatter binaryFormatter17 = new BinaryFormatter();
			using (Stream stream19 = zipHelper.GetData("tabmodulepara"))
			{
				if (stream19 != null)
				{
					TabModuleButtonParaList = (List<TabModuleButtonParaItem>)binaryFormatter17.Deserialize(stream19);
				}
			}
			BinaryFormatter binaryFormatter18 = new BinaryFormatter();
			using (Stream stream20 = zipHelper.GetData("tabmodulebutton"))
			{
				if (stream20 != null)
				{
					TabModuleButtonList = (List<TabModuleButtonItem>)binaryFormatter18.Deserialize(stream20);
				}
			}
			BinaryFormatter binaryFormatter19 = new BinaryFormatter();
			using (Stream stream21 = zipHelper.GetData("popupbutton"))
			{
				if (stream21 != null)
				{
					PopupButtonList = (List<PopupButtonItem>)binaryFormatter19.Deserialize(stream21);
				}
			}
			BinaryFormatter binaryFormatter20 = new BinaryFormatter();
			using (Stream stream22 = zipHelper.GetData("eventscript"))
			{
				if (stream22 != null)
				{
					EventScriptList = (List<EventScriptItem>)binaryFormatter20.Deserialize(stream22);
				}
			}
			BinaryFormatter binaryFormatter21 = new BinaryFormatter();
			using (Stream stream23 = zipHelper.GetData("piechart"))
			{
				if (stream23 != null)
				{
					PieChartItemList = (List<PieChartElement>)binaryFormatter21.Deserialize(stream23);
				}
			}
			BinaryFormatter binaryFormatter22 = new BinaryFormatter();
			using (Stream stream24 = zipHelper.GetData("dashboard"))
			{
				if (stream24 != null)
				{
					DashBoardChartItemList = (List<DashboardChartElement>)binaryFormatter22.Deserialize(stream24);
				}
			}
			BinaryFormatter binaryFormatter23 = new BinaryFormatter();
			using (Stream stream25 = zipHelper.GetData("linechart"))
			{
				if (stream25 != null)
				{
					LineChartItemList = (List<LineChartElement>)binaryFormatter23.Deserialize(stream25);
				}
			}
			BinaryFormatter binaryFormatter24 = new BinaryFormatter();
			using (Stream stream26 = zipHelper.GetData("barchart"))
			{
				if (stream26 != null)
				{
					BarChartItemList = (List<BarChartElement>)binaryFormatter24.Deserialize(stream26);
				}
			}
			BinaryFormatter binaryFormatter25 = new BinaryFormatter();
			using (Stream stream27 = zipHelper.GetData("linebarchart"))
			{
				if (stream27 != null)
				{
					LineBarChartItemList = (List<LineBarChartElement>)binaryFormatter25.Deserialize(stream27);
				}
			}
			BinaryFormatter binaryFormatter26 = new BinaryFormatter();
			using (Stream stream28 = zipHelper.GetData("scatterplotchart"))
			{
				if (stream28 != null)
				{
					ScatterPlotChartItemList = (List<ScatterPlotChartDesignerItem>)binaryFormatter26.Deserialize(stream28);
				}
			}
			BinaryFormatter binaryFormatter27 = new BinaryFormatter();
			using (Stream stream29 = zipHelper.GetData("parameterreport"))
			{
				if (stream29 != null)
				{
					ParameterReportItemtList = (List<ParameterReportItem>)binaryFormatter27.Deserialize(stream29);
				}
			}
			BinaryFormatter binaryFormatter28 = new BinaryFormatter();
			using (Stream stream30 = zipHelper.GetData("tdview"))
			{
				if (stream30 != null)
				{
					TDDesignerItemList = (List<TDDesignerItem>)binaryFormatter28.Deserialize(stream30);
				}
			}
			BinaryFormatter binaryFormatter29 = new BinaryFormatter();
			using (Stream stream31 = zipHelper.GetData("alarmgroup"))
			{
				if (stream31 != null)
				{
					AlarmGroupItemList = (List<AlarmGroupItem>)binaryFormatter29.Deserialize(stream31);
				}
			}
			BinaryFormatter binaryFormatter30 = new BinaryFormatter();
			using (Stream stream32 = zipHelper.GetData("alarmtag"))
			{
				if (stream32 != null)
				{
					AlarmTagItemList = (List<AlarmTagItem>)binaryFormatter30.Deserialize(stream32);
				}
			}
			BinaryFormatter binaryFormatter31 = new BinaryFormatter();
			using (Stream stream33 = zipHelper.GetData("comboboxlist"))
			{
				if (stream33 != null)
				{
					ComboBoxList = (List<AssociateComboBoxItem>)binaryFormatter31.Deserialize(stream33);
				}
			}
			BinaryFormatter binaryFormatter32 = new BinaryFormatter();
			using (Stream stream34 = zipHelper.GetData("associatedatetimepickerlist"))
			{
				if (stream34 != null)
				{
					AssociateDateTimePickerList = (List<AssociateDateTimePickerItem>)binaryFormatter32.Deserialize(stream34);
				}
			}
			BinaryFormatter binaryFormatter33 = new BinaryFormatter();
			using (Stream stream35 = zipHelper.GetData("outputbuttonlist"))
			{
				if (stream35 != null)
				{
					OutputButtonList = (List<OutputButtonItem>)binaryFormatter33.Deserialize(stream35);
				}
			}
			BinaryFormatter binaryFormatter34 = new BinaryFormatter();
			using (Stream stream36 = zipHelper.GetData("numericals"))
			{
				if (stream36 != null)
				{
					AssociateNumericalEntityList = (List<AssociateNumericalEntity>)binaryFormatter34.Deserialize(stream36);
				}
			}
			BinaryFormatter binaryFormatter35 = new BinaryFormatter();
			using (Stream stream37 = zipHelper.GetData("textimportlist"))
			{
				if (stream37 != null)
				{
					TextImportList = (List<TextImportItem>)binaryFormatter35.Deserialize(stream37);
				}
			}
			BinaryFormatter binaryFormatter36 = new BinaryFormatter();
			using (Stream stream38 = zipHelper.GetData("querybuttonlist"))
			{
				if (stream38 != null)
				{
					QueryButtonList = (List<QueryButtonItem>)binaryFormatter36.Deserialize(stream38);
				}
			}
			BinaryFormatter binaryFormatter37 = new BinaryFormatter();
			using (Stream stream39 = zipHelper.GetData("printingbuttonlist"))
			{
				if (stream39 != null)
				{
					PrintingButtonList = (List<PrintingButtonItem>)binaryFormatter37.Deserialize(stream39);
				}
			}
			BinaryFormatter binaryFormatter38 = new BinaryFormatter();
			using (Stream stream40 = zipHelper.GetData("flowpipe"))
			{
				if (stream40 != null)
				{
					FlowPipeAnimationList = (List<FlowPipeAnimationItem>)binaryFormatter38.Deserialize(stream40);
				}
			}
			BinaryFormatter binaryFormatter39 = new BinaryFormatter();
			using (Stream stream41 = zipHelper.GetData("tank"))
			{
				if (stream41 != null)
				{
					TankAnimationList = (List<TankAnimationItem>)binaryFormatter39.Deserialize(stream41);
				}
			}
			BinaryFormatter binaryFormatter40 = new BinaryFormatter();
			using (Stream stream42 = zipHelper.GetData("matrixgrid"))
			{
				if (stream42 != null)
				{
					MatrixGridAnimationList = (List<MatrixGridAnimationItem>)binaryFormatter40.Deserialize(stream42);
				}
			}
			BinaryFormatter binaryFormatter41 = new BinaryFormatter();
			using (Stream stream43 = zipHelper.GetData("matrixgridset"))
			{
				if (stream43 != null)
				{
					MatrixGridSetAnimationList = (List<MatrixGridSetAnimationItem>)binaryFormatter41.Deserialize(stream43);
				}
			}
			BinaryFormatter binaryFormatter42 = new BinaryFormatter();
			using (Stream stream44 = zipHelper.GetData("keyboardcontrollist"))
			{
				if (stream44 != null)
				{
					KeyboardControlList = (List<KeyboardControl>)binaryFormatter42.Deserialize(stream44);
				}
			}
			if (JudgeIsCancelPublic())
			{
				return 3;
			}
			new BinaryFormatter();
			using (Stream stream45 = zipHelper.GetData("view"))
			{
				if (stream45 != null)
				{
					try
					{
						ParserContext parserContext = new ParserContext();
						parserContext.XmlnsDictionary.Add("gif", "http://wpfanimatedgif.codeplex.com");
						parserContext.XamlTypeMapper = new XamlTypeMapper(new string[0]);
						parserContext.XamlTypeMapper.AddMappingProcessingInstruction("http://wpfanimatedgif.codeplex.com", "WpfAnimatedGif", "WpfAnimatedGif");
						CurrentCanvas = XamlReader.Load(stream45, parserContext) as Canvas;
					}
					catch (Exception exception5)
					{
						SYCLog.Error($"Web发布加载界面文件<{argFilePath}>失败", exception5);
						ErrorViewList.Add(FileName + ".view");
						return 2;
					}
				}
			}
			return 1;
		}
		catch (Exception exception6)
		{
			SYCLog.Error("Web发布LoadView出现异常", exception6);
			return 2;
		}
	}

	private void SaveJsonFile()
	{
		try
		{
			if (CurrentCanvas == null)
			{
				SYCMessageBox.Show($"Web发布<{FileName}>界面为空，无法保存json文件");
				SYCLog.ErrorFormatted("Web发布<{0}>界面为空，无法保存json文件", FileName);
				return;
			}
			new Window
			{
				FontFamily = new System.Windows.Media.FontFamily(new Uri("pack://application:,,,/"), "./Resources/#思源黑体 CN Normal"),
				Content = CurrentCanvas
			};
			ViewJson viewJson = new ViewJson();
			ViewControl viewControl = new ViewControl();
			viewControl.Name = CurrentCanvas.Name;
			viewControl.ControlType = "canvas";
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary["Width"] = CurrentCanvas.Width.ToString();
			dictionary["Height"] = CurrentCanvas.Height.ToString();
			dictionary["Background"] = WebPublicHelper.BrushToJson(CurrentCanvas.Background);
			viewControl.PropertyList = dictionary;
			List<ViewControl> list = new List<ViewControl>();
			foreach (object child in CurrentCanvas.Children)
			{
				if (!(child is ContentControl))
				{
					continue;
				}
				ContentControl contentControl = child as ContentControl;
				Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
				dictionary2["Width"] = contentControl.Width.ToString();
				dictionary2["Height"] = contentControl.Height.ToString();
				dictionary2["Left"] = Canvas.GetLeft(contentControl).ToString();
				dictionary2["Top"] = Canvas.GetTop(contentControl).ToString();
				if (contentControl.RenderTransform is RotateTransform)
				{
					dictionary2["RotateAngle"] = ((RotateTransform)contentControl.RenderTransform).Angle.ToString();
				}
				else
				{
					dictionary2["RotateAngle"] = "0";
				}
				object content = contentControl.Content;
				if (!(content is Grid))
				{
					continue;
				}
				FrameworkElement frameworkElement = (FrameworkElement)(content as Grid).Children[0];
				dictionary2["Opacity"] = (frameworkElement.Opacity * 100.0).ToString();
				if (frameworkElement == null)
				{
					continue;
				}
				if (frameworkElement.GetType() == typeof(Line))
				{
					Line line = frameworkElement as Line;
					ViewControl viewControl2 = new ViewControl();
					viewControl2.Name = line.Name;
					viewControl2.ControlType = "line";
					dictionary2["StrokeThickness"] = line.StrokeThickness.ToString();
					dictionary2["Stroke"] = WebPublicHelper.BrushToJson(line.Stroke);
					dictionary2["StrokeDashArray"] = line.StrokeDashArray.ToString();
					viewControl2.PropertyList = dictionary2;
					list.Add(viewControl2);
				}
				else if (frameworkElement.GetType() == typeof(SolidRectangle))
				{
					SolidRectangle solidRectangle = frameworkElement as SolidRectangle;
					ViewControl viewControl3 = new ViewControl();
					viewControl3.Name = solidRectangle.Name;
					viewControl3.ControlType = "solidrectangle";
					dictionary2["Fill"] = WebPublicHelper.BrushToJson(solidRectangle.Fill);
					dictionary2["StrokeThickness"] = solidRectangle.StrokeThickness.ToString();
					dictionary2["Stroke"] = WebPublicHelper.BrushToJson(solidRectangle.Stroke);
					dictionary2["StrokeDashArray"] = solidRectangle.StrokeDashArray.ToString();
					dictionary2["Shadow"] = WebPublicHelper.ShadowToJson(solidRectangle.OuterShadow, solidRectangle.InnerShadow, solidRectangle.InnerShadowThickness);
					viewControl3.PropertyList = dictionary2;
					list.Add(viewControl3);
				}
				else if (frameworkElement.GetType() == typeof(SolidEllipse))
				{
					SolidEllipse solidEllipse = frameworkElement as SolidEllipse;
					ViewControl viewControl4 = new ViewControl();
					viewControl4.Name = solidEllipse.Name;
					viewControl4.ControlType = "solidellipse";
					dictionary2["Fill"] = WebPublicHelper.BrushToJson(solidEllipse.Fill);
					dictionary2["StrokeThickness"] = solidEllipse.StrokeThickness.ToString();
					dictionary2["Stroke"] = WebPublicHelper.BrushToJson(solidEllipse.Stroke);
					dictionary2["StrokeDashArray"] = solidEllipse.StrokeDashArray.ToString();
					dictionary2["Shadow"] = WebPublicHelper.ShadowToJson(solidEllipse.OuterShadow, solidEllipse.InnerShadow, solidEllipse.InnerShadowThickness);
					viewControl4.PropertyList = dictionary2;
					list.Add(viewControl4);
				}
				else if (frameworkElement.GetType() == typeof(System.Windows.Controls.Image))
				{
					System.Windows.Controls.Image image = frameworkElement as System.Windows.Controls.Image;
					ViewControl viewControl5 = new ViewControl();
					viewControl5.Name = image.Name;
					viewControl5.ControlType = "image";
					dictionary2["Source"] = null;
					if (ImageList != null && image.Source != null)
					{
						string s = image.Source.ToString();
						ImageInfo imageInfo = ImageList.SingleOrDefault((ImageInfo l) => l.Uri == s);
						if (imageInfo != null)
						{
							dictionary2["Source"] = imageInfo.FileName;
						}
					}
					viewControl5.PropertyList = dictionary2;
					list.Add(viewControl5);
				}
				else if (frameworkElement.GetType() == typeof(StaticText))
				{
					StaticText staticText = frameworkElement as StaticText;
					ViewControl viewControl6 = new ViewControl();
					viewControl6.Name = staticText.Name;
					viewControl6.ControlType = "statictextblock";
					dictionary2["Text"] = staticText.Text.ToString();
					dictionary2["Foreground"] = WebPublicHelper.BrushToJson(staticText.Foreground);
					dictionary2["FontFamily"] = GetFontFamily(staticText.FontFamily.FamilyNames.Values);
					dictionary2["FontSize"] = staticText.FontSize.ToString();
					dictionary2["Blod"] = ((staticText.FontWeight == FontWeights.Bold) ? true : false).ToString();
					dictionary2["HorizontalAlignment"] = staticText.HorizontalContentAlignment.ToString();
					dictionary2["VerticalAlignment"] = staticText.VerticalContentAlignment.ToString();
					bool flag = false;
					if (staticText.TextDecorations != null && staticText.TextDecorations.Count > 0)
					{
						flag = staticText.TextDecorations[0].Location.Equals(TextDecorations.Underline[0].Location);
					}
					dictionary2["TextDecorations"] = flag.ToString();
					dictionary2["Background"] = WebPublicHelper.BrushToJson(staticText.Background);
					viewControl6.PropertyList = dictionary2;
					list.Add(viewControl6);
				}
				else if (frameworkElement.GetType() == typeof(CornerButton))
				{
					CornerButton cornerButton = frameworkElement as CornerButton;
					ViewControl viewControl7 = new ViewControl();
					viewControl7.Name = cornerButton.Name;
					viewControl7.ControlType = "cornerbutton";
					dictionary2["Content"] = ((cornerButton.Content == null) ? "" : cornerButton.Content.ToString());
					dictionary2["CornerRadius"] = cornerButton.CornerRadius.ToString();
					dictionary2["Foreground"] = WebPublicHelper.BrushToJson(cornerButton.Foreground);
					dictionary2["FontFamily"] = GetFontFamily(cornerButton.FontFamily.FamilyNames.Values);
					dictionary2["FontSize"] = cornerButton.FontSize.ToString();
					dictionary2["Blod"] = ((cornerButton.FontWeight == FontWeights.Bold) ? true : false).ToString();
					dictionary2["Background"] = WebPublicHelper.BrushToJson(cornerButton.Background);
					dictionary2["BorderBrush"] = WebPublicHelper.BrushToJson(cornerButton.BorderBrush);
					dictionary2["BorderThickness"] = cornerButton.BorderThickness.Left.ToString();
					dictionary2["Shadow"] = WebPublicHelper.ShadowToJson(cornerButton.OuterShadow, cornerButton.InnerShadow, cornerButton.InnerShadowThickness);
					viewControl7.PropertyList = dictionary2;
					list.Add(viewControl7);
				}
				else if (frameworkElement.GetType() == typeof(PressButton))
				{
					PressButton pressButton = frameworkElement as PressButton;
					ViewControl viewControl8 = new ViewControl();
					viewControl8.Name = pressButton.Name;
					viewControl8.ControlType = "pressbutton";
					dictionary2["Content"] = ((pressButton.Content == null) ? "" : pressButton.Content.ToString());
					dictionary2["CornerRadius"] = pressButton.CornerRadius.ToString();
					dictionary2["Foreground"] = WebPublicHelper.BrushToJson(pressButton.Foreground);
					dictionary2["FontFamily"] = GetFontFamily(pressButton.FontFamily.FamilyNames.Values);
					dictionary2["FontSize"] = pressButton.FontSize.ToString();
					dictionary2["Blod"] = ((pressButton.FontWeight == FontWeights.Bold) ? true : false).ToString();
					dictionary2["Background"] = WebPublicHelper.BrushToJson(pressButton.Background);
					dictionary2["BorderBrush"] = WebPublicHelper.BrushToJson(pressButton.BorderBrush);
					dictionary2["BorderThickness"] = pressButton.BorderThickness.Left.ToString();
					dictionary2["Shadow"] = WebPublicHelper.ShadowToJson(pressButton.OuterShadow, pressButton.InnerShadow, pressButton.InnerShadowThickness);
					viewControl8.PropertyList = dictionary2;
					list.Add(viewControl8);
				}
				else if (frameworkElement.GetType() == typeof(SwitchButton))
				{
					SwitchButton switchButton = frameworkElement as SwitchButton;
					ViewControl viewControl9 = new ViewControl();
					viewControl9.Name = switchButton.Name;
					viewControl9.ControlType = "switchinslide";
					dictionary2["OnText"] = switchButton.OnText;
					dictionary2["OffText"] = switchButton.OffText;
					dictionary2["CornerRadius"] = switchButton.CornerRadius.ToString();
					dictionary2["Foreground"] = WebPublicHelper.BrushToJson(switchButton.Foreground);
					dictionary2["FontFamily"] = GetFontFamily(switchButton.FontFamily.FamilyNames.Values);
					dictionary2["FontSize"] = switchButton.FontSize.ToString();
					dictionary2["Blod"] = ((switchButton.FontWeight == FontWeights.Bold) ? true : false).ToString();
					dictionary2["Background"] = WebPublicHelper.BrushToJson(switchButton.Background);
					dictionary2["Shadow"] = WebPublicHelper.ShadowToJson(switchButton.OuterShadow, switchButton.InnerShadow, switchButton.InnerShadowThickness);
					viewControl9.PropertyList = dictionary2;
					list.Add(viewControl9);
				}
				else if (frameworkElement.GetType() == typeof(SwitchText))
				{
					SwitchText switchText = frameworkElement as SwitchText;
					ViewControl viewControl10 = new ViewControl();
					viewControl10.Name = switchText.Name;
					viewControl10.ControlType = "switchinslide";
					dictionary2["OnText"] = switchText.OnText;
					dictionary2["OffText"] = switchText.OffText;
					dictionary2["Foreground"] = WebPublicHelper.BrushToJson(switchText.Foreground);
					dictionary2["FontFamily"] = GetFontFamily(switchText.FontFamily.FamilyNames.Values);
					dictionary2["FontSize"] = switchText.FontSize.ToString();
					dictionary2["Blod"] = ((switchText.FontWeight == FontWeights.Bold) ? true : false).ToString();
					dictionary2["Background"] = WebPublicHelper.BrushToJson(switchText.Background);
					dictionary2["Shadow"] = WebPublicHelper.ShadowToJson(switchText.OuterShadow, switchText.InnerShadow, switchText.InnerShadowThickness);
					viewControl10.PropertyList = dictionary2;
					list.Add(viewControl10);
				}
				else if (frameworkElement.GetType() == typeof(SwitchInSlide))
				{
					SwitchInSlide switchInSlide = frameworkElement as SwitchInSlide;
					ViewControl viewControl11 = new ViewControl();
					viewControl11.Name = switchInSlide.Name;
					viewControl11.ControlType = "switchinslide";
					dictionary2["OnText"] = switchInSlide.OnText;
					dictionary2["OffText"] = switchInSlide.OffText;
					dictionary2["CornerRadius"] = switchInSlide.CornerRadius.ToString();
					dictionary2["Foreground"] = WebPublicHelper.BrushToJson(switchInSlide.Foreground);
					dictionary2["FontFamily"] = GetFontFamily(switchInSlide.FontFamily.FamilyNames.Values);
					dictionary2["FontSize"] = switchInSlide.FontSize.ToString();
					dictionary2["Blod"] = ((switchInSlide.FontWeight == FontWeights.Bold) ? true : false).ToString();
					dictionary2["Background"] = WebPublicHelper.BrushToJson(switchInSlide.Background);
					dictionary2["Shadow"] = WebPublicHelper.ShadowToJson(switchInSlide.OuterShadow, switchInSlide.InnerShadow, switchInSlide.InnerShadowThickness);
					viewControl11.PropertyList = dictionary2;
					list.Add(viewControl11);
				}
				else if (frameworkElement.GetType() == typeof(SwitchOutSlide))
				{
					SwitchOutSlide switchOutSlide = frameworkElement as SwitchOutSlide;
					ViewControl viewControl12 = new ViewControl();
					viewControl12.Name = switchOutSlide.Name;
					viewControl12.ControlType = "switchinslide";
					dictionary2["OnText"] = switchOutSlide.OnText;
					dictionary2["OffText"] = switchOutSlide.OffText;
					dictionary2["Foreground"] = WebPublicHelper.BrushToJson(switchOutSlide.Foreground);
					dictionary2["FontFamily"] = GetFontFamily(switchOutSlide.FontFamily.FamilyNames.Values);
					dictionary2["FontSize"] = switchOutSlide.FontSize.ToString();
					dictionary2["Blod"] = ((switchOutSlide.FontWeight == FontWeights.Bold) ? true : false).ToString();
					dictionary2["Background"] = WebPublicHelper.BrushToJson(switchOutSlide.Background);
					dictionary2["Shadow"] = WebPublicHelper.ShadowToJson(switchOutSlide.OuterShadow, switchOutSlide.InnerShadow, switchOutSlide.InnerShadowThickness);
					viewControl12.PropertyList = dictionary2;
					list.Add(viewControl12);
				}
				else if (frameworkElement.GetType() == typeof(TabModuleButton))
				{
					TabModuleButton tabModuleButton = frameworkElement as TabModuleButton;
					ViewControl viewControl13 = new ViewControl();
					viewControl13.Name = tabModuleButton.Name;
					viewControl13.ControlType = "tabmodulebutton";
					dictionary2["Content"] = ((tabModuleButton.Content == null) ? "" : tabModuleButton.Content.ToString());
					dictionary2["CornerRadius"] = tabModuleButton.CornerRadius.ToString();
					dictionary2["Foreground"] = WebPublicHelper.BrushToJson(tabModuleButton.Foreground);
					dictionary2["FontFamily"] = GetFontFamily(tabModuleButton.FontFamily.FamilyNames.Values);
					dictionary2["FontSize"] = tabModuleButton.FontSize.ToString();
					dictionary2["Blod"] = ((tabModuleButton.FontWeight == FontWeights.Bold) ? true : false).ToString();
					dictionary2["Background"] = WebPublicHelper.BrushToJson(tabModuleButton.Background);
					dictionary2["BorderBrush"] = WebPublicHelper.BrushToJson(tabModuleButton.BorderBrush);
					dictionary2["BorderThickness"] = tabModuleButton.BorderThickness.Left.ToString();
					dictionary2["Shadow"] = WebPublicHelper.ShadowToJson(tabModuleButton.OuterShadow, tabModuleButton.InnerShadow, tabModuleButton.InnerShadowThickness);
					viewControl13.PropertyList = dictionary2;
					list.Add(viewControl13);
				}
				else if (frameworkElement.GetType() == typeof(PopupButton))
				{
					PopupButton popupButton = frameworkElement as PopupButton;
					ViewControl viewControl14 = new ViewControl();
					viewControl14.Name = popupButton.Name;
					viewControl14.ControlType = "popupbutton";
					dictionary2["Content"] = ((popupButton.Content == null) ? "" : popupButton.Content.ToString());
					dictionary2["CornerRadius"] = popupButton.CornerRadius.ToString();
					dictionary2["Foreground"] = WebPublicHelper.BrushToJson(popupButton.Foreground);
					dictionary2["FontFamily"] = GetFontFamily(popupButton.FontFamily.FamilyNames.Values);
					dictionary2["FontSize"] = popupButton.FontSize.ToString();
					dictionary2["Blod"] = ((popupButton.FontWeight == FontWeights.Bold) ? true : false).ToString();
					dictionary2["Background"] = WebPublicHelper.BrushToJson(popupButton.Background);
					dictionary2["BorderBrush"] = WebPublicHelper.BrushToJson(popupButton.BorderBrush);
					dictionary2["BorderThickness"] = popupButton.BorderThickness.Left.ToString();
					dictionary2["Shadow"] = WebPublicHelper.ShadowToJson(popupButton.OuterShadow, popupButton.InnerShadow, popupButton.InnerShadowThickness);
					viewControl14.PropertyList = dictionary2;
					list.Add(viewControl14);
				}
				else if (frameworkElement.GetType() == typeof(DataTextBox))
				{
					DataTextBox dataTextBox = frameworkElement as DataTextBox;
					ViewControl viewControl15 = new ViewControl();
					viewControl15.Name = dataTextBox.Name;
					viewControl15.ControlType = "datatextbox";
					dictionary2["Foreground"] = WebPublicHelper.BrushToJson(dataTextBox.Foreground);
					dictionary2["FontFamily"] = GetFontFamily(dataTextBox.FontFamily.FamilyNames.Values);
					dictionary2["FontSize"] = dataTextBox.FontSize.ToString();
					dictionary2["Blod"] = ((dataTextBox.FontWeight == FontWeights.Bold) ? true : false).ToString();
					bool flag2 = false;
					if (dataTextBox.TextDecorations != null && dataTextBox.TextDecorations.Count > 0)
					{
						flag2 = dataTextBox.TextDecorations[0].Location.Equals(TextDecorations.Underline[0].Location);
					}
					dictionary2["TextDecorations"] = flag2.ToString();
					dictionary2["Background"] = WebPublicHelper.BrushToJson(dataTextBox.Background);
					dictionary2["BorderBrush"] = WebPublicHelper.BrushToJson(dataTextBox.BorderBrush);
					dictionary2["BorderThickness"] = dataTextBox.BorderThickness.Left.ToString();
					dictionary2["Shadow"] = WebPublicHelper.ShadowToJson(dataTextBox.OuterShadow, dataTextBox.InnerShadow, dataTextBox.InnerShadowThickness);
					viewControl15.PropertyList = dictionary2;
					list.Add(viewControl15);
				}
				else if (frameworkElement.GetType() == typeof(AssociateNumerical))
				{
					AssociateNumerical associateNumerical = frameworkElement as AssociateNumerical;
					ViewControl viewControl16 = new ViewControl();
					viewControl16.Name = associateNumerical.Name;
					viewControl16.ControlType = "associatenumerical";
					dictionary2["Foreground"] = WebPublicHelper.BrushToJson(associateNumerical.Foreground);
					dictionary2["FontFamily"] = GetFontFamily(associateNumerical.FontFamily.FamilyNames.Values);
					dictionary2["FontSize"] = associateNumerical.FontSize.ToString();
					dictionary2["Blod"] = ((associateNumerical.FontWeight == FontWeights.Bold) ? true : false).ToString();
					dictionary2["Background"] = WebPublicHelper.BrushToJson(associateNumerical.Background);
					bool flag3 = false;
					if (associateNumerical.TextDecorations != null && associateNumerical.TextDecorations.Count > 0)
					{
						flag3 = associateNumerical.TextDecorations[0].Location.Equals(TextDecorations.Underline[0].Location);
					}
					dictionary2["TextDecorations"] = flag3.ToString();
					dictionary2["BorderBrush"] = WebPublicHelper.BrushToJson(associateNumerical.GlobalBorderBrush);
					dictionary2["BorderThickness"] = associateNumerical.GlobalBorderThickness.Left.ToString();
					dictionary2["Shadow"] = WebPublicHelper.ShadowToJson(associateNumerical.OuterShadow, associateNumerical.InnerShadow, associateNumerical.InnerShadowThickness);
					viewControl16.PropertyList = dictionary2;
					list.Add(viewControl16);
				}
				else if (frameworkElement.GetType() == typeof(DataTextBlock))
				{
					DataTextBlock dataTextBlock = frameworkElement as DataTextBlock;
					ViewControl viewControl17 = new ViewControl();
					viewControl17.Name = dataTextBlock.Name;
					viewControl17.ControlType = "datatextblock";
					dictionary2["Foreground"] = WebPublicHelper.BrushToJson(dataTextBlock.Foreground);
					dictionary2["FontFamily"] = GetFontFamily(dataTextBlock.FontFamily.FamilyNames.Values);
					dictionary2["FontSize"] = dataTextBlock.FontSize.ToString();
					dictionary2["Blod"] = ((dataTextBlock.FontWeight == FontWeights.Bold) ? true : false).ToString();
					bool flag4 = false;
					if (dataTextBlock.TextDecorations != null && dataTextBlock.TextDecorations.Count > 0)
					{
						flag4 = dataTextBlock.TextDecorations[0].Location.Equals(TextDecorations.Underline[0].Location);
					}
					dictionary2["TextDecorations"] = flag4.ToString();
					dictionary2["Background"] = WebPublicHelper.BrushToJson(dataTextBlock.Background);
					dictionary2["BorderBrush"] = WebPublicHelper.BrushToJson(dataTextBlock.BorderBrush);
					dictionary2["BorderThickness"] = dataTextBlock.BorderThickness.Left.ToString();
					dictionary2["Shadow"] = WebPublicHelper.ShadowToJson(dataTextBlock.OuterShadow, dataTextBlock.InnerShadow, dataTextBlock.InnerShadowThickness);
					viewControl17.PropertyList = dictionary2;
					list.Add(viewControl17);
				}
				else if (frameworkElement.GetType() == typeof(RWTextBox))
				{
					RWTextBox rWTextBox = frameworkElement as RWTextBox;
					ViewControl viewControl18 = new ViewControl();
					viewControl18.Name = rWTextBox.Name;
					viewControl18.ControlType = "rwtextbox";
					dictionary2["Foreground"] = WebPublicHelper.BrushToJson(rWTextBox.Foreground);
					dictionary2["FontFamily"] = GetFontFamily(rWTextBox.FontFamily.FamilyNames.Values);
					dictionary2["FontSize"] = rWTextBox.FontSize.ToString();
					dictionary2["Blod"] = ((rWTextBox.FontWeight == FontWeights.Bold) ? true : false).ToString();
					bool flag5 = false;
					if (rWTextBox.TextDecorations != null && rWTextBox.TextDecorations.Count > 0)
					{
						flag5 = rWTextBox.TextDecorations[0].Location.Equals(TextDecorations.Underline[0].Location);
					}
					dictionary2["TextDecorations"] = flag5.ToString();
					dictionary2["Background"] = WebPublicHelper.BrushToJson(rWTextBox.Background);
					dictionary2["BorderBrush"] = WebPublicHelper.BrushToJson(rWTextBox.BorderBrush);
					dictionary2["BorderThickness"] = rWTextBox.BorderThickness.Left.ToString();
					dictionary2["Shadow"] = WebPublicHelper.ShadowToJson(rWTextBox.OuterShadow, rWTextBox.InnerShadow, rWTextBox.InnerShadowThickness);
					viewControl18.PropertyList = dictionary2;
					list.Add(viewControl18);
				}
				else if (frameworkElement.GetType() == typeof(EllipseLamp))
				{
					EllipseLamp ellipseLamp = frameworkElement as EllipseLamp;
					ViewControl viewControl19 = new ViewControl();
					viewControl19.Name = ellipseLamp.Name;
					viewControl19.ControlType = "ellipselamp";
					dictionary2["Fill"] = ellipseLamp.Fill.ToString();
					dictionary2["StrokeThickness"] = ellipseLamp.StrokeThickness.ToString();
					dictionary2["Stroke"] = ellipseLamp.Stroke.ToString();
					dictionary2["Shadow"] = WebPublicHelper.ShadowToJson(ellipseLamp.OuterShadow, ellipseLamp.InnerShadow, ellipseLamp.InnerShadowThickness);
					viewControl19.PropertyList = dictionary2;
					list.Add(viewControl19);
				}
				else if (frameworkElement.GetType() == typeof(CommonLamp))
				{
					CommonLamp commonLamp = frameworkElement as CommonLamp;
					ViewControl viewControl20 = new ViewControl();
					viewControl20.Name = commonLamp.Name;
					viewControl20.ControlType = "commonlamp";
					dictionary2["Fill"] = commonLamp.Fill.ToString();
					dictionary2["StrokeThickness"] = commonLamp.StrokeThickness.ToString();
					dictionary2["Stroke"] = commonLamp.Stroke.ToString();
					dictionary2["CornerRadius"] = commonLamp.CornerRadius.ToString();
					dictionary2["Shadow"] = WebPublicHelper.ShadowToJson(commonLamp.OuterShadow, commonLamp.InnerShadow, commonLamp.InnerShadowThickness);
					viewControl20.PropertyList = dictionary2;
					list.Add(viewControl20);
				}
				else if (frameworkElement.GetType() == typeof(DynamicText))
				{
					DynamicText dynamicText = frameworkElement as DynamicText;
					ViewControl viewControl21 = new ViewControl();
					viewControl21.Name = dynamicText.Name;
					viewControl21.ControlType = "dynamictext";
					dictionary2["Foreground"] = dynamicText.Foreground.ToString();
					dictionary2["FontFamily"] = GetFontFamily(dynamicText.FontFamily.FamilyNames.Values);
					dictionary2["FontSize"] = dynamicText.FontSize.ToString();
					dictionary2["Blod"] = ((dynamicText.FontWeight == FontWeights.Bold) ? true : false).ToString();
					bool flag6 = false;
					if (dynamicText.TextDecorations != null && dynamicText.TextDecorations.Count > 0)
					{
						flag6 = dynamicText.TextDecorations[0].Location.Equals(TextDecorations.Underline[0].Location);
					}
					dictionary2["TextDecorations"] = flag6.ToString();
					dictionary2["BorderBrush"] = dynamicText.BorderBrush.ToString();
					viewControl21.PropertyList = dictionary2;
					list.Add(viewControl21);
				}
				else if (frameworkElement.GetType() == typeof(StaticImage))
				{
					StaticImage staticImage = frameworkElement as StaticImage;
					ViewControl viewControl22 = new ViewControl();
					viewControl22.Name = staticImage.Name;
					viewControl22.ControlType = "staticimage";
					dictionary2["Source"] = null;
					_ = ImageList.Count;
					_ = 4;
					if (ImageList != null && staticImage.Source != null)
					{
						string s2 = staticImage.Source.ToString();
						ImageInfo imageInfo2 = ImageList.SingleOrDefault((ImageInfo l) => l.Uri == s2);
						if (imageInfo2 != null)
						{
							dictionary2["Source"] = imageInfo2.FileName;
						}
					}
					viewControl22.PropertyList = dictionary2;
					list.Add(viewControl22);
				}
				else if (frameworkElement.GetType() == typeof(SYCMediaPlayer))
				{
					SYCMediaPlayer sYCMediaPlayer = frameworkElement as SYCMediaPlayer;
					ViewControl viewControl23 = new ViewControl();
					viewControl23.Name = sYCMediaPlayer.Name;
					viewControl23.ControlType = "mediaplayer";
					dictionary2["Source"] = null;
					if (MediaList != null && sYCMediaPlayer.Tag != null)
					{
						string s3 = sYCMediaPlayer.Tag.ToString();
						MediaInfo mediaInfo = MediaList.SingleOrDefault((MediaInfo l) => l.MediaName == s3);
						if (mediaInfo != null)
						{
							dictionary2["Source"] = mediaInfo.FileName;
						}
					}
					viewControl23.PropertyList = dictionary2;
					list.Add(viewControl23);
				}
				else if (frameworkElement.GetType() == typeof(ParameterReport))
				{
					ParameterReport parameterReport = frameworkElement as ParameterReport;
					ViewControl viewControl24 = new ViewControl();
					viewControl24.Name = parameterReport.Name;
					viewControl24.ControlType = "parameterreport";
					viewControl24.PropertyList = dictionary2;
					list.Add(viewControl24);
				}
				else if (frameworkElement.GetType() == typeof(TDView))
				{
					TDView tDView = frameworkElement as TDView;
					ViewControl viewControl25 = new ViewControl();
					viewControl25.Name = tDView.Name;
					viewControl25.ControlType = "tdview";
					viewControl25.PropertyList = dictionary2;
					list.Add(viewControl25);
				}
				else if (frameworkElement.GetType() == typeof(PieChart))
				{
					PieChart pieChart = frameworkElement as PieChart;
					ViewControl viewControl26 = new ViewControl();
					viewControl26.Name = pieChart.Name;
					viewControl26.ControlType = "piechart";
					viewControl26.PropertyList = dictionary2;
					list.Add(viewControl26);
				}
				else if (frameworkElement.GetType() == typeof(DashBoardChart))
				{
					DashBoardChart dashBoardChart = frameworkElement as DashBoardChart;
					ViewControl viewControl27 = new ViewControl();
					viewControl27.Name = dashBoardChart.Name;
					viewControl27.ControlType = "dashboardchart";
					viewControl27.PropertyList = dictionary2;
					list.Add(viewControl27);
				}
				else if (frameworkElement.GetType() == typeof(LineChart))
				{
					LineChart lineChart = frameworkElement as LineChart;
					ViewControl viewControl28 = new ViewControl();
					viewControl28.Name = lineChart.Name;
					viewControl28.ControlType = "linechart";
					viewControl28.PropertyList = dictionary2;
					list.Add(viewControl28);
				}
				else if (frameworkElement.GetType() == typeof(BarChart))
				{
					BarChart barChart = frameworkElement as BarChart;
					ViewControl viewControl29 = new ViewControl();
					viewControl29.Name = barChart.Name;
					viewControl29.ControlType = "barchart";
					viewControl29.PropertyList = dictionary2;
					list.Add(viewControl29);
				}
				else if (frameworkElement.GetType() == typeof(LineBarChart))
				{
					LineBarChart lineBarChart = frameworkElement as LineBarChart;
					ViewControl viewControl30 = new ViewControl();
					viewControl30.Name = lineBarChart.Name;
					viewControl30.ControlType = "linebarchart";
					viewControl30.PropertyList = dictionary2;
					list.Add(viewControl30);
				}
				else if (frameworkElement.GetType() == typeof(AlarmUserControl))
				{
					AlarmUserControl alarmUserControl = frameworkElement as AlarmUserControl;
					ViewControl viewControl31 = new ViewControl();
					viewControl31.Name = alarmUserControl.Name;
					viewControl31.ControlType = "alarmusercontrol";
					viewControl31.PropertyList = dictionary2;
					dictionary2["WraperBorderBrush"] = WebPublicHelper.BrushToJson(alarmUserControl.WraperBorderBrush);
					dictionary2["WraperBorderThickness"] = alarmUserControl.WraperBorderThickness.Left.ToString();
					bool flag7 = false;
					if (alarmUserControl.TextDecorations != null && alarmUserControl.TextDecorations.Count > 0)
					{
						flag7 = alarmUserControl.TextDecorations[0].Location.Equals(TextDecorations.Underline[0].Location);
					}
					dictionary2["Blod"] = ((alarmUserControl.FontWeight == FontWeights.Bold) ? true : false).ToString();
					dictionary2["TextDecorations"] = flag7.ToString();
					dictionary2["WraperCornerRadius"] = alarmUserControl.WraperCornerRadius.ToString();
					dictionary2["OutWraperCornerRadius"] = alarmUserControl.WraperCornerRadius.ToString();
					dictionary2["WraperBackground"] = WebPublicHelper.BrushToJson(alarmUserControl.WraperBackground);
					dictionary2["ItemBackground"] = WebPublicHelper.BrushToJson(alarmUserControl.ItemBackground);
					dictionary2["Foreground"] = WebPublicHelper.BrushToJson(alarmUserControl.Foreground);
					dictionary2["HeaderFontSize"] = alarmUserControl.HeaderFontSize.ToString();
					dictionary2["FontSize"] = alarmUserControl.FontSize.ToString();
					dictionary2["FontFamily"] = GetFontFamily(alarmUserControl.FontFamily.FamilyNames.Values);
					dictionary2["HeaderFontFamily"] = GetFontFamily(alarmUserControl.HeaderFontFamily.FamilyNames.Values);
					dictionary2["HeaderBlod"] = ((alarmUserControl.HeaderFontWeight == FontWeights.Bold) ? true : false).ToString();
					dictionary2["HeaderForeground"] = WebPublicHelper.BrushToJson(alarmUserControl.HeaderForeground);
					bool flag8 = false;
					if (alarmUserControl.HeaderTextDecorations != null && alarmUserControl.HeaderTextDecorations.Count > 0)
					{
						flag8 = alarmUserControl.HeaderTextDecorations[0].Location.Equals(TextDecorations.Underline[0].Location);
					}
					dictionary2["HeaderTextDecorations"] = flag8.ToString();
					list.Add(viewControl31);
				}
				else if (frameworkElement.GetType() == typeof(QueryButton))
				{
					QueryButton queryButton = frameworkElement as QueryButton;
					ViewControl viewControl32 = new ViewControl();
					viewControl32.Name = queryButton.Name;
					viewControl32.ControlType = "querybutton";
					dictionary2["Content"] = ((queryButton.Content == null) ? "" : queryButton.Content.ToString());
					dictionary2["CornerRadius"] = queryButton.CornerRadius.ToString();
					dictionary2["Foreground"] = WebPublicHelper.BrushToJson(queryButton.Foreground);
					dictionary2["FontFamily"] = GetFontFamily(queryButton.FontFamily.FamilyNames.Values);
					dictionary2["FontSize"] = queryButton.FontSize.ToString();
					dictionary2["Blod"] = ((queryButton.FontWeight == FontWeights.Bold) ? true : false).ToString();
					dictionary2["Background"] = WebPublicHelper.BrushToJson(queryButton.Background);
					dictionary2["BorderBrush"] = WebPublicHelper.BrushToJson(queryButton.BorderBrush);
					dictionary2["BorderThickness"] = queryButton.BorderThickness.Left.ToString();
					dictionary2["Shadow"] = WebPublicHelper.ShadowToJson(queryButton.OuterShadow, queryButton.InnerShadow, queryButton.InnerShadowThickness);
					viewControl32.PropertyList = dictionary2;
					list.Add(viewControl32);
				}
				else if (frameworkElement.GetType() == typeof(OutputButton))
				{
					OutputButton outputButton = frameworkElement as OutputButton;
					ViewControl viewControl33 = new ViewControl();
					viewControl33.Name = outputButton.Name;
					viewControl33.ControlType = "outputbutton";
					dictionary2["Content"] = ((outputButton.Content == null) ? "" : outputButton.Content.ToString());
					dictionary2["CornerRadius"] = outputButton.CornerRadius.ToString();
					dictionary2["Foreground"] = WebPublicHelper.BrushToJson(outputButton.Foreground);
					dictionary2["FontFamily"] = GetFontFamily(outputButton.FontFamily.FamilyNames.Values);
					dictionary2["FontSize"] = outputButton.FontSize.ToString();
					dictionary2["Blod"] = ((outputButton.FontWeight == FontWeights.Bold) ? true : false).ToString();
					dictionary2["Background"] = WebPublicHelper.BrushToJson(outputButton.Background);
					dictionary2["BorderBrush"] = WebPublicHelper.BrushToJson(outputButton.BorderBrush);
					dictionary2["BorderThickness"] = outputButton.BorderThickness.Left.ToString();
					dictionary2["Shadow"] = WebPublicHelper.ShadowToJson(outputButton.OuterShadow, outputButton.InnerShadow, outputButton.InnerShadowThickness);
					viewControl33.PropertyList = dictionary2;
					list.Add(viewControl33);
				}
				else if (frameworkElement.GetType() == typeof(PrintingButton))
				{
					PrintingButton printingButton = frameworkElement as PrintingButton;
					ViewControl viewControl34 = new ViewControl();
					viewControl34.Name = printingButton.Name;
					viewControl34.ControlType = "printingbutton";
					dictionary2["Content"] = ((printingButton.Content == null) ? "" : printingButton.Content.ToString());
					dictionary2["CornerRadius"] = printingButton.CornerRadius.ToString();
					dictionary2["Foreground"] = WebPublicHelper.BrushToJson(printingButton.Foreground);
					dictionary2["FontFamily"] = GetFontFamily(printingButton.FontFamily.FamilyNames.Values);
					dictionary2["FontSize"] = printingButton.FontSize.ToString();
					dictionary2["Blod"] = ((printingButton.FontWeight == FontWeights.Bold) ? true : false).ToString();
					dictionary2["Background"] = WebPublicHelper.BrushToJson(printingButton.Background);
					dictionary2["BorderBrush"] = WebPublicHelper.BrushToJson(printingButton.BorderBrush);
					dictionary2["BorderThickness"] = printingButton.BorderThickness.Left.ToString();
					viewControl34.PropertyList = dictionary2;
					list.Add(viewControl34);
				}
				else if (frameworkElement.GetType() == typeof(ShadowComboxBox))
				{
					ShadowComboxBox shadowComboxBox = frameworkElement as ShadowComboxBox;
					ViewControl viewControl35 = new ViewControl();
					viewControl35.Name = shadowComboxBox.Name;
					viewControl35.ControlType = "combobox";
					viewControl35.PropertyList = dictionary2;
					dictionary2["Background"] = WebPublicHelper.BrushToJson(shadowComboxBox.Background);
					dictionary2["Foreground"] = WebPublicHelper.BrushToJson(shadowComboxBox.Foreground);
					dictionary2["BorderBrush"] = WebPublicHelper.BrushToJson(shadowComboxBox.BorderBrush);
					dictionary2["BorderThickness"] = shadowComboxBox.BorderThickness.Left.ToString();
					dictionary2["Shadow"] = WebPublicHelper.ShadowToJson(shadowComboxBox.OuterShadow, shadowComboxBox.InnerShadow, shadowComboxBox.InnerShadowThickness);
					dictionary2["FontFamily"] = GetFontFamily(shadowComboxBox.FontFamily.FamilyNames.Values);
					dictionary2["FontSize"] = shadowComboxBox.FontSize.ToString();
					dictionary2["Blod"] = ((shadowComboxBox.FontWeight == FontWeights.Bold) ? true : false).ToString();
					dictionary2["Shadow"] = WebPublicHelper.ShadowToJson(shadowComboxBox.OuterShadow, shadowComboxBox.InnerShadow, shadowComboxBox.InnerShadowThickness);
					list.Add(viewControl35);
				}
				else if (frameworkElement.GetType() == typeof(AssociateDateTimePicker))
				{
					AssociateDateTimePicker associateDateTimePicker = frameworkElement as AssociateDateTimePicker;
					ViewControl viewControl36 = new ViewControl();
					viewControl36.Name = associateDateTimePicker.Name;
					viewControl36.ControlType = "associatedatetimepicker";
					viewControl36.PropertyList = dictionary2;
					dictionary2["Foreground"] = WebPublicHelper.BrushToJson(associateDateTimePicker.Foreground);
					dictionary2["FontFamily"] = GetFontFamily(associateDateTimePicker.FontFamily.FamilyNames.Values);
					dictionary2["FontSize"] = associateDateTimePicker.FontSize.ToString();
					dictionary2["Blod"] = ((associateDateTimePicker.FontWeight == FontWeights.Bold) ? true : false).ToString();
					bool flag9 = false;
					if (associateDateTimePicker.TextDecorations != null && associateDateTimePicker.TextDecorations.Count > 0)
					{
						flag9 = associateDateTimePicker.TextDecorations[0].Location.Equals(TextDecorations.Underline[0].Location);
					}
					dictionary2["TextDecorations"] = flag9.ToString();
					dictionary2["Background"] = WebPublicHelper.BrushToJson(associateDateTimePicker.Background);
					dictionary2["BorderBrush"] = WebPublicHelper.BrushToJson(associateDateTimePicker.BorderBrush);
					dictionary2["BorderThickness"] = associateDateTimePicker.BorderThickness.Left.ToString();
					dictionary2["Shadow"] = WebPublicHelper.ShadowToJson(associateDateTimePicker.OuterShadow, associateDateTimePicker.InnerShadow, associateDateTimePicker.InnerShadowThickness);
					list.Add(viewControl36);
				}
				else if (frameworkElement.GetType() == typeof(TextImport))
				{
					TextImport textImport = frameworkElement as TextImport;
					ViewControl viewControl37 = new ViewControl();
					viewControl37.Name = textImport.Name;
					viewControl37.ControlType = "textimport";
					viewControl37.PropertyList = dictionary2;
					dictionary2["Foreground"] = WebPublicHelper.BrushToJson(textImport.Foreground);
					dictionary2["FontFamily"] = GetFontFamily(textImport.FontFamily.FamilyNames.Values);
					dictionary2["FontSize"] = textImport.FontSize.ToString();
					dictionary2["Blod"] = ((textImport.FontWeight == FontWeights.Bold) ? true : false).ToString();
					dictionary2["Background"] = WebPublicHelper.BrushToJson(textImport.Background);
					dictionary2["BorderBrush"] = WebPublicHelper.BrushToJson(textImport.BorderBrush);
					dictionary2["BorderThickness"] = textImport.BorderThickness.Left.ToString();
					dictionary2["Shadow"] = WebPublicHelper.ShadowToJson(textImport.OuterShadow, textImport.InnerShadow, textImport.InnerShadowThickness);
					bool flag10 = false;
					if (textImport.TextDecorations != null && textImport.TextDecorations.Count > 0)
					{
						flag10 = textImport.TextDecorations[0].Location.Equals(TextDecorations.Underline[0].Location);
					}
					dictionary2["TextDecorations"] = flag10.ToString();
					list.Add(viewControl37);
				}
				else if (frameworkElement is ProductFlowWraper || frameworkElement is MovableProductFlowWraper)
				{
					ProductFlowWraper productFlowWraper = frameworkElement as ProductFlowWraper;
					ViewControl viewControl38 = new ViewControl();
					viewControl38.Name = productFlowWraper.Name;
					viewControl38.ControlType = "productflow";
					viewControl38.PropertyList = dictionary2;
					dictionary2["Fill"] = WebPublicHelper.BrushToJson(productFlowWraper.Fill);
					dictionary2["Stroke"] = WebPublicHelper.BrushToJson(productFlowWraper.Stroke);
					dictionary2["StrokeThickness"] = productFlowWraper.StrokeThickness.ToString();
					dictionary2["StrokeDashArray"] = productFlowWraper.StrokeDashArray.ToString();
					dictionary2["Shadow"] = WebPublicHelper.ShadowToJson(productFlowWraper.OuterShadow, productFlowWraper.InnerShadow, productFlowWraper.InnerShadowThickness);
					list.Add(viewControl38);
				}
				else if (frameworkElement is FlowPipe)
				{
					FlowPipe flowPipe = frameworkElement as FlowPipe;
					ViewControl viewControl39 = new ViewControl();
					viewControl39.Name = flowPipe.Name;
					viewControl39.ControlType = "flowpipe";
					viewControl39.PropertyList = dictionary2;
					dictionary2["LineStroke"] = WebPublicHelper.BrushToJson(flowPipe.LineStroke);
					dictionary2["LineStrokeDashArray"] = flowPipe.LineStrokeDashArray.ToString();
					dictionary2["FlowSpeed"] = ((int)flowPipe.FlowSpeed).ToString();
					dictionary2["Fill"] = WebPublicHelper.BrushToJson(flowPipe.Fill);
					dictionary2["Shadow"] = WebPublicHelper.ShadowToJson(flowPipe.OuterShadow, flowPipe.InnerShadow, flowPipe.InnerShadowThickness);
					list.Add(viewControl39);
				}
				else if (frameworkElement is FlowPipe)
				{
					FlowPipe flowPipe2 = frameworkElement as FlowPipe;
					ViewControl viewControl40 = new ViewControl();
					viewControl40.Name = flowPipe2.Name;
					viewControl40.ControlType = "flowpipe";
					viewControl40.PropertyList = dictionary2;
					dictionary2["LineStroke"] = WebPublicHelper.BrushToJson(flowPipe2.LineStroke);
					dictionary2["LineStrokeDashArray"] = flowPipe2.LineStrokeDashArray.ToString();
					dictionary2["FlowSpeed"] = ((int)flowPipe2.FlowSpeed).ToString();
					dictionary2["Fill"] = WebPublicHelper.BrushToJson(flowPipe2.Fill);
					dictionary2["Shadow"] = WebPublicHelper.ShadowToJson(flowPipe2.OuterShadow, flowPipe2.InnerShadow, flowPipe2.InnerShadowThickness);
					list.Add(viewControl40);
				}
				else if (frameworkElement is Tank)
				{
					Tank tank = frameworkElement as Tank;
					ViewControl viewControl41 = new ViewControl();
					viewControl41.Name = tank.Name;
					viewControl41.ControlType = "tank";
					viewControl41.PropertyList = dictionary2;
					dictionary2["TankText"] = tank.TankText;
					dictionary2["TankTextFontSize"] = tank.TankTextFontSize.ToString();
					dictionary2["TankTextForeground"] = WebPublicHelper.BrushToJson(tank.TankTextForeground);
					dictionary2["TankWallFill"] = WebPublicHelper.BrushToJson(tank.TankWallFill);
					dictionary2["Fill"] = WebPublicHelper.BrushToJson(tank.Fill);
					dictionary2["LiquidFill"] = WebPublicHelper.BrushToJson(tank.LiquidFill);
					dictionary2["CornerRadius"] = tank.CornerRadius.ToString();
					dictionary2["TankWall"] = tank.TankWall.ToString();
					dictionary2["TankOrientation"] = tank.TankOrientation.ToString();
					dictionary2["TankLiquidHeight"] = tank.TankLiquidHeight.ToString();
					dictionary2["TankLiquidMin"] = tank.TankLiquidMin.ToString();
					dictionary2["TankLiquidMax"] = tank.TankLiquidMax.ToString();
					dictionary2["Shadow"] = WebPublicHelper.ShadowToJson(tank.OuterShadow, tank.InnerShadow, tank.InnerShadowThickness);
					list.Add(viewControl41);
				}
				else if (frameworkElement is MatrixGridSet)
				{
					MatrixGridSet matrixGridSet = frameworkElement as MatrixGridSet;
					ViewControl viewControl42 = new ViewControl();
					viewControl42.Name = matrixGridSet.Name;
					viewControl42.ControlType = "matrixgridset";
					viewControl42.PropertyList = dictionary2;
					dictionary2["FontFamily"] = GetFontFamily(matrixGridSet.FontFamily.FamilyNames.Values);
					dictionary2["IsBlod"] = ((matrixGridSet.FontWeight == FontWeights.Bold) ? true : false).ToString();
					bool flag11 = false;
					if (matrixGridSet.TextDecorations != null && matrixGridSet.TextDecorations.Count > 0)
					{
						flag11 = matrixGridSet.TextDecorations[0].Location.Equals(TextDecorations.Underline[0].Location);
					}
					dictionary2["TextDecorations"] = flag11.ToString();
					dictionary2["FontSize"] = matrixGridSet.FontSize.ToString();
					dictionary2["Foreground"] = WebPublicHelper.BrushToJson(matrixGridSet.Foreground);
					dictionary2["Background"] = WebPublicHelper.BrushToJson(matrixGridSet.CellFill);
					dictionary2["BorderThickness"] = matrixGridSet.BorderThickness.Left.ToString();
					dictionary2["BorderBrush"] = WebPublicHelper.BrushToJson(matrixGridSet.BorderBrush);
					dictionary2["AdjustmentValue"] = matrixGridSet.AdjustmentValue.ToString();
					dictionary2["SpaceRowHeight"] = matrixGridSet.SpaceRowHeight.ToString();
					dictionary2["SpaceColumnWidth"] = matrixGridSet.SpaceColumnWidth.ToString();
					dictionary2["Shadow"] = WebPublicHelper.ShadowToJson(matrixGridSet.OuterShadow, matrixGridSet.InnerShadow, matrixGridSet.InnerShadowThickness);
					list.Add(viewControl42);
				}
				else if (frameworkElement is MatrixGrid)
				{
					MatrixGrid matrixGrid = frameworkElement as MatrixGrid;
					ViewControl viewControl43 = new ViewControl();
					viewControl43.Name = matrixGrid.Name;
					viewControl43.ControlType = "matrixgrid";
					viewControl43.PropertyList = dictionary2;
					dictionary2["FontFamily"] = GetFontFamily(matrixGrid.FontFamily.FamilyNames.Values);
					dictionary2["IsBlod"] = ((matrixGrid.FontWeight == FontWeights.Bold) ? true : false).ToString();
					bool flag12 = false;
					if (matrixGrid.TextDecorations != null && matrixGrid.TextDecorations.Count > 0)
					{
						flag12 = matrixGrid.TextDecorations[0].Location.Equals(TextDecorations.Underline[0].Location);
					}
					dictionary2["TextDecorations"] = flag12.ToString();
					dictionary2["FontSize"] = matrixGrid.FontSize.ToString();
					dictionary2["Foreground"] = WebPublicHelper.BrushToJson(matrixGrid.Foreground);
					dictionary2["Background"] = WebPublicHelper.BrushToJson(matrixGrid.CellFill);
					dictionary2["BorderThickness"] = matrixGrid.BorderThickness.Left.ToString();
					dictionary2["BorderBrush"] = WebPublicHelper.BrushToJson(matrixGrid.BorderBrush);
					dictionary2["AdjustmentValue"] = matrixGrid.AdjustmentValue.ToString();
					dictionary2["SpaceRowHeight"] = matrixGrid.SpaceRowHeight.ToString();
					dictionary2["SpaceColumnWidth"] = matrixGrid.SpaceColumnWidth.ToString();
					dictionary2["Shadow"] = WebPublicHelper.ShadowToJson(matrixGrid.OuterShadow, matrixGrid.InnerShadow, matrixGrid.InnerShadowThickness);
					list.Add(viewControl43);
				}
			}
			viewControl.ControlList = list;
			viewJson.Controls = viewControl;
			ViewData viewData = new ViewData();
			viewData.DataAnimationList = DataAnimationList;
			viewData.DataStatusTextColorEffectAnimationList = DataStatusTextColorEffectAnimationList;
			viewData.InputDataList = InputDataList;
			viewData.RWDataList = RWDataList;
			viewData.CommonButtonGroupList = CommonButtonGroupList;
			viewData.CommonButtonList = CommonButtonList;
			viewData.PressButtonList = PressButtonList;
			viewData.TabModuleButtonParaList = TabModuleButtonParaList;
			viewData.TabModuleButtonList = TabModuleButtonList;
			viewData.PopupButtonList = PopupButtonList;
			viewData.SwitchList = SwitchList;
			viewData.StatusAnimationList = StatusAnimationList;
			viewData.TextAnimationList = TextAnimationList;
			viewData.ImageAnimationList = ImageAnimationList;
			viewData.ElementList = ElementList;
			viewData.EventScriptList = EventScriptList;
			viewData.ParameterReportItemtList = ParameterReportItemtList;
			List<TDDesignerItem> list2 = CopyHelper.DeepCopyByBin(TDDesignerItemList);
			foreach (TDDesignerItem item5 in list2)
			{
				item5.xModelTreeList = new List<xModelTreeItem>();
			}
			viewData.TDDesignerItemList = list2;
			foreach (PieChartElement pieChartItem in PieChartItemList)
			{
				JToken jToken = PackHelper.MakeJsonFrom(pieChartItem, ignoreThrowupInnerChangedAttribute: true);
				bool flag13 = AnalogDataHelper.IsTime(pieChartItem);
				Task<IDataView> task = AnalogDataHelper.GenData(pieChartItem.IsUseVariables2 ? pieChartItem.Variables2 : pieChartItem.Variables, flag13 ? XAxisSettings.Time : XAxisSettings.Variable);
				Task.WaitAll(task);
				JObject jObject = MakeChangeHelper.MakeChanges(task.Result, pieChartItem, null, pieChartItem.Variables);
				if (AnalogDataHelper.IsTime(pieChartItem))
				{
					DateTime now = DateTime.Now;
					jObject["XData"] = JArray.FromObject((from x in Enumerable.Range(0, pieChartItem.Variables.Count)
						select now.AddSeconds(-x) into x
						select x.ToString("yyyy-MM-dd")).ToArray());
				}
				else
				{
					jObject["XData"] = JArray.FromObject(pieChartItem.Variables.Select((PieVariable x) => x.DimensionName).ToArray());
				}
				jToken["Datas"] = jObject;
				Dictionary<string, object> dictionary3 = new Dictionary<string, object>
				{
					{ "name", pieChartItem.ElementName },
					{ "variable", pieChartItem.Variables },
					{
						"option",
						jToken.ToString()
					}
				};
				if (pieChartItem.IsUseVariables2)
				{
					dictionary3["variable2"] = pieChartItem.Variables2;
				}
				viewData.PieChartItemList.Add(dictionary3);
			}
			foreach (DashboardChartElement dashBoardChartItem in DashBoardChartItemList)
			{
				JToken jToken2 = PackHelper.MakeJsonFrom(dashBoardChartItem, ignoreThrowupInnerChangedAttribute: true);
				jToken2["IsTime"] = false;
				jToken2["Datas"] = JArray.FromObject(DataView.FromBucket(new DataBucket { ["var"] = new Dictionary<StringValue, StringValue> { ["var"] = 1 } }));
				Dictionary<string, object> item = new Dictionary<string, object>
				{
					{ "name", dashBoardChartItem.ElementName },
					{ "variable", dashBoardChartItem.Variables },
					{
						"option",
						jToken2.ToString()
					}
				};
				viewData.DashBoardChartItemList.Add(item);
			}
			foreach (LineChartElement lineChartItem in LineChartItemList)
			{
				JToken jToken3 = PackHelper.MakeJsonFrom(lineChartItem, ignoreThrowupInnerChangedAttribute: true);
				JObject jObject2 = MakeChangeHelper.MakeChanges(AnalogDataHelper.GenData<LineChartElement, LineVariable, Guid>(lineChartItem), lineChartItem, lineChartItem.AuxiliaryLines, lineChartItem.Variables);
				if (AnalogDataHelper.IsTime(lineChartItem))
				{
					DateTime now2 = DateTime.Now;
					jObject2["XData"] = JArray.FromObject((from x in Enumerable.Range(0, lineChartItem.Variables.Count)
						select now2.AddSeconds(-x) into x
						select x.ToString("yyyy-MM-dd")).ToArray());
				}
				else
				{
					jObject2["XData"] = JArray.FromObject(lineChartItem.Variables.Select((LineVariable x) => x.DimensionName).ToArray());
				}
				if (AnalogDataHelper.IsOrigin(lineChartItem))
				{
					jToken3["IsOrigin"] = true;
				}
				jToken3["Datas"] = jObject2;
				jToken3["IsTime"] = AnalogDataHelper.IsTime(lineChartItem);
				Dictionary<string, object> item2 = new Dictionary<string, object>
				{
					{ "name", lineChartItem.ElementName },
					{ "variable", lineChartItem.Variables },
					{
						"option",
						jToken3.ToString()
					}
				};
				viewData.LineChartItemList.Add(item2);
			}
			foreach (BarChartElement barChartItem in BarChartItemList)
			{
				JToken jToken4 = PackHelper.MakeJsonFrom(barChartItem, ignoreThrowupInnerChangedAttribute: true);
				JObject jObject3 = MakeChangeHelper.MakeChanges(AnalogDataHelper.GenData<BarChartElement, BarVariable, Guid>(barChartItem), barChartItem, barChartItem.AuxiliaryLines, barChartItem.Variables);
				if (AnalogDataHelper.IsTime(barChartItem))
				{
					DateTime now3 = DateTime.Now;
					jObject3["XData"] = JArray.FromObject((from x in Enumerable.Range(0, barChartItem.Variables.Count)
						select now3.AddSeconds(-x) into x
						select x.ToString("yyyy-MM-dd")).ToArray());
				}
				else
				{
					jObject3["XData"] = JArray.FromObject(barChartItem.Variables.Select((BarVariable x) => x.DimensionName).ToArray());
				}
				if (AnalogDataHelper.IsOrigin(barChartItem))
				{
					jToken4["IsOrigin"] = true;
				}
				jToken4["Datas"] = jObject3;
				jToken4["IsTime"] = AnalogDataHelper.IsTime(barChartItem);
				Dictionary<string, object> item3 = new Dictionary<string, object>
				{
					{ "name", barChartItem.ElementName },
					{ "variable", barChartItem.Variables },
					{
						"option",
						jToken4.ToString()
					}
				};
				viewData.BarChartItemList.Add(item3);
			}
			foreach (LineBarChartElement lineBarChartItem in LineBarChartItemList)
			{
				JToken jToken5 = PackHelper.MakeJsonFrom(lineBarChartItem, ignoreThrowupInnerChangedAttribute: true);
				JObject jObject4 = MakeChangeHelper.MakeChanges(AnalogDataHelper.GenData<LineBarChartElement, LineBarVariable, Guid>(lineBarChartItem), lineBarChartItem, lineBarChartItem.AuxiliaryLines, lineBarChartItem.Variables);
				if (AnalogDataHelper.IsTime(lineBarChartItem))
				{
					DateTime now4 = DateTime.Now;
					jObject4["XData"] = JArray.FromObject((from x in Enumerable.Range(0, lineBarChartItem.Variables.Count)
						select now4.AddSeconds(-x) into x
						select x.ToString("yyyy-MM-dd")).ToArray());
				}
				else
				{
					jObject4["XData"] = JArray.FromObject(lineBarChartItem.Variables.Select((LineBarVariable x) => x.DimensionName).ToArray());
				}
				if (AnalogDataHelper.IsOrigin(lineBarChartItem))
				{
					jToken5["IsOrigin"] = true;
				}
				jToken5["Datas"] = jObject4;
				jToken5["IsTime"] = AnalogDataHelper.IsTime(lineBarChartItem);
				Dictionary<string, object> item4 = new Dictionary<string, object>
				{
					{ "name", lineBarChartItem.ElementName },
					{ "variable", lineBarChartItem.Variables },
					{
						"option",
						jToken5.ToString()
					}
				};
				viewData.LineBarChartItemList.Add(item4);
			}
			viewData.ZIndexs = (from x in CurrentCanvas.Children.OfType<ContentControl>()
				select new Tuple<string, int>(((x.Content as Grid).Children[0] as FrameworkElement).Name, System.Windows.Controls.Panel.GetZIndex(x))).ToDictionary((Tuple<string, int> x) => x.Item1, (Tuple<string, int> x) => x.Item2);
			viewData.AlarmGroupItemList = AlarmGroupItemList;
			viewData.AlarmTagItemList = AlarmTagItemList;
			viewData.QueryButtonList = QueryButtonList;
			viewData.AssociateNumericalEntityList = AssociateNumericalEntityList;
			viewData.OutputButtonList = OutputButtonList;
			viewData.PrintingButtonList = PrintingButtonList;
			viewData.ComboBoxList = ComboBoxList;
			viewData.AssociateDateTimePickerList = AssociateDateTimePickerList;
			viewData.TextImportList = TextImportList;
			viewData.ProductFlowList = ProductFlowList.Concat(MovableProductFlowList).OfType<object>().ToList();
			viewData.FlowPipeAnimationList = FlowPipeAnimationList;
			viewData.TankAnimationList = TankAnimationList;
			viewData.MatrixGridAnimationList = MatrixGridAnimationList;
			viewData.MatrixGridSetAnimationList = MatrixGridSetAnimationList;
			viewData.KeyboardControlList = KeyboardControlList;
			viewJson.Data = viewData;
			string contents = JsonConvert.SerializeObject(viewJson);
			string text = AppDomain.CurrentDomain.BaseDirectory + "..\\nginx-1.17.3\\html\\Page\\dist\\ViewJson\\";
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			File.WriteAllText(text + FileName + ".json", contents, Encoding.UTF8);
		}
		catch (Exception ex)
		{
			SYCLog.ErrorFormatted("Web发布<{0}>界面json文件保存失败！{1}", FileName, ex.ToString());
			SYCMessageBox.Show($"Web发布<{FileName}>界面json文件保存失败！");
			ErrorViewList.Add(FileName + ".view");
		}
	}

	private string GetFontFamily(ICollection<string> argICollection)
	{
		if (argICollection.Count > 1)
		{
			return argICollection.ElementAt(1);
		}
		return argICollection.ElementAt(0);
	}

	private void SaveImage()
	{
		try
		{
			string text = AppDomain.CurrentDomain.BaseDirectory + "..\\nginx-1.17.3\\html\\Page\\dist\\ViewImage\\" + FileName + "\\";
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			if (ImageList == null)
			{
				return;
			}
			foreach (ImageInfo image in ImageList)
			{
				string text2 = text + image.FileName;
				string text3 = AppDomain.CurrentDomain.BaseDirectory + "./Images/" + image.FileName;
				try
				{
					File.Copy(text3, text2);
				}
				catch (Exception exception)
				{
					if (!File.Exists(text2))
					{
						SYCLog.Error($"复制{text3}图片到{text}目录出错", exception);
						ErrorViewList.Add(FileName + ".view");
					}
				}
			}
		}
		catch (Exception ex)
		{
			SYCLog.ErrorFormatted("Web发布<{0}>界面图片文件保存失败！{1}", FileName, ex.ToString());
			ErrorViewList.Add(FileName + ".view");
			SYCMessageBox.Show($"Web发布<{FileName}>界面图片文件保存失败！");
		}
	}

	private async Task SaveMedia()
	{
		try
		{
			string dir = AppDomain.CurrentDomain.BaseDirectory + "..\\nginx-1.17.3\\html\\Page\\dist\\ViewMedia\\" + FileName + "\\";
			if (!Directory.Exists(dir))
			{
				Directory.CreateDirectory(dir);
			}
			if (MediaList == null)
			{
				return;
			}
			foreach (MediaInfo media in MediaList)
			{
				string tpath = dir + media.FileName;
				string spath = ShellViewModel.ProjectPath + "/Medias/" + media.FileName;
				try
				{
					using FileStream streamS = File.OpenRead(spath);
					using FileStream streamD = File.Open(tpath, FileMode.Create);
					await streamS.CopyToAsync(streamD);
				}
				catch (Exception exception)
				{
					if (!File.Exists(tpath))
					{
						SYCLog.Error($"复制{spath}视频到{dir}目录出错", exception);
						ErrorViewList.Add(FileName + ".view");
					}
				}
			}
		}
		catch (Exception ex)
		{
			SYCLog.ErrorFormatted("Web发布<{0}>界面视频文件保存失败！{1}", FileName, ex.ToString());
			ErrorViewList.Add(FileName + ".view");
			SYCMessageBox.Show($"Web发布<{FileName}>界面视频文件保存失败！");
		}
	}

	private void ClearViewData()
	{
		CurrentCanvas = null;
		ImageList.Clear();
		MediaList.Clear();
		DataAnimationList.Clear();
		DataStatusTextColorEffectAnimationList.Clear();
		InputDataList.Clear();
		RWDataList.Clear();
		CommonButtonGroupList.Clear();
		CommonButtonList.Clear();
		PressButtonList.Clear();
		TabModuleButtonParaList.Clear();
		TabModuleButtonList.Clear();
		PopupButtonList.Clear();
		SwitchList.Clear();
		StatusAnimationList.Clear();
		ProductFlowList.Clear();
		MovableProductFlowList.Clear();
		TextAnimationList.Clear();
		ImageAnimationList.Clear();
		PieChartItemList.Clear();
		DashBoardChartItemList.Clear();
		LineChartItemList.Clear();
		BarChartItemList.Clear();
		LineBarChartItemList.Clear();
		ScatterPlotChartItemList.Clear();
		ElementList.Clear();
		EventScriptList.Clear();
		ParameterReportItemtList.Clear();
		TDDesignerItemList.Clear();
		AlarmGroupItemList.Clear();
		AlarmTagItemList.Clear();
		ComboBoxList.Clear();
		AssociateDateTimePickerList.Clear();
		OutputButtonList.Clear();
		TextImportList.Clear();
		PrintingButtonList.Clear();
		QueryButtonList.Clear();
		FlowPipeAnimationList.Clear();
		TankAnimationList.Clear();
		MatrixGridAnimationList.Clear();
		MatrixGridSetAnimationList.Clear();
		KeyboardControlList.Clear();
	}

	private async Task<bool> ConvertJsonFile()
	{
		try
		{
			if (JudgeIsCancelPublic())
			{
				return true;
			}
			SetOneProgressBarInfo("正在清空发布路径下的旧工程信息", 0);
			string path = AppDomain.CurrentDomain.BaseDirectory + "..\\nginx-1.17.3\\html\\Page\\dist\\ViewJson";
			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}
			else
			{
				Directory.Delete(path, recursive: true);
				Directory.CreateDirectory(path);
			}
			string path2 = AppDomain.CurrentDomain.BaseDirectory + "..\\nginx-1.17.3\\html\\Page\\dist\\ViewImage";
			if (!Directory.Exists(path2))
			{
				Directory.CreateDirectory(path2);
			}
			else
			{
				Directory.Delete(path2, recursive: true);
				Directory.CreateDirectory(path2);
			}
			string path3 = AppDomain.CurrentDomain.BaseDirectory + "..\\nginx-1.17.3\\html\\Page\\dist\\ViewMedia";
			if (!Directory.Exists(path3))
			{
				Directory.CreateDirectory(path3);
			}
			else
			{
				Directory.Delete(path3, recursive: true);
				Directory.CreateDirectory(path3);
			}
			if (JudgeIsCancelPublic())
			{
				return true;
			}
			SetOneProgressBarInfo("清空发布路径下的旧工程信息完成", 100);
			SetAllProgressBarInfo("", 10);
			List<FileInfo> file = FileHelper.GetFile(ShellViewModel.ProjectPath + "\\development\\", ".view");
			double OneViewSchedule = 0.0;
			if (file.Count != 0)
			{
				OneViewSchedule = 80.0 / (double)file.Count();
			}
			double count = 10.0;
			if (JudgeIsCancelPublic())
			{
				return true;
			}
			foreach (FileInfo item in file)
			{
				if (JudgeIsCancelPublic())
				{
					return true;
				}
				SetOneProgressBarInfo(string.Format("正在转换：" + System.IO.Path.GetFileName(item.FullName)), 0);
				FileName = System.IO.Path.GetFileNameWithoutExtension(item.FullName);
				ClearViewData();
				switch (LoadView(item.FullName))
				{
				case 1:
					SaveJsonFile();
					SaveImage();
					await SaveMedia();
					break;
				case 3:
					return true;
				}
				count += OneViewSchedule;
				SetAllProgressBarInfo("", int.Parse(Math.Floor(count).ToString()));
				SetOneProgressBarInfo(string.Format(System.IO.Path.GetFileName(item.FullName) + "转换完成"), 100);
			}
		}
		catch (Exception ex)
		{
			SYCLog.ErrorFormatted("获取工程目录下所有二次开发界面转换为json文件保存到指定目录下失败：{0}", ex.ToString());
			ErrorViewList.Add(FileName + ".view");
		}
		return false;
	}

	public IReadOnlyList<string> GetErrors()
	{
		if (ErrorViewList != null)
		{
			return ErrorViewList.ToList();
		}
		return new List<string>(0);
	}

	public void ClosePublic()
	{
		if (PublicFlag == 0)
		{
			if (SYCMessageBox.Show("是否确定取消发布？", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
			{
				CancelFlag = 1;
				SYCLog.Info("在发布期间，用户点击取消发布");
			}
		}
		else if (ErrorViewList.Count > 0)
		{
			SetViewVisibility(Visibility.Visible, Visibility.Collapsed);
		}
		else
		{
			RequestClose(true);
		}
	}
}
