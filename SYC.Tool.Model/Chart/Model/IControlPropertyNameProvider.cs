namespace Chart.Model;

public interface IControlPropertyNameProvider
{
	string TimePropertyName { get; }

	string TextPropertyName { get; }

	string TextMatchPropertyName { get; }

	string ComboBoxValuePropertyName { get; }

	string NumericalValue1PropertyName { get; }

	string NumericalValue2PropertyName { get; }

	string SelectedComparerTypePropertyName { get; }
}
