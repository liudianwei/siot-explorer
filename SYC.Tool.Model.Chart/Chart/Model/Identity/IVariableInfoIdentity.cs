using System.Drawing;

namespace Chart.Model.Identity;

public interface IVariableInfoIdentity : ICountable<int>
{
	int ValueDigit { get; }

	string Unit { get; }

	string DimensionName { get; }

	string VariableName { get; }

	Color Color { get; }

	int ColourId { get; }

	string Descript { get; }
}
