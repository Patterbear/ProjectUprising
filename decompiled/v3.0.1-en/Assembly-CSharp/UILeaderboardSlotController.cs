using System;
using System.Collections;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000AF8 RID: 2808
public class UILeaderboardSlotController : MonoBehaviour
{
	// Token: 0x060055E8 RID: 21992 RVA: 0x001BAB9C File Offset: 0x001B8D9C
	private void Awake()
	{
		this.Clear();
	}

	// Token: 0x060055E9 RID: 21993 RVA: 0x001BABA4 File Offset: 0x001B8DA4
	public void SetPartyMember(Id playerId)
	{
		this._playerId = playerId;
		this.playerPortraitObject.SetActive(true);
		this.playerIcon.SetPlayerID(this._playerId);
		bool active = Hub.Instance.LoginManager.LocalUserId == this._playerId;
		this.partyLeaderObject.SetActive(PartyHandler.IsInParty && PartyHandler.PartyLeader == this._playerId);
		this.highlightObject.SetActive(active);
		this.damageTaken.gameObject.SetActive(true);
		this.damageDealt.gameObject.SetActive(true);
		this.kills.gameObject.SetActive(true);
		PlayerStats stats = DungeonStatsCollector.Instance.GetStats(this._playerId);
		if (stats != null)
		{
			this.playerName.LiteralText = stats.name;
			this.playerLevel.LiteralText = stats.level.ToString();
			Color color = (!stats.isDead) ? Color.white : Color.red;
			color.a = ((!stats.isDisconnected) ? 1f : 0.4f);
			this.playerIcon.SetColor(color);
		}
		else
		{
			this.playerName.LiteralText = string.Empty;
			this.playerLevel.transform.parent.gameObject.SetActive(false);
		}
		base.StartCoroutine(this.UpdateStats());
	}

	// Token: 0x060055EA RID: 21994 RVA: 0x001BAD1C File Offset: 0x001B8F1C
	public void Clear()
	{
		base.StopAllCoroutines();
		this.playerPortraitObject.SetActive(false);
		this.partyLeaderObject.SetActive(false);
		this.highlightObject.SetActive(false);
		this.damageTaken.gameObject.SetActive(false);
		this.damageDealt.gameObject.SetActive(false);
		this.kills.gameObject.SetActive(false);
		this._playerId = Id.Null;
	}

	// Token: 0x17000DB1 RID: 3505
	// (get) Token: 0x060055EB RID: 21995 RVA: 0x001BAD94 File Offset: 0x001B8F94
	public bool HasPlayer
	{
		get
		{
			return this._playerId != Id.Null;
		}
	}

	// Token: 0x060055EC RID: 21996 RVA: 0x001BADA8 File Offset: 0x001B8FA8
	private IEnumerator UpdateStats()
	{
		for (;;)
		{
			PlayerStats stats = null;
			if (this.HasPlayer)
			{
				stats = DungeonStatsCollector.Instance.GetStats(this._playerId);
			}
			this.damageDealt.LiteralText = ((stats != null) ? GameUtils.SafeCastInt32<float>(stats.damageDealt, 0).ToString() : "0");
			this.damageTaken.LiteralText = ((stats != null) ? GameUtils.SafeCastInt32<float>(stats.damageTaken, 0).ToString() : "0");
			this.kills.LiteralText = ((stats != null) ? stats.kills.ToString() : "0");
			yield return new WaitForSeconds(1f);
		}
		yield break;
	}

	// Token: 0x04005AC5 RID: 23237
	public GameObject playerPortraitObject;

	// Token: 0x04005AC6 RID: 23238
	public PlayerIconLogic playerIcon;

	// Token: 0x04005AC7 RID: 23239
	public GameObject highlightObject;

	// Token: 0x04005AC8 RID: 23240
	public GameObject partyLeaderObject;

	// Token: 0x04005AC9 RID: 23241
	public UILabel damageTaken;

	// Token: 0x04005ACA RID: 23242
	public UILabel damageDealt;

	// Token: 0x04005ACB RID: 23243
	public UILabel kills;

	// Token: 0x04005ACC RID: 23244
	public UILabel playerLevel;

	// Token: 0x04005ACD RID: 23245
	public UILabel playerName;

	// Token: 0x04005ACE RID: 23246
	private Id _playerId = Id.Null;
}
