using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using SYC.LogToFile;

namespace ProtocalManagement;

public class MachineVariableHelper
{
	public static string AutoArrayNamePrefix = "CNC_";

	private static Dictionary<string, List<MachineVariable>> _dicMachineVariables = new Dictionary<string, List<MachineVariable>>();

	public static List<MachineVariable> GetMachineVariables(string FileName)
	{
		string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "VariableConfigs", FileName);
		if (!File.Exists(filePath))
		{
			return null;
		}
		List<MachineVariable> listMachineVariable = new List<MachineVariable>();
		if (_dicMachineVariables.ContainsKey(filePath))
		{
			listMachineVariable.AddRange(_dicMachineVariables[filePath]);
		}
		else
		{
			try
			{
				IWorkbook workBook = null;
				using (FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
				{
					workBook = new HSSFWorkbook(fileStream);
				}
				ISheet sheet = workBook.GetSheetAt(0);
				for (int i = 1; i <= sheet.LastRowNum; i++)
				{
					IRow row = sheet.GetRow(i);
					if (row != null)
					{
						listMachineVariable.Add(new MachineVariable
						{
							GroupName = row.GetCell(1)?.ToString(),
							Describe = row.GetCell(2)?.ToString(),
							DataType = row.GetCell(3)?.ToString(),
							Address = row.GetCell(4)?.ToString()
						});
					}
				}
				_dicMachineVariables.Add(filePath, listMachineVariable);
			}
			catch (Exception ex)
			{
				SYCLog.Error("GetMachineVariables error" + ex);
			}
		}
		return listMachineVariable;
	}

	public static List<string> GetMachineVariableDataTypes(string FileName)
	{
		List<MachineVariable> list = GetMachineVariables(FileName);
		if (list == null)
		{
			return new List<string>();
		}
		return list.Select((MachineVariable p) => p.DataType).Distinct().ToList();
	}
}
