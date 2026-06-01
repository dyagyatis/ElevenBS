using System;
using GalaSoft.MvvmLight.Ioc;

namespace BlueStacks.BlueStacksUI.Helper
{
	// Token: 0x020002C7 RID: 711
	public class ViewModelLocator
	{
		// Token: 0x06001A92 RID: 6802 RVA: 0x00011CEB File Offset: 0x0000FEEB
		static ViewModelLocator()
		{
			// Removed registration that was causing StackOverflowException
			// MinimizeBlueStacksOnCloseView requires MainWindow parameter in constructor
			// but was being registered without parameters during App initialization
			// SimpleIoc.Default.Register<MinimizeBlueStacksOnCloseView>();
		}
	}
}
