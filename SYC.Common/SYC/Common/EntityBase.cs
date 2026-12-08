using Newtonsoft.Json;

namespace SYC.Common;

public class EntityBase : NotifyPropertyChangedBase
{
	public EntityBase DeepCopy()
	{
		return (EntityBase)JsonConvert.DeserializeObject(JsonConvert.SerializeObject(this), GetType());
	}
}
