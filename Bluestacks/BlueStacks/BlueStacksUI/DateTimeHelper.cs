using System;
using System.Globalization;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000176 RID: 374
	internal class DateTimeHelper
	{
		// Token: 0x06000F25 RID: 3877 RVA: 0x00060594 File Offset: 0x0005E794
		internal static string GetReadableDateTimeString(DateTime yourDate)
		{
			if (yourDate.ToLocalTime().Date == DateTime.Now.Date)
			{
				return "Today at " + yourDate.ToLocalTime().ToString("HH:mm", CultureInfo.InvariantCulture);
			}
			if (yourDate.ToLocalTime().Date.Year == DateTime.Now.Date.Year)
			{
				return yourDate.ToLocalTime().ToString("%d MMM',' HH:mm", CultureInfo.InvariantCulture);
			}
			return yourDate.ToLocalTime().ToString("%d MMM yyyy',' HH:mm", CultureInfo.InvariantCulture);
		}
	}
}
