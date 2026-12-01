using System;

// Token: 0x020003C3 RID: 963
public class GameEvent : IPoolable
{
	// Token: 0x060020B6 RID: 8374 RVA: 0x000CFCF4 File Offset: 0x000CDEF4
	public void OnPoolActivate()
	{
		this.ResetInternal();
	}

	// Token: 0x060020B7 RID: 8375 RVA: 0x000CFCFC File Offset: 0x000CDEFC
	public void OnPoolDeactivate()
	{
		this.ResetInternal();
	}

	// Token: 0x060020B8 RID: 8376 RVA: 0x000CFD04 File Offset: 0x000CDF04
	public void Use()
	{
		this._used = true;
	}

	// Token: 0x060020B9 RID: 8377 RVA: 0x000CFD10 File Offset: 0x000CDF10
	public bool IsUsed()
	{
		return this._used;
	}

	// Token: 0x060020BA RID: 8378 RVA: 0x000CFD18 File Offset: 0x000CDF18
	private void ResetInternal()
	{
		this._used = false;
		this.Reset();
	}

	// Token: 0x060020BB RID: 8379 RVA: 0x000CFD28 File Offset: 0x000CDF28
	protected virtual void Reset()
	{
	}

	// Token: 0x040018F6 RID: 6390
	private bool _used;
}
