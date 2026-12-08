using Stylet;
using StyletIoC;

namespace SCMSExplorer;

public class StyletEnv
{
	public static StyletEnv Instance { get; internal set; }

	[Inject]
	public IContainer Container { get; private set; }

	[Inject]
	public IWindowManager WindowManager { get; private set; }

	[Inject]
	public IViewManager ViewManager { get; private set; }

	[Inject]
	public IEventAggregator EventAggregator { get; private set; }
}
