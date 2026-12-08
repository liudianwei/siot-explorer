using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using Stylet;

namespace SCMSExplorer.Development.Windows;

public class SelectFlowPipeStyleViewModel : Stylet.Screen
{
	public class FlowPipeModel
	{
		public System.Windows.Media.Brush LineStroke { get; set; }

		public System.Windows.Media.Brush FlowPipeFill { get; set; }
	}

	private bool _hasSelected;

	public Action<System.Windows.Media.Brush, System.Windows.Media.Brush> SelectedAction
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("SelectedAction");
			}
		}
	}

	public FlowPipeModel SelectedItemCube
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("SelectedItemCube");
			}
		}
	}

	public List<FlowPipeModel> CubeFlowPipeList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CubeFlowPipeList");
			}
		}
	}

	public FlowPipeModel SelectedItemPlane
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("SelectedItemPlane");
			}
		}
	}

	public List<FlowPipeModel> PlaneFlowPipeList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("PlaneFlowPipeList");
			}
		}
	}

	public SelectFlowPipeStyleViewModel()
	{
		CubeFlowPipeList = new List<FlowPipeModel>();
		PlaneFlowPipeList = new List<FlowPipeModel>();
		Init();
	}

	public SelectFlowPipeStyleViewModel(string argLineStroke, string argFill)
	{
		CubeFlowPipeList = new List<FlowPipeModel>();
		PlaneFlowPipeList = new List<FlowPipeModel>();
		Init();
		SetSelected(argLineStroke, argFill);
	}

	private void SetSelected(string argLineStroke, string argFill)
	{
		try
		{
			foreach (FlowPipeModel cubeFlowPipe in CubeFlowPipeList)
			{
				if (cubeFlowPipe.LineStroke.ToString() == argLineStroke.ToString() && cubeFlowPipe.FlowPipeFill.ToString() == argFill.ToString())
				{
					SelectedItemCube = cubeFlowPipe;
					return;
				}
			}
			foreach (FlowPipeModel planeFlowPipe in PlaneFlowPipeList)
			{
				if (planeFlowPipe.LineStroke.ToString() == argLineStroke.ToString() && planeFlowPipe.FlowPipeFill.ToString() == argFill.ToString())
				{
					SelectedItemPlane = planeFlowPipe;
					break;
				}
			}
		}
		catch
		{
		}
	}

	private void Init()
	{
		CubeFlowPipeList.Add(new FlowPipeModel
		{
			LineStroke = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#7A7A7A")),
			FlowPipeFill = new LinearGradientBrush
			{
				StartPoint = new System.Windows.Point(0.0, 0.5),
				EndPoint = new System.Windows.Point(1.0, 0.5),
				GradientStops = new GradientStopCollection
				{
					new GradientStop((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#858A93"), 0.0),
					new GradientStop((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#DEE2E8"), 0.5),
					new GradientStop((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#858A93"), 1.0)
				},
				RelativeTransform = new RotateTransform(90.0, 0.5, 0.5)
			}
		});
		CubeFlowPipeList.Add(new FlowPipeModel
		{
			LineStroke = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#22758B")),
			FlowPipeFill = new LinearGradientBrush
			{
				StartPoint = new System.Windows.Point(0.0, 0.5),
				EndPoint = new System.Windows.Point(1.0, 0.5),
				GradientStops = new GradientStopCollection
				{
					new GradientStop((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#1CC7F2"), 0.0),
					new GradientStop((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#8DE8FF"), 0.5),
					new GradientStop((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#1CC7F2"), 1.0)
				},
				RelativeTransform = new RotateTransform(90.0, 0.5, 0.5)
			}
		});
		CubeFlowPipeList.Add(new FlowPipeModel
		{
			LineStroke = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#FFF45C")),
			FlowPipeFill = new LinearGradientBrush
			{
				StartPoint = new System.Windows.Point(0.0, 0.5),
				EndPoint = new System.Windows.Point(1.0, 0.5),
				GradientStops = new GradientStopCollection
				{
					new GradientStop((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#4C79BA"), 0.0),
					new GradientStop((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#9AC5FF"), 0.5),
					new GradientStop((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#4C79BA"), 1.0)
				},
				RelativeTransform = new RotateTransform(90.0, 0.5, 0.5)
			}
		});
		CubeFlowPipeList.Add(new FlowPipeModel
		{
			LineStroke = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#5B8EEE")),
			FlowPipeFill = new LinearGradientBrush
			{
				StartPoint = new System.Windows.Point(0.0, 0.5),
				EndPoint = new System.Windows.Point(1.0, 0.5),
				GradientStops = new GradientStopCollection
				{
					new GradientStop((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#314160"), 0.0),
					new GradientStop((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#355AA0"), 0.5),
					new GradientStop((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#314160"), 1.0)
				},
				RelativeTransform = new RotateTransform(90.0, 0.5, 0.5)
			}
		});
		PlaneFlowPipeList.Add(new FlowPipeModel
		{
			LineStroke = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#AAAAAA")),
			FlowPipeFill = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#D7D7D7"))
		});
		PlaneFlowPipeList.Add(new FlowPipeModel
		{
			LineStroke = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#0EB0D8")),
			FlowPipeFill = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#8CD5E9"))
		});
		PlaneFlowPipeList.Add(new FlowPipeModel
		{
			LineStroke = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#FFF45C")),
			FlowPipeFill = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#739EDC"))
		});
		PlaneFlowPipeList.Add(new FlowPipeModel
		{
			LineStroke = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#5387E9")),
			FlowPipeFill = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#33466C"))
		});
	}

	public void SelectFlowPipe(object sender, MouseButtonEventArgs e)
	{
		if (sender is Border border)
		{
			_hasSelected = true;
			if (border.DataContext is FlowPipeModel flowPipeModel)
			{
				SelectedAction?.Invoke(flowPipeModel.FlowPipeFill, flowPipeModel.LineStroke);
			}
			Close();
		}
	}

	protected override void OnViewLoaded()
	{
		if (View is Window window)
		{
			System.Drawing.Point position = System.Windows.Forms.Cursor.Position;
			float num = Graphics.FromHwnd(IntPtr.Zero).DpiX / 96f;
			position.X = (int)((float)position.X / num);
			position.Y = (int)((float)position.Y / num);
			double primaryScreenHeight = SystemParameters.PrimaryScreenHeight;
			window.Top = (((double)(position.Y + 10) + window.Height > primaryScreenHeight) ? (primaryScreenHeight - window.Height) : ((double)(position.Y + 10)));
			window.Left = (((double)position.X - window.Width - 20.0 < 0.0) ? 0.0 : ((double)position.X - window.Width - 20.0));
			window.Deactivated += W_Deactivated;
		}
		base.OnViewLoaded();
	}

	private void W_Deactivated(object sender, EventArgs e)
	{
		if (!_hasSelected)
		{
			Close();
		}
	}

	private void Close()
	{
		if (View is Window window)
		{
			window.Close();
		}
	}
}
