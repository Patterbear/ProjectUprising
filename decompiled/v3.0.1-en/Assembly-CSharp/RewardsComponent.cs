using System;
using System.Collections.Generic;
using EB.Sparx;
using Pathfinding.RVO;
using UnityEngine;

// Token: 0x0200033C RID: 828
public class RewardsComponent : BaseComponent
{
	// Token: 0x170003EC RID: 1004
	// (get) Token: 0x06001C9B RID: 7323 RVA: 0x000C05B4 File Offset: 0x000BE7B4
	// (set) Token: 0x06001C9C RID: 7324 RVA: 0x000C05BC File Offset: 0x000BE7BC
	public SocketData.CharacterData PredeterminedCharacterData { get; set; }

	// Token: 0x170003ED RID: 1005
	// (get) Token: 0x06001C9D RID: 7325 RVA: 0x000C05C8 File Offset: 0x000BE7C8
	// (set) Token: 0x06001C9E RID: 7326 RVA: 0x000C05D0 File Offset: 0x000BE7D0
	public int PredeterminedXP { get; set; }

	// Token: 0x170003EE RID: 1006
	// (get) Token: 0x06001C9F RID: 7327 RVA: 0x000C05DC File Offset: 0x000BE7DC
	// (set) Token: 0x06001CA0 RID: 7328 RVA: 0x000C05E4 File Offset: 0x000BE7E4
	public List<SocketData.DropData> PredeterminedDrops
	{
		get
		{
			return this._predeterminedDrops;
		}
		set
		{
			this._predeterminedDrops = value;
		}
	}

	// Token: 0x06001CA1 RID: 7329 RVA: 0x000C05F0 File Offset: 0x000BE7F0
	public void SetDropHealthAndMana(bool dropHealth, bool dropMana)
	{
		this._wereDropsSet = true;
		this._dropHealth = dropHealth;
		this._dropMana = dropMana;
	}

	// Token: 0x06001CA2 RID: 7330 RVA: 0x000C0608 File Offset: 0x000BE808
	private void Start()
	{
		StatsComponent component = base.GetComponent<StatsComponent>();
		if (component != null)
		{
			component.onDeath += this.OnDeath;
		}
	}

	// Token: 0x06001CA3 RID: 7331 RVA: 0x000C063C File Offset: 0x000BE83C
	private void OnEnable()
	{
		this._hasBeenKilled = false;
	}

	// Token: 0x06001CA4 RID: 7332 RVA: 0x000C0648 File Offset: 0x000BE848
	public void Initialize(CharacterModel characterModel)
	{
		this._characterModel = characterModel;
	}

	// Token: 0x06001CA5 RID: 7333 RVA: 0x000C0654 File Offset: 0x000BE854
	private void OnDeath(GameObject gameObject, GameObject killer, bool isForcedKill)
	{
		if (this._hasBeenKilled)
		{
			Debug.LogError("Enemy cannot drop rewards twice! Why was onDeath event triggered twice?");
			return;
		}
		if (isForcedKill)
		{
			return;
		}
		if (gameObject.GetComponent<CharacterComponent>() == null)
		{
			return;
		}
		DungeonTelemetryManager dungeonTelemetryManager = DungeonTelemetryManager.Current();
		this._hasBeenKilled = true;
		FlippyComponent.ShuffleFlippyAngles();
		Simulator simulator = (gameObject.GetComponent<CharacterComponent>().LocomotionComponent as LocomotionComponentAPP).Simulator;
		float num = this._characterModel.xpRewardRadius * this._characterModel.xpRewardRadius;
		GameObject y = global::PlayerManager.LocalPlayerGameObject();
		foreach (PlayerController playerController in global::PlayerManager.sPlayerControllers)
		{
			if (dungeonTelemetryManager != null && playerController.gameObject == y)
			{
				dungeonTelemetryManager.CountKill();
			}
			if (GameUtils.GetDistSqXZ(base.transform.position, playerController.transform.position) < num)
			{
				MiscInventoryComponent component = playerController.gameObject.GetComponent<MiscInventoryComponent>();
				bool isKiller = killer == playerController.gameObject;
				component.AddXP(this.PredeterminedXP, isKiller);
			}
		}
		if (GameConstants.UseHealthAndManaOrbs)
		{
			if (!this._wereDropsSet)
			{
				RewardsComponent.RollDrops(this._characterModel, ref this._dropHealth, ref this._dropMana);
			}
			if (this._dropHealth)
			{
				this.dropHealth();
			}
			if (this._dropMana)
			{
				this.dropMana();
			}
		}
		if (this._predeterminedDrops != null)
		{
			LootListModel.DropLoot(this._predeterminedDrops, gameObject.transform, simulator, FlippyComponent.FlippyDistributionArc.FullCircle, 3f);
		}
		else
		{
			Debug.LogWarning("Character (" + gameObject + ") should have been assigned loot by server, but was not.");
		}
	}

