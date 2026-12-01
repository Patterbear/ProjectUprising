using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace Ionic.Zip
{
	// Token: 0x02000293 RID: 659
	[Guid("ebc25cf6-9120-4283-b972-0e5520d00009")]
	[Serializable]
	public class BadCrcException : ZipException
	{
		// Token: 0x06000D5C RID: 3420 RVA: 0x0002E5A8 File Offset: 0x0002C7A8
		public BadCrcException()
		{
		}

		// Token: 0x06000D5D RID: 3421 RVA: 0x0002E5B0 File Offset: 0x0002C7B0
		public BadCrcException(string message) : base(message)
		{
		}

		// Token: 0x06000D5E RID: 3422 RVA: 0x0002E5BC File Offset: 0x0002C7BC
		protected BadCrcException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
