using System;
using System.Data;
using System.IO;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;

namespace SYC.ExcelHelper;

public class ExcelHelper
{
	public static void SimpleExportExcel(DataTable dt, string savePath)
	{
		try
		{
			IWorkbook workbook = new HSSFWorkbook();
			ISheet sheet = workbook.CreateSheet(dt.TableName ?? "sheet1");
			IRow rowH = sheet.CreateRow(0);
			ICellStyle cellStyle = workbook.CreateCellStyle();
			IDataFormat dataFormat = workbook.CreateDataFormat();
			cellStyle.DataFormat = dataFormat.GetFormat("@");
			foreach (DataColumn col in dt.Columns)
			{
				rowH.CreateCell(col.Ordinal).SetCellValue(col.Caption);
				rowH.Cells[col.Ordinal].CellStyle = cellStyle;
			}
			for (int i = 0; i < dt.Rows.Count; i++)
			{
				IRow row = sheet.CreateRow(i + 1);
				for (int j = 0; j < dt.Columns.Count; j++)
				{
					ICell cell = row.CreateCell(j);
					cell.SetCellValue(dt.Rows[i][j].ToString());
					cell.CellStyle = cellStyle;
				}
			}
			FileStream fileStream = new FileStream(savePath, FileMode.Create, FileAccess.Write);
			MemoryStream ms = new MemoryStream();
			workbook.Write(ms);
			byte[] bytes = ms.ToArray();
			fileStream.Write(bytes, 0, bytes.Length);
			fileStream.Flush();
			bytes = null;
			ms.Close();
			ms.Dispose();
			fileStream.Close();
			fileStream.Dispose();
			workbook.Close();
			sheet = null;
			workbook = null;
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}
}
