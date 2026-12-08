using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Xml;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class LogoPreviewViewModel : AutoScreen
{
	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private IEventAggregator EventAggregator;

	public Image image_Letf;

	public Image image_Right;

	public Image image_Main;

	public Visibility LoginVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("LoginVisibility");
			}
		}
	}

	public Visibility MainVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("MainVisibility");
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

	public string PicPath
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("PicPath");
			}
		}
	}

	private string SCMSLogoConfigPath { get; } = AppDomain.CurrentDomain.BaseDirectory + "..\\SCMS\\Logo\\LogoConfig.xml";

	private string SCMSPath { get; } = AppDomain.CurrentDomain.BaseDirectory + "..\\SCMS\\Logo\\";

	private string ProjectLogoConfigPath { get; }

	private string ProjectPath { get; }

	public LogoPreviewViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, string picPath, string projectName, int int_Falg, string projectPath)
	{
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		PicPath = picPath;
		ProjectName = projectName;
		Int_Falg = int_Falg;
		ProjectLogoConfigPath = projectPath + "LogoConfig.xml";
		ProjectPath = projectPath;
		BackgroundVisibility();
	}

	public void ImageLeft_Loaded(object sender, RoutedEventArgs e)
	{
		if (Int_Falg == 3)
		{
			return;
		}
		image_Letf = sender as Image;
		try
		{
			if (Int_Falg == 1)
			{
				image_Letf.Source = new BitmapImage(new Uri(PicPath, UriKind.RelativeOrAbsolute));
				return;
			}
			string text = ProjectPath;
			if (!Directory.Exists(ProjectPath))
			{
				text = SCMSPath;
				if (!Directory.Exists(SCMSPath))
				{
					SYCMessageBox.Show("加载失败，找不到路径" + text);
					SYCLog.InfoFormatted("ImageLeft_Loaded（）左边logo加载事件中，找不到文件夹路径" + text);
					return;
				}
			}
			string text2 = ReadXmlElements("SYCLeftLogo");
			image_Letf.Source = new BitmapImage(new Uri(text + text2, UriKind.RelativeOrAbsolute));
		}
		catch (Exception ex)
		{
			SYCMessageBox.Show("加载logo文件失败，窗口将要关闭！");
			SYCLog.Info("ImageLeft_Loaded方法左边logo加载出错，异常信息为：" + ex);
			MainWindow.Close();
		}
	}

	public void ImageRight_Loaded(object sender, RoutedEventArgs e)
	{
		if (Int_Falg == 3)
		{
			return;
		}
		try
		{
			image_Right = sender as Image;
			if (Int_Falg == 2)
			{
				image_Right.Source = new BitmapImage(new Uri(PicPath, UriKind.RelativeOrAbsolute));
				return;
			}
			string text = ProjectPath;
			if (!Directory.Exists(ProjectPath))
			{
				text = SCMSPath;
				if (!Directory.Exists(SCMSPath))
				{
					SYCMessageBox.Show("加载失败，找不到路径" + text);
					SYCLog.InfoFormatted("ImageRight_Loaded（）右边logo加载事件中，找不到文件夹路径" + text);
					return;
				}
			}
			string text2 = ReadXmlElements("SYCRightLogo");
			image_Right.Source = new BitmapImage(new Uri(text + text2, UriKind.RelativeOrAbsolute));
		}
		catch (Exception ex)
		{
			SYCMessageBox.Show("加载logo文件失败，窗口将要关闭！");
			SYCLog.Info("ImageRight_Loaded方法右边logo加载出错，异常信息为：" + ex);
			MainWindow.Close();
		}
	}

	public void ImageMain_Loaded(object sender, RoutedEventArgs e)
	{
		if (Int_Falg == 1 || Int_Falg == 2)
		{
			return;
		}
		try
		{
			image_Main = sender as Image;
			image_Main.Source = new BitmapImage(new Uri(PicPath, UriKind.RelativeOrAbsolute));
		}
		catch (Exception ex)
		{
			SYCMessageBox.Show("加载logo文件失败，窗口将要关闭！");
			SYCLog.Info("ImageMain_Loaded方法主界面左侧logo加载出错，异常信息为：" + ex);
			MainWindow.Close();
		}
	}

	public void BackgroundVisibility()
	{
		if (Int_Falg == 1 || Int_Falg == 2)
		{
			LoginVisibility = Visibility.Visible;
			MainVisibility = Visibility.Collapsed;
		}
		else if (Int_Falg == 3)
		{
			LoginVisibility = Visibility.Collapsed;
			MainVisibility = Visibility.Visible;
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

	public void Grid_MouseDown(object sender, MouseButtonEventArgs e)
	{
		MainWindow.Close();
	}
}
