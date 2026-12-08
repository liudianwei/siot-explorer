using System.Runtime.CompilerServices;
using System.Windows.Media;
using SIOTGatewayAPI.Model;

namespace SCMSExplorer.Model;

public class GatewayInfoRow : DataGridRowWrap<GatewayInfoResult>
{
	private static readonly Brush WhileForeground = new SolidColorBrush(Colors.White);

	private static readonly Brush GreenForeground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#3BC00D"));

	private bool _isExist;

	public Brush Foreground
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				NotifyOfPropertyChange("Foreground");
			}
		}
	}

	public bool IsExist
	{
		get
		{
			return _isExist;
		}
		set
		{
			if (_isExist != value)
			{
				if (SetAndNotify(ref _isExist, value, "IsExist"))
				{
					Foreground = (value ? GreenForeground : WhileForeground);
				}
				NotifyOfPropertyChange("IsExist");
			}
		}
	}

	public GatewayInfoRow()
	{
		Foreground = WhileForeground;
	}
}
