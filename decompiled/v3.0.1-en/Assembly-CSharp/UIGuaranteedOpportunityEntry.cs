using System;
using EB;
using UnityEngine;

// Token: 0x02000A3B RID: 2619
public class UIGuaranteedOpportunityEntry : MonoBehaviour
{
	// Token: 0x06004FB9 RID: 20409 RVA: 0x0019A16C File Offset: 0x0019836C
	public void Init(Color c)
	{
		this.numStars.LiteralText = (this.rarity + 1).ToString();
		this.counter.SetFormattedText("ID_UI_AMT_OF_AMT", new object[]
		{
			this.count,
			this.guaranteed
		});
		this.starSprite.color = ((eItemRarity)this.rarity).GetColor();
		this.background.color = c;
	}

	// Token: 0x06004FBA RID: 20410 RVA: 0x0019A1E8 File Offset: 0x001983E8
	public static UIGuaranteedOpportunityEntry Create(GameObject parent, int index)
	{
		GameObject gameObject = Assets.Load<GameObject>("UIPrefabs/GlobalUI_Elements/UI_GuaranteedOpportunityEntry_Container");
		GameObject gameObject2 = NGUITools.AddChild(parent, gameObject);
		gameObject2.name = "UI_GuaranteedOpportunityEntry_Container_" + index;
		Assets.Unload(gameObject);
		return gameObject2.GetComponent<UIGuaranteedOpportunityEntry>();
	}

	// Token: 0x0400546B RID: 21611
	[NonSerialized]
	public int guaranteed;

	// Token: 0x0400546C RID: 21612
	[NonSerialized]
	public int count;

	// Token: 0x0400546D RID: 21613
	[NonSerialized]
	public int rarity;

	// Token: 0x0400546E RID: 21614
	public UISprite background;

	// Token: 0x0400546F RID: 21615
	public UILabel numStars;

	// Token: 0x04005470 RID: 21616
	public UILabel counter;

	// Token: 0x04005471 RID: 21617
	public UISprite starSprite;
}
