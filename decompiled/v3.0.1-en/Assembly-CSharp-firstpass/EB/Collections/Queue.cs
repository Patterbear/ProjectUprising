using System;
using System.Collections.Generic;

namespace EB.Collections
{
	// Token: 0x02000342 RID: 834
	public class Queue<T> : List<T>
	{
		// Token: 0x0600145A RID: 5210 RVA: 0x00053D78 File Offset: 0x00051F78
		public Queue()
		{
		}

		// Token: 0x0600145B RID: 5211 RVA: 0x00053D80 File Offset: 0x00051F80
		public Queue(int capacity) : base(capacity)
		{
		}

		// Token: 0x0600145C RID: 5212 RVA: 0x00053D8C File Offset: 0x00051F8C
		public void Enqueue(T obj)
		{
			this.Add(obj);
		}

		// Token: 0x0600145D RID: 5213 RVA: 0x00053D98 File Offset: 0x00051F98
		public T Peek()
		{
			return this[0];
		}

		// Token: 0x0600145E RID: 5214 RVA: 0x00053DA4 File Offset: 0x00051FA4
		public T Dequeue()
		{
			T result = this[0];
			this.RemoveAt(0);
			return result;
		}
	}
}
