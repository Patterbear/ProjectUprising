using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace Ionic.Zip
{
	// Token: 0x02000296 RID: 662
	[Guid("ebc25cf6-9120-4283-b972-0e5520d00006")]
	[Serializable]
	public class ZipException : Exception
	{
		// Token: 0x06000D66 RID: 3430 RVA: 0x0002E614 File Offset: 0x0002C814
		public ZipException()
		{
		}

		// Token: 0x06000D67 RID: 3431 RVA: 0x0002E61C File Offset: 0x0002C81C
		public ZipException(string message) : base(message)
		{
		}

		// Token: 0x06000D68 RID: 3432 RVA: 0x0002E628 File Offset: 0x0002C828
		public ZipException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000D69 RID: 3433 RVA: 0x0002E634 File Offset: 0x0002C834
		protected ZipException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
