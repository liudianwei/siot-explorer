using System;

namespace SCMSExplorer.Model;

public class CustomException : Exception
{
	public int Code { get; set; }

	public CustomException()
	{
	}

	public CustomException(string message, int code)
		: base(message)
	{
		Code = code;
	}
}
