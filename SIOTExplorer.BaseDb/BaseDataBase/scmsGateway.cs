using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BaseDataBase;

[Table("scmsGateway")]
public class scmsGateway
{
	[Key]
	public Guid Id { get; set; }

	[Required]
	[MaxLength(255)]
	[Index]
	public string Name { get; set; }

	[Required]
	[MaxLength(255)]
	[Index]
	public string IP { get; set; }

	public int Port { get; set; }

	[MaxLength(255)]
	[Index]
	public string SN { get; set; }

	public string Desc { get; set; }

	[Required]
	[Index]
	public Guid FatherId { get; set; }

	public bool IsPermanentAuth { get; set; }

	public DateTime AuthTime { get; set; }

	public long AuthPoints { get; set; }

	public long? AuthDevices { get; set; }

	[Required]
	[Index]
	public DateTime CreateTime { get; set; }

	[Required]
	[Index]
	public DateTime ModifyTime { get; set; }

	public bool AuthProbation { get; set; }

	public string Ext1 { get; set; }

	public string Ext2 { get; set; }
}
