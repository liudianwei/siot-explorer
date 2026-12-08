namespace SCMSExplorer.Pages.Puppages;

public class NewDevice_Syntec : NewDevice_Focas2
{
	public override string FileName { get; set; } = "Syntec.xls";

	public override bool EnableManualVariable { get; set; } = true;
}
