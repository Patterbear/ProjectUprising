using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000752 RID: 1874
public class UISpiritMissionSummary : MonoBehaviour
{
	// Token: 0x060036C4 RID: 14020 RVA: 0x00134184 File Offset: 0x00132384
	private void Awake()
	{
		this.spiritWidget = Assets.Load<GameObject>("UIPrefabs/Crew/UI_CrewClaimAll_CrewXP");
	}

	// Token: 0x060036C5 RID: 14021 RVA: 0x00134198 File Offset: 0x00132398
	private void OnDestroy()
	{
		Assets.Unload(this.spiritWidget);
	}

	// Token: 0x060036C6 RID: 14022 RVA: 0x001341A8 File Offset: 0x001323A8
	public void Setup(FusionMission mission, bool success, float successChance, List<SpiritInstance> oldSpirits, List<RedeemerItem> rewards)
	{
		this.successContainer.SetActive(success);
		this.failContainer.SetActive(!success);
		this.nameLabel.LiteralText = mission.DisplayName;
		this.typeLabel.text = mission.Type.GetMissionTypeLabel();
		this.stars.SetStars(mission.TargetRarity - 1);
		string str = "[" + GameUtils.ColorToHex(SpiritMissionHelper.ChanceToColor(successChance)) + "]";
		this.chanceLabel.LiteralText = str + UIUtils.FormatPercentageString((successChance * 100f).ToString());
		this.dangerous.SetActive(mission.Dangerous);
		bool flag = mission.Faction != eFaction.Neutral;
		if (flag)
		{
			this.factionIcon.spriteName = mission.Faction.GetSprite();
			this.factionIcon.color = mission.Faction.GetColor();
			this.factionLabel.text = mission.Faction.GetName();
			this.factionLabel.color = this.factionIcon.color;
		}
		this.factionContainer.SetActive(flag);
		if (rewards != null && rewards.Count > 0)
		{
			this.RenderRewards(rewards, this.rewardWidgets);
		}
		else
		{
			UnityEngine.Object.Destroy(this.rewardContainer);
		}
		this.RenderSpirits(oldSpirits, this.spiritWidgets);
		Coroutines.NextFrame(delegate
		{
			if (this == null)
			{
				return;
			}
			this.statusGrid.Reposition();
		});
	}

	// Token: 0x060036C7 RID: 14023 RVA: 0x0013432C File Offset: 0x0013252C
	private void RenderSpirits(List<SpiritInstance> spirits, UIGrid grid)
	{
		if (spirits == null || spirits.Count == 0)
		{
			return;
		}
		UIModalSpiritMissionResultsModel uimodalSpiritMissionResultsModel = new UIModalSpiritMissionResultsModel();
		uimodalSpiritMissionResultsModel.spiritsImproved = spirits;
		for (int i = 0; i < spirits.Count; i++)
		{
			UISuccessDialogueSpiritXPWidget component = NGUITools.AddChild(grid.gameObject, this.spiritWidget).GetComponent<UISuccessDialogueSpiritXPWidget>();
			component.index = i;
			component.gameObject.name = component.index + component.gameObject.name;
			component.Initialize(uimodalSpiritMissionResultsModel);
			component.Animate(false);
		}
		Coroutines.NextFrame(delegate
		{
			if (this == null)
			{
				return;
			}
			grid.Reposition();
		});
	}

