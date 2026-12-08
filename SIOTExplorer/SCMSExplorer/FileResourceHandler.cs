using System;
using System.IO;
using System.Net;
using CefSharp;

namespace SCMSExplorer;

internal class FileResourceHandler : ResourceHandler
{
	private static readonly string chartFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "chart");

	public FileResourceHandler()
		: base("text/html", (Stream)null, false, (string)null)
	{
	}

	public override CefReturnValue ProcessRequestAsync(IRequest request, ICallback callback)
	{
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		Uri uri = new Uri(request.Url);
		string text = WebUtility.UrlDecode(uri.AbsolutePath);
		text = text.Replace('/', '\\');
		if (uri.IsFile && File.Exists(text))
		{
			string extension = Path.GetExtension(uri.AbsolutePath);
			string mimeType = "application/octet-stream";
			switch (extension)
			{
			case ".htm":
			case ".html":
				mimeType = "text/html";
				break;
			case ".js":
				mimeType = "text/javascript";
				break;
			case ".css":
				mimeType = "text/css";
				break;
			case ".txt":
				mimeType = "text/plain";
				break;
			case ".png":
				mimeType = "image/png";
				break;
			case ".jpg":
			case ".jpeg":
				mimeType = "image/jpeg";
				break;
			}
			((ResourceHandler)this).MimeType = mimeType;
			((ResourceHandler)this).Stream = File.OpenRead(text);
			callback.Continue();
			return (CefReturnValue)1;
		}
		return ((ResourceHandler)this).ProcessRequestAsync(request, callback);
	}
}
