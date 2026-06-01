using System;
using System.Collections.Generic;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020001C6 RID: 454
	public static class HttpHandlerSetup
	{
		// Token: 0x1700030B RID: 779
		// (get) Token: 0x0600121A RID: 4634 RVA: 0x0000CFFC File Offset: 0x0000B1FC
		// (set) Token: 0x0600121B RID: 4635 RVA: 0x0000D003 File Offset: 0x0000B203
		public static HTTPServer Server { get; set; }

		// Token: 0x0600121C RID: 4636 RVA: 0x0007014C File Offset: 0x0006E34C
		public static void InitHTTPServer(Dictionary<string, HTTPServer.RequestHandler> routes)
		{
			int num = 2871;
			int num2 = num + 10;
			HttpHandlerSetup.Server = HTTPUtils.SetupServer(num, num2, routes, string.Empty);
			RegistryManager.Instance.PartnerServerPort = HttpHandlerSetup.Server.Port;
			HttpHandlerSetup.Server.Run();
		}
	}
}
