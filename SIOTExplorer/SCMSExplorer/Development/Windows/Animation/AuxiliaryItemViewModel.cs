using System;
using System.Collections.Specialized;
using System.Linq;
using System.Windows.Media;
using Chart.Model.Identity;
using Prism.Commands;
using Prism.Mvvm;
using SYC.PopUpControls;

namespace SCMSExplorer.Development.Windows.Animation;

public class AuxiliaryItemViewModel<TVariable, TId> : BindableBase, IDisposable where TVariable : VariableInfoBase<TId>
{
	public VariableCollection<TVariable, TId> VariableCollection { get; }

	public AuxiliaryLineCollection AuxiliaryLines { get; }

	public ContrastAxisCollection YAxises { get; }

	public DelegateCommand<AuxiliaryLine> RemoveCommand { get; }

	public DelegateCommand<AuxiliaryLine> SelectColorCommand { get; }

	public event Action<AuxiliaryLine> InvokeRemoved;

	public AuxiliaryItemViewModel(AuxiliaryLineCollection auxiliaryLines, VariableCollection<TVariable, TId> variableCollection, ContrastAxisCollection yAxises)
	{
		AuxiliaryLines = auxiliaryLines;
		VariableCollection = variableCollection;
		YAxises = yAxises;
		RemoveCommand = new DelegateCommand<AuxiliaryLine>(RemoveLine);
		SelectColorCommand = new DelegateCommand<AuxiliaryLine>(SelectColor);
		yAxises.CollectionChanged += YAxises_CollectionChanged;
		foreach (AuxiliaryLine item in auxiliaryLines)
		{
			if (item.TargetVariableName != null)
			{
				TVariable targetVariable = VariableCollection.FirstOrDefault((TVariable v) => v.VariableName == item.TargetVariableName);
				item.TargetVariable = targetVariable;
			}
		}
	}

	private void YAxises_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.Action != NotifyCollectionChangedAction.Remove)
		{
			return;
		}
		int[] source = (from x in e.OldItems.OfType<ContrastAxis>()
			select x.Value).ToArray();
		for (int num = 0; num < AuxiliaryLines.Count; num++)
		{
			AuxiliaryLine auxiliaryLine = AuxiliaryLines[num];
			if (auxiliaryLine.Axis == null || source.Contains(auxiliaryLine.Axis.Value))
			{
				auxiliaryLine.Axis = YAxises.FirstOrDefault();
			}
		}
	}

	public void RemoveLine(AuxiliaryLine line)
	{
		InvokeRemoved?.Invoke(line);
	}

	public void SelectColor(AuxiliaryLine line)
	{
		ColorPicker.GetSolidColorBrush(new SolidColorBrush(line.Color), (SolidColorBrush b) =>
		{
			line.Color = b.Color;
		});
	}

	public void Close()
	{
		YAxises.CollectionChanged -= YAxises_CollectionChanged;
	}

	public void Dispose()
	{
		Close();
	}
}
