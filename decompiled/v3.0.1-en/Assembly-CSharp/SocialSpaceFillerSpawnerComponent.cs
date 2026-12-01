using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200034A RID: 842
public class SocialSpaceFillerSpawnerComponent : SpawnerComponent
{
	// Token: 0x170003F2 RID: 1010
	// (get) Token: 0x06001CF4 RID: 7412 RVA: 0x000C2308 File Offset: 0x000C0508
	private SpawnerLocationComponent[] SpawnLocs
	{
		get
		{
			if (this._spawnLocations == null)
			{
				this._spawnLocations = base.GetLocationRoot().GetComponentsInChildren<SpawnerLocationComponent>();
			}
			return this._spawnLocations;
		}
	}

	// Token: 0x06001CF5 RID: 7413 RVA: 0x000C2338 File Offset: 0x000C0538
	public override void Awake()
	{
		this.spawnTriggerType = SpawnerComponent.eSpawnTriggerType.Overworld;
		this._spawnerType = SpawnerComponent.eSpawnerType.Character;
		this.EnsureEachLocationHasFillerType();
		base.Awake();
	}

	// Token: 0x06001CF6 RID: 7414 RVA: 0x000C2354 File Offset: 0x000C0554
	public void EnsureEachLocationHasFillerType()
	{
		while (this.fillerTypesAtLocations.Count > this.SpawnLocs.Length)
		{
			this.fillerTypesAtLocations.RemoveAt(this.fillerTypesAtLocations.Count - 1);
		}
		while (this.fillerTypesAtLocations.Count < this.SpawnLocs.Length)
		{
			this.fillerTypesAtLocations.Add(SocialSpaceFillerSpawnerComponent.FillerType.Standing);
		}
	}

	// Token: 0x06001CF7 RID: 7415 RVA: 0x000C23C0 File Offset: 0x000C05C0
	public void Spawn()
	{
		for (int i = 0; i < this.SpawnLocs.Length; i++)
		{
			SpawnerLocationComponent spawnerLocationComponent = this.SpawnLocs[i];
			if (!spawnerLocationComponent.HasSpawned())
			{
				CharacterModel randomFillerNPC = GameUtils.GetRandomFillerNPC(this.fillerTypesAtLocations[i]);
				if (null != randomFillerNPC)
				{
					if (null == spawnerLocationComponent.Spawn(randomFillerNPC, eSpawnAnimation.None, false, null, new CharacterTuningData(), false))
					{
						Debug.LogError("SocialSpaceFillerSpawnerComponent.AddFillerNPCs() : Did not spawn = " + spawnerLocationComponent.name + " character model = " + randomFillerNPC.GetName());
					}
				}
				else
				{
					DebugSystem.LogError("FillerSpawnerComponent.AddFillerNPCs() : Filler NPC could not be found");
				}
			}
		}
	}

	// Token: 0x040016BE RID: 5822
	public List<SocialSpaceFillerSpawnerComponent.FillerType> fillerTypesAtLocations = new List<SocialSpaceFillerSpawnerComponent.FillerType>();

	// Token: 0x040016BF RID: 5823
	private SpawnerLocationComponent[] _spawnLocations;

	// Token: 0x0200034B RID: 843
	public enum FillerType
	{
		// Token: 0x040016C1 RID: 5825
		None,
		// Token: 0x040016C2 RID: 5826
		Sitting,
		// Token: 0x040016C3 RID: 5827
		Standing,
		// Token: 0x040016C4 RID: 5828
		HighClassSitting,
		// Token: 0x040016C5 RID: 5829
		HighClassStanding,
		// Token: 0x040016C6 RID: 5830
		PrisonStanding
	}
}
