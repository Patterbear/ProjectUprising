using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace Ionic.Zip
{
	// Token: 0x02000292 RID: 658
	[Guid("ebc25cf6-9120-4283-b972-0e5520d0000A")]
	[Serializable]
	public class BadReadException : ZipException
	{
		// Token: 0x06000D58 RID: 3416 RVA: 0x0002E57C File Offset: 0x0002C77C
		public BadReadException()
		{
		}

		// Token: 0x06000D59 RID: 3417 RVA: 0x0002E584 File Offset: 0x0002C784
		public BadReadException(string message) : base(message)
		{
		}

		// Token: 0x06000D5A RID: 3418 RVA: 0x0002E590 File Offset: 0x0002C790
		public BadReadException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000D5B RID: 3419 RVA: 0x0002E59C File Offset: 0x0002C79C
		protected BadReadException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
