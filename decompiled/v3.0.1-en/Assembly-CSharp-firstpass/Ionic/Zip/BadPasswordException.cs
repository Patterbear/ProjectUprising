using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace Ionic.Zip
{
	// Token: 0x02000291 RID: 657
	[Guid("ebc25cf6-9120-4283-b972-0e5520d0000B")]
	[Serializable]
	public class BadPasswordException : ZipException
	{
		// Token: 0x06000D54 RID: 3412 RVA: 0x0002E550 File Offset: 0x0002C750
		public BadPasswordException()
		{
		}

		// Token: 0x06000D55 RID: 3413 RVA: 0x0002E558 File Offset: 0x0002C758
		public BadPasswordException(string message) : base(message)
		{
		}

		// Token: 0x06000D56 RID: 3414 RVA: 0x0002E564 File Offset: 0x0002C764
		public BadPasswordException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000D57 RID: 3415 RVA: 0x0002E570 File Offset: 0x0002C770
		protected BadPasswordException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
