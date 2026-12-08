using System;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using SYC.CustomMessageBox;
using SYC.LogToFile;

namespace SCMSExplorer.Pages.Puppages.Inteface;

public partial class PopupProgressWindow : Window, IComponentConnector
{
	private PopupProgressWindow(Action<PopupProgressWindow> action)
	{
		PopupProgressWindow popupProgressWindow = this;
		InitializeComponent();
		Storyboard storyboard = grid.Resources["Storyboard_Loaded"] as Storyboard;
		grid.BeginStoryboard(storyboard);
		Task.Factory.StartNew(() =>
		{
			Thread.Sleep(50);
			popupProgressWindow.DoEvents();
		});
		BackgroundWorker backgroundWorker = new BackgroundWorker();
		backgroundWorker.DoWork += (object s, DoWorkEventArgs e) =>
		{
			action(popupProgressWindow);
		};
		backgroundWorker.RunWorkerCompleted += (object s, RunWorkerCompletedEventArgs e) =>
		{
			if (e.Error != null)
			{
				SYCLog.Error(e.Error);
				SYCMessageBox.Show(e.Error.Message);
			}
			popupProgressWindow.DialogResult = e.Error == null;
		};
		backgroundWorker.RunWorkerAsync();
	}

	public void UpdateMessage(string message)
	{
		Application.Current.Dispatcher.Invoke(() =>
		{
			tips.Text = message;
		});
	}

	private void DoEvents()
	{
		DispatcherFrame dispatcherFrame = new DispatcherFrame();
		Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background, (DispatcherOperationCallback)((object f) =>
		{
			((DispatcherFrame)f).Continue = false;
			return (object)null;
		}), dispatcherFrame);
		Dispatcher.PushFrame(dispatcherFrame);
	}

	public static bool ShowProgress(Action<PopupProgressWindow> action, Window owner = null)
	{
		return new PopupProgressWindow(action)
		{
			Owner = (owner ?? Application.Current.MainWindow)
		}.ShowDialog() == true;
	}
}
