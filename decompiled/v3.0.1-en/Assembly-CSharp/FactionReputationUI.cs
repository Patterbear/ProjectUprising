using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000983 RID: 2435
public class FactionReputationUI : FusionScreenUI
{
	// Token: 0x06004990 RID: 18832 RVA: 0x0017C87C File Offset: 0x0017AA7C
	private void Start()
	{
		eFaction[] array = new eFaction[]
		{
			eFaction.CorellianTradeSpineShippingLeague,
			eFaction.Syndicate,
			eFaction.RebelAlliance,
			eFaction.NobleCourt,
			eFaction.Kouhun
		};
		GameObject gameObject = null;
		GameObject gameObject2 = null;
		GameObject gameObject3 = null;
		foreach (eFaction faction in array)
		{
			if (faction.CanSetAsPrimaryFaction())
			{
				this._areAnyFactionsUnlocked = true;
			}
			FusionGlobalSettingsFactionReputationData.eRankType rank = faction.GetRank(eFactionDataTime.Current);
			GameObject prefab;
			if (rank == FusionGlobalSettingsFactionReputationData.eRankType.Undiscovered)
			{
				if (gameObject == null)
				{
					gameObject = Assets.Load<GameObject>("UIPrefabs/Factions/UI_FactionPanel_Undiscovered_Container");
				}
				prefab = gameObject;
			}
			else if (rank < FusionGlobalSettingsFactionReputationData.eRankType.Trusted)
			{
				if (gameObject2 == null)
				{
					gameObject2 = Assets.Load<GameObject>("UIPrefabs/Factions/UI_FactionPanel_Untrusted_Container");
				}
				prefab = gameObject2;
			}
			else
			{
				if (gameObject3 == null)
				{
					gameObject3 = Assets.Load<GameObject>("UIPrefabs/Factions/UI_FactionPanel_Trusted_Container");
				}
				prefab = gameObject3;
			}
			GameObject gameObject4 = NGUITools.AddChild(this.grid.gameObject, prefab);
			FactionReputationPanelUI component = gameObject4.GetComponent<FactionReputationPanelUI>();
			component.SetFaction(faction);
			component.OnPrimaryFactionSet += this.OnPrimaryFactionSet;
			this.reputationPanels.Add(component);
		}
		NGUITools.AddChild(this.grid.gameObject, Assets.Load<GameObject>("UIPrefabs/Factions/UI_LastMonthPanel_Container"));
		this.grid.Reposition();
		Assets.Unload(gameObject);
		Assets.Unload(gameObject2);
		Assets.Unload(gameObject3);
		this.UpdatePrimaryFaction();
		bool flag = this._launchParameter == "SWK_Icon_ArrowBack";
		this.influenceButton.SetActive(!flag);
		this.backButton.SetActive(flag);
	}

	// Token: 0x06004991 RID: 18833 RVA: 0x0017CA00 File Offset: 0x0017AC00
	protected override void OnDestroy()
	{
		base.OnDestroy();
		this.ClearSeenPrimaryFaction();
	}

	// Token: 0x06004992 RID: 18834 RVA: 0x0017CA10 File Offset: 0x0017AC10
	public void TogglePrimaryFactionSelection()
	{
		this.ClearSeenPrimaryFaction();
		this.SetPrimaryFactionSelectionVisible(!this._isSelectingPrimaryFaction);
	}

	// Token: 0x06004993 RID: 18835 RVA: 0x0017CA28 File Offset: 0x0017AC28
	private void ClearSeenPrimaryFaction()
	{
		CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
		bool flag = false;
		for (int i = 0; i < 6; i++)
		{
			eFaction eFaction = (eFaction)i;
			if (eFaction.CanSetAsPrimaryFaction() && currentCharacter != null && !currentCharacter.ProgressFlagsRecord.seenPrimaryFactions.Contains(eFaction))
			{
				currentCharacter.ProgressFlagsRecord.seenPrimaryFactions.Add(eFaction);
				flag = true;
			}
		}
		if (flag)
		{
			EventManager.instance.Raise(new MainHUDNumberChangedEvent());
			CharacterManager.Instance.UpdateCharacter(currentCharacter, false, delegate(eResponseCode response)
			{
			}, true, false);
		}
	}

