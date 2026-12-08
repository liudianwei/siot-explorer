using System.Collections.Generic;
using SYC.Common;

namespace SIOTGatewayAPI;

public class Pdu : BaseNotifyPropertyChanged
{
	public int pduSize { get; set; }

	public List<PeriodGroup> periodGroup { get; set; }

	public List<PduCollection> pdu { get; set; }
}
