using System.Collections.Generic;
using BaseDataBase;

namespace SCMSExplorer.Pages.Puppages;

public class ChangeAlarmType
{
	public List<scmsAlarmType> ModifyList { get; set; } = new List<scmsAlarmType>();

	public List<scmsAlarmType> DeleteList { get; set; } = new List<scmsAlarmType>();
}
