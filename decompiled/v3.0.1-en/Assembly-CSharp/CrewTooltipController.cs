using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020008C8 RID: 2248
public class CrewTooltipController : TooltipController, ITooltipController<SpiritInstance>, ITooltipController
{
	// Token: 0x06004334 RID: 17204 RVA: 0x001605BC File Offset: 0x0015E7BC
	public void SetTooltipData(SpiritInstance data)
	{
		this.nameLabel.text = data.Model.displayName;
		this.rarity.SetSpirit(data);
		this.colorStats.SetSpirit(data.Model);
		this.tier.SetTier(data.Model.tier);
		if (data.Level >= data.Model.maxLevel)
		{
			this.levelLabel.text = "ID_UI_MAX";
		}
		else
		{
			this.levelLabel.SetFormattedText("ID_UI_AMT_OF_AMT", new object[]
			{
				data.Level,
				data.Model.maxLevel
			});
		}
		List<StatModifier> modifiers = data.GetModifiers();
		GameObject prefab = Assets.Load<GameObject>("UIPrefabs/Crew/UI_SkillDisplay_Container");
		if (modifiers.Count >= 1)
		{
			bool flag = true;
			foreach (StatModifier stat in modifiers)
			{
				GameObject gameObject = NGUITools.AddChild(this.skillTable.gameObject, prefab);
				StatDisplayController component = gameObject.GetComponent<StatDisplayController>();
				component.Stat = stat;
				component.ShowBackground = flag;
				flag = !flag;
			}
			this.skillTable.repositionNow = true;
		}
		else
		{
			NGUITools.AddChild(this.skillTable.gameObject, prefab);
		}
		this.rectContainer.ForceRefreshBounds();
		this.background.Update();
		this.background.UpdateAnchors();
		base.StartCoroutine(base.WaitAndForceOnScreen());
	}

	// Token: 0x0400498F RID: 18831
	public UISprite background;

	// Token: 0x04004990 RID: 18832
	public UITable skillTable;

	// Token: 0x04004991 RID: 18833
	public UIRectContainer rectContainer;

	// Token: 0x04004992 RID: 18834
	public UILabel nameLabel;

	// Token: 0x04004993 RID: 18835
	public UILabel levelLabel;

	// Token: 0x04004994 RID: 18836
	public UIRarityStars rarity;

	// Token: 0x04004995 RID: 18837
	public UITierDisplay tier;

	// Token: 0x04004996 RID: 18838
	public UIColorizedStats colorStats;
}
