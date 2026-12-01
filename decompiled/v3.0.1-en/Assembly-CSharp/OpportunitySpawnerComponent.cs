using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000349 RID: 841
public class OpportunitySpawnerComponent : SpawnerComponent
{
	// Token: 0x170003F0 RID: 1008
	// (get) Token: 0x06001CE5 RID: 7397 RVA: 0x000C1C60 File Offset: 0x000BFE60
	// (set) Token: 0x06001CE6 RID: 7398 RVA: 0x000C1C68 File Offset: 0x000BFE68
	public CharacterModel MajordomoCharacterModel { get; private set; }

	// Token: 0x170003F1 RID: 1009
	// (get) Token: 0x06001CE7 RID: 7399 RVA: 0x000C1C74 File Offset: 0x000BFE74
	private GuildManager GuildManager
	{
		get
		{
			if (this._guildManager == null)
			{
				this._guildManager = Hub.Instance.GetManager<GuildManager>();
			}
			return this._guildManager;
		}
	}

	// Token: 0x06001CE8 RID: 7400 RVA: 0x000C1C98 File Offset: 0x000BFE98
	public static OpportunitySpawnerComponent GetOpportunitySpawner(eOpportunitySpawnLocationType type)
	{
		return OpportunitySpawnerComponent._opportunitySpawners[(int)type];
	}

	// Token: 0x06001CE9 RID: 7401 RVA: 0x000C1CA4 File Offset: 0x000BFEA4
	public bool IsMajordomoCharacter(CharacterModel charModel)
	{
		return this.MajordomoCharacterModel != null && this.GuildManager.CurrentGuild != null && charModel.id == this.MajordomoCharacterModel.id;
	}

	// Token: 0x06001CEA RID: 7402 RVA: 0x000C1CE8 File Offset: 0x000BFEE8
	public string GetSpawnedMajordomoCharacterName()
	{
		if (this.MajordomoCharacterModel != null && this.GuildManager.CurrentGuild != null)
		{
			return this.GuildManager.CurrentGuild.MajordomoName;
		}
		return string.Empty;
	}

	// Token: 0x06001CEB RID: 7403 RVA: 0x000C1D2C File Offset: 0x000BFF2C
	public override void Awake()
	{
		if (Application.isPlaying)
		{
			OpportunitySpawnerComponent._opportunitySpawners[(int)this.opportunitySpawnLocationType] = this;
		}
		this._manager = Hub.Instance.GetManager<FusionOpportunityManager>();
		this.spawnTriggerType = SpawnerComponent.eSpawnTriggerType.Overworld;
		this._spawnerType = SpawnerComponent.eSpawnerType.Character;
		base.onSpawnEnemy += this.OnAddNPCToScene;
		base.Awake();
	}

	// Token: 0x06001CEC RID: 7404 RVA: 0x000C1D88 File Offset: 0x000BFF88
	protected override void OnDestroy()
	{
		base.OnDestroy();
		this._manager.OnOpportunitiesRefreshed -= this.OnOpportunitiesRefreshed;
		OpportunitySpawnerComponent._opportunitySpawners[(int)this.opportunitySpawnLocationType] = null;
	}

