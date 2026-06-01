using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Data;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x0200007C RID: 124
	public class GuidanceListToStringConverter : IValueConverter
	{
		// Token: 0x060005DC RID: 1500 RVA: 0x00022238 File Offset: 0x00020438
		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			IEnumerable<string> enumerable = value as IEnumerable<string>;
			if (enumerable != null)
			{
				List<string> list = new List<string>();
				foreach (string text in enumerable)
				{
					list.Add(KMManager.GetKeyUIValue(text));
				}
				return string.Join(" / ", list.ToArray());
			}
			return string.Empty;
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x00005F05 File Offset: 0x00004105
		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			return Binding.DoNothing;
		}
	}
}
