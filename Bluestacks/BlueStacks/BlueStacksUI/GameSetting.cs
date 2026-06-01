using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x0200003F RID: 63
	internal class GameSetting
	{
		// Token: 0x1700016F RID: 367
		// (get) Token: 0x060003B0 RID: 944 RVA: 0x0000469F File Offset: 0x0000289F
		// (set) Token: 0x060003B1 RID: 945 RVA: 0x000046A7 File Offset: 0x000028A7
		[JsonProperty(PropertyName = "setting_type")]
		public string SettingType { get; set; }

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x060003B2 RID: 946 RVA: 0x000046B0 File Offset: 0x000028B0
		// (set) Token: 0x060003B3 RID: 947 RVA: 0x000046B8 File Offset: 0x000028B8
		public List<Dictionary<string, object>> SettingsData { get; set; } = new List<Dictionary<string, object>>();
	}
}
