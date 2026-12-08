using System;
using System.Collections.Generic;

namespace Chart.Model;

public class AsObjectSetting
{
	public static AsObjectSetting Default => new AsObjectSetting();

	public bool IgnoreObject { get; set; }

	public bool IgnoreRedirect { get; set; }

	public bool IgnoreDecorator { get; set; }

	public bool EnumToString { get; set; }

	public IEnumerable<Type> IncludeConveters { get; set; }
}
