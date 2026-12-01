using System;

// Token: 0x0200034C RID: 844
public class SocialSpaceLayeringFillerSpawner : SocialSpaceLayeringSpawner
{
	// Token: 0x06001CF9 RID: 7417 RVA: 0x000C246C File Offset: 0x000C066C
	protected override void SpawnInternal()
	{
		SocialSpaceFillerSpawnerComponent componentInChildren = base.GetComponentInChildren<SocialSpaceFillerSpawnerComponent>();
		if (null != componentInChildren)
		{
			componentInChildren.Spawn();
		}
	}

	// Token: 0x06001CFA RID: 7418 RVA: 0x000C2494 File Offset: 0x000C0694
	private void OnEnable()
	{
	}

	// Token: 0x06001CFB RID: 7419 RVA: 0x000C2498 File Offset: 0x000C0698
	private void OnDisable()
	{
	}
}
