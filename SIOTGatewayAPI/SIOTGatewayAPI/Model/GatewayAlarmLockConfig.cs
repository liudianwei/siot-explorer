using System.Collections.Generic;

namespace SIOTGatewayAPI.Model;

public class GatewayAlarmLockConfig : CodeResultBase
{
	public List<GatewayAlarmLock> scmsalarmlock { get; set; }
}
