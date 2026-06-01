using System;
using System.Runtime.Serialization;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020001C5 RID: 453
	[Serializable]
	public class FractionException : Exception
	{
		// Token: 0x06001216 RID: 4630 RVA: 0x0000CFD7 File Offset: 0x0000B1D7
		public FractionException()
		{
		}

		// Token: 0x06001217 RID: 4631 RVA: 0x0000CFDF File Offset: 0x0000B1DF
		public FractionException(string Message)
			: base(Message)
		{
		}

		// Token: 0x06001218 RID: 4632 RVA: 0x0000CFE8 File Offset: 0x0000B1E8
		public FractionException(string Message, Exception InnerException)
			: base(Message, InnerException)
		{
		}

		// Token: 0x06001219 RID: 4633 RVA: 0x0000CFF2 File Offset: 0x0000B1F2
		protected FractionException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}
	}
}
