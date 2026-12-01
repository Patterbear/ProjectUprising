using System;
using System.Collections;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x020004CB RID: 1227
public class DungeonTelemetryManager
{
	// Token: 0x0600284E RID: 10318 RVA: 0x000EEEC0 File Offset: 0x000ED0C0
	public DungeonTelemetryManager()
	{
		SocketDataSet currentSocketData = GameStateManager.Instance.GetCurrentSocketData();
		this._currentDungeon = GameStateManager.Instance.GetCurrentDungeon();
		if (currentSocketData != null)
		{
			this._instanceId = currentSocketData.HostInstanceId;
		}
	}

	// Token: 0x17000594 RID: 1428
	// (get) Token: 0x0600284F RID: 10319 RVA: 0x000EEF24 File Offset: 0x000ED124
	private DungeonTelemetryManager.ZoneDetails CurZoneDetails
	{
		get
		{
			if (!(this._currentZone != null))
			{
				return null;
			}
			int runtimeSocketIndex = this._currentZone.RuntimeSocketIndex;
			if (this._socketDetails.ContainsKey(runtimeSocketIndex))
			{
				return this._socketDetails[runtimeSocketIndex];
			}
			this._socketDetails[runtimeSocketIndex] = new DungeonTelemetryManager.ZoneDetails(this._instanceId, this._currentDungeon.biNickname, runtimeSocketIndex, this._currentZone.name, this._playOrderIncrement);
			this._playOrderIncrement++;
			return this._socketDetails[runtimeSocketIndex];
		}
	}

	// Token: 0x06002850 RID: 10320 RVA: 0x000EEFBC File Offset: 0x000ED1BC
	public static DungeonTelemetryManager Current()
	{
		GameStateDungeon gameState = GameStateManager.Instance.GetGameState<GameStateDungeon>();
		if (gameState != null)
		{
			return gameState.TelemetryManager;
		}
		return null;
	}

	// Token: 0x06002851 RID: 10321 RVA: 0x000EEFE4 File Offset: 0x000ED1E4
	public void CountKill()
	{
		DungeonTelemetryManager.ZoneDetails curZoneDetails = this.CurZoneDetails;
		if (curZoneDetails != null)
		{
			curZoneDetails.numKills++;
		}
	}

	// Token: 0x06002852 RID: 10322 RVA: 0x000EF00C File Offset: 0x000ED20C
	public void CountSpawn()
	{
		DungeonTelemetryManager.ZoneDetails curZoneDetails = this.CurZoneDetails;
		if (curZoneDetails != null)
		{
			curZoneDetails.numSpawns++;
		}
	}

	// Token: 0x06002853 RID: 10323 RVA: 0x000EF034 File Offset: 0x000ED234
	public void CountDrop(FlippyComponent.eFlippyType flippyType)
	{
		DungeonTelemetryManager.ZoneDetails curZoneDetails = this.CurZoneDetails;
		if (curZoneDetails != null)
		{
			switch (flippyType)
			{
			case FlippyComponent.eFlippyType.Item:
				curZoneDetails.numItemDrops++;
				break;
			case FlippyComponent.eFlippyType.Relic:
				curZoneDetails.numSpiritDrops++;
				break;
			case FlippyComponent.eFlippyType.Gold:
				curZoneDetails.numGoldDrops++;
				break;
			case FlippyComponent.eFlippyType.Mana:
				curZoneDetails.numManaDrops++;
				break;
			case FlippyComponent.eFlippyType.Health:
				curZoneDetails.numHealthDrops++;
				break;
			}
		}
	}

	// Token: 0x06002854 RID: 10324 RVA: 0x000EF0D0 File Offset: 0x000ED2D0
	public void CountLooted(FlippyComponent.eFlippyType flippyType)
	{
		DungeonTelemetryManager.ZoneDetails curZoneDetails = this.CurZoneDetails;
		if (curZoneDetails != null)
		{
			switch (flippyType)
			{
			case FlippyComponent.eFlippyType.Item:
				curZoneDetails.numItemsLooted++;
				break;
			case FlippyComponent.eFlippyType.Relic:
				curZoneDetails.numSpiritsLooted++;
				break;
			case FlippyComponent.eFlippyType.Gold:
				curZoneDetails.numGoldLooted++;
				break;
			case FlippyComponent.eFlippyType.Mana:
				curZoneDetails.numManaLooted++;
				break;
			case FlippyComponent.eFlippyType.Health:
				curZoneDetails.numHealthLooted++;
				break;
			}
		}
	}

