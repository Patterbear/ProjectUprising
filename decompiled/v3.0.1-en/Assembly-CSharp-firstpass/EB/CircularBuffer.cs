using System;

namespace EB
{
	// Token: 0x02000341 RID: 833
	public class CircularBuffer<T>
	{
		// Token: 0x0600144F RID: 5199 RVA: 0x00053B34 File Offset: 0x00051D34
		public CircularBuffer(int size)
		{
			this.bufferSize = size;
			this._latestTailIndex = 0;
			this._latestHeadIndex = 0;
			this._buffer = new T[this.bufferSize];
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06001450 RID: 5200 RVA: 0x00053B70 File Offset: 0x00051D70
		// (set) Token: 0x06001451 RID: 5201 RVA: 0x00053B78 File Offset: 0x00051D78
		public int bufferSize { get; private set; }

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06001452 RID: 5202 RVA: 0x00053B84 File Offset: 0x00051D84
		// (set) Token: 0x06001453 RID: 5203 RVA: 0x00053B8C File Offset: 0x00051D8C
		public int Count
		{
			get
			{
				return this._count;
			}
			set
			{
				this._count = value;
			}
		}

		// Token: 0x06001454 RID: 5204 RVA: 0x00053B98 File Offset: 0x00051D98
		public void Reset()
		{
			this._latestHeadIndex = 0;
			this._latestTailIndex = 0;
			this._count = 0;
		}

		// Token: 0x06001455 RID: 5205 RVA: 0x00053BB0 File Offset: 0x00051DB0
		public bool Enqueue(T item)
		{
			if (this._count == this.bufferSize)
			{
				Debug.LogWarning("Enqueue called on Full Buffer", new object[0]);
				return false;
			}
			this._buffer[this._latestHeadIndex] = item;
			this._latestHeadIndex++;
			if (this._latestHeadIndex == this.bufferSize)
			{
				this._latestHeadIndex = 0;
			}
			this._count++;
			return true;
		}

		// Token: 0x06001456 RID: 5206 RVA: 0x00053C28 File Offset: 0x00051E28
		public T Dequeue()
		{
			if (this._count == 0)
			{
				Debug.LogWarning("Dequeue called on Empty Buffer", new object[0]);
				return default(T);
			}
			T result = this._buffer[this._latestTailIndex];
			this._buffer[this._latestTailIndex] = default(T);
			this._latestTailIndex++;
			if (this._latestTailIndex == this.bufferSize)
			{
				this._latestTailIndex = 0;
			}
			this._count--;
			return result;
		}

		// Token: 0x17000226 RID: 550
		public T this[int i]
		{
			get
			{
				if (i > this._count)
				{
					Debug.LogError("Item out of range, returning head index.", new object[0]);
					return this._buffer[this._latestHeadIndex];
				}
				int num = this._latestHeadIndex - i - 1;
				num = ((num < 0) ? (num + this.bufferSize) : num);
				return this._buffer[num];
			}
			set
			{
				this._buffer[i] = value;
			}
		}

		// Token: 0x06001459 RID: 5209 RVA: 0x00053D34 File Offset: 0x00051F34
		public T Peek()
		{
			if (this._count == 0)
			{
				Debug.LogWarning("Peek on empty Buffer", new object[0]);
				return default(T);
			}
			return this._buffer[this._latestTailIndex];
		}

		// Token: 0x04000D7C RID: 3452
		private T[] _buffer;

		// Token: 0x04000D7D RID: 3453
		private int _latestTailIndex;

		// Token: 0x04000D7E RID: 3454
		private int _latestHeadIndex;

		// Token: 0x04000D7F RID: 3455
		private int _count;
	}
}
