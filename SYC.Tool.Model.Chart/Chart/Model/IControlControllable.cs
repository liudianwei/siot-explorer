using Chart.Model.Identity.Filter;

namespace Chart.Model;

public interface IControlControllable
{
	FilterControlPickerCollection ControlPickers { get; }
}
