using System;
using System.ComponentModel;
using System.Globalization;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020001C9 RID: 457
	public class PennerDoubleAnimationTypeConverter : TypeConverter
	{
		// Token: 0x06001253 RID: 4691 RVA: 0x0000D34E File Offset: 0x0000B54E
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string);
		}

		// Token: 0x06001254 RID: 4692 RVA: 0x0000D35D File Offset: 0x0000B55D
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(Enum);
		}

		// Token: 0x06001255 RID: 4693 RVA: 0x00070E28 File Offset: 0x0006F028
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			foreach (object obj in Enum.GetValues(typeof(PennerDoubleAnimation.Equations)))
			{
				int num = (int)obj;
				if (Enum.GetName(typeof(PennerDoubleAnimation.Equations), num) == ((value != null) ? value.ToString() : null))
				{
					return (PennerDoubleAnimation.Equations)num;
				}
			}
			return null;
		}

		// Token: 0x06001256 RID: 4694 RVA: 0x00070EB8 File Offset: 0x0006F0B8
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (value != null)
			{
				return ((PennerDoubleAnimation.Equations)value).ToString();
			}
			return null;
		}
	}
}
