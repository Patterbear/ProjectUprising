using System;

// Token: 0x0200060E RID: 1550
[Serializable]
public class EZTransitionList
{
	// Token: 0x06002B49 RID: 11081 RVA: 0x000AE060 File Offset: 0x000AC260
	public EZTransitionList(EZTransition[] l)
	{
		this.list = l;
	}

	// Token: 0x06002B4A RID: 11082 RVA: 0x000AE07C File Offset: 0x000AC27C
	public EZTransitionList()
	{
		this.list = new EZTransition[0];
	}

	// Token: 0x06002B4B RID: 11083 RVA: 0x000AE09C File Offset: 0x000AC29C
	public void Clone(int source, bool force)
	{
		if (source >= this.list.Length)
		{
			return;
		}
		EZTransition eztransition = this.list[source];
		if (!force && eztransition.animationTypes.Length < 1)
		{
			return;
		}
		for (int i = 0; i < this.list.Length; i++)
		{
			if (i != source && (force || !this.list[i].initialized))
			{
				this.list[i].Copy(eztransition);
			}
		}
	}

	// Token: 0x06002B4C RID: 11084 RVA: 0x000AE11C File Offset: 0x000AC31C
	public void CloneAsNeeded(int source)
	{
		this.Clone(source, false);
	}

	// Token: 0x06002B4D RID: 11085 RVA: 0x000AE128 File Offset: 0x000AC328
	public void CloneAll(int source)
	{
		this.Clone(source, true);
	}

	// Token: 0x06002B4E RID: 11086 RVA: 0x000AE134 File Offset: 0x000AC334
	public void MarkAllInitialized()
	{
		for (int i = 0; i < this.list.Length; i++)
		{
			this.list[i].initialized = true;
		}
	}

	// Token: 0x06002B4F RID: 11087 RVA: 0x000AE168 File Offset: 0x000AC368
	public string[] GetTransitionNames()
	{
		if (this.list == null)
		{
			return null;
		}
		string[] array = new string[this.list.Length];
		for (int i = 0; i < this.list.Length; i++)
		{
			array[i] = this.list[i].name;
		}
		return array;
	}

	// Token: 0x06002B50 RID: 11088 RVA: 0x000AE1BC File Offset: 0x000AC3BC
	public void CopyTo(EZTransitionList target)
	{
		this.CopyTo(target, false);
	}

	// Token: 0x06002B51 RID: 11089 RVA: 0x000AE1C8 File Offset: 0x000AC3C8
	public void CopyTo(EZTransitionList target, bool copyInit)
	{
		if (target == null)
		{
			return;
		}
		if (target.list == null)
		{
			return;
		}
		int num = 0;
		while (num < this.list.Length && num < target.list.Length)
		{
			if (target.list[num] != null)
			{
				target.list[num].Copy(this.list[num]);
				if (copyInit)
				{
					target.list[num].initialized = this.list[num].initialized;
				}
			}
			num++;
		}
	}

	// Token: 0x06002B52 RID: 11090 RVA: 0x000AE258 File Offset: 0x000AC458
	public void CopyToNew(EZTransitionList target)
	{
		this.CopyToNew(target, false);
	}

	// Token: 0x06002B53 RID: 11091 RVA: 0x000AE264 File Offset: 0x000AC464
	public void CopyToNew(EZTransitionList target, bool copyInit)
	{
		if (target == null)
		{
			return;
		}
		if (target.list == null)
		{
			return;
		}
		target.list = new EZTransition[this.list.Length];
		for (int i = 0; i < target.list.Length; i++)
		{
			target.list[i] = new EZTransition(this.list[i].name);
		}
		this.CopyTo(target, copyInit);
	}

	// Token: 0x04001A22 RID: 6690
	public EZTransition[] list = new EZTransition[0];
}