	// Token: 0x06004994 RID: 18836 RVA: 0x0017CAD4 File Offset: 0x0017ACD4
	private void SetPrimaryFactionSelectionVisible(bool isVisible)
	{
		this._isSelectingPrimaryFaction = isVisible;
		foreach (FactionReputationPanelUI factionReputationPanelUI in this.reputationPanels)
		{
			factionReputationPanelUI.SetPrimaryFactionSelectionVisible(isVisible);
		}
		if (null != this.primaryFactionHighlight)
		{
			this.primaryFactionHighlight.SetActive(isVisible);
		}
	}

	// Token: 0x06004995 RID: 18837 RVA: 0x0017CB60 File Offset: 0x0017AD60
	public void OnPrimaryFactionSet(eFaction faction)
	{
		CharacterRecord record = CharacterManager.Instance.CurrentCharacter;
		if (record != null)
		{
			if (faction.IsPrimaryFaction())
			{
				return;
			}
			string faction2 = faction.ToServerString();
			if (faction == eFaction.Neutral)
			{
				faction2 = "none";
			}
			FusionFactionRepManager manager = Hub.Instance.GetManager<FusionFactionRepManager>();
			manager.ChangePrimaryFaction(record.Id, faction2, delegate(eResponseCode response, Hashtable data)
			{
				if (response.CheckAndShowModal(null))
				{
					record.ReputationRecord.Load(data);
					this.UpdatePrimaryFaction();
				}
				this.SetPrimaryFactionSelectionVisible(false);
			});
		}
	}

	// Token: 0x06004996 RID: 18838 RVA: 0x0017CBE0 File Offset: 0x0017ADE0
	public void UpdatePrimaryFaction()
	{
		if (SectorMapHelper.GetOngoingBattle() == null && this._areAnyFactionsUnlocked)
		{
			if (null != this.primaryFactionLocked)
			{
				this.primaryFactionLocked.SetActive(false);
			}
			if (null != this.primaryFactionUnlocked)
			{
				this.primaryFactionUnlocked.SetActive(true);
			}
			if (null != this.primaryFactionButton)
			{
				this.primaryFactionButton.isEnabled = true;
			}
			CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
			if (currentCharacter != null && null != this.primaryFactionNameLabel)
			{
				this.primaryFactionNameLabel.LiteralText = ((currentCharacter.ReputationRecord.PrimaryFaction != eFaction.Neutral) ? currentCharacter.ReputationRecord.PrimaryFaction.GetLocalizedName() : GlobalStringData.GetLocalizedString("ID_UI_NONE", true));
			}
		}
		else
		{
			if (null != this.primaryFactionButton)
			{
				this.primaryFactionButton.isEnabled = false;
			}
			if (null != this.primaryFactionLocked)
			{
				this.primaryFactionLocked.SetActive(true);
			}
			if (null != this.primaryFactionUnlocked)
			{
				this.primaryFactionUnlocked.SetActive(false);
			}
			if (null != this.primaryFactionLockedMessage)
			{
				this.primaryFactionLockedMessage.text = ((!this._areAnyFactionsUnlocked) ? "ID_UI_PRIMARYFACTION_LOCKED_STORY" : "ID_UI_PRIMARYFACTION_LOCKED_SECTORBATTLE");
			}
		}
	}

	// Token: 0x04004EE3 RID: 20195
	public UIGrid grid;

	// Token: 0x04004EE4 RID: 20196
	public UILabel primaryFactionNameLabel;

	// Token: 0x04004EE5 RID: 20197
	public UIButton primaryFactionButton;

	// Token: 0x04004EE6 RID: 20198
	public GameObject primaryFactionHighlight;

	// Token: 0x04004EE7 RID: 20199
	public GameObject primaryFactionLocked;

	// Token: 0x04004EE8 RID: 20200
	public GameObject primaryFactionUnlocked;

	// Token: 0x04004EE9 RID: 20201
	public UILabel primaryFactionLockedMessage;

	// Token: 0x04004EEA RID: 20202
	public GameObject influenceButton;

	// Token: 0x04004EEB RID: 20203
	public GameObject backButton;

	// Token: 0x04004EEC RID: 20204
	private bool _isSelectingPrimaryFaction;

	// Token: 0x04004EED RID: 20205
	private List<FactionReputationPanelUI> reputationPanels = new List<FactionReputationPanelUI>();

	// Token: 0x04004EEE RID: 20206
	private bool _areAnyFactionsUnlocked;
}
