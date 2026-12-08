using System;
using System.Windows;

namespace ProductFlow.Flushing;

public interface IProductContentAdapter
{
	Func<UIElement> MakeContent(IProductContentMakeContext context);

	void UpdateContent(IProductContentMakeContext context);
}
