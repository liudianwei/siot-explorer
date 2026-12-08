using System.Windows.Controls;

namespace SCMSExplorer;

public interface IUndoCommand
{
	void Do(Canvas argCanvas);

	void Redo();

	void Undo();
}
