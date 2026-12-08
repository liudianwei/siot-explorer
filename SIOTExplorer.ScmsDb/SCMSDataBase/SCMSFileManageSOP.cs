using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSFileManageSOP")]
public class SCMSFileManageSOP
{
	[Key]
	public Guid SID { get; set; }

	[Required]
	public string SOPTitle { get; set; }

	public int SOPType { get; set; }

	public Guid AID { get; set; }

	public string SOPDesc { get; set; }

	[Required]
	public string AddPerson { get; set; }

	public DateTime AddTime { get; set; }
}
