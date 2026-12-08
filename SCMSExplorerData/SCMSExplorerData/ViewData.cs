using System.Collections.Generic;
using SCMSExplorerData.ControlEntities;

namespace SCMSExplorerData;

public class ViewData
{
	public List<Dictionary<string, object>> PieChartItemList = new List<Dictionary<string, object>>();

	public List<Dictionary<string, object>> DashBoardChartItemList = new List<Dictionary<string, object>>();

	public List<Dictionary<string, object>> LineChartItemList = new List<Dictionary<string, object>>();

	public List<Dictionary<string, object>> BarChartItemList = new List<Dictionary<string, object>>();

	public List<Dictionary<string, object>> LineBarChartItemList = new List<Dictionary<string, object>>();

	public List<ScatterPlotChartDesignerItem> ScatterPlotChartItemList = new List<ScatterPlotChartDesignerItem>();

	public List<InputDataItem> InputDataList = new List<InputDataItem>();

	public List<RWDataItem> RWDataList = new List<RWDataItem>();

	public List<CommonButtonGroupItem> CommonButtonGroupList = new List<CommonButtonGroupItem>();

	public List<CommonButtonItem> CommonButtonList = new List<CommonButtonItem>();

	public List<PressButtonItem> PressButtonList = new List<PressButtonItem>();

	public List<TabModuleButtonParaItem> TabModuleButtonParaList = new List<TabModuleButtonParaItem>();

	public List<TabModuleButtonItem> TabModuleButtonList = new List<TabModuleButtonItem>();

	public List<PopupButtonItem> PopupButtonList = new List<PopupButtonItem>();

	public List<SwitchItem> SwitchList = new List<SwitchItem>();

	public List<StatusAnimationItem> StatusAnimationList = new List<StatusAnimationItem>();

	public List<TextAnimationItem> TextAnimationList = new List<TextAnimationItem>();

	public List<ImageAnimationItem> ImageAnimationList = new List<ImageAnimationItem>();

	public List<ElementItem> ElementList = new List<ElementItem>();

	public List<EventScriptItem> EventScriptList = new List<EventScriptItem>();

	public List<ParameterReportItem> ParameterReportItemtList = new List<ParameterReportItem>();

	public List<TDDesignerItem> TDDesignerItemList = new List<TDDesignerItem>();

	public List<AlarmGroupItem> AlarmGroupItemList = new List<AlarmGroupItem>();

	public List<AlarmTagItem> AlarmTagItemList = new List<AlarmTagItem>();

	public List<AssociateComboBoxItem> ComboBoxList = new List<AssociateComboBoxItem>();

	public List<AssociateDateTimePickerItem> AssociateDateTimePickerList = new List<AssociateDateTimePickerItem>();

	public List<OutputButtonItem> OutputButtonList = new List<OutputButtonItem>();

	public List<TextImportItem> TextImportList = new List<TextImportItem>();

	public List<PrintingButtonItem> PrintingButtonList = new List<PrintingButtonItem>();

	public List<QueryButtonItem> QueryButtonList = new List<QueryButtonItem>();

	public List<AssociateNumericalEntity> AssociateNumericalEntityList = new List<AssociateNumericalEntity>();

	public List<object> ProductFlowList = new List<object>();

	public List<FlowPipeAnimationItem> FlowPipeAnimationList = new List<FlowPipeAnimationItem>();

	public List<TankAnimationItem> TankAnimationList = new List<TankAnimationItem>();

	public List<MatrixGridAnimationItem> MatrixGridAnimationList = new List<MatrixGridAnimationItem>();

	public List<MatrixGridSetAnimationItem> MatrixGridSetAnimationList = new List<MatrixGridSetAnimationItem>();

	public List<KeyboardControl> KeyboardControlList = new List<KeyboardControl>();

	public Dictionary<string, int> ZIndexs = new Dictionary<string, int>();

	public List<DataAnimationItem> DataAnimationList { get; set; }

	public List<DataStatusTextColorEffectAnimationItem> DataStatusTextColorEffectAnimationList { get; set; }
}
