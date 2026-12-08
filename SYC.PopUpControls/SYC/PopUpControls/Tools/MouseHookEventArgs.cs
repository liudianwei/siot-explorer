using System;

namespace SYC.PopUpControls.Tools;

internal class MouseHookEventArgs : EventArgs
{
	public MouseHookMessageType MessageType { get; set; }

	public Interop.POINT Point { get; set; }
}