	// Token: 0x06001CA6 RID: 7334 RVA: 0x000C0824 File Offset: 0x000BEA24
	public void dropHealth()
	{
		DungeonTelemetryManager dungeonTelemetryManager = DungeonTelemetryManager.Current();
		Simulator simulator = (base.gameObject.GetComponent<CharacterComponent>().LocomotionComponent as LocomotionComponentAPP).Simulator;
		int index = UnityEngine.Random.Range(0, 6);
		Vector3 distributedFlippyPosition = FlippyComponent.GetDistributedFlippyPosition(base.gameObject.transform, index, simulator, FlippyComponent.FlippyDistributionArc.FullCircle, 3f);
		GameObject gameObject = (GameObject)ObjectManager.instance.GetNext("Bundles/VFX/FX_HealthOrb", distributedFlippyPosition, Quaternion.identity, string.Empty);
		FlippyComponent component = gameObject.GetComponent<FlippyComponent>();
		component.SetHealth(GlobalBalanceData.Instance.healthOrbRestore / 100f);
		if (dungeonTelemetryManager != null && component != null)
		{
			dungeonTelemetryManager.CountDrop(component.type);
		}
	}

	// Token: 0x06001CA7 RID: 7335 RVA: 0x000C08D4 File Offset: 0x000BEAD4
	public void dropMana()
	{
		DungeonTelemetryManager dungeonTelemetryManager = DungeonTelemetryManager.Current();
		Simulator simulator = (base.gameObject.GetComponent<CharacterComponent>().LocomotionComponent as LocomotionComponentAPP).Simulator;
		int index = UnityEngine.Random.Range(0, 6);
		Vector3 distributedFlippyPosition = FlippyComponent.GetDistributedFlippyPosition(base.gameObject.transform, index, simulator, FlippyComponent.FlippyDistributionArc.FullCircle, 3f);
		GameObject gameObject = (GameObject)ObjectManager.instance.GetNext("Bundles/VFX/FX_ManaOrb", distributedFlippyPosition, Quaternion.identity, string.Empty);
		FlippyComponent component = gameObject.GetComponent<FlippyComponent>();
		component.SetMana(GlobalBalanceData.Instance.manaOrbRestore / 100f);
		if (dungeonTelemetryManager != null && component != null)
		{
			dungeonTelemetryManager.CountDrop(component.type);
		}
	}

	// Token: 0x06001CA8 RID: 7336 RVA: 0x000C0984 File Offset: 0x000BEB84
	public static void RollDrops(CharacterModel characterModel, ref bool dropHealth, ref bool dropMana)
	{
		DungeonModel currentDungeon = GameStateManager.Instance.GetCurrentDungeon();
		float num = 1f;
		float num2 = 1f;
		if (currentDungeon != null)
		{
			num = currentDungeon.healthOrbMultiplier;
			num2 = currentDungeon.manaOrbMultiplier;
		}
		dropHealth = (UnityEngine.Random.Range(0f, 1f) <= characterModel.hpRewardChance * num);
		dropMana = (UnityEngine.Random.Range(0f, 1f) <= characterModel.manaRewardChance * num2);
	}

	// Token: 0x04001671 RID: 5745
	private CharacterModel _characterModel;

	// Token: 0x04001672 RID: 5746
	private bool _hasBeenKilled;

	// Token: 0x04001673 RID: 5747
	private List<SocketData.DropData> _predeterminedDrops;

	// Token: 0x04001674 RID: 5748
	private bool _dropHealth;

	// Token: 0x04001675 RID: 5749
	private bool _dropMana;

	// Token: 0x04001676 RID: 5750
	private bool _wereDropsSet;
}