	// Token: 0x06002855 RID: 10325 RVA: 0x000EF16C File Offset: 0x000ED36C
	public void CountAbilityUsed(AbilityModel model)
	{
		if (!this._numAbilitiesUsed.ContainsKey(model))
		{
			this._numAbilitiesUsed[model] = 1;
		}
		else
		{
			Dictionary<AbilityModel, int> numAbilitiesUsed;
			Dictionary<AbilityModel, int> dictionary = numAbilitiesUsed = this._numAbilitiesUsed;
			int num = numAbilitiesUsed[model];
			dictionary[model] = num + 1;
		}
	}

	// Token: 0x06002856 RID: 10326 RVA: 0x000EF1B8 File Offset: 0x000ED3B8
	public void CountAutoAttackUsed(AutoAttackSetModel aa)
	{
		if (!this._numAutoAttacksUsed.ContainsKey(aa))
		{
			this._numAutoAttacksUsed[aa] = 1;
		}
		else
		{
			Dictionary<AutoAttackSetModel, int> numAutoAttacksUsed;
			Dictionary<AutoAttackSetModel, int> dictionary = numAutoAttacksUsed = this._numAutoAttacksUsed;
			int num = numAutoAttacksUsed[aa];
			dictionary[aa] = num + 1;
		}
	}

	// Token: 0x06002857 RID: 10327 RVA: 0x000EF204 File Offset: 0x000ED404
	public void CountDeath()
	{
		DungeonTelemetryManager.ZoneDetails curZoneDetails = this.CurZoneDetails;
		if (curZoneDetails != null)
		{
			curZoneDetails.numDeaths++;
		}
	}

	// Token: 0x06002858 RID: 10328 RVA: 0x000EF22C File Offset: 0x000ED42C
	public void CountRevive()
	{
		DungeonTelemetryManager.ZoneDetails curZoneDetails = this.CurZoneDetails;
		if (curZoneDetails != null)
		{
			curZoneDetails.numRevives++;
		}
	}

	// Token: 0x06002859 RID: 10329 RVA: 0x000EF254 File Offset: 0x000ED454
	public void CountCurrencyPurchase()
	{
		DungeonTelemetryManager.ZoneDetails curZoneDetails = this.CurZoneDetails;
		if (curZoneDetails != null)
		{
			curZoneDetails.numCurrencyPurchases++;
		}
	}

	// Token: 0x0600285A RID: 10330 RVA: 0x000EF27C File Offset: 0x000ED47C
	public void CountItemInventoryPurchase()
	{
		DungeonTelemetryManager.ZoneDetails curZoneDetails = this.CurZoneDetails;
		if (curZoneDetails != null)
		{
			curZoneDetails.numItemInventoryPurchases++;
		}
	}

	// Token: 0x0600285B RID: 10331 RVA: 0x000EF2A4 File Offset: 0x000ED4A4
	public void CountSpiritInventoryPurchase()
	{
		DungeonTelemetryManager.ZoneDetails curZoneDetails = this.CurZoneDetails;
		if (curZoneDetails != null)
		{
			curZoneDetails.numSpiritInventoryPurchases++;
		}
	}

	// Token: 0x0600285C RID: 10332 RVA: 0x000EF2CC File Offset: 0x000ED4CC
	public void Update(LevelDescriptor levelRoot)
	{
		if (levelRoot == null)
		{
			return;
		}
		if (this._sinceLastZoneUpdate > 1f)
		{
			this._sinceLastZoneUpdate = 0f;
			GameObject gameObject = global::PlayerManager.LocalPlayerGameObject();
			if (gameObject != null)
			{
				ZoneDescriptor zoneForPosition = levelRoot.GetZoneForPosition(gameObject.transform.position);
				if (zoneForPosition != this._currentZone)
				{
					this.FlushStats();
					this._currentZone = zoneForPosition;
				}
			}
		}
		else
		{
			this._sinceLastZoneUpdate += Time.deltaTime;
		}
		DungeonTelemetryManager.ZoneDetails curZoneDetails = this.CurZoneDetails;
		if (curZoneDetails != null)
		{
			curZoneDetails.fpsCounter.Update();
		}
	}

