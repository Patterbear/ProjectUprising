using System;
using System.Runtime.InteropServices;

namespace Ionic.Zlib
{
	// Token: 0x020002C5 RID: 709
	[Guid("ebc25cf6-9120-4283-b972-0e5520d0000E")]
	public class ZlibException : Exception
	{
		// Token: 0x06001059 RID: 4185 RVA: 0x00042DD4 File Offset: 0x00040FD4
		public ZlibException()
		{
		}

		// Token: 0x0600105A RID: 4186 RVA: 0x00042DDC File Offset: 0x00040FDC
		public ZlibException(string s) : base(s)
		{
		}
	}
}
