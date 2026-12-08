using System.Windows;

namespace SCMSExplorer;

public class ColorType
{
	public int NO { get; set; }

	public bool IsSelected { get; set; }

	public string Fill { get; set; }

	public string Foreground { get; set; }

	public string Background { get; set; }

	public string Border { get; set; }

	public Visibility PathVisibility { get; set; } = Visibility.Collapsed;
}