	// Token: 0x0600285D RID: 10333 RVA: 0x000EF374 File Offset: 0x000ED574
	public void FireSocketEvents()
	{
		this.FlushStats();
		foreach (int key in this._socketDetails.Keys)
		{
			DungeonTelemetryManager.ZoneDetails zoneDetails = this._socketDetails[key];
			FusionTelemetry.PostEvent(FusionTelemetry.eTelemetryEvents.DUNGEON_DETAILS, 1, zoneDetails.ToHashtable(), false);
		}
		foreach (AbilityModel abilityModel in this._numAbilitiesUsed.Keys)
		{
			Hashtable hashtable = new Hashtable();
			hashtable["name"] = abilityModel.abilityName;
			hashtable["count"] = this._numAbilitiesUsed[abilityModel];
			hashtable["slot"] = (int)abilityModel.slotNumber;
			hashtable["instance_id"] = this._instanceId;
			hashtable["dungeon_nickname"] = this._currentDungeon.biNickname;
			FusionTelemetry.PostEvent(FusionTelemetry.eTelemetryEvents.ABILITY_USED, 1, hashtable, false);
		}
		foreach (AutoAttackSetModel autoAttackSetModel in this._numAutoAttacksUsed.Keys)
		{
			Hashtable hashtable2 = new Hashtable();
			hashtable2["name"] = autoAttackSetModel.autoAttackName;
			hashtable2["count"] = this._numAutoAttacksUsed[autoAttackSetModel];
			hashtable2["slot"] = 0;
			hashtable2["instance_id"] = this._instanceId;
			hashtable2["dungeon_nickname"] = this._currentDungeon.biNickname;
			FusionTelemetry.PostEvent(FusionTelemetry.eTelemetryEvents.ABILITY_USED, 1, hashtable2, false);
		}
		FusionTelemetry.Flush();
	}

	// Token: 0x0600285E RID: 10334 RVA: 0x000EF5A8 File Offset: 0x000ED7A8
	private void FlushStats()
	{
		PlayerController playerController = global::PlayerManager.LocalPlayerController();
		if (playerController != null)
		{
			StatsComponent stats = playerController.Stats;
			DungeonTelemetryManager.ZoneDetails curZoneDetails = this.CurZoneDetails;
			if (curZoneDetails != null)
			{
				curZoneDetails.damageDealt += stats.DamageDealt;
				curZoneDetails.damageReceived += stats.DamageReceived;
			}
			stats.ResetTracking();
		}
	}

	// Token: 0x040031E4 RID: 12772
	private DungeonModel _currentDungeon;

	// Token: 0x040031E5 RID: 12773
	private ZoneDescriptor _currentZone;

	// Token: 0x040031E6 RID: 12774
	private float _sinceLastZoneUpdate;

	// Token: 0x040031E7 RID: 12775
	private int _playOrderIncrement;

	// Token: 0x040031E8 RID: 12776
	private string _instanceId;

	// Token: 0x040031E9 RID: 12777
	private Dictionary<int, DungeonTelemetryManager.ZoneDetails> _socketDetails = new Dictionary<int, DungeonTelemetryManager.ZoneDetails>();

	// Token: 0x040031EA RID: 12778
	private Dictionary<AbilityModel, int> _numAbilitiesUsed = new Dictionary<AbilityModel, int>();

	// Token: 0x040031EB RID: 12779
	private Dictionary<AutoAttackSetModel, int> _numAutoAttacksUsed = new Dictionary<AutoAttackSetModel, int>();

