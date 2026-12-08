using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows.Media;
using Chart.Bar.Data;
using Chart.Dashboard.Data;
using Chart.Line.Data;
using Chart.LineBar.Data;
using Chart.Pie.Data;
using ProductFlow.Settings;
using ProductFlow.Settings.Information;
using SCMSExplorerData;
using SYC.CustomMessageBox;
using SYCCustomControl;
using Stylet;

namespace SCMSExplorer.Development.Windows;

public class TagReplaceViewModel : AutoScreen
{
	public enum DataSort
	{
		OriginalNameAescending,
		OriginalNameDescending,
		ReplaceNameAescending,
		ReplaceNameDescending
	}

	public class DataItem : ValidatingModelBase
	{
		public int No
		{
			get;
			[CompilerGenerated]
			set
			{
				if (field != value)
				{
					field = value;
					OnPropertyChanged("No");
				}
			}
		}

		public string OriginalName
		{
			get;
			[CompilerGenerated]
			set
			{
				if (!string.Equals(field, value, StringComparison.Ordinal))
				{
					field = value;
					OnPropertyChanged("OriginalName");
				}
			}
		}

		public ObservableCollection<MultiColorTextBlock.DataItem> DataItems
		{
			get;
			[CompilerGenerated]
			set
			{
				if (!object.Equals(field, value))
				{
					field = value;
					OnPropertyChanged("DataItems");
				}
			}
		}

		public string ReplaceName
		{
			get;
			[CompilerGenerated]
			set
			{
				if (!string.Equals(field, value, StringComparison.Ordinal))
				{
					field = value;
					OnPropertyChanged("ReplaceName");
				}
			}
		}
	}

	private Dictionary<string, string> viewTags;

	private Dictionary<string, string> tags;

	private DataSort dataSort;

