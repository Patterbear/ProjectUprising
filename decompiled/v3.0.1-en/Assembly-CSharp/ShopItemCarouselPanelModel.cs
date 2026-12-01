using System;
using System.Collections;
using System.Collections.Generic;
using EB.Sparx;

// Token: 0x02000A8B RID: 2699
public abstract class ShopItemCarouselPanelModel : ShopCarouselPanelModel
{
	// Token: 0x17000D46 RID: 3398
	// (get) Token: 0x06005312 RID: 21266
	public abstract string Title { get; }

	// Token: 0x17000D47 RID: 3399
	// (get) Token: 0x06005313 RID: 21267
	public abstract string Description { get; }

	// Token: 0x17000D48 RID: 3400
	// (get) Token: 0x06005314 RID: 21268
	public abstract RedeemerItem ItemAmount { get; }

	// Token: 0x17000D49 RID: 3401
	// (get) Token: 0x06005315 RID: 21269
	public abstract RedeemerItem RecurringRedeemer { get; }

	// Token: 0x17000D4A RID: 3402
	// (get) Token: 0x06005316 RID: 21270
	public abstract Hashtable Metadata { get; }

	// Token: 0x17000D4B RID: 3403
	// (get) Token: 0x06005317 RID: 21271
	public abstract List<RedeemerItem> Items { get; }

	// Token: 0x17000D4C RID: 3404
	// (get) Token: 0x06005318 RID: 21272
	public abstract TimeSpan TimeLeft { get; }

	// Token: 0x17000D4D RID: 3405
	// (get) Token: 0x06005319 RID: 21273
	public abstract bool Expires { get; }

	// Token: 0x17000D4E RID: 3406
	// (get) Token: 0x0600531A RID: 21274
	public abstract UIAtlas Atlas { get; }

	// Token: 0x17000D4F RID: 3407
	// (get) Token: 0x0600531B RID: 21275
	public abstract string ArtPath { get; }

	// Token: 0x17000D50 RID: 3408
	// (get) Token: 0x0600531C RID: 21276
	public abstract bool OnSale { get; }

	// Token: 0x17000D51 RID: 3409
	// (get) Token: 0x0600531D RID: 21277 RVA: 0x001ACC78 File Offset: 0x001AAE78
	public virtual bool IsFeatured
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000D52 RID: 3410
	// (get) Token: 0x0600531E RID: 21278
	public abstract ProfileManager.eCurrencyType CostType { get; }

	// Token: 0x17000D53 RID: 3411
	// (get) Token: 0x0600531F RID: 21279
	public abstract string CostAmount { get; }

	// Token: 0x06005320 RID: 21280 RVA: 0x001ACC7C File Offset: 0x001AAE7C
	public override string GetPrefabPath()
	{
		return string.Format("UIPrefabs/GlobalUI_Elements/{0}", "UI_ShopItem");
	}

	// Token: 0x06005321 RID: 21281
	public abstract void Purchase(Action<bool> onCompleted);
}
