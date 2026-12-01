using System;
using System.Threading;

namespace Pathfinding.Util
{
	// Token: 0x020000CE RID: 206
	public class LockFreeStack
	{
		// Token: 0x0600077C RID: 1916 RVA: 0x00045230 File Offset: 0x00043430
		public void Push(Path p)
		{
			Path path;
			do
			{
				p.next = this.head;
				path = Interlocked.CompareExchange<Path>(ref this.head, p, p.next);
			}
			while (path != p.next);
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x00045274 File Offset: 0x00043474
		public Path PopAll()
		{
			return Interlocked.Exchange<Path>(ref this.head, null);
		}

		// Token: 0x040005CA RID: 1482
		public Path head;
	}
}
