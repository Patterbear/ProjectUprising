using System;

namespace EB.Collections
{
	// Token: 0x02000344 RID: 836
	public class Tuple<T1, T2>
	{
		// Token: 0x06001463 RID: 5219 RVA: 0x00053E50 File Offset: 0x00052050
		public Tuple(T1 item1, T2 item2)
		{
			this.Item1 = item1;
			this.Item2 = item2;
		}

		// Token: 0x04000D81 RID: 3457
		public T1 Item1;

		// Token: 0x04000D82 RID: 3458
		public T2 Item2;
	}
}
