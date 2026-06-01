using System;
using System.Globalization;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020001D7 RID: 471
	internal static class Stats
	{
		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06001289 RID: 4745 RVA: 0x0000D4EF File Offset: 0x0000B6EF
		// (set) Token: 0x0600128A RID: 4746 RVA: 0x0000D503 File Offset: 0x0000B703
		private static string SessionId
		{
			get
			{
				if (Stats.sSessionId == null)
				{
					Stats.ResetSessionId();
				}
				return Stats.sSessionId;
			}
			set
			{
				Stats.sSessionId = value;
			}
		}

		// Token: 0x0600128B RID: 4747 RVA: 0x0000D50B File Offset: 0x0000B70B
		public static string GetSessionId()
		{
			return Stats.SessionId;
		}

		// Token: 0x0600128C RID: 4748 RVA: 0x0000D512 File Offset: 0x0000B712
		public static string ResetSessionId()
		{
			Stats.SessionId = Stats.Timestamp;
			return Stats.SessionId;
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x0600128D RID: 4749 RVA: 0x0007220C File Offset: 0x0007040C
		private static string Timestamp
		{
			get
			{
				long num = DateTime.Now.Ticks - DateTime.Parse("01/01/1970 00:00:00", CultureInfo.InvariantCulture).Ticks;
				return (num / 10000000L).ToString(CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x04000C07 RID: 3079
		private static string sSessionId;
	}
}
