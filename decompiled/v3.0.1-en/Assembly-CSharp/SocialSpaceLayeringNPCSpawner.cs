using System;
using UnityEngine;

// Token: 0x0200034E RID: 846
public class SocialSpaceLayeringNPCSpawner : SocialSpaceLayeringSpawner
{
	// Token: 0x06001D00 RID: 7424 RVA: 0x000C24B4 File Offset: 0x000C06B4
	protected override void SpawnInternal()
	{
		SpawnerManager.ProcedurallyCreateSpawnerAndStartSpawn(GameUtils.GetRandomFillerNPC(this.lowBoneNPCType), this.ToString(), base.transform, SpawnerComponent.eSpawnTriggerType.Overworld);
	}

	// Token: 0x06001D01 RID: 7425 RVA: 0x000C24E0 File Offset: 0x000C06E0
	private void OnEnable()
	{
	}

	// Token: 0x06001D02 RID: 7426 RVA: 0x000C24E4 File Offset: 0x000C06E4
	private void Start()
	{
		Renderer component = base.GetComponent<Renderer>();
		if (component)
		{
			component.enabled = false;
		}
	}

	// Token: 0x06001D03 RID: 7427 RVA: 0x000C250C File Offset: 0x000C070C
	private void OnDisable()
	{
	}

	// Token: 0x040016C7 RID: 5831
	public SocialSpaceFillerSpawnerComponent.FillerType lowBoneNPCType;
}
