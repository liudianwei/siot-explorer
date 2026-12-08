using System.Collections.Generic;
using SCMSExplorerData.ControlEntities;
using SYC.Common;

namespace HMIChart;

public class BindAssociateData : BaseNotifyPropertyChanged
{
	public List<BindDateTimePickerData> DateTimePickerBindData = new List<BindDateTimePickerData>();

	public List<BindComboBoxData> ComboBoxBindData = new List<BindComboBoxData>();

	public List<BindTextImportData> TextImportBindData = new List<BindTextImportData>();

	public List<AssociateNumericalEntity> NumericalBindData = new List<AssociateNumericalEntity>();

	public double ViewHeight { get; set; } = 952.0;

	public double ViewWidth { get; set; } = 1920.0;
}
