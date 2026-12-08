using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSFileManageDeviceData")]
public class SCMSFileManageDeviceData
{
	[Key]
	public Guid DID { get; set; }

	[Required]
	public string DataTitle { get; set; }

	public int DataType { get; set; }

	public Guid AID { get; set; }

	public string FileName { get; set; }

	public string FileType { get; set; }

	[Required]
	public string AddPerson { get; set; }

	public DateTime AddTime { get; set; }
}
