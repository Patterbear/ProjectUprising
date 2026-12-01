using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200075A RID: 1882
public class DailyOpportunityTooltipController : TooltipController, ITooltipController<EndedFusionOpportunity>, ITooltipController
{
	// Token: 0x06003708 RID: 14088 RVA: 0x00135FC8 File Offset: 0x001341C8
	public void SetTooltipData(EndedFusionOpportunity opp)
	{
		if (opp == null)
		{
			DebugSystem.LogError("Null opp!");
			return;
		}
		if (opp.NPC != null)
		{
			this.npcName.text = opp.NPC.displayNamesLevelSpecific.GetCurrent().displayName;
			this.npcPortrait.LoadMainTexture(opp.NPC.ResourcePIPPortraitPath);
		}
		this.portraitFrame.color = ((opp.Faction == eFaction.Neutral) ? OpportunityIconController.OriginalFrameColor : opp.Faction.GetColor());
		this.stars.SetStars(opp.Rarity, opp.Rarity);
		for (int i = 0; i < this.statusContainers.Length; i++)
		{
			this.statusContainers[i].SetActive(i == (int)opp.Status);
		}
		if (opp.Faction != eFaction.Neutral)
		{
			this.factionContainer.gameObject.SetActive(true);
			this.factionSprite.spriteName = opp.Faction.GetSalvageSprite();
			this.factionLabel.LiteralText = opp.Faction.GetLocalizedName();
			this.factionLabel.color = opp.Faction.GetColor();
		}
		else
		{
			this.factionContainer.gameObject.SetActive(false);
		}
		this.oppDetails.Reposition();
	}

	// Token: 0x04003FD2 RID: 16338
	public UILabel npcName;

	// Token: 0x04003FD3 RID: 16339
	public UITextureAsync npcPortrait;

	// Token: 0x04003FD4 RID: 16340
	public UISprite portraitFrame;

	// Token: 0x04003FD5 RID: 16341
	public UITable oppDetails;

	// Token: 0x04003FD6 RID: 16342
	public UIRarityStars stars;

	// Token: 0x04003FD7 RID: 16343
	public UIWidget factionContainer;

	// Token: 0x04003FD8 RID: 16344
	public UISprite factionSprite;

	// Token: 0x04003FD9 RID: 16345
	public UILabel factionLabel;

	// Token: 0x04003FDA RID: 16346
	public GameObject[] statusContainers;
}
