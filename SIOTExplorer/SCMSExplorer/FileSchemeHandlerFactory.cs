using CefSharp;

namespace SCMSExplorer;

internal class FileSchemeHandlerFactory : ISchemeHandlerFactory
{
	public IResourceHandler Create(IBrowser browser, IFrame frame, string schemeName, IRequest request)
	{
		return (IResourceHandler)(object)new FileResourceHandler();
	}
}
