using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using SYC.CustomMessageBox;
using SYC.PopUpControls;
using SYCCustomControl;
using Stylet;

namespace SCMSExplorer.Development.Windows;

public class ViewViewModel : AutoScreen
{
	public string DevelopmentFolder;

	private string m_oldViewName;

	public bool IsFocusUserAccount
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsFocusUserAccount");
			}
		}
	}

	public bool IsNeedSub
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsNeedSub");
			}
		}
	}

	public Visibility IsNeedSubCheckBoxVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsNeedSubCheckBoxVisibility");
			}
		}
	}

	public string OldViewName
	{
		get
		{
			return m_oldViewName;
		}
		set
		{
			if (m_oldViewName != value)
			{
				m_oldViewName = value;
				OnPropertyChanged("OldViewName");
				CurrentViewName = m_oldViewName;
			}
		}
	}

	public string CurrentViewName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("CurrentViewName");
			}
		}
	}

	public ObservableCollection<NewViewSize> ViewList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ViewList");
			}
		}
	}

	public int Height
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("Height");
			}
		}
	}

	public int Width
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("Width");
			}
		}
	}

	public Brush BackgroundColor
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("BackgroundColor");
			}
		}
	}

	public string ViewView_Title
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ViewView_Title");
			}
		}
	}

	public string ViewView_Button
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ViewView_Button");
			}
		}
	}

	public ViewViewModel(string argDevelopmentFolder, int flag)
	{
		IsNeedSub = true;
		Height = 1080;
		Width = 1920;
		BackgroundColor = Brushes.White;
		DevelopmentFolder = argDevelopmentFolder;
		IsFocusUserAccount = true;
		switch (flag)
		{
		case 1:
			ViewView_Title = "新建画面";
			ViewView_Button = "创建";
			break;
		case 2:
			ViewView_Title = "修改画面信息";
			ViewView_Button = "保存";
			IsNeedSubCheckBoxVisibility = Visibility.Hidden;
			break;
		}
		InitViewList();
	}

	private void InitViewList()
	{
		ViewList = new ObservableCollection<NewViewSize>();
		BitmapImage imageSource = new BitmapImage(new Uri("/Image/PicNEW/ShowSize.png", UriKind.Relative));
		ViewList.Add(new NewViewSize
		{
			ImageSource = imageSource,
			NameContent = "常见尺寸",
			Width = 1920,
			Height = 1080
		});
		ViewList.Add(new NewViewSize
		{
			ImageSource = imageSource,
			NameContent = "常见尺寸",
			Width = 1280,
			Height = 1024
		});
		ViewList.Add(new NewViewSize
		{
			ImageSource = imageSource,
			NameContent = "常见尺寸",
			Width = 1080,
			Height = 768
		});
		ViewList.Add(new NewViewSize
		{
			ImageSource = imageSource,
			NameContent = "常见尺寸",
			Width = 1024,
			Height = 768
		});
		ViewList.Add(new NewViewSize
		{
			ImageSource = imageSource,
			NameContent = "常见尺寸",
			Width = 800,
			Height = 600
		});
	}

	public void NewViewSizeSelectChange(object sender, RoutedEventArgs e)
	{
		if (sender is ShowImage { DataContext: NewViewSize dataContext })
		{
			Width = dataContext.Width;
			Height = dataContext.Height;
		}
	}

	public void SetBackgroundColor()
	{
		ColorPicker colorPicker = new ColorPicker(BackgroundColor);
		colorPicker.BrushChanged += (object sender, BrushChangedEventArgs e) =>
		{
			Brush brush = e.Brush;
			if (brush != null)
			{
				BackgroundColor = brush;
			}
		};
		colorPicker.Show();
	}

	public int GetHeight()
	{
		int num = Height;
		if (IsNeedSub)
		{
			num -= 128;
		}
		return num;
	}

	public int GetWidth()
	{
		return Width;
	}

	public void Confirm()
	{
		if (string.IsNullOrEmpty(CurrentViewName))
		{
			SYCMessageBox.Show("界面名称不能为空");
		}
		else
		{
			if (!Regex.IsMatch(CurrentViewName, "^(?!_)(?!.*?_$)[a-zA-Z0-9_\\u4e00-\\u9fa5]{1,50}$"))
			{
				SYCMessageBox.Show("抱歉，界面名称只能含有1-50个汉字、数字、字母、下划线，且不能以下划线开头和结尾!");
				return;
			}
			if (IsNeedSub && Height - 128 <= 0)
			{
				SYCMessageBox.Show("抱歉，减去非画面区域功能栏高度不能为0，请输入大于128的正整数高度!");
				return;
			}
			if (Height == 0 || Width == 0)
			{
				SYCMessageBox.Show("抱歉，宽高不能为0，请重新输入!");
				return;
			}
			if (!string.IsNullOrEmpty(OldViewName) && OldViewName == CurrentViewName)
			{
				RequestClose(false);
				return;
			}
			if (!File.Exists(DevelopmentFolder + CurrentViewName + ".view"))
			{
				RequestClose(true);
				return;
			}
			SYCMessageBox.Show($"项目目录<{DevelopmentFolder}>已存在<{CurrentViewName}>的界面！", "提示", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
		IsFocusUserAccount = true;
	}
}
