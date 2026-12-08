using System.Windows.Media;

namespace SCMSExplorer.Development.Windows;

public class NewViewSize
{
	public ImageSource ImageSource { get; set; }

	public string NameContent { get; set; }

	public string SizeContent => Width + "*" + Height;

	public int Height { get; set; }

	public int Width { get; set; }
}
