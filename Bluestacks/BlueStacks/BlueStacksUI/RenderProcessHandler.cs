using System;
using Xilium.CefGlue;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000227 RID: 551
	internal sealed class RenderProcessHandler : CefRenderProcessHandler
	{
		// Token: 0x06001491 RID: 5265 RVA: 0x0007C3E0 File Offset: 0x0007A5E0
		protected override void OnWebKitInitialized()
		{
			string text = "var gmApi = function(jsonArg) {\r\n                    native function MyNativeFunction(jsonArg);\r\n                    return MyNativeFunction(jsonArg);\r\n                };";
			CefRuntime.RegisterExtension("MessageEvent", text, this.myCefV8Handler);
			base.OnWebKitInitialized();
		}

		// Token: 0x06001492 RID: 5266 RVA: 0x0000E50A File Offset: 0x0000C70A
		protected override bool OnProcessMessageReceived(CefBrowser browser, CefProcessId sourceProcess, CefProcessMessage message)
		{
			this.myCefV8Handler.OnProcessMessageReceived(message);
			return base.OnProcessMessageReceived(browser, sourceProcess, message);
		}

		// Token: 0x04000CF5 RID: 3317
		private MyCustomCefV8Handler myCefV8Handler = new MyCustomCefV8Handler();
	}
}
