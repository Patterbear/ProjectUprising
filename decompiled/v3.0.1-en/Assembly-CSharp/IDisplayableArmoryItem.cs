using System;
using System.Collections.Generic;

// Token: 0x0200020A RID: 522
public interface IDisplayableArmoryItem
{
	// Token: 0x17000289 RID: 649
	// (get) Token: 0x0600120D RID: 4621
	string DisplayName { get; }

	// Token: 0x1700028A RID: 650
	// (get) Token: 0x0600120E RID: 4622
	string LocationDescription { get; }

	// Token: 0x1700028B RID: 651
	// (get) Token: 0x0600120F RID: 4623
	int Rarity { get; }

	// Token: 0x1700028C RID: 652
	// (get) Token: 0x06001210 RID: 4624
	List<int> Rarities { get; }

	// Token: 0x1700028D RID: 653
	// (get) Token: 0x06001211 RID: 4625
	int Tier { get; }

	// Token: 0x1700028E RID: 654
	// (get) Token: 0x06001212 RID: 4626
	bool Completed { get; }

	// Token: 0x1700028F RID: 655
	// (get) Token: 0x06001213 RID: 4627
	bool Seen { get; }

	// Token: 0x17000290 RID: 656
	// (get) Token: 0x06001214 RID: 4628
	bool IsVanitySet { get; }

	// Token: 0x17000291 RID: 657
	// (get) Token: 0x06001215 RID: 4629
	ArmorySetModel.eArmorySetType Type { get; }

	// Token: 0x17000292 RID: 658
	// (get) Token: 0x06001216 RID: 4630
	List<ICompletableGear> Items { get; }

	// Token: 0x17000293 RID: 659
	// (get) Token: 0x06001217 RID: 4631
	ArmoryMetaSetModel MetaSet { get; }

	// Token: 0x06001218 RID: 4632
	bool IsSlotDiscovered(int slot);

	// Token: 0x06001219 RID: 4633
	bool IsSlotCompleted(int slot);
}
