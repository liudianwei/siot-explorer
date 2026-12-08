using System;
using System.Collections.Generic;
using System.IO;
using ICSharpCode.SharpZipLib.Checksum;
using ICSharpCode.SharpZipLib.Core;
using ICSharpCode.SharpZipLib.Zip;

namespace SCMSExplorer;

public class ZipHelper
{
	public Dictionary<string, byte[]> data = new Dictionary<string, byte[]>();

	public void Load(string fileName)
	{
		using FileStream baseInputStream = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.Read);
		using ZipInputStream zipInputStream = new ZipInputStream(baseInputStream);
		byte[] buffer = new byte[2048];
		ZipEntry nextEntry;
		while ((nextEntry = zipInputStream.GetNextEntry()) != null)
		{
			using MemoryStream memoryStream = ((nextEntry.Size > 0) ? new MemoryStream((int)nextEntry.Size) : new MemoryStream());
			StreamUtils.Copy(zipInputStream, memoryStream, buffer);
			memoryStream.Flush();
			string name = nextEntry.Name;
			name = name.Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar);
			data.Add(name, memoryStream.ToArray());
		}
	}

	public void Save(string fileName)
	{
		if (File.Exists(fileName))
		{
			File.Delete(fileName);
		}
		using FileStream baseOutputStream = new FileStream(fileName, FileMode.Create, FileAccess.ReadWrite, FileShare.None);
		using ZipOutputStream zipOutputStream = new ZipOutputStream(baseOutputStream);
		zipOutputStream.SetLevel(9);
		Crc32 crc = new Crc32();
		foreach (KeyValuePair<string, byte[]> datum in data)
		{
			ZipEntry zipEntry = new ZipEntry(datum.Key);
			zipEntry.DateTime = DateTime.Now;
			zipEntry.Size = datum.Value.LongLength;
			crc.Reset();
			crc.Update(datum.Value);
			zipEntry.Crc = crc.Value;
			zipOutputStream.PutNextEntry(zipEntry);
			zipOutputStream.Write(datum.Value, 0, datum.Value.Length);
		}
		zipOutputStream.Finish();
		zipOutputStream.Flush();
		zipOutputStream.Close();
	}

	public void SetData(string name, Stream data_block)
	{
		name = name.Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar);
		data_block.Flush();
		data_block.Seek(0L, SeekOrigin.Begin);
		byte[] array = new byte[data_block.Length];
		data_block.Read(array, 0, (int)data_block.Length);
		data[name] = array;
	}

	public Stream GetData(string name)
	{
		name = name.Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar);
		if (!data.ContainsKey(name))
		{
			return null;
		}
		return new MemoryStream(data[name], writable: false);
	}
}
