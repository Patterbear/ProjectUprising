using System;
using System.Collections;

namespace Org.BouncyCastle.Utilities.Collections
{
	// Token: 0x02000217 RID: 535
	public sealed class EnumerableProxy : IEnumerable
	{
		// Token: 0x06000DF2 RID: 3570 RVA: 0x0004EB8C File Offset: 0x0004CD8C
		public EnumerableProxy(IEnumerable inner)
		{
			if (inner == null)
			{
				throw new ArgumentNullException("inner");
			}
			this.inner = inner;
		}

		// Token: 0x06000DF3 RID: 3571 RVA: 0x0004EBAC File Offset: 0x0004CDAC
		public IEnumerator GetEnumerator()
		{
			return this.inner.GetEnumerator();
		}

		// Token: 0x0400097E RID: 2430
		private readonly IEnumerable inner;
	}
}
