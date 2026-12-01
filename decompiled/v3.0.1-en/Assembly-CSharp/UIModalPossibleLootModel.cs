using System;
using System.Collections.Generic;
using EB.Sparx;

// Token: 0x02000A1E RID: 2590
public class UIModalPossibleLootModel : UIModalModel
{
	// Token: 0x06004EF1 RID: 20209 RVA: 0x00196340 File Offset: 0x00194540
	public UIModalPossibleLootModel()
	{
		this.visualStyle = eModalVisualStyle.PossibleLoot;
	}

	// Token: 0x0400534D RID: 21325
	public List<RedeemerItem> guaranteedRewards;

	// Token: 0x0400534E RID: 21326
	public List<ItemModel> possibleRewards;
}
