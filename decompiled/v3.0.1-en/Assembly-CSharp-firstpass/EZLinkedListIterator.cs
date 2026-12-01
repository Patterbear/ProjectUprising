using System;

// Token: 0x0200060B RID: 1547
public class EZLinkedListIterator<T> where T : IEZLinkedListItem<T>
{
	// Token: 0x17000756 RID: 1878
	// (get) Token: 0x06002B30 RID: 11056 RVA: 0x000ADA54 File Offset: 0x000ABC54
	// (set) Token: 0x06002B31 RID: 11057 RVA: 0x000ADA5C File Offset: 0x000ABC5C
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

	// Token: 0x06002B32 RID: 11058 RVA: 0x000ADA68 File Offset: 0x000ABC68
	public bool Begin(EZLinkedList<T> l)
	{
		this.list = l;
		this.cur = l.Head;
		return this.cur == null;
	}

	// Token: 0x06002B33 RID: 11059 RVA: 0x000ADA8C File Offset: 0x000ABC8C
	public void End()
	{
		this.list.End(this);
	}

	// Token: 0x17000757 RID: 1879
	// (get) Token: 0x06002B34 RID: 11060 RVA: 0x000ADA9C File Offset: 0x000ABC9C
	public bool Done
	{
		get
		{
			return this.cur == null;
		}
	}

	// Token: 0x06002B35 RID: 11061 RVA: 0x000ADAAC File Offset: 0x000ABCAC
	public bool Next()
	{
		if (this.cur != null)
		{
			this.cur = this.cur.next;
		}
		if (this.cur == null)
		{
			this.list.End(this);
			return false;
		}
		return true;
	}

	// Token: 0x06002B36 RID: 11062 RVA: 0x000ADB00 File Offset: 0x000ABD00
	public bool NextNoRemove()
	{
		if (this.cur != null)
		{
			this.cur = this.cur.next;
		}
		return this.cur != null;
	}

	// Token: 0x04001A17 RID: 6679
	protected T cur;

	// Token: 0x04001A18 RID: 6680
	protected EZLinkedList<T> list;
}
