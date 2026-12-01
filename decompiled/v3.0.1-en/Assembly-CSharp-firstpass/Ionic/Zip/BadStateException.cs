using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace Ionic.Zip
{
	// Token: 0x02000295 RID: 661
	[Guid("ebc25cf6-9120-4283-b972-0e5520d00007")]
	[Serializable]
	public class BadStateException : ZipException
	{
		// Token: 0x06000D62 RID: 3426 RVA: 0x0002E5E8 File Offset: 0x0002C7E8
		public BadStateException()
		{
		}

		// Token: 0x06000D63 RID: 3427 RVA: 0x0002E5F0 File Offset: 0x0002C7F0
		public BadStateException(string message) : base(message)
		{
		}

		// Token: 0x06000D64 RID: 3428 RVA: 0x0002E5FC File Offset: 0x0002C7FC
		public BadStateException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000D65 RID: 3429 RVA: 0x0002E608 File Offset: 0x0002C808
		protected BadStateException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
