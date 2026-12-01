using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace Ionic.Zip
{
	// Token: 0x02000294 RID: 660
	[Guid("ebc25cf6-9120-4283-b972-0e5520d00008")]
	[Serializable]
	public class SfxGenerationException : ZipException
	{
		// Token: 0x06000D5F RID: 3423 RVA: 0x0002E5C8 File Offset: 0x0002C7C8
		public SfxGenerationException()
		{
		}

		// Token: 0x06000D60 RID: 3424 RVA: 0x0002E5D0 File Offset: 0x0002C7D0
		public SfxGenerationException(string message) : base(message)
		{
		}

		// Token: 0x06000D61 RID: 3425 RVA: 0x0002E5DC File Offset: 0x0002C7DC
		protected SfxGenerationException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
