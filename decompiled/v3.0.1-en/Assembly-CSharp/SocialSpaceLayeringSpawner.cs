using System;
using UnityEngine;

// Token: 0x02000352 RID: 850
public abstract class SocialSpaceLayeringSpawner : MonoBehaviour
{
	// Token: 0x170003F3 RID: 1011
	// (get) Token: 0x06001D15 RID: 7445 RVA: 0x000C284C File Offset: 0x000C0A4C
	// (set) Token: 0x06001D16 RID: 7446 RVA: 0x000C2854 File Offset: 0x000C0A54
	public bool IsFallbackSpawner { get; set; }

	// Token: 0x06001D17 RID: 7447 RVA: 0x000C2860 File Offset: 0x000C0A60
	public virtual void PreSpawn()
	{
	}

	// Token: 0x06001D18 RID: 7448 RVA: 0x000C2864 File Offset: 0x000C0A64
	public void Spawn()
	{
		if (!this.IsFallbackSpawner)
		{
			this.SpawnInternal();
		}
	}

	// Token: 0x06001D19 RID: 7449 RVA: 0x000C2878 File Offset: 0x000C0A78
	public void FallbackSpawn()
	{
		if (this.IsFallbackSpawner)
		{
			this.SpawnInternal();
		}
	}

	// Token: 0x06001D1A RID: 7450 RVA: 0x000C288C File Offset: 0x000C0A8C
	public virtual bool HasSpawningCompleted()
	{
		return true;
	}

	// Token: 0x06001D1B RID: 7451
	protected abstract void SpawnInternal();
}
