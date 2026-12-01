using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A3A RID: 2618
public class OpportunityIconController : MonoBehaviour, ITooltippable<EndedFusionOpportunity>, ITooltippable
{
	// Token: 0x17000CEC RID: 3308
	// (get) Token: 0x06004FB2 RID: 20402 RVA: 0x00199E78 File Offset: 0x00198078
	EndedFusionOpportunity ITooltippable<EndedFusionOpportunity>.TooltipData
	{
		get
		{
			return this._opportunity;
		}
	}

	// Token: 0x17000CED RID: 3309
	// (get) Token: 0x06004FB3 RID: 20403 RVA: 0x00199E80 File Offset: 0x00198080
	public static Color OriginalFrameColor
	{
		get
		{
			return (OpportunityIconController._originalFrameColor == null) ? Color.white : OpportunityIconController._originalFrameColor.Value;
		}
	}

	// Token: 0x06004FB4 RID: 20404 RVA: 0x00199EA8 File Offset: 0x001980A8
	public void OnTooltipped(ITooltipController tooltip)
	{
	}

	// Token: 0x06004FB5 RID: 20405 RVA: 0x00199EAC File Offset: 0x001980AC
	public void SetEndedFusionOpportunity(EndedFusionOpportunity opp, bool isCurrentDay)
	{
		if (opp == null || this._opportunity != opp || isCurrentDay != this._isCurrentDay)
		{
			this._opportunity = opp;
			this._isCurrentDay = isCurrentDay;
			if (opp != null)
			{
				this.container.gameObject.SetActive(true);
				this.statusIcon.gameObject.SetActive(true);
				this.starCount.LiteralText = (opp.Rarity + 1).ToString();
				this.starCount.color = ((eItemRarity)opp.Rarity).GetColor();
				this.starSprite.color = ((eItemRarity)opp.Rarity).GetColor();
				if (opp.Faction == eFaction.Neutral)
				{
					this.coloredFrame.color = OpportunityIconController._originalFrameColor.Value;
					this.factionIcon.spriteName = string.Empty;
					this.factionIcon.enabled = false;
					this.factionIconBg.enabled = false;
				}
				else
				{
					this.coloredFrame.color = opp.Faction.GetColor();
					this.factionIcon.spriteName = opp.Faction.GetSalvageSprite();
					this.factionIcon.enabled = true;
					this.factionIconBg.enabled = true;
				}
				if (opp.NPC != null)
				{
					this.npcIcon.LoadMainTexture(opp.NPC.ResourcePIPPortraitPath);
				}
				switch (opp.Status)
				{
				case eEndedOpportunityStatus.Current:
					this.statusIcon.spriteName = string.Empty;
					break;
				case eEndedOpportunityStatus.InProgress:
					this.statusIcon.spriteName = "SWK_Icon_HourglassSmall";
					this.statusIcon.color = GlobalUIData.Instance.questInProgressColor;
					break;
				case eEndedOpportunityStatus.Failed:
					this.statusIcon.spriteName = "SWK_Icon_Close";
					this.statusIcon.color = GlobalUIData.Instance.questFailedColor;
					break;
				case eEndedOpportunityStatus.Completed:
					this.statusIcon.spriteName = "SWK_Icon_CheckmarkSmall";
					this.statusIcon.color = GlobalUIData.Instance.questCompleteColor;
					break;
				}
			}
			else
			{
				this.container.gameObject.SetActive(false);
				this.statusIcon.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x06004FB6 RID: 20406 RVA: 0x0019A0EC File Offset: 0x001982EC
	public static OpportunityIconController Create(GameObject parent)
	{
		GameObject gameObject = Assets.Load<GameObject>("UIPrefabs/GlobalUI_Elements/UI_Opportunity_Container");
		GameObject gameObject2 = NGUITools.AddChild(parent, gameObject);
		Assets.Unload(gameObject);
		OpportunityIconController component = gameObject2.GetComponent<OpportunityIconController>();
		if (OpportunityIconController._originalFrameColor == null)
		{
			OpportunityIconController._originalFrameColor = new Color?(component.coloredFrame.color);
		}
		return component;
	}

	// Token: 0x06004FB7 RID: 20407 RVA: 0x0019A140 File Offset: 0x00198340
	public void Init(int day, EndedFusionOpportunity opp, bool isCurrentDay)
	{
		this._isCurrentDay = isCurrentDay;
		this.dayLabel.LiteralText = day.ToString();
		this.SetEndedFusionOpportunity(opp, isCurrentDay);
	}

	// Token: 0x0400545F RID: 21599
	public UISprite coloredFrame;

	// Token: 0x04005460 RID: 21600
	public UITextureAsync npcIcon;

	// Token: 0x04005461 RID: 21601
	public UISprite factionIcon;

	// Token: 0x04005462 RID: 21602
	public UISprite statusIcon;

	// Token: 0x04005463 RID: 21603
	public UILabel dayLabel;

	// Token: 0x04005464 RID: 21604
	public UILabel starCount;

	// Token: 0x04005465 RID: 21605
	public UIWidget container;

	// Token: 0x04005466 RID: 21606
	public UISprite factionIconBg;

	// Token: 0x04005467 RID: 21607
	public UISprite starSprite;

	// Token: 0x04005468 RID: 21608
	private EndedFusionOpportunity _opportunity;

	// Token: 0x04005469 RID: 21609
	private bool _isCurrentDay;

	// Token: 0x0400546A RID: 21610
	private static Color? _originalFrameColor;
}
