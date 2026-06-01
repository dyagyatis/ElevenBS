using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020001DB RID: 475
	internal class AppInfoExtractor
	{
		// Token: 0x060012B8 RID: 4792 RVA: 0x00072468 File Offset: 0x00070668
		internal static AppInfoExtractor GetApkInfo(string apkFile)
		{
			AppInfoExtractor appInfoExtractor = new AppInfoExtractor();
			try
			{
				string text = string.Empty;
				using (Process process = new Process())
				{
					process.StartInfo.UseShellExecute = false;
					process.StartInfo.CreateNoWindow = true;
					process.StartInfo.RedirectStandardOutput = true;
					process.StartInfo.StandardOutputEncoding = Encoding.UTF8;
					process.StartInfo.FileName = Path.Combine(RegistryStrings.InstallDir, "hd-aapt.exe");
					process.StartInfo.Arguments = string.Format(CultureInfo.InvariantCulture, "dump badging \"{0}\"", new object[] { apkFile });
					process.Start();
					text = process.StandardOutput.ReadToEnd();
					process.WaitForExit();
				}
				Match match = new Regex("package:\\sname='(.+?)'").Match(text);
				appInfoExtractor.PackageName = match.Groups[1].Value;
				if (!string.IsNullOrEmpty(appInfoExtractor.PackageName))
				{
					match = new Regex("application:\\slabel='(.+)'\\sicon='(.+?)'").Match(text);
					appInfoExtractor.AppName = match.Groups[1].Value;
					appInfoExtractor.AppName = Regex.Replace(appInfoExtractor.AppName, "[\\x22\\\\\\/:*?|<>]", "");
					match.Groups[2].Value.Replace("/", "\\");
					match = new Regex("launchable\\sactivity\\sname='(.+?)'").Match(text);
					appInfoExtractor.ActivityName = match.Groups[1].Value;
				}
			}
			catch
			{
				Logger.Error("Error getting file info");
			}
			return appInfoExtractor;
		}

		// Token: 0x04000C1C RID: 3100
		internal string PackageName;

		// Token: 0x04000C1D RID: 3101
		internal string AppName;

		// Token: 0x04000C1E RID: 3102
		internal string ActivityName;
	}
}
