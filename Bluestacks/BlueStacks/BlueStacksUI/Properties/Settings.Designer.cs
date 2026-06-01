using System;
using System.CodeDom.Compiler;
using System.Configuration;
using System.Runtime.CompilerServices;

namespace BlueStacks.BlueStacksUI.Properties
{
	// Token: 0x020002B3 RID: 691
	[CompilerGenerated]
	[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "14.0.0.0")]
	internal sealed partial class Settings : ApplicationSettingsBase
	{
		// Token: 0x1700038D RID: 909
		// (get) Token: 0x0600198E RID: 6542 RVA: 0x00011481 File Offset: 0x0000F681
		public static Settings Default
		{
			get
			{
				return Settings.defaultInstance;
			}
		}

		// Token: 0x04001022 RID: 4130
		private static Settings defaultInstance = (Settings)SettingsBase.Synchronized(new Settings());
	}
}
