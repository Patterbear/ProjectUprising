using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000282 RID: 642
public class DungeonStatsCollector
{
	// Token: 0x170002FB RID: 763
	// (get) Token: 0x060014A3 RID: 5283 RVA: 0x000979A0 File Offset: 0x00095BA0
	public static DungeonStatsCollector Instance
	{
		get
		{
			if (DungeonStatsCollector._instance == null)
			{
				DungeonStatsCollector._instance = new DungeonStatsCollector();
			}
			return DungeonStatsCollector._instance;
		}
	}

	// Token: 0x060014A4 RID: 5284 RVA: 0x000979BC File Offset: 0x00095BBC
	public void StartDungeon()
	{
		this._stats = new Dictionary<Id, PlayerStats>();
	}

	// Token: 0x060014A5 RID: 5285 RVA: 0x000979CC File Offset: 0x00095BCC
	public void AddDamage(float damage, GameObject attacker, GameObject receiver)
	{
		if (this._stats == null)
		{
			return;
		}
		PlayerController component = attacker.GetComponent<PlayerController>();
		if (component != null)
		{
			Id id = DungeonStatsCollector.IdForController(component);
			if (id != Id.Null)
			{
				if (!this._stats.ContainsKey(id))
				{
					this._stats[id] = new PlayerStats(id);
				}
				this._stats[id].damageDealt += damage;
			}
		}
		PlayerController component2 = receiver.GetComponent<PlayerController>();
		if (component2 != null)
		{
			Id id2 = DungeonStatsCollector.IdForController(component2);
			if (id2 != Id.Null)
			{
				if (!this._stats.ContainsKey(id2))
				{
					this._stats[id2] = new PlayerStats(id2);
				}
				this._stats[id2].damageTaken += damage;
			}
		}
	}

	// Token: 0x060014A6 RID: 5286 RVA: 0x00097AB4 File Offset: 0x00095CB4
	public void AddKill(GameObject attacker)
	{
		if (attacker == null)
		{
			return;
		}
		PlayerController component = attacker.GetComponent<PlayerController>();
		if (component != null)
		{
			Id id = DungeonStatsCollector.IdForController(component);
			if (id != Id.Null)
			{
				if (!this._stats.ContainsKey(id))
				{
					this._stats[id] = new PlayerStats(id);
				}
				this._stats[id].kills++;
			}
		}
	}

	// Token: 0x060014A7 RID: 5287 RVA: 0x00097B34 File Offset: 0x00095D34
	public PlayerStats GetStats(Id playerId)
	{
		return (!this._stats.ContainsKey(playerId)) ? null : this._stats[playerId];
	}

	// Token: 0x060014A8 RID: 5288 RVA: 0x00097B5C File Offset: 0x00095D5C
	public List<Id> GetPlayerIds()
	{
		return new List<Id>(this._stats.Keys);
	}

	// Token: 0x060014A9 RID: 5289 RVA: 0x00097B70 File Offset: 0x00095D70
	public void UpdatePlayerStatuses()
	{
		if (this._stats == null)
		{
			return;
		}
		List<Id> playerIds = this.GetPlayerIds();
		foreach (Id id in playerIds)
		{
			PlayerStats playerStats = this._stats[id];
			if (playerStats != null)
			{
				if (Hub.Instance.GameManager.Game != null && Hub.Instance.GameManager.Game.GetPlayer(id) == null)
				{
					playerStats.isDisconnected = true;
				}
				PlayerController playerController = global::PlayerManager.GetPlayerController(id);
				if (!(playerController == null))
				{
					playerStats.isDead = playerController.IsDead;
				}
			}
		}
	}

	// Token: 0x060014AA RID: 5290 RVA: 0x00097C58 File Offset: 0x00095E58
	private static Id IdForController(PlayerController playerController)
	{
		if (playerController.ReplicationPlayer != null)
		{
			return playerController.ReplicationPlayer.UserId;
		}
		if (playerController == global::PlayerManager.LocalPlayerController())
		{
			return Hub.Instance.LoginManager.LocalUserId;
		}
		return Id.Null;
	}

	// Token: 0x0400118A RID: 4490
	private static DungeonStatsCollector _instance;

	// Token: 0x0400118B RID: 4491
	private Dictionary<Id, PlayerStats> _stats;
}