	// Token: 0x06001CED RID: 7405 RVA: 0x000C1DC0 File Offset: 0x000BFFC0
	public static bool AreAllOpportunitySpawnersReadyToSpawn()
	{
		for (int i = 0; i < 5; i++)
		{
			if (null != OpportunitySpawnerComponent._opportunitySpawners[i] && !OpportunitySpawnerComponent._opportunitySpawners[i]._isReadyToSpawn)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06001CEE RID: 7406 RVA: 0x000C1E08 File Offset: 0x000C0008
	public static void InitialSpawnAll()
	{
		for (int i = 0; i < 5; i++)
		{
			if (null != OpportunitySpawnerComponent._opportunitySpawners[i] && OpportunitySpawnerComponent._opportunitySpawners[i]._isReadyToSpawn)
			{
				OpportunitySpawnerComponent._opportunitySpawners[i].InitialSpawn();
			}
		}
	}

	// Token: 0x06001CEF RID: 7407 RVA: 0x000C1E58 File Offset: 0x000C0058
	protected override void SpawnOverworldCharacters()
	{
		this._isReadyToSpawn = true;
	}

	// Token: 0x06001CF0 RID: 7408 RVA: 0x000C1E64 File Offset: 0x000C0064
	private void InitialSpawn()
	{
		if (this._hasSpawned)
		{
			return;
		}
		this._hasSpawned = true;
		this.MajordomoCharacterModel = null;
		if (this._manager != null)
		{
			foreach (ActiveFusionOpportunity activeFusionOpportunity in this._manager.ActiveOpportunities)
			{
				if (activeFusionOpportunity.Opportunity.GetSpawnLocation() == this.opportunitySpawnLocationType && activeFusionOpportunity.Opportunity.NPC != null)
				{
					if (this._locations.Count > 0)
					{
						if (activeFusionOpportunity.Opportunity.Category == eOpportunityCategory.Cartel)
						{
							this.MajordomoCharacterModel = activeFusionOpportunity.Opportunity.NPC;
						}
						this._locations[0].Spawn(activeFusionOpportunity.Opportunity.NPC, eSpawnAnimation.None, false, null, new CharacterTuningData(), false);
					}
					else
					{
						DebugSystem.LogError("No locations set up for opportunity [" + this.opportunitySpawnLocationType + "]!");
					}
					break;
				}
			}
			this._manager.OnOpportunitiesRefreshed += this.OnOpportunitiesRefreshed;
		}
	}

	// Token: 0x06001CF1 RID: 7409 RVA: 0x000C1FB4 File Offset: 0x000C01B4
	private void OnOpportunitiesRefreshed(List<ActiveFusionOpportunity> newOpps)
	{
		if (!this._hasSpawned)
		{
			this.InitialSpawn();
			return;
		}
		int num = 0;
		foreach (ActiveFusionOpportunity activeFusionOpportunity in newOpps)
		{
			if (activeFusionOpportunity.Opportunity.GetSpawnLocation() == this.opportunitySpawnLocationType)
			{
				if (activeFusionOpportunity.Opportunity.Category == eOpportunityCategory.Battle || activeFusionOpportunity.Opportunity.Category == eOpportunityCategory.Imperial)
				{
					FusionSectorBattleInstance ongoingBattle = SectorMapHelper.GetOngoingBattle();
					if (ongoingBattle == null || ongoingBattle.Status != eFusionSectorBattleInstanceStatus.Live || !GlobalUIData.Instance.sectorBattlesAvailable.EvaluateCondition())
					{
						continue;
					}
				}
				if (activeFusionOpportunity.Opportunity.Category != eOpportunityCategory.Cartel || SectorMapHelper.IsAnyBattleFillingReadiness())
				{
					num++;
				}
			}
		}
		if (num == 0)
		{
			if (this._locations.Count > 0)
			{
				Queue<EnemyController> enemiesToDestroy = new Queue<EnemyController>();
				this._locations[0].ForEachSpawnedEnemyController(delegate(EnemyController enemy)
				{
					enemiesToDestroy.Enqueue(enemy);
					return true;
				});
				while (enemiesToDestroy.Count > 0)
				{
					enemiesToDestroy.Dequeue().Stats.ForceKill();
				}
			}
			else
			{
				DebugSystem.LogError("No locations set up for opportunity [" + this.opportunitySpawnLocationType + "]!");
			}
		}
		else
		{
			ActiveFusionOpportunity opp;
			foreach (ActiveFusionOpportunity opp2 in newOpps)
			{
				opp = opp2;
				if (opp.Opportunity.GetSpawnLocation() == this.opportunitySpawnLocationType && opp.Opportunity.NPC != null)
				{
					if (this._locations.Count > 0)
					{
						Queue<EnemyController> enemiesToDestroy = new Queue<EnemyController>();
						bool correctNPCAlreadySpawned = false;
						this._locations[0].ForEachSpawnedEnemyController(delegate(EnemyController enemy)
						{
							if (enemy.CharacterModel == opp.Opportunity.NPC)
							{
								correctNPCAlreadySpawned = true;
								return false;
							}
							enemiesToDestroy.Enqueue(enemy);
							return true;
						});
						if (correctNPCAlreadySpawned)
						{
							break;
						}
						while (enemiesToDestroy.Count > 0)
						{
							enemiesToDestroy.Dequeue().Stats.ForceKill();
						}
						this._locations[0].Spawn(opp.Opportunity.NPC, eSpawnAnimation.None, false, null, new CharacterTuningData(), false);
					}
					else
					{
						DebugSystem.LogError("No locations set up for opportunity [" + this.opportunitySpawnLocationType + "]!");
					}
				}
			}
		}
	}

	// Token: 0x06001CF2 RID: 7410 RVA: 0x000C22C0 File Offset: 0x000C04C0
	public void OnAddNPCToScene(SpawnerComponent comp, GameObject enemy)
	{
		EnemyController component = enemy.GetComponent<EnemyController>();
		if (this.IsMajordomoCharacter(component.CharacterModel))
		{
			component.setDynamicNameUI(this.GetSpawnedMajordomoCharacterName());
		}
	}

	// Token: 0x040016B7 RID: 5815
	public eOpportunitySpawnLocationType opportunitySpawnLocationType;

	// Token: 0x040016B8 RID: 5816
	private FusionOpportunityManager _manager;

	// Token: 0x040016B9 RID: 5817
	private static OpportunitySpawnerComponent[] _opportunitySpawners = new OpportunitySpawnerComponent[5];

	// Token: 0x040016BA RID: 5818
	private bool _hasSpawned;

	// Token: 0x040016BB RID: 5819
	private bool _isReadyToSpawn;

	// Token: 0x040016BC RID: 5820
	private GuildManager _guildManager;
}
