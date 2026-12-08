using System;
using System.Collections.Generic;
using SYC.IOService.Models;

namespace SYC.IOService;

public interface IIODriven : IDisposable
{
	ResponseData SingleRead(string tagName);

	IDictionary<string, ResponseData> MultipleRead(IList<string> tagNames);

	int SingleWrite(string tagName, object value);

	int SingleWrite(string tagName, string value);

	IDictionary<string, int> MultipleWrite(IDictionary<string, object> tagValues);

	IDictionary<string, int> MultipleWrite(IDictionary<string, string> tagValues);

	int Exit();
}
