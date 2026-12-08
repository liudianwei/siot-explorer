namespace Chart.Model.Identity;

public interface IVariableContainer<TId>
{
	VariableCollection<TId> GetVariableCollection();
}
public interface IVariableContainer<TVariable, TId> : IVariableContainer<TId> where TVariable : VariableInfoBase<TId>
{
	new VariableCollection<TVariable, TId> GetVariableCollection();
}
