using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A39 RID: 2617
public class OpportunityDetailsUIController : FusionScreenUI
{
	// Token: 0x140000D9 RID: 217
	// (add) Token: 0x06004FA7 RID: 20391 RVA: 0x00199A4C File Offset: 0x00197C4C
	// (remove) Token: 0x06004FA8 RID: 20392 RVA: 0x00199A68 File Offset: 0x00197C68
	public event System.Action onAccept;

	// Token: 0x140000DA RID: 218
	// (add) Token: 0x06004FA9 RID: 20393 RVA: 0x00199A84 File Offset: 0x00197C84
	// (remove) Token: 0x06004FAA RID: 20394 RVA: 0x00199AA0 File Offset: 0x00197CA0
	public event System.Action onDecline;

	// Token: 0x06004FAB RID: 20395 RVA: 0x00199ABC File Offset: 0x00197CBC
	public static void ShowDetailsForOpportunity(ActiveFusionOpportunity opportunity, System.Action onAccept, System.Action onDecline)
	{
		if (opportunity == null || opportunity.Opportunity == null)
		{
			DebugSystem.LogError("Opportunity error: Active opportunity has no matching opportunity in catalog.");
			return;
		}
		GameObject gameObject = Assets.Load<GameObject>("UIPrefabs/Opportunities/UI_OpportunityDetails_Container");
		GameObject gameObject2 = (!(UIHierarchyHelper.Instance != null)) ? null : UIHierarchyHelper.Instance.LoadAndPlace(gameObject, UIHierarchyHelper.eUIType.NewPanel, new UIAnchor.Side?(UIAnchor.Side.Center));
		OpportunityDetailsUIController opportunityDetailsUIController = (!(gameObject2 != null)) ? null : gameObject2.GetComponent<OpportunityDetailsUIController>();
		Assets.Unload(gameObject);
		if (opportunityDetailsUIController != null)
		{
			opportunityDetailsUIController.SetOpportunity(opportunity);
			opportunityDetailsUIController.onAccept = onAccept;
			opportunityDetailsUIController.onDecline = onDecline;
		}
	}

	// Token: 0x06004FAC RID: 20396 RVA: 0x00199B5C File Offset: 0x00197D5C
	public void SetOpportunity(ActiveFusionOpportunity opportunity)
	{
		this._opportunity = opportunity;
		this.bodyLabel.LiteralText = this._opportunity.Opportunity.AcceptMenuText;
		this.titleLabel.text = opportunity.Opportunity.GetCategoryName();
		this.opportunityTitleLabel.LiteralText = this._opportunity.Opportunity.DisplayName;
		this.countdown.SetExpiration(string.Empty, this._opportunity.ExpiresAt, "ID_UI_EXPIRED");
		this.categoryIcon.LoadMainTexture(opportunity.Opportunity.GetCategoryBadgeTexture());
		int currentBattlePlans = SectorMapHelper.GetCurrentBattlePlans();
		if (this._opportunity.Opportunity.BattlePlanCost > 0)
		{
			this.costContainer.SetActive(true);
			this.battlePlanCostLabel.LiteralText = this._opportunity.Opportunity.BattlePlanCost.ToString();
			this.battlePlanOwnedLabel.LiteralText = currentBattlePlans.ToString();
		}
		else
		{
			this.costContainer.SetActive(false);
		}
		if (opportunity.Opportunity.Faction == eFaction.Neutral)
		{
			NGUITools.SetActive(this.factionBar, false);
			NGUITools.SetActive(this.nonFactionBar, true);
			this.stars.SetStars(opportunity.Opportunity.Rarity);
		}
		else
		{
			NGUITools.SetActive(this.factionBar, true);
			NGUITools.SetActive(this.nonFactionBar, false);
			this.factionStars.SetStars(opportunity.Opportunity.Rarity);
			this.factionIcon.LoadMainTexture(opportunity.Opportunity.Faction.GetRawTypeTexture());
			this.factionNameLabel.text = opportunity.Opportunity.Faction.GetName();
		}
	}

	// Token: 0x06004FAD RID: 20397 RVA: 0x00199D08 File Offset: 0x00197F08
	public void Accept()
	{
		int currentBattlePlans = SectorMapHelper.GetCurrentBattlePlans();
		if (currentBattlePlans < this._opportunity.Opportunity.BattlePlanCost)
		{
			RedeemerItem itemToBuy = new RedeemerItem("characterbattleplans", string.Empty, this._opportunity.Opportunity.BattlePlanCost, null);
			InlineBuyModalModel inlineBuyModalModel = new InlineBuyModalModel(itemToBuy, new System.Action(this.Accept), "ID_UI_NeedMoreCurrency");
			inlineBuyModalModel.CreateAndShow();
			return;
		}
		if (EB.Time.Now > this._opportunity.ExpiresAt)
		{
			UIModalModel.ShowDialog("ID_UI_OPPORTUNITY_EXPIRED", "ID_UI_OPPORTUNITY_EXPIRED_BODY", delegate(eModalButtons button)
			{
				this.Decline();
			}, false, true, true);
		}
		else
		{
			if (this.onAccept != null)
			{
				this.onAccept();
			}
			if (this._opportunity.Opportunity.Type == eOpportunityType.QuestLine && !SectorMapHelper.IsQuestLineInSocialSpace(this._opportunity.Opportunity.Quest, SectorMapHelper.GetCurrentSocialSpace()))
			{
				GameObject gameObject = OpportunityController.FindGameObjectForOpportunity(this._opportunity);
				if (gameObject != null)
				{
					SectorMapButtonUIComponent.FlyVFXToMap(gameObject, this._opportunity.Opportunity.Category == eOpportunityCategory.Imperial);
				}
			}
			this.Window.Close();
		}
	}

	// Token: 0x06004FAE RID: 20398 RVA: 0x00199E34 File Offset: 0x00198034
	public void Decline()
	{
		if (this.onDecline != null)
		{
			this.onDecline();
		}
		this.Window.Close();
	}

	// Token: 0x0400544E RID: 21582
	public UILabel bodyLabel;

	// Token: 0x0400544F RID: 21583
	public UILabel titleLabel;

	// Token: 0x04005450 RID: 21584
	public UILabel opportunityTitleLabel;

	// Token: 0x04005451 RID: 21585
	public GameObject costContainer;

	// Token: 0x04005452 RID: 21586
	public UILabel battlePlanCostLabel;

	// Token: 0x04005453 RID: 21587
	public UILabel battlePlanOwnedLabel;

	// Token: 0x04005454 RID: 21588
	public UICountdown countdown;

	// Token: 0x04005455 RID: 21589
	public UIRarityStars stars;

	// Token: 0x04005456 RID: 21590
	public UIRarityStars factionStars;

	// Token: 0x04005457 RID: 21591
	public UITextureAsync factionIcon;

	// Token: 0x04005458 RID: 21592
	public UILabel factionNameLabel;

	// Token: 0x04005459 RID: 21593
	public GameObject factionBar;

	// Token: 0x0400545A RID: 21594
	public GameObject nonFactionBar;

	// Token: 0x0400545B RID: 21595
	public UITextureAsync categoryIcon;

	// Token: 0x0400545C RID: 21596
	private ActiveFusionOpportunity _opportunity;
}
