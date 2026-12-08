using System;
using System.Linq;
using System.Runtime.CompilerServices;
using BaseDataBase;
using SYC.CustomMessageBox;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class NewGlobalScriptViewModel : AutoScreen
{
	public string Name
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Name");
			}
		}
	}

	public void Save()
	{
		if (string.IsNullOrEmpty(Name))
		{
			return;
		}
		using (BaseDbContext baseDbContext = new BaseDbContext())
		{
			if (baseDbContext.scmsTree.SingleOrDefault((scmsTree p) => p.nodeName == Name && p.nodeType == "script") != null)
			{
				SYCMessageBox.Show($"已存在<{Name}>的全局脚本！");
				return;
			}
		}
		RequestClose(true);
	}
}