	public string QueryWord
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("QueryWord");
			}
		}
	}

	public string ReplaceWord
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ReplaceWord");
			}
		}
	}

	public int TotalAmount
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("TotalAmount");
			}
		}
	}

	public ObservableCollection<DataItem> Datas
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("Datas");
			}
		}
	}

	public DataUndoBuffer UndoBuff
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("UndoBuff");
			}
		}
	}

	public TagReplaceViewModel()
	{
		QueryWord = string.Empty;
		ReplaceWord = string.Empty;
		Datas = new ObservableCollection<DataItem>();
		viewTags = new Dictionary<string, string>();
		tags = new Dictionary<string, string>();
		RefreshTags();
		Init();
		UndoBuff = new DataUndoBuffer();
	}

	private void RefreshTags()
	{
	}

	private void Init()
	{
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel != null)
		{
			List<string> list = new List<string>();
			IEnumerable<string> collection = currentDesignerViewModel.CommonButtonList.Select((CommonButtonItem l) => l.TagName);
			list.AddRange(collection);
			IEnumerable<string> collection2 = currentDesignerViewModel.PressButtonList.Select((PressButtonItem l) => l.TagName);
			list.AddRange(collection2);
			IEnumerable<string> collection3 = currentDesignerViewModel.SwitchList.Select((SwitchItem l) => l.TagName);
			list.AddRange(collection3);
			IEnumerable<string> collection4 = currentDesignerViewModel.InputDataList.Select((InputDataItem l) => l.TagName);
			list.AddRange(collection4);
			IEnumerable<string> collection5 = currentDesignerViewModel.DataAnimationList.Select((DataAnimationItem l) => l.TagName);
			list.AddRange(collection5);
			IEnumerable<string> collection6 = currentDesignerViewModel.RWDataList.Select((RWDataItem l) => l.TagName);
			list.AddRange(collection6);
			foreach (MatrixGridAnimationItem matrixGridAnimation in currentDesignerViewModel.MatrixGridAnimationList)
			{
				IEnumerable<string> collection7 = matrixGridAnimation.MatrixGridDatas.Select((MatrixGridDataItem l) => l.TagName);
				list.AddRange(collection7);
				IEnumerable<string> collection8 = from l in matrixGridAnimation.MatrixCellStyles
					where !string.IsNullOrEmpty(l.TagDataType)
					select l.TagName;
				list.AddRange(collection8);
			}
			foreach (MatrixGridSetAnimationItem matrixGridSetAnimation in currentDesignerViewModel.MatrixGridSetAnimationList)
			{
				IEnumerable<string> collection9 = matrixGridSetAnimation.MatrixGridDatas.Select((MatrixGridDataItem l) => l.TagName);
				list.AddRange(collection9);
			}
			IEnumerable<string> collection10 = currentDesignerViewModel.AlarmTagItemList.Select((AlarmTagItem l) => l.TagName);
			list.AddRange(collection10);
			IEnumerable<string> collection11 = from l in currentDesignerViewModel.FlowPipeAnimationList
				where !string.IsNullOrEmpty(l.LineTagDataType)
				select l.LineTagName;
			list.AddRange(collection11);
			IEnumerable<string> collection12 = from l in currentDesignerViewModel.FlowPipeAnimationList
				where !string.IsNullOrEmpty(l.SpeedTagDataType)
				select l.SpeedTagName;
			list.AddRange(collection12);
			IEnumerable<string> collection13 = from l in currentDesignerViewModel.TankAnimationList
				where !string.IsNullOrEmpty(l.FillTagDataType)
				select l.FillTagName;
			list.AddRange(collection13);
			IEnumerable<string> collection14 = from l in currentDesignerViewModel.TankAnimationList
				where !string.IsNullOrEmpty(l.TagDataTypeMax)
				select l.TagNameMax;
			list.AddRange(collection14);
			IEnumerable<string> collection15 = from l in currentDesignerViewModel.TankAnimationList
				where !string.IsNullOrEmpty(l.TagDataTypeMin)
				select l.TagNameMin;
			list.AddRange(collection15);
			foreach (TankAnimationItem tankAnimation in currentDesignerViewModel.TankAnimationList)
			{
				IEnumerable<string> collection16 = from l in tankAnimation.TankAuxiliaryLineList
					where !string.IsNullOrEmpty(l.TagDataType)
					select l.TagName;
				list.AddRange(collection16);
			}
			foreach (ProductFlowElement productFlowElement in currentDesignerViewModel.ProductFlowElementList)
			{
				IEnumerable<string> collection17 = productFlowElement.CorrelationInfos.Select((CorrelationInfo l) => l.Info.VariableName);
				list.AddRange(collection17);
			}
			IEnumerable<string> collection18 = currentDesignerViewModel.MovableProductFlowElementList.Select((MovableProductFlowElement l) => l.SpeedVariable);
			list.AddRange(collection18);
			IEnumerable<string> collection19 = currentDesignerViewModel.MovableProductFlowElementList.Select((MovableProductFlowElement l) => l.EntryVariable);
			list.AddRange(collection19);
			foreach (MovableProductFlowElement movableProductFlowElement in currentDesignerViewModel.MovableProductFlowElementList)
			{
				IEnumerable<string> collection20 = movableProductFlowElement.CorrelationInfos.Select((CorrelationInfo l) => l.Info.VariableName);
				list.AddRange(collection20);
			}
			IEnumerable<string> collection21 = currentDesignerViewModel.StatusAnimationList.Select((StatusAnimationItem l) => l.TagName);
			list.AddRange(collection21);
			IEnumerable<string> collection22 = currentDesignerViewModel.TextAnimationList.Select((TextAnimationItem l) => l.TagName);
			list.AddRange(collection22);
			IEnumerable<string> collection23 = currentDesignerViewModel.ImageAnimationList.Select((ImageAnimationItem l) => l.TagName);
			list.AddRange(collection23);
			foreach (PieChartElement pieChartItem in currentDesignerViewModel.PieChartItemList)
			{
				IEnumerable<string> collection24 = pieChartItem.Variables.Select((PieVariable l) => l.VariableName);
				list.AddRange(collection24);
			}
			foreach (DashboardChartElement dashBoardChartItem in currentDesignerViewModel.DashBoardChartItemList)
			{
				IEnumerable<string> collection25 = dashBoardChartItem.Variables.Select((DashboardVariable l) => l.VariableName);
				list.AddRange(collection25);
			}
			foreach (LineChartElement lineChartItem in currentDesignerViewModel.LineChartItemList)
			{
				IEnumerable<string> collection26 = lineChartItem.Variables.Select((LineVariable l) => l.VariableName);
				list.AddRange(collection26);
			}
			foreach (BarChartElement barChartItem in currentDesignerViewModel.BarChartItemList)
			{
				IEnumerable<string> collection27 = barChartItem.Variables.Select((BarVariable l) => l.VariableName);
				list.AddRange(collection27);
			}
			foreach (LineBarChartElement lineBarChartItem in currentDesignerViewModel.LineBarChartItemList)
			{
				IEnumerable<string> collection28 = lineBarChartItem.Variables.Select((LineBarVariable l) => l.VariableName);
				list.AddRange(collection28);
			}
			foreach (EventScriptItem eventScript in currentDesignerViewModel.EventScriptList)
			{
				string script = eventScript.Script;
				string pattern = "DA.Read[(][\\s]*?\\\"[\\S]+\\\"";
				foreach (Match item in Regex.Matches(script, pattern))
				{
					pattern = "DA.Read[(][\\s]*?";
					string input = Regex.Replace(item.Value, pattern, "");
					pattern = "\\\"";
					input = Regex.Replace(input, pattern, "");
					if (tags.ContainsKey(input))
					{
						list.Add(input);
					}
				}
				pattern = "call[\\s]+DA.Write[(][\\s]*?\\\"[\\S]+\\\"";
				foreach (Match item2 in Regex.Matches(script, pattern))
				{
					pattern = "call[\\s]+DA.Write[(][\\s]*?\\\"";
					string input2 = Regex.Replace(item2.Value, pattern, "");
					pattern = "\\\"";
					input2 = Regex.Replace(input2, pattern, "");
					if (tags.ContainsKey(input2))
					{
						list.Add(input2);
					}
				}
			}
			list = (from l in list.Distinct()
				where !string.IsNullOrEmpty(l)
				orderby l
				select l).ToList();
			viewTags = list.ToDictionary((string item) => item, (string item) => string.Empty);
		}
		RefreshDatas();
	}

	private void RefreshDatas()
	{
		List<KeyValuePair<string, string>> list = viewTags.ToList();
		if (!string.IsNullOrEmpty(QueryWord))
		{
			list = list.Where((KeyValuePair<string, string> l) => l.Key.Contains(QueryWord)).ToList();
		}
		List<DataItem> list2 = new List<DataItem>();
		int num = 0;
		foreach (KeyValuePair<string, string> item2 in list)
		{
			num++;
			List<MultiColorTextBlock.DataItem> list3 = new List<MultiColorTextBlock.DataItem>();
			string key = item2.Key;
			string queryWord = QueryWord;
			if (!string.IsNullOrEmpty(queryWord))
			{
				int length = key.Length;
				int num2 = 0;
				foreach (Match item3 in Regex.Matches(key, queryWord))
				{
					int index = item3.Index;
					if (index > 0 && num2 < index)
					{
						int length2 = index - num2;
						string text = key.Substring(num2, length2);
						list3.Add(new MultiColorTextBlock.DataItem
						{
							Text = text,
							Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F5F5F5"))
						});
						num2 += index;
					}
					num2 += queryWord.Length;
					list3.Add(new MultiColorTextBlock.DataItem
					{
						Text = queryWord,
						Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D8A30A"))
					});
				}
				if (num2 < length)
				{
					int length3 = length - num2;
					string text2 = key.Substring(num2, length3);
					list3.Add(new MultiColorTextBlock.DataItem
					{
						Text = text2,
						Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F5F5F5"))
					});
				}
			}
			else
			{
				list3.Add(new MultiColorTextBlock.DataItem
				{
					Text = key,
					Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F5F5F5"))
				});
			}
			DataItem item = new DataItem
			{
				No = num,
				OriginalName = item2.Key,
				ReplaceName = item2.Value,
				DataItems = new ObservableCollection<MultiColorTextBlock.DataItem>(list3)
			};
			list2.Add(item);
		}
		Datas = new ObservableCollection<DataItem>(list2);
		TotalAmount = Datas.Count;
	}

	public void QueryWordTextChanged()
	{
		RefreshDatas();
	}

	public void Replace()
	{
		if (string.IsNullOrEmpty(QueryWord))
		{
			SYCMessageBox.Show("查找内容不能为空！");
			return;
		}
		foreach (DataItem data in Datas)
		{
			string text = data.OriginalName.Replace(QueryWord, ReplaceWord);
			if (string.IsNullOrEmpty(text))
			{
				SYCMessageBox.Show($"序号【{data.No}】的替换变量不能为空！");
				return;
			}
			if (tags.ContainsKey(text))
			{
				string text2 = string.Empty;
				if (tags.ContainsKey(data.OriginalName))
				{
					text2 = tags[data.OriginalName];
				}
				string text3 = tags[text];
				if (text2 != text3)
				{
					SYCMessageBox.Show($"序号【{data.No}】的替换变量类型错误，请确保其为【{text2}】类型！");
					return;
				}
				continue;
			}
			SYCMessageBox.Show($"序号【{data.No}】的替换变量【{text}】不存在！");
			return;
		}
		if (Datas.Count <= 0)
		{
			return;
		}
		if (UndoBuff != null)
		{
			DataCache argDataCache = new DataCache
			{
				QueryWord = QueryWord,
				ReplaceWord = ReplaceWord,
				Tags = new Dictionary<string, string>(viewTags)
			};
			UndoBuff.AddCommand(argDataCache);
		}
		foreach (DataItem data2 in Datas)
		{
			string value = (data2.ReplaceName = data2.OriginalName.Replace(QueryWord, ReplaceWord));
			if (viewTags.ContainsKey(data2.OriginalName))
			{
				viewTags[data2.OriginalName] = value;
			}
		}
		RefreshDatas();
		SYCMessageBox.Show("已经成功查找并完成替换，保存后生效！");
	}

	public void Withdraw()
	{
		if (UndoBuff != null)
		{
			DataCache dataCache = UndoBuff.UndoCommand();
			if (dataCache != null)
			{
				QueryWord = dataCache.QueryWord;
				ReplaceWord = dataCache.ReplaceWord;
				viewTags = dataCache.Tags;
			}
		}
		RefreshDatas();
	}

	private void RefreshDatas(List<DataItem> argList)
	{
		List<DataItem> list = argList.Select((DataItem l, int i) => new DataItem
		{
			No = ++i,
			DataItems = l.DataItems,
			OriginalName = l.OriginalName,
			ReplaceName = l.ReplaceName
		}).ToList();
		Datas = new ObservableCollection<DataItem>(list);
	}

	public void OriginalNameAescending()
	{
		List<DataItem> argList = Datas.OrderBy((DataItem l) => l.OriginalName).ToList();
		RefreshDatas(argList);
	}

	public void OriginalNameDescending()
	{
		List<DataItem> argList = Datas.OrderByDescending((DataItem l) => l.OriginalName).ToList();
		RefreshDatas(argList);
	}

	public void ReplaceNameAescending()
	{
		List<DataItem> argList = Datas.OrderBy((DataItem l) => l.ReplaceName).ToList();
		RefreshDatas(argList);
	}

	public void ReplaceNameDescending()
	{
		List<DataItem> argList = Datas.OrderByDescending((DataItem l) => l.ReplaceName).ToList();
		RefreshDatas(argList);
	}

	public void Confirm()
	{
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel != null)
		{
			foreach (KeyValuePair<string, string> tag in viewTags.Where((KeyValuePair<string, string> l) => !string.IsNullOrEmpty(l.Value)))
			{
				currentDesignerViewModel.CommonButtonList.ForEach((CommonButtonItem l) =>
				{
					if (l.TagName == tag.Key)
					{
						l.TagName = tag.Value;
					}
				});
				currentDesignerViewModel.PressButtonList.ForEach((PressButtonItem l) =>
				{
					if (l.TagName == tag.Key)
					{
						l.TagName = tag.Value;
					}
				});
				currentDesignerViewModel.SwitchList.ForEach((SwitchItem l) =>
				{
					if (l.TagName == tag.Key)
					{
						l.TagName = tag.Value;
					}
				});
				currentDesignerViewModel.InputDataList.ForEach((InputDataItem l) =>
				{
					if (l.TagName == tag.Key)
					{
						l.TagName = tag.Value;
					}
				});
				currentDesignerViewModel.DataAnimationList.ForEach((DataAnimationItem l) =>
				{
					if (l.TagName == tag.Key)
					{
						l.TagName = tag.Value;
					}
				});
				currentDesignerViewModel.RWDataList.ForEach((RWDataItem l) =>
				{
					if (l.TagName == tag.Key)
					{
						l.TagName = tag.Value;
					}
				});
				currentDesignerViewModel.MatrixGridAnimationList.ForEach((MatrixGridAnimationItem l) =>
				{
					l.MatrixGridDatas.ForEach((MatrixGridDataItem matrixGridDataItem) =>
					{
						if (matrixGridDataItem.TagName == tag.Key)
						{
							matrixGridDataItem.TagName = tag.Value;
						}
					});
					l.MatrixCellStyles.ForEach((MatrixCellStyleAnimationItem matrixCellStyleAnimationItem) =>
					{
						if (matrixCellStyleAnimationItem.TagName == tag.Key)
						{
							matrixCellStyleAnimationItem.TagName = tag.Value;
						}
					});
				});
				currentDesignerViewModel.MatrixGridSetAnimationList.ForEach((MatrixGridSetAnimationItem l) =>
				{
					l.MatrixGridDatas.ForEach((MatrixGridDataItem matrixGridDataItem) =>
					{
						if (matrixGridDataItem.TagName == tag.Key)
						{
							matrixGridDataItem.TagName = tag.Value;
						}
					});
				});
				currentDesignerViewModel.AlarmTagItemList.ForEach((AlarmTagItem l) =>
				{
					if (l.TagName == tag.Key)
					{
						l.TagName = tag.Value;
					}
				});
				currentDesignerViewModel.FlowPipeAnimationList.ForEach((FlowPipeAnimationItem l) =>
				{
					if (l.LineTagName == tag.Key)
					{
						l.LineTagName = tag.Value;
					}
					if (l.SpeedTagName == tag.Key)
					{
						l.SpeedTagName = tag.Value;
					}
				});
				currentDesignerViewModel.TankAnimationList.ForEach((TankAnimationItem l) =>
				{
					if (l.FillTagName == tag.Key)
					{
						l.FillTagName = tag.Value;
					}
					if (l.TagNameMax == tag.Key)
					{
						l.TagNameMax = tag.Value;
					}
					if (l.TagNameMin == tag.Key)
					{
						l.TagNameMin = tag.Value;
					}
					l.TankAuxiliaryLineList.ForEach((TankAuxiliaryLineItem tankAuxiliaryLineItem) =>
					{
						if (tankAuxiliaryLineItem.TagName == tag.Key)
						{
							tankAuxiliaryLineItem.TagName = tag.Value;
						}
					});
				});
				currentDesignerViewModel.ProductFlowElementList.ForEach((ProductFlowElement l) =>
				{
					foreach (CorrelationInfo correlationInfo in l.CorrelationInfos)
					{
						if (correlationInfo.Info.VariableName == tag.Key)
						{
							correlationInfo.Info.VariableName = tag.Value;
						}
					}
				});
				currentDesignerViewModel.MovableProductFlowElementList.ForEach((MovableProductFlowElement l) =>
				{
					if (l.SpeedVariable == tag.Key)
					{
						l.SpeedVariable = tag.Value;
					}
					if (l.EntryVariable == tag.Key)
					{
						l.EntryVariable = tag.Value;
					}
					foreach (CorrelationInfo correlationInfo2 in l.CorrelationInfos)
					{
						if (correlationInfo2.Info.VariableName == tag.Key)
						{
							correlationInfo2.Info.VariableName = tag.Value;
						}
					}
				});
				currentDesignerViewModel.StatusAnimationList.ForEach((StatusAnimationItem l) =>
				{
					if (l.TagName == tag.Key)
					{
						l.TagName = tag.Value;
					}
				});
				currentDesignerViewModel.TextAnimationList.ForEach((TextAnimationItem l) =>
				{
					if (l.TagName == tag.Key)
					{
						l.TagName = tag.Value;
					}
				});
				currentDesignerViewModel.ImageAnimationList.ForEach((ImageAnimationItem l) =>
				{
					if (l.TagName == tag.Key)
					{
						l.TagName = tag.Value;
					}
				});
				currentDesignerViewModel.PieChartItemList.ForEach((PieChartElement l) =>
				{
					foreach (PieVariable variable in l.Variables)
					{
						if (variable.VariableName == tag.Key)
						{
							variable.VariableName = tag.Value;
						}
					}
				});
				currentDesignerViewModel.DashBoardChartItemList.ForEach((DashboardChartElement l) =>
				{
					foreach (DashboardVariable variable2 in l.Variables)
					{
						if (variable2.VariableName == tag.Key)
						{
							variable2.VariableName = tag.Value;
						}
					}
				});
				currentDesignerViewModel.LineChartItemList.ForEach((LineChartElement l) =>
				{
					foreach (LineVariable variable3 in l.Variables)
					{
						if (variable3.VariableName == tag.Key)
						{
							variable3.VariableName = tag.Value;
						}
					}
				});
				currentDesignerViewModel.BarChartItemList.ForEach((BarChartElement l) =>
				{
					foreach (BarVariable variable4 in l.Variables)
					{
						if (variable4.VariableName == tag.Key)
						{
							variable4.VariableName = tag.Value;
						}
					}
				});
				currentDesignerViewModel.LineBarChartItemList.ForEach((LineBarChartElement l) =>
				{
					foreach (LineBarVariable variable5 in l.Variables)
					{
						if (variable5.VariableName == tag.Key)
						{
							variable5.VariableName = tag.Value;
						}
					}
				});
				foreach (EventScriptItem eventScript in currentDesignerViewModel.EventScriptList)
				{
					string text = eventScript.Script;
					string pattern = "DA.Read[(][\\s]*?\\\"[\\S]+\\\"";
					foreach (Match item in Regex.Matches(text, pattern))
					{
						pattern = tag.Key;
						string newValue = item.Value.Replace(pattern, tag.Value);
						text = text.Replace(item.Value, newValue);
					}
					pattern = "call[\\s]+DA.Write[(][\\s]*?\\\"[\\S]+\\\"";
					foreach (Match item2 in Regex.Matches(text, pattern))
					{
						pattern = tag.Key;
						string newValue2 = item2.Value.Replace(pattern, tag.Value);
						text = text.Replace(item2.Value, newValue2);
					}
					eventScript.Script = text;
				}
			}
		}
		RequestClose(true);
	}
}
