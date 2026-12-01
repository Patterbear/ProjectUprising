using System;
using System.Collections;

namespace EB.Collections
{
	// Token: 0x02000345 RID: 837
	public class CircularBuffer : IEnumerable
	{
		// Token: 0x06001464 RID: 5220 RVA: 0x00053E68 File Offset: 0x00052068
		public CircularBuffer(int size)
		{
			this._buffer = new object[size];
		}

		// Token: 0x06001465 RID: 5221 RVA: 0x00053E7C File Offset: 0x0005207C
		public void Clear()
		{
			this._head = (this._tail = 0);
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06001466 RID: 5222 RVA: 0x00053E9C File Offset: 0x0005209C
		public int Count
		{
			get
			{
				return (this._tail + this._buffer.Length - this._head) % this._buffer.Length;
			}
		}

		// Token: 0x06001467 RID: 5223 RVA: 0x00053EC0 File Offset: 0x000520C0
		public object[] ToArray()
		{
			object[] array = new object[this.Count];
			for (int i = 0; i < array.Length; i++)
			{
				int num = (this._head + i) % this._buffer.Length;
				array[i] = this._buffer[num];
			}
			return array;
		}

		// Token: 0x06001468 RID: 5224 RVA: 0x00053F0C File Offset: 0x0005210C
		public void Push(object obj)
		{
			this._buffer[this._tail] = obj;
			this._tail = (this._tail + 1) % this._buffer.Length;
			if (this._tail == this._head)
			{
				this._head = (this._head + 1) % this._buffer.Length;
			}
		}

		// Token: 0x06001469 RID: 5225 RVA: 0x00053F68 File Offset: 0x00052168
		public bool Contains(object obj)
		{
			for (int num = this._head; num != this._tail; num = (num + 1) % this._buffer.Length)
			{
				if (obj.Equals(this._buffer[num]))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600146A RID: 5226 RVA: 0x00053FB0 File Offset: 0x000521B0
		public IEnumerator GetEnumerator()
		{
			for (int i = this._head; i != this._tail; i = (i + 1) % this._buffer.Length)
			{
				yield return this._buffer[i];
			}
			yield break;
		}

		// Token: 0x04000D83 RID: 3459
		private object[] _buffer;

		// Token: 0x04000D84 RID: 3460
		private int _head;

		// Token: 0x04000D85 RID: 3461
		private int _tail;
	}
}
