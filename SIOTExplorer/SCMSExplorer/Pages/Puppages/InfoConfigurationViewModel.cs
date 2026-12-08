using System;
using System.Collections.Generic;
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

public class InfoConfigurationViewModel : AutoScreen
{
	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private IEventAggregator EventAggregator;

	private Image image;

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

	public string ShowPicPath
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ShowPicPath");
			}
		}
	}

	public string InfoText
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("InfoText");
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

	private string XmlInfoText
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("XmlInfoText");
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

	private string SCMSLogoConfigPath { get; }

	private string SCMSPath { get; }

	private string ProjectLogoConfigPath { get; }

	private string ProjectPath { get; }

	public List<MyFontFamily> FontFamilyList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("FontFamilyList");
			}
		}
	}

	public List<string> FontSizeList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("FontSizeList");
			}
		}
	}

	public InfoConfigurationViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, string projectPath)
	{
		WindowTitle = "软件信息配置";
		PicTips = "提示：推荐使用宽高不超过400 x 300px的透明背景图片(PNG格式)";
		XmlSYCPropagandaLogo = "SYCPropagandaLogo";
		XmlInfoText = "InfoText";
		XmlSYCLeftLogo = "SYCLeftLogo";
		XmlSYCRightLogo = "SYCRightLogo";
		XmlSYCMainLogo = "SYCMainLogo";
		SCMSLogoConfigPath = AppDomain.CurrentDomain.BaseDirectory + "..\\SCMS\\Logo\\LogoConfig.xml";
		SCMSPath = AppDomain.CurrentDomain.BaseDirectory + "..\\SCMS\\Logo\\";
		FontFamilyList = new List<MyFontFamily>();
		FontSizeList = new List<string>
		{
			"6", "8", "10", "12", "14", "16", "8", "20", "22", "24",
			"36", "48", "72"
		};
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		ProjectLogoConfigPath = projectPath + "\\Logo\\LogoConfig.xml";
		ProjectPath = projectPath + "\\Logo\\";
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
			string text2 = ReadXmlElements(XmlSYCPropagandaLogo);
			InfoText = ReadXmlElements(XmlInfoText);
			if (File.Exists(text + text2))
			{
				BitmapImage bitmapImage = new BitmapImage();
				bitmapImage.BeginInit();
				bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
				bitmapImage.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
				bitmapImage.UriSource = new Uri(text + text2, UriKind.RelativeOrAbsolute);
				ShowPicPath = text + text2;
				image.Source = bitmapImage;
				bitmapImage.EndInit();
				return;
			}
			SYCMessageBox.Show("logo配置出现异常，已还原默认配置！");
			SYCLog.Info("发生未知错误,程序读取" + SCMSLogoConfigPath + "文件失败，未找到图片" + ShowPicPath + ",已还原默认配置！");
			WriteXmlElements(XmlSYCPropagandaLogo, XmlSYCPropagandaLogo + ".png");
			text2 = XmlSYCPropagandaLogo + ".png";
			BitmapImage bitmapImage2 = new BitmapImage();
			bitmapImage2.BeginInit();
			bitmapImage2.CacheOption = BitmapCacheOption.OnLoad;
			bitmapImage2.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
			bitmapImage2.UriSource = new Uri(SCMSPath + text2, UriKind.RelativeOrAbsolute);
			ShowPicPath = text + text2;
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
				ShowPicPath = PIcNewSource;
				Int_FalgChange = 1;
			}
		}
		catch (Exception ex)
		{
			SYCMessageBox.Show("导入失败,请重新尝试！");
			SYCLog.InfoFormatted("AddImage()方法导入logo图片发生错误，图片路径为：" + PIcNewSource + "异常信息为：" + ex);
		}
	}

	public void PreviewImage()
	{
		InfoPreviewViewModel viewModel = new InfoPreviewViewModel(WindowManager, ViewManager, EventAggregator, ShowPicPath, InfoText);
		WindowManager.ShowDialog(viewModel);
	}

	public void SetFontFamily()
	{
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
			WriteXmlElements(XmlInfoText, InfoText);
			if (!string.IsNullOrEmpty(PIcNewSource))
			{
				string fileName = Path.GetFileName(PIcNewSource);
				if ((fileName == ReadXmlElements(XmlSYCRightLogo) || fileName == ReadXmlElements(XmlSYCLeftLogo) || fileName == ReadXmlElements(XmlSYCMainLogo)) && SYCMessageBox.Show("导入图片与登录界面左侧、右侧或主界面logo图片名称相同，是否保存？\n是--保存并覆盖\n否--不保存（若不想覆盖可重命名该图片再尝试操作）", MessageBoxButton.YesNo) == MessageBoxResult.No)
				{
					return;
				}
				string text2 = ReadXmlElements(XmlSYCPropagandaLogo);
				string text3 = text + fileName;
				if (ReadXmlElements(XmlSYCLeftLogo) != ReadXmlElements(XmlSYCRightLogo) && ReadXmlElements(XmlSYCLeftLogo) != ReadXmlElements(XmlSYCMainLogo) && ReadXmlElements(XmlSYCLeftLogo) != ReadXmlElements(XmlSYCPropagandaLogo) && ReadXmlElements(XmlSYCRightLogo) != ReadXmlElements(XmlSYCMainLogo) && ReadXmlElements(XmlSYCRightLogo) != ReadXmlElements(XmlSYCPropagandaLogo) && ReadXmlElements(XmlSYCPropagandaLogo) != ReadXmlElements(XmlSYCMainLogo))
				{
					try
					{
						if (!PicIsDefault(text2) && PIcNewSource != text3)
						{
							File.Delete(text + text2);
						}
					}
					catch (Exception ex)
					{
						SYCLog.Info("SaveAndCloseWindow（）保存方法中删除旧logo图片失败" + text + text2 + "，异常信息为:" + ex);
					}
				}
				WriteXmlElements(XmlSYCPropagandaLogo, fileName);
				try
				{
					if (!PicIsDefault(fileName))
					{
						File.Copy(PIcNewSource, text + fileName, overwrite: true);
					}
				}
				catch (Exception ex2)
				{
					SYCLog.Info("SaveAndCloseWindow（）保存方法中复制新logo图片失败，把图片" + PIcNewSource + ",复制到" + text + fileName + "，异常信息为:" + ex2);
					SYCMessageBox.Show("该图片可能正在被使用，请关闭图片后重新尝试配置！");
					return;
				}
				ShowPicPath = text + fileName;
			}
			Int_FalgChange = 0;
			RequestClose(true);
		}
		catch (Exception ex3)
		{
			SYCLog.Info("SaveAndCloseWindow()方法保存图片失败，异常信息为：" + ex3);
			SYCMessageBox.Show("保存图片失败，请重新尝试配置！");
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
		case "SYCLeftLogo.png":
		case "SYCRightLogo.png":
		case "SYCMainLogo.png":
		case "SYCPropagandaLogo.png":
		case "Transparent.png":
			return true;
		default:
			return false;
		}
	}
}
