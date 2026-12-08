using System;
using System.Collections.Generic;
using System.IO;
using ICSharpCode.SharpZipLib.Checksum;
using ICSharpCode.SharpZipLib.Core;
using ICSharpCode.SharpZipLib.Zip;

namespace SYC.DataSetHelper;

public class ZipHelper
{
	public Dictionary<string, byte[]> data = new Dictionary<string, byte[]>();

	public void Load(string fileName)
	{
		using FileStream zipFileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.Read);
		using ZipInputStream zipInput = new ZipInputStream(zipFileStream);
		byte[] tmp_buff = new byte[2048];
		ZipEntry entry;
		while ((entry = zipInput.GetNextEntry()) != null)
		{
			using MemoryStream ms = ((entry.Size > 0) ? new MemoryStream((int)entry.Size) : new MemoryStream());
			StreamUtils.Copy(zipInput, ms, tmp_buff);
			ms.Flush();
			string resultingName = entry.Name;
			resultingName = resultingName.Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar);
			data.Add(resultingName, ms.ToArray());
		}
	}

	public void Save(string fileName)
	{
		if (File.Exists(fileName))
		{
			File.Delete(fileName);
		}
		using FileStream zipFileStream = new FileStream(fileName, FileMode.Create, FileAccess.ReadWrite, FileShare.None);
		using ZipOutputStream zipOutput = new ZipOutputStream(zipFileStream);
		zipOutput.SetLevel(9);
		Crc32 crc = new Crc32();
		foreach (KeyValuePair<string, byte[]> pair in data)
		{
			ZipEntry entry = new ZipEntry(pair.Key);
			entry.DateTime = DateTime.Now;
			entry.Size = pair.Value.LongLength;
			crc.Reset();
			crc.Update(pair.Value);
			entry.Crc = crc.Value;
			zipOutput.PutNextEntry(entry);
			zipOutput.Write(pair.Value, 0, pair.Value.Length);
		}
		zipOutput.Finish();
		zipOutput.Flush();
		zipOutput.Close();
	}

	public void SetData(string name, Stream data_block)
	{
		name = name.Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar);
		data_block.Flush();
		data_block.Seek(0L, SeekOrigin.Begin);
		byte[] bytes = new byte[data_block.Length];
		data_block.Read(bytes, 0, (int)data_block.Length);
		data[name] = bytes;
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
