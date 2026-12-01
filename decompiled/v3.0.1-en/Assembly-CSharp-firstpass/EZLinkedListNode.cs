using System;

// Token: 0x0200060C RID: 1548
public class EZLinkedListNode<T> : IEZLinkedListItem<EZLinkedListNode<T>>
{
	// Token: 0x06002B37 RID: 11063 RVA: 0x000ADB48 File Offset: 0x000ABD48
	public EZLinkedListNode(T v)
	{
		this.val = v;
	}

	// Token: 0x17000758 RID: 1880
	// (get) Token: 0x06002B38 RID: 11064 RVA: 0x000ADB58 File Offset: 0x000ABD58
	// (set) Token: 0x06002B39 RID: 11065 RVA: 0x000ADB60 File Offset: 0x000ABD60
	public EZLinkedListNode<T> prev
	{
		get
		{
			return this.m_prev;
		}
		set
		{
			this.m_prev = value;
		}
	}

	// Token: 0x17000759 RID: 1881
	// (get) Token: 0x06002B3A RID: 11066 RVA: 0x000ADB6C File Offset: 0x000ABD6C
	// (set) Token: 0x06002B3B RID: 11067 RVA: 0x000ADB74 File Offset: 0x000ABD74
	public EZLinkedListNode<T> next
	{
		get
		{
			return this.m_next;
		}
		set
		{
			this.m_next = value;
		}
	}

	// Token: 0x04001A19 RID: 6681
	public T val;

	// Token: 0x04001A1A RID: 6682
	private EZLinkedListNode<T> m_prev;

	// Token: 0x04001A1B RID: 6683
	private EZLinkedListNode<T> m_next;
}
