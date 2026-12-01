using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000A2A RID: 2602
public class UIModalMetapowerWindow : UIModalWindow
{
	// Token: 0x06004F40 RID: 20288 RVA: 0x0019776C File Offset: 0x0019596C
	public override void SetModel(UIModalModel model)
	{
		base.SetModel(model);
		UIModalMetapowerModel uimodalMetapowerModel = model as UIModalMetapowerModel;
		this.basePlayerRatingLabel.LiteralText = uimodalMetapowerModel.basePlayerRating.ToString();
		this.gearRatingLabel.LiteralText = uimodalMetapowerModel.gearRating.ToString();
		if (uimodalMetapowerModel.multiplayerBonus == 0)
		{
			this.multiPlayerBonus.SetActive(false);
		}
		else
		{
			this.multiPlayerBonus.SetActive(true);
			this.multiplayerBonusLabel.LiteralText = uimodalMetapowerModel.multiplayerBonus.ToString();
		}
		List<eElement> elements = uimodalMetapowerModel.damageType.GetElements();
		if (elements.Count > 0 || uimodalMetapowerModel.damageTypeBonus != 0)
		{
			this.elementBonus.SetActive(true);
			for (int i = 0; i < elements.Count; i++)
			{
				GameObject gameObject = NGUITools.AddChild(this.elementGrid.gameObject, this.elementTypePrefab);
				UISprite component = gameObject.GetComponent<UISprite>();
				component.spriteName = elements[i].GetSpriteName();
				component.color = elements[i].GetColor();
				this.elementGrid.AddChild(gameObject.transform);
				gameObject.transform.localScale = Vector3.one;
			}
			this.elementGrid.AddChild(this.elementTitleBonusLabel.gameObject.transform);
			this.elementTypeBonusLabel.LiteralText = uimodalMetapowerModel.damageTypeBonus.ToString();
			this.elementGrid.Reposition();
		}
		else
		{
			this.elementBonus.SetActive(false);
		}
		this.totalPlayerRatingLabel.LiteralText = uimodalMetapowerModel.totalPlayerRating.ToString();
		this.metaPowerGrid.Reposition();
	}

	// Token: 0x040053DC RID: 21468
	public UILabel basePlayerRatingLabel;

	// Token: 0x040053DD RID: 21469
	public UILabel gearRatingLabel;

	// Token: 0x040053DE RID: 21470
	public UILabel totalPlayerRatingLabel;

	// Token: 0x040053DF RID: 21471
	public UIGrid metaPowerGrid;

	// Token: 0x040053E0 RID: 21472
	[Tooltip("The game object that is the parent for all of the multiplayer UI objects")]
	public GameObject multiPlayerBonus;

	// Token: 0x040053E1 RID: 21473
	public UILabel multiplayerBonusLabel;

	// Token: 0x040053E2 RID: 21474
	[Tooltip("The game object that is the parent for all of the element UI objects")]
	public GameObject elementBonus;

	// Token: 0x040053E3 RID: 21475
	[Tooltip("The game prefab for the element icon image")]
	public GameObject elementTypePrefab;

	// Token: 0x040053E4 RID: 21476
	public UIGrid elementGrid;

	// Token: 0x040053E5 RID: 21477
	public UILabel elementTypeBonusLabel;

	// Token: 0x040053E6 RID: 21478
	public UILabel elementTitleBonusLabel;
}
