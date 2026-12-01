using System;
using System.Runtime.Serialization;

namespace com.amazon.device.iap.cpt
{
	// Token: 0x0200001F RID: 31
	public class AmazonException : ApplicationException
	{
		// Token: 0x060000E8 RID: 232 RVA: 0x0000519C File Offset: 0x0000339C
		public AmazonException()
		{
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x000051A4 File Offset: 0x000033A4
		public AmazonException(string message) : base(message)
		{
		}

		// Token: 0x060000EA RID: 234 RVA: 0x000051B0 File Offset: 0x000033B0
		public AmazonException(string message, Exception inner) : base(message, inner)
		{
		}

		// Token: 0x060000EB RID: 235 RVA: 0x000051BC File Offset: 0x000033BC
		protected AmazonException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
