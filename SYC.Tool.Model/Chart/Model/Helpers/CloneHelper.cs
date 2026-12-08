using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace Chart.Model.Helpers;

public static class CloneHelper
{
	public static T CloneByBinary<T>(T @object)
	{
		BinaryFormatter bf = new BinaryFormatter();
		using MemoryStream ms = new MemoryStream();
		bf.Serialize(ms, @object);
		ms.Seek(0L, SeekOrigin.Begin);
		return (T)bf.Deserialize(ms);
	}
}