	// Token: 0x060036C8 RID: 14024 RVA: 0x001343EC File Offset: 0x001325EC
	private void RenderRewards(List<RedeemerItem> rewards, UITable grid)
	{
		if (rewards == null || rewards.Count == 0)
		{
			return;
		}
		RedeemerItem redeemerItem = rewards.Find((RedeemerItem redeemer) => redeemer.GetPrizeType() == PrizeData.PrizeType.CharacterFactionRep);
		if (redeemerItem != null)
		{
			rewards.Remove(redeemerItem);
			UIModalSpiritMissionResultsModel uimodalSpiritMissionResultsModel = new UIModalSpiritMissionResultsModel();
			uimodalSpiritMissionResultsModel.FactionRepRedeemer = redeemerItem;
			GameObject gameObject = Assets.Load<GameObject>("UIPrefabs/Crew/UI_ReputationWidget");
			GameObject gameObject2 = NGUITools.AddChild(grid.gameObject, gameObject);
			UISuccessDialogueReputationWidget component = gameObject2.GetComponent<UISuccessDialogueReputationWidget>();
			component.Initialize(uimodalSpiritMissionResultsModel);
			component.Animate(true);
			Assets.Unload(gameObject);
		}
		GameObject gameObject3 = Assets.Load<GameObject>("UIPrefabs/GlobalUI_Elements/UI_ResultsScreenSpiritIcon_Container");
		GameObject gameObject4 = Assets.Load<GameObject>("UIPrefabs/GlobalUI_Elements/UI_ResultsScreenIcon_Container");
		for (int i = 0; i < rewards.Count; i++)
		{
			RedeemerItem redeemer2 = rewards[i];
			GearInstance prizeGearInstance = redeemer2.GetPrizeGearInstance();
			if (prizeGearInstance != null && prizeGearInstance is SpiritInstance)
			{
				GameObject gameObject5 = (!(gameObject3 != null)) ? null : NGUITools.AddChild(grid.gameObject, gameObject3);
				SpiritIconUI spiritIconUI = (!(gameObject5 != null)) ? null : gameObject5.GetComponent<SpiritIconUI>();
				if (spiritIconUI != null)
				{
					spiritIconUI.DisplayMode = eGearDisplayMode.VictoryScreen;
					spiritIconUI.SetSpirit(prizeGearInstance as SpiritInstance, "Bundles/UI/UI_Containers/Icon_Crate_Crew_0{0}.png");
					spiritIconUI.ForceReveal();
				}
			}
			else if (prizeGearInstance != null && prizeGearInstance is ItemInstance)
			{
				GameObject gameObject6 = (!(gameObject4 != null)) ? null : NGUITools.AddChild(grid.gameObject, gameObject4);
				ItemIconUI itemIconUI = (!(gameObject6 != null)) ? null : gameObject6.GetComponent<ItemIconUI>();
				if (itemIconUI != null)
				{
					itemIconUI.SetItem(prizeGearInstance as ItemInstance, true, 1);
					itemIconUI.ForceReveal();
				}
			}
			else
			{
				RewardIcon.Create(grid.gameObject, redeemer2, true, true);
			}
		}
		Assets.Unload(gameObject3);
		Assets.Unload(gameObject4);
		Coroutines.NextFrame(delegate
		{
			if (this == null)
			{
				return;
			}
			grid.Reposition();
		});
	}

	// Token: 0x04003F69 RID: 16233
	public UIRarityStars stars;

	// Token: 0x04003F6A RID: 16234
	public UISprite factionIcon;

	// Token: 0x04003F6B RID: 16235
	public UILabel factionLabel;

	// Token: 0x04003F6C RID: 16236
	public GameObject factionContainer;

	// Token: 0x04003F6D RID: 16237
	public UILabel nameLabel;

	// Token: 0x04003F6E RID: 16238
	public UILabel typeLabel;

	// Token: 0x04003F6F RID: 16239
	public UILabel chanceLabel;

	// Token: 0x04003F70 RID: 16240
	public GameObject successContainer;

	// Token: 0x04003F71 RID: 16241
	public GameObject failContainer;

	// Token: 0x04003F72 RID: 16242
	public GameObject dangerous;

	// Token: 0x04003F73 RID: 16243
	public UIGrid spiritWidgets;

	// Token: 0x04003F74 RID: 16244
	public UIGrid statusGrid;

	// Token: 0x04003F75 RID: 16245
	public GameObject rewardContainer;

	// Token: 0x04003F76 RID: 16246
	public UITable rewardWidgets;

	// Token: 0x04003F77 RID: 16247
	private GameObject spiritWidget;
}
