using System;
using System.Collections.Generic;

namespace EB.Collections
{
	// Token: 0x02000343 RID: 835
	public class Stack<T> : List<T>
	{
		// Token: 0x06001460 RID: 5216 RVA: 0x00053DCC File Offset: 0x00051FCC
		public void Push(T obj)
		{
			this.Add(obj);
		}

		// Token: 0x06001461 RID: 5217 RVA: 0x00053DD8 File Offset: 0x00051FD8
		public T Peek()
		{
			if (this.Count <= 0)
			{
				return default(T);
			}
			return this[this.Count - 1];
		}

		// Token: 0x06001462 RID: 5218 RVA: 0x00053E0C File Offset: 0x0005200C
		public T Pop()
		{
			if (this.Count <= 0)
			{
				return default(T);
			}
			T result = this[this.Count - 1];
			this.RemoveAt(this.Count - 1);
			return result;
		}
	}
}
