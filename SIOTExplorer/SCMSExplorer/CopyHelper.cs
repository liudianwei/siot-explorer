using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Xml.Serialization;

namespace SCMSExplorer;

public class CopyHelper
{
	public static T DeepCopyByXml<T>(T obj)
	{
		object obj2;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
			xmlSerializer.Serialize(memoryStream, obj);
			memoryStream.Seek(0L, SeekOrigin.Begin);
			obj2 = xmlSerializer.Deserialize(memoryStream);
			memoryStream.Close();
		}
		return (T)obj2;
	}

	public static T DeepCopyByBin<T>(T obj)
	{
		object obj2;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			binaryFormatter.Serialize(memoryStream, obj);
			memoryStream.Seek(0L, SeekOrigin.Begin);
			obj2 = binaryFormatter.Deserialize(memoryStream);
			memoryStream.Close();
		}
		return (T)obj2;
	}

	public static List<T> DeepListCopyByBin<T>(object List)
	{
		List<T> list = new List<T>();
		using MemoryStream memoryStream = new MemoryStream();
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		binaryFormatter.Serialize(memoryStream, List);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		list = binaryFormatter.Deserialize(memoryStream) as List<T>;
		memoryStream.Close();
		return list;
	}
}
