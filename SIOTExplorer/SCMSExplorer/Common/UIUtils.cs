using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Forms;
using System.Windows.Media;
using System.Windows.Threading;
using SYC.CustomMessageBox;

namespace SCMSExplorer.Common;

public static class UIUtils
{
	public static T1 FindVisualChild<T1>(DependencyObject obj) where T1 : DependencyObject
	{
		if (obj != null)
		{
			for (int i = 0; i < VisualTreeHelper.GetChildrenCount(obj); i++)
			{
				DependencyObject child = VisualTreeHelper.GetChild(obj, i);
				if (child != null && child is T1)
				{
					return (T1)child;
				}
				T1 val = FindVisualChild<T1>(child);
				if (val != null)
				{
					return val;
				}
			}
		}
		return null;
	}

	public static System.Windows.Controls.DataGridCell GetCell(this System.Windows.Controls.DataGrid data, int row, int column)
	{
		DataGridRow row2 = data.GetRow(row);
		if (row2 != null)
		{
			DataGridCellsPresenter dataGridCellsPresenter = FindVisualChild<DataGridCellsPresenter>(row2);
			if (dataGridCellsPresenter == null)
			{
				data.ScrollIntoView(row2, data.Columns[column]);
				dataGridCellsPresenter = FindVisualChild<DataGridCellsPresenter>(row2);
			}
			return (System.Windows.Controls.DataGridCell)dataGridCellsPresenter.ItemContainerGenerator.ContainerFromIndex(column);
		}
		return null;
	}

	public static DataGridRow GetRow(this System.Windows.Controls.DataGrid data, int index)
	{
		DataGridRow dataGridRow = (DataGridRow)data.ItemContainerGenerator.ContainerFromIndex(index);
		if (dataGridRow == null)
		{
			data.ScrollIntoView(data.Items[index]);
			dataGridRow = (DataGridRow)data.ItemContainerGenerator.ContainerFromIndex(index);
		}
		return dataGridRow;
	}

	public static void TryFocus(this System.Windows.Controls.DataGrid data, object obj, int start = 0)
	{
		System.Windows.Application.Current.Dispatcher.BeginInvoke(DispatcherPriority.Render, (Action)(() =>
		{
			int row = data.Items.IndexOf(obj);
			for (int i = start; i < data.Columns.Count; i++)
			{
				System.Windows.Controls.TextBox textBox = FindVisualChild<System.Windows.Controls.TextBox>(data.GetCell(row, i));
				if (textBox != null && textBox.IsEnabled && !textBox.IsReadOnly)
				{
					textBox.Focus();
					break;
				}
			}
		}));
	}

	public static bool CheckExport(string filter, string defaultFileName, out string filePath)
	{
		filePath = null;
		SaveFileDialog saveFileDialog = new SaveFileDialog();
		saveFileDialog.Filter = filter ?? "All files (*.*)|*.*";
		saveFileDialog.RestoreDirectory = true;
		saveFileDialog.FileName = defaultFileName;
		if (saveFileDialog.ShowDialog() == DialogResult.OK)
		{
			try
			{
				if (File.Exists(saveFileDialog.FileName))
				{
					File.OpenWrite(saveFileDialog.FileName).Close();
				}
				filePath = saveFileDialog.FileName;
			}
			catch
			{
				SYCMessageBox.Show("抱歉，导出失败，该文件被占用，请检查是否已打开该文件！");
			}
		}
		return filePath != null;
	}

	public static bool CheckImport(string filter, out string filePath)
	{
		filePath = null;
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = filter ?? "All files (*.*)|*.*";
		openFileDialog.RestoreDirectory = true;
		if (openFileDialog.ShowDialog() == DialogResult.OK)
		{
			filePath = openFileDialog.FileName;
		}
		return filePath != null;
	}
}