	// Token: 0x020004CC RID: 1228
	public class ZoneDetails
	{
		// Token: 0x0600285F RID: 10335 RVA: 0x000EF608 File Offset: 0x000ED808
		public ZoneDetails(string instanceId, string dungeonNickname, int socketIndex, string zoneName, int playOrder)
		{
			this.instanceId = instanceId;
			this.dungeonNickname = dungeonNickname;
			this.socketIndex = socketIndex;
			this.zoneName = zoneName;
			this.playOrder = playOrder;
			this.fpsCounter = new FPSCounter();
		}

		// Token: 0x06002860 RID: 10336 RVA: 0x000EF64C File Offset: 0x000ED84C
		public Hashtable ToHashtable()
		{
			Hashtable hashtable = new Hashtable();
			hashtable["instance_id"] = this.instanceId;
			hashtable["dungeon_nickname"] = this.dungeonNickname;
			hashtable["socket_index"] = this.socketIndex;
			hashtable["zone"] = this.zoneName;
			hashtable["spawn"] = this.numSpawns;
			hashtable["kills"] = this.numKills;
			hashtable["drop_item"] = this.numItemDrops;
			hashtable["drop_spirit"] = this.numSpiritDrops;
			hashtable["drop_gold"] = this.numGoldDrops;
			hashtable["drop_health"] = this.numHealthDrops;
			hashtable["drop_mana"] = this.numManaDrops;
			hashtable["loot_item"] = this.numItemsLooted;
			hashtable["loot_spirit"] = this.numSpiritsLooted;
			hashtable["loot_gold"] = this.numGoldLooted;
			hashtable["loot_health"] = this.numHealthLooted;
			hashtable["loot_mana"] = this.numManaLooted;
			hashtable["damage_dealt"] = ((this.damageDealt != float.PositiveInfinity) ? this.damageDealt : 0f);
			hashtable["damage_received"] = this.damageReceived;
			hashtable["deaths"] = this.numDeaths;
			hashtable["revives"] = this.numRevives;
			hashtable["purchases"] = this.numCurrencyPurchases;
			hashtable["item_inventory_purchases"] = this.numItemInventoryPurchases;
			hashtable["spirit_inventory_purchases"] = this.numSpiritInventoryPurchases;
			hashtable["play_order"] = this.playOrder;
			hashtable["avg_framerate"] = this.fpsCounter.GetCurrentFPS();
			return hashtable;
		}

		// Token: 0x040031EC RID: 12780
		public string instanceId;

		// Token: 0x040031ED RID: 12781
		public string dungeonNickname;

		// Token: 0x040031EE RID: 12782
		public int socketIndex;

		// Token: 0x040031EF RID: 12783
		public string zoneName;

		// Token: 0x040031F0 RID: 12784
		public int playOrder;

		// Token: 0x040031F1 RID: 12785
		public int numSpawns;

		// Token: 0x040031F2 RID: 12786
		public int numKills;

		// Token: 0x040031F3 RID: 12787
		public int numItemDrops;

		// Token: 0x040031F4 RID: 12788
		public int numSpiritDrops;

		// Token: 0x040031F5 RID: 12789
		public int numGoldDrops;

		// Token: 0x040031F6 RID: 12790
		public int numHealthDrops;

		// Token: 0x040031F7 RID: 12791
		public int numManaDrops;

		// Token: 0x040031F8 RID: 12792
		public int numItemsLooted;

		// Token: 0x040031F9 RID: 12793
		public int numSpiritsLooted;

		// Token: 0x040031FA RID: 12794
		public int numGoldLooted;

		// Token: 0x040031FB RID: 12795
		public int numHealthLooted;

		// Token: 0x040031FC RID: 12796
		public int numManaLooted;

		// Token: 0x040031FD RID: 12797
		public float damageDealt;

		// Token: 0x040031FE RID: 12798
		public float damageReceived;

		// Token: 0x040031FF RID: 12799
		public int numDeaths;

		// Token: 0x04003200 RID: 12800
		public int numRevives;

		// Token: 0x04003201 RID: 12801
		public int numCurrencyPurchases;

		// Token: 0x04003202 RID: 12802
		public int numItemInventoryPurchases;

		// Token: 0x04003203 RID: 12803
		public int numSpiritInventoryPurchases;

		// Token: 0x04003204 RID: 12804
		public FPSCounter fpsCounter;
	}
}
