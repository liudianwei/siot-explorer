using System.Windows.Media.Animation;

namespace ProductFlow.Floating;

public interface IStoryboardFloatingAdapter : IFloatingAdapter
{
	Storyboard Storyboard { get; }
}
