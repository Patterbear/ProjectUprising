using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Replication;

// Token: 0x02000609 RID: 1545
public class RPCList<T> : IEnumerable, EB.Replication.ISerializable where T : EB.Replication.ISerializable, new()
{
	// Token: 0x060031B6 RID: 12726 RVA: 0x0011C678 File Offset: 0x0011A878
	public RPCList()
	{
		this._list = new List<T>();
	}

	// Token: 0x060031B7 RID: 12727 RVA: 0x0011C68C File Offset: 0x0011A88C
	public RPCList(List<T> copy)
	{
		this._list = copy;
	}

	// Token: 0x17000728 RID: 1832
	// (get) Token: 0x060031B8 RID: 12728 RVA: 0x0011C69C File Offset: 0x0011A89C
	public List<T> UnderlyingList
	{
		get
		{
			return this._list;
		}
	}

	// Token: 0x17000729 RID: 1833
	// (get) Token: 0x060031B9 RID: 12729 RVA: 0x0011C6A4 File Offset: 0x0011A8A4
	public int Count
	{
		get
		{
			return this._list.Count;
		}
	}

	// Token: 0x1700072A RID: 1834
	public T this[int index]
	{
		get
		{
			return this._list[index];
		}
	}

	// Token: 0x060031BB RID: 12731 RVA: 0x0011C6C4 File Offset: 0x0011A8C4
	public void Add(T element)
	{
		this._list.Add(element);
	}

	// Token: 0x060031BC RID: 12732 RVA: 0x0011C6D4 File Offset: 0x0011A8D4
	public IEnumerator GetEnumerator()
	{
		return this._list.GetEnumerator();
	}

	// Token: 0x060031BD RID: 12733 RVA: 0x0011C6E8 File Offset: 0x0011A8E8
	public void Serialize(BitStream bs)
	{
		int num = 0;
		if (!bs.isReading)
		{
			num = this._list.Count;
		}
		bs.Serialize(ref num);
		if (bs.isReading)
		{
			for (int i = 0; i < num; i++)
			{
				T item = (default(T) == null) ? Activator.CreateInstance<T>() : default(T);
				item.Serialize(bs);
				this._list.Add(item);
			}
		}
		else
		{
			for (int j = 0; j < num; j++)
			{
				T t = this._list[j];
				t.Serialize(bs);
			}
		}
	}

	// Token: 0x040039BA RID: 14778
	private List<T> _list;
}
