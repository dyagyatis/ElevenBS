using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x0200003B RID: 59
	[Serializable]
	public class AppPackageListObject
	{
		// Token: 0x1700016C RID: 364
		// (get) Token: 0x060003A2 RID: 930 RVA: 0x00004652 File Offset: 0x00002852
		// (set) Token: 0x060003A3 RID: 931 RVA: 0x0000465A File Offset: 0x0000285A
		[JsonProperty(PropertyName = "app_pkg_list", DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate, NullValueHandling = NullValueHandling.Include)]
		public List<string> CloudPackageList { get; set; } = new List<string>();

		// Token: 0x060003A4 RID: 932 RVA: 0x00004663 File Offset: 0x00002863
		public AppPackageListObject(List<string> packageList)
		{
			this.CloudPackageList = packageList;
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x00019508 File Offset: 0x00017708
		public bool IsPackageAvailable(string appPackage)
		{
			foreach (string text in this.CloudPackageList)
			{
				string text2 = text;
				if (text.EndsWith("*", StringComparison.InvariantCulture))
				{
					text2 = text.TrimEnd(new char[] { '*' });
				}
				if (text2.StartsWith("~", StringComparison.InvariantCulture))
				{
					if (appPackage.StartsWith(text2.Substring(1), StringComparison.InvariantCulture))
					{
						return false;
					}
				}
				else if (appPackage.StartsWith(text2, StringComparison.InvariantCulture))
				{
					return true;
				}
			}
			return false;
		}
	}
}
