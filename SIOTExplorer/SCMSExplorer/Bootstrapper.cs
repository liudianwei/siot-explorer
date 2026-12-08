using System.Windows;
using SCMSExplorer.Pages;
using Stylet;
using StyletIoC;

namespace SCMSExplorer;

public class Bootstrapper : Bootstrapper<ShellViewModel>
{
	protected override void OnLaunch()
	{
		base.OnLaunch();
		IPCChannel.Instance.Start();
	}

	protected override void OnExit(ExitEventArgs e)
	{
		base.OnExit(e);
		IPCChannel.Instance.Close();
	}

	protected override void ConfigureIoC(IStyletIoCBuilder builder)
	{
		builder.Bind<StyletEnv>().ToSelf().InSingletonScope();
	}

	protected override void Configure()
	{
		StyletEnv.Instance = Container.Get<StyletEnv>();
	}
}
