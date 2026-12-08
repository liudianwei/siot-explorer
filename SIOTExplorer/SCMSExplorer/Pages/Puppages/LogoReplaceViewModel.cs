using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Xml;
using Microsoft.Win32;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class LogoReplaceViewModel : AutoScreen
{
	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private IEventAggregator EventAggregator;

	private Image image;

	private CheckBox checkBox;

	private int Int_Falg
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("Int_Falg");
			}
		}
	}

	private int Int_FalgTransparent
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("Int_FalgTransparent");
			}
		}
	}

	private int Int_FalgChange
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("Int_FalgChange");
			}
		}
	}

	public bool IsDisplay
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsDisplay");
			}
		}
	}

	public Visibility ProjectNameVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("ProjectNameVisibility");
			}
		}
	}

	public string WindowTitle
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("WindowTitle");
			}
		}
	}

	public string ProjectName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ProjectName");
			}
		}
	}

	public string PicTips
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("PicTips");
			}
		}
	}

	public string PIcNewSource
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("PIcNewSource");
			}
		}
	}

	public string PreviousPicPath
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("PreviousPicPath");
			}
		}
	}

	private string XmlSYCLeftLogo
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("XmlSYCLeftLogo");
			}
		}
	}

	private string XmlSYCRightLogo
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("XmlSYCRightLogo");
			}
		}
	}

	private string XmlSYCMainLogo
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("XmlSYCMainLogo");
			}
		}
	}

	private string XmlSYCPropagandaLogo
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("XmlSYCPropagandaLogo");
			}
		}
	}

	private string XmlSYCLeftLogoFlag
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("XmlSYCLeftLogoFlag");
			}
		}
	}

	private string XmlSYCRightLogoFlag
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("XmlSYCRightLogoFlag");
			}
		}
	}

	private string XmlSYCMainLogoFlag
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("XmlSYCMainLogoFlag");
			}
		}
	}

	private string XmlTitleText
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("XmlTitleText");
			}
		}
	}

	private string PicTransparent
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("PicTransparent");
			}
		}
	}

	private string SCMSLogoConfigPath { get; }

	private string SCMSPath { get; }

	private string ProjectLogoConfigPath { get; }

	private string ProjectPath { get; }

	public LogoReplaceViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, int int_Falg, string projectPath)
	{
		ProjectNameVisibility = Visibility.Collapsed;
		ProjectName = "CMS管控一体化系统";
		XmlSYCLeftLogo = "SYCLeftLogo";
		XmlSYCRightLogo = "SYCRightLogo";
		XmlSYCMainLogo = "SYCMainLogo";
		XmlSYCPropagandaLogo = "SYCPropagandaLogo";
		XmlSYCLeftLogoFlag = "SYCLeftLogoFlag";
		XmlSYCRightLogoFlag = "SYCRightLogoFlag";
		XmlSYCMainLogoFlag = "SYCMainLogoFlag";
		XmlTitleText = "TitleText";
		PicTransparent = "Transparent.png";
		SCMSLogoConfigPath = AppDomain.CurrentDomain.BaseDirectory + "..\\SCMS\\Logo\\LogoConfig.xml";
		SCMSPath = AppDomain.CurrentDomain.BaseDirectory + "..\\SCMS\\Logo\\";
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		Int_Falg = int_Falg;
		ProjectLogoConfigPath = projectPath + "\\Logo\\LogoConfig.xml";
		ProjectPath = projectPath + "\\Logo\\";
		LoadText();
	}

	public void Image_Loaded(object sender, RoutedEventArgs e)
	{
		image = sender as Image;
		try
		{
			string text = ProjectPath;
			if (!File.Exists(ProjectLogoConfigPath))
			{
				text = SCMSPath;
				if (!File.Exists(SCMSLogoConfigPath))
				{
					SYCMessageBox.Show("找不到" + SCMSLogoConfigPath + "文件，窗口将要关闭！");
					SYCLog.Info("找不到" + ProjectLogoConfigPath + "文件,并且也找不到" + SCMSLogoConfigPath);
					MainWindow.Close();
					return;
				}
			}
			string text2 = "";
			if (Int_Falg == 1)
			{
				text2 = JudgePicName(XmlSYCLeftLogoFlag, XmlSYCLeftLogo);
			}
			else if (Int_Falg == 2)
			{
				text2 = JudgePicName(XmlSYCRightLogoFlag, XmlSYCRightLogo);
			}
			else if (Int_Falg == 3)
			{
				text2 = JudgePicName(XmlSYCMainLogoFlag, XmlSYCMainLogo);
				ProjectName = ReadXmlElements(XmlTitleText);
			}
			string previousPicPath;
			if (File.Exists(text + text2))
			{
				BitmapImage bitmapImage = new BitmapImage();
				bitmapImage.BeginInit();
				bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
				bitmapImage.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
				bitmapImage.UriSource = new Uri(text + text2, UriKind.RelativeOrAbsolute);
				previousPicPath = (PIcNewSource = text + text2);
				PreviousPicPath = previousPicPath;
				image.Source = bitmapImage;
				bitmapImage.EndInit();
				return;
			}
			SYCMessageBox.Show("logo配置出现异常，已还原默认配置！");
			SYCLog.Info("发生未知错误,程序读取" + SCMSLogoConfigPath + "文件失败，未找到图片" + PreviousPicPath + ",已还原默认配置！");
			if (Int_Falg == 1)
			{
				WriteXmlElements(XmlSYCLeftLogo, XmlSYCLeftLogo + ".png");
				text2 = XmlSYCLeftLogo + ".png";
			}
			else if (Int_Falg == 2)
			{
				WriteXmlElements(XmlSYCRightLogo, XmlSYCRightLogo + ".png");
				text2 = XmlSYCRightLogo + ".png";
			}
			else if (Int_Falg == 3)
			{
				WriteXmlElements(XmlSYCMainLogo, XmlSYCMainLogo + ".png");
				text2 = XmlSYCMainLogo + ".png";
			}
			BitmapImage bitmapImage2 = new BitmapImage();
			bitmapImage2.BeginInit();
			bitmapImage2.CacheOption = BitmapCacheOption.OnLoad;
			bitmapImage2.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
			bitmapImage2.UriSource = new Uri(SCMSPath + text2, UriKind.RelativeOrAbsolute);
			previousPicPath = (PIcNewSource = ProjectPath + text2);
			PreviousPicPath = previousPicPath;
			image.Source = bitmapImage2;
			bitmapImage2.EndInit();
		}
		catch (Exception exception)
		{
			SYCMessageBox.Show("logo图片可能被占用，请关闭图片后重新尝试配置！");
			SYCLog.Error("Image_Loaded()Logo加载失败,logo图片可能被占用", exception);
			MainWindow.Close();
		}
	}

	public string JudgePicName(string XmlLogoFlag, string XmlLogo)
	{
		if (ReadXmlElements(XmlLogoFlag) == "1")
		{
			return ReadXmlElements(XmlLogo);
		}
		return PicTransparent;
	}

	public void CheckBox_Loaded(object sender, RoutedEventArgs e)
	{
		checkBox = sender as CheckBox;
		LoadIsTransparent();
	}

	public void LoadIsTransparent()
	{
		string text = "1";
		if (Int_Falg == 1)
		{
			text = ReadXmlElements(XmlSYCLeftLogoFlag);
		}
		else if (Int_Falg == 2)
		{
			text = ReadXmlElements(XmlSYCRightLogoFlag);
		}
		else if (Int_Falg == 3)
		{
			text = ReadXmlElements(XmlSYCMainLogoFlag);
		}
		if (text == "0")
		{
			IsDisplay = false;
		}
		else
		{
			IsDisplay = true;
		}
	}

	public void LoadText()
	{
		if (Int_Falg == 1)
		{
			WindowTitle = "配置登录界面左侧Logo";
			PicTips = "提示：推荐使用高为53px，宽为245px的透明背景图片(PNG格式)";
		}
		else if (Int_Falg == 2)
		{
			WindowTitle = "配置登录界面右侧Logo";
			PicTips = "提示：推荐使用高为53px，宽为245px的透明背景图片(PNG格式)";
		}
		else if (Int_Falg == 3)
		{
			WindowTitle = "配置主界面左侧Logo";
			PicTips = "提示：推荐使用高为30px，宽为140px的透明背景图片(PNG格式)";
			ProjectNameVisibility = Visibility.Visible;
		}
	}

	public void AddImage()
	{
		try
		{
			string path = AppDomain.CurrentDomain.BaseDirectory + "/Images";
			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Title = "选择文件";
			openFileDialog.Filter = "图像文件|*.jpg;*.png;*.jpeg;*.bmp;*.gif";
			openFileDialog.FileName = string.Empty;
			openFileDialog.Multiselect = false;
			openFileDialog.FilterIndex = 1;
			openFileDialog.RestoreDirectory = true;
			if (openFileDialog.ShowDialog() == true)
			{
				PIcNewSource = openFileDialog.FileName;
				BitmapImage bitmapImage = new BitmapImage();
				bitmapImage.BeginInit();
				bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
				bitmapImage.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
				bitmapImage.UriSource = new Uri(PIcNewSource, UriKind.RelativeOrAbsolute);
				image.Source = bitmapImage;
				bitmapImage.EndInit();
				PreviousPicPath = PIcNewSource;
				Int_FalgChange = 1;
				Int_FalgTransparent = 0;
			}
		}
		catch (Exception ex)
		{
			SYCMessageBox.Show("导入失败,请重新尝试！");
			SYCLog.InfoFormatted("AddImage()方法导入logo图片发生错误，图片路径为：" + PreviousPicPath + "异常信息为：" + ex);
		}
	}

	public void PreviewImage()
	{
		LogoPreviewViewModel viewModel = new LogoPreviewViewModel(WindowManager, ViewManager, EventAggregator, PIcNewSource, ProjectName, Int_Falg, ProjectPath);
		WindowManager.ShowDialog(viewModel);
	}

	public void SaveAndCloseWindow()
	{
		try
		{
			string text = ProjectPath;
			if (!Directory.Exists(ProjectPath))
			{
				text = SCMSPath;
				if (!Directory.Exists(SCMSPath))
				{
					SYCMessageBox.Show("保存失败，找不到路径" + text);
					SYCLog.InfoFormatted("SaveAndCloseWindow（）保存方法中，找不到文件夹路径" + text);
					return;
				}
			}
			if (Int_Falg == 3)
			{
				WriteXmlElements(XmlTitleText, ProjectName);
			}
			if (!string.IsNullOrEmpty(PIcNewSource))
			{
				string fileName = Path.GetFileName(PIcNewSource);
				string text2 = text + fileName;
				string text3 = "";
				if (Int_Falg == 1)
				{
					text3 = ReadXmlElements(XmlSYCLeftLogo);
					if ((fileName == ReadXmlElements(XmlSYCRightLogo) || fileName == ReadXmlElements(XmlSYCMainLogo) || fileName == ReadXmlElements(XmlSYCPropagandaLogo)) && fileName != PicTransparent && SYCMessageBox.Show("导入图片与登录界面左侧、右侧或主界面logo图片名称相同，是否保存？\n是--保存并覆盖\n否--不保存（若不想覆盖可重命名该图片再尝试操作）", MessageBoxButton.YesNo) == MessageBoxResult.No)
					{
						return;
					}
				}
				else if (Int_Falg == 2)
				{
					text3 = ReadXmlElements(XmlSYCRightLogo);
					if ((fileName == ReadXmlElements(XmlSYCLeftLogo) || fileName == ReadXmlElements(XmlSYCMainLogo) || fileName == ReadXmlElements(XmlSYCPropagandaLogo)) && fileName != PicTransparent && SYCMessageBox.Show("导入图片与登录界面左侧、右侧或主界面logo图片名称相同，是否保存？\n是--保存并覆盖\n否--不保存（若不想覆盖可重命名该图片再尝试操作）", MessageBoxButton.YesNo) == MessageBoxResult.No)
					{
						return;
					}
				}
				else if (Int_Falg == 3)
				{
					text3 = ReadXmlElements(XmlSYCMainLogo);
					if ((fileName == ReadXmlElements(XmlSYCRightLogo) || fileName == ReadXmlElements(XmlSYCLeftLogo) || fileName == ReadXmlElements(XmlSYCPropagandaLogo)) && fileName != PicTransparent && SYCMessageBox.Show("导入图片与登录界面左侧、右侧或主界面logo图片名称相同，是否保存？\n是--保存并覆盖\n否--不保存（若不想覆盖可重命名该图片再尝试操作）", MessageBoxButton.YesNo) == MessageBoxResult.No)
					{
						return;
					}
				}
				if (ReadXmlElements(XmlSYCLeftLogo) != ReadXmlElements(XmlSYCRightLogo) && ReadXmlElements(XmlSYCLeftLogo) != ReadXmlElements(XmlSYCMainLogo) && ReadXmlElements(XmlSYCLeftLogo) != ReadXmlElements(XmlSYCPropagandaLogo) && ReadXmlElements(XmlSYCRightLogo) != ReadXmlElements(XmlSYCMainLogo) && ReadXmlElements(XmlSYCRightLogo) != ReadXmlElements(XmlSYCPropagandaLogo) && ReadXmlElements(XmlSYCPropagandaLogo) != ReadXmlElements(XmlSYCMainLogo))
				{
					try
					{
						if (!PicIsDefault(text3) && PIcNewSource != text2)
						{
							File.Delete(text + text3);
						}
					}
					catch (Exception ex)
					{
						SYCLog.Info("SaveAndCloseWindow（）保存方法中删除旧logo图片失败" + text + text3 + "，异常信息为:" + ex);
					}
				}
				if (Int_Falg == 1)
				{
					WriteXmlElements(XmlSYCLeftLogo, fileName);
					if (IsDisplay)
					{
						WriteXmlElements(XmlSYCLeftLogoFlag, "1");
					}
					else
					{
						WriteXmlElements(XmlSYCLeftLogoFlag, "0");
					}
				}
				else if (Int_Falg == 2)
				{
					WriteXmlElements(XmlSYCRightLogo, fileName);
					if (IsDisplay)
					{
						WriteXmlElements(XmlSYCRightLogoFlag, "1");
					}
					else
					{
						WriteXmlElements(XmlSYCRightLogoFlag, "0");
					}
				}
				else if (Int_Falg == 3)
				{
					WriteXmlElements(XmlSYCMainLogo, fileName);
					if (IsDisplay)
					{
						WriteXmlElements(XmlSYCMainLogoFlag, "1");
					}
					else
					{
						WriteXmlElements(XmlSYCMainLogoFlag, "0");
					}
				}
				try
				{
					if (!PicIsDefault(fileName) && PIcNewSource != text2)
					{
						File.Copy(PIcNewSource, text2, overwrite: true);
					}
				}
				catch (Exception ex2)
				{
					SYCLog.InfoFormatted("SaveAndCloseWindow（）保存方法中复制新logo图片失败，把图片" + PIcNewSource + ",复制到" + text + fileName + "异常信息为:" + ex2);
					SYCMessageBox.Show("该图片可能正在被使用，请关闭图片后重新尝试配置！");
					return;
				}
				Int_FalgChange = 0;
			}
			RequestClose(true);
		}
		catch (Exception ex3)
		{
			SYCMessageBox.Show("保存图片失败，请重新尝试配置！");
			SYCLog.Info("SaveAndCloseWindow()方法保存图片失败，异常信息为：" + ex3);
		}
	}

	public string ReadXmlElements(string name)
	{
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			if (!File.Exists(ProjectLogoConfigPath))
			{
				if (!File.Exists(SCMSLogoConfigPath))
				{
					SYCLog.Info("ReadXmlElements(string name)方法读取logo配置文件中的节点值失败,找不到文件路径" + ProjectLogoConfigPath + "和" + SCMSLogoConfigPath);
					return null;
				}
				xmlDocument.Load(SCMSLogoConfigPath);
			}
			else
			{
				xmlDocument.Load(ProjectLogoConfigPath);
			}
			string text = xmlDocument.DocumentElement.GetElementsByTagName(name)[0].InnerText;
			if (text == null && text.Contains("Logo"))
			{
				text = name + ".png";
				WriteXmlElements(name, text);
				SYCLog.Info("ReadXmlElements(string name)方法中，读取到logo配置文件中的节点值为空,已写上默认值：" + text);
			}
			return text;
		}
		catch (Exception ex)
		{
			SYCLog.Info("ReadXmlElements(string name)方法读取logo配置文件中的节点值失败，异常信息为：" + ex);
			return null;
		}
	}

	public void WriteXmlElements(string name, string value)
	{
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			string filename = ProjectLogoConfigPath;
			if (!File.Exists(ProjectLogoConfigPath))
			{
				if (!File.Exists(SCMSLogoConfigPath))
				{
					SYCMessageBox.Show("写入文件失败，未找到" + SCMSLogoConfigPath + "文件！");
					SYCLog.Info("ReadXmlElements(string name)方法读取logo配置文件中的节点值失败,找不到文件路径" + ProjectLogoConfigPath + "和" + SCMSLogoConfigPath);
					return;
				}
				filename = SCMSLogoConfigPath;
			}
			xmlDocument.Load(filename);
			xmlDocument.DocumentElement.SelectSingleNode(name).InnerText = value;
			xmlDocument.Save(filename);
		}
		catch (Exception ex)
		{
			SYCMessageBox.Show("写入文件失败！");
			SYCLog.Info("WriteXmlElements(" + name + ", " + value + ")方法写入logo配置文件中的节点值失败，异常信息为：" + ex);
		}
	}

	public bool PicIsDefault(string picName)
	{
		switch (picName)
		{
		default:
			if (!(picName == PicTransparent))
			{
				return false;
			}
			goto case "SYCLeftLogo.png";
		case "SYCLeftLogo.png":
		case "SYCRightLogo.png":
		case "SYCMainLogo.png":
			return true;
		}
	}

	public void CheckBox_Click()
	{
		try
		{
			if (checkBox.IsChecked == false)
			{
				string text = ProjectPath;
				if (!Directory.Exists(ProjectPath))
				{
					text = SCMSPath;
					if (!Directory.Exists(SCMSPath))
					{
						SYCMessageBox.Show("设置失败，找不到路径" + text);
						SYCLog.InfoFormatted("CheckBox_Click（）方法中，找不到文件夹路径" + text);
						return;
					}
				}
				PIcNewSource = text + PicTransparent;
				BitmapImage bitmapImage = new BitmapImage();
				bitmapImage.BeginInit();
				bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
				bitmapImage.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
				bitmapImage.UriSource = new Uri(PIcNewSource, UriKind.RelativeOrAbsolute);
				image.Source = bitmapImage;
				bitmapImage.EndInit();
				Int_FalgTransparent = 1;
			}
			else
			{
				PIcNewSource = PreviousPicPath;
				BitmapImage bitmapImage2 = new BitmapImage();
				bitmapImage2.BeginInit();
				bitmapImage2.CacheOption = BitmapCacheOption.OnLoad;
				bitmapImage2.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
				bitmapImage2.UriSource = new Uri(PIcNewSource, UriKind.RelativeOrAbsolute);
				image.Source = bitmapImage2;
				bitmapImage2.EndInit();
				Int_FalgTransparent = 0;
			}
			Int_FalgChange = 1;
		}
		catch (Exception ex)
		{
			SYCMessageBox.Show("设置失败");
			SYCLog.Info("CheckBox_Click()是否显示按钮方异常信息为：" + ex);
		}
	}
}
