using System;
using System.Collections.Generic;

// Token: 0x0200060D RID: 1549
public class EZLinkedList<T> where T : IEZLinkedListItem<T>
{
	// Token: 0x1700075A RID: 1882
	// (get) Token: 0x06002B3D RID: 11069 RVA: 0x000ADBA0 File Offset: 0x000ABDA0
	public int Count
	{
		get
		{
			return this.count;
		}
	}

	// Token: 0x1700075B RID: 1883
	// (get) Token: 0x06002B3E RID: 11070 RVA: 0x000ADBA8 File Offset: 0x000ABDA8
	public bool Empty
	{
		get
		{
			return this.head == null;
		}
	}

	// Token: 0x1700075C RID: 1884
	// (get) Token: 0x06002B3F RID: 11071 RVA: 0x000ADBB8 File Offset: 0x000ABDB8
	public T Head
	{
		get
		{
			return this.head;
		}
	}

	// Token: 0x1700075D RID: 1885
	// (get) Token: 0x06002B40 RID: 11072 RVA: 0x000ADBC0 File Offset: 0x000ABDC0
	// (set) Token: 0x06002B41 RID: 11073 RVA: 0x000ADBC8 File Offset: 0x000ABDC8
	public T Current
	{
		get
		{
			return this.cur;
		}
		set
		{
			this.cur = value;
		}
	}

	// Token: 0x06002B42 RID: 11074 RVA: 0x000ADBD4 File Offset: 0x000ABDD4
	public EZLinkedListIterator<T> Begin()
	{
		EZLinkedListIterator<T> ezlinkedListIterator;
		if (this.freeIters.Count > 0)
		{
			ezlinkedListIterator = this.freeIters[this.freeIters.Count - 1];
			this.freeIters.RemoveAt(this.freeIters.Count - 1);
		}
		else
		{
			ezlinkedListIterator = new EZLinkedListIterator<T>();
		}
		this.iters.Add(ezlinkedListIterator);
		ezlinkedListIterator.Begin(this);
		return ezlinkedListIterator;
	}

	// Token: 0x06002B43 RID: 11075 RVA: 0x000ADC44 File Offset: 0x000ABE44
	public void End(EZLinkedListIterator<T> it)
	{
		if (this.iters.Remove(it))
		{
			this.freeIters.Add(it);
		}
	}

	// Token: 0x06002B44 RID: 11076 RVA: 0x000ADC64 File Offset: 0x000ABE64
	public bool Rewind()
	{
		this.cur = this.head;
		if (this.cur != null)
		{
			this.nextItem = this.cur.next;
			return true;
		}
		this.nextItem = default(T);
		return false;
	}

	// Token: 0x06002B45 RID: 11077 RVA: 0x000ADCB8 File Offset: 0x000ABEB8
	public bool MoveNext()
	{
		this.cur = this.nextItem;
		if (this.cur != null)
		{
			this.nextItem = this.cur.next;
		}
		return this.cur != null;
	}

	// Token: 0x06002B46 RID: 11078 RVA: 0x000ADD0C File Offset: 0x000ABF0C
	public void Add(T item)
	{
		if (this.head != null)
		{
			item.next = this.head;
			this.head.prev = item;
		}
		this.head = item;
		this.count++;
	}

	// Token: 0x06002B47 RID: 11079 RVA: 0x000ADD64 File Offset: 0x000ABF64
	public void Remove(T item)
	{
		if (this.head == null || item == null)
		{
			return;
		}
		if (this.head.Equals(item))
		{
			this.head = item.next;
			if (this.iters.Count > 0)
			{
				for (int i = 0; i < this.iters.Count; i++)
				{
					if (this.iters[i].Current != null)
					{
						T t = this.iters[i].Current;
						if (t.Equals(item))
						{
							this.iters[i].Current = item.next;
						}
					}
				}
			}
		}
		else
		{
			if (this.iters.Count > 0)
			{
				for (int j = 0; j < this.iters.Count; j++)
				{
					if (this.iters[j].Current != null)
					{
						T t2 = this.iters[j].Current;
						if (t2.Equals(item))
						{
							this.iters[j].Current = item.prev;
						}
					}
				}
			}
			if (item.next != null)
			{
				T prev = item.prev;
				prev.next = item.next;
				T next = item.next;
				next.prev = item.prev;
			}
			else if (item.prev != null)
			{
				T prev2 = item.prev;
				prev2.next = default(T);
			}
		}
		item.next = default(T);
		item.prev = default(T);
		this.count--;
	}

	// Token: 0x06002B48 RID: 11080 RVA: 0x000ADFC8 File Offset: 0x000AC1C8
	public void Clear()
	{
		if (this.head == null)
		{
			return;
		}
		this.cur = this.head;
		this.head = default(T);
		do
		{
			T next = this.cur.next;
			this.cur.prev = default(T);
			this.cur.next = default(T);
			this.cur = next;
		}
		while (this.cur != null);
	}

	// Token: 0x04001A1C RID: 6684
	private List<EZLinkedListIterator<T>> iters = new List<EZLinkedListIterator<T>>();

	// Token: 0x04001A1D RID: 6685
	private List<EZLinkedListIterator<T>> freeIters = new List<EZLinkedListIterator<T>>();

	// Token: 0x04001A1E RID: 6686
	protected T head;

	// Token: 0x04001A1F RID: 6687
	protected T cur;

	// Token: 0x04001A20 RID: 6688
	protected T nextItem;

	// Token: 0x04001A21 RID: 6689
	protected int count;
}
