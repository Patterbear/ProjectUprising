using System;
using System.Collections.Generic;
using EB.Sparx;

// Token: 0x02000A1C RID: 2588
public class UIModalDungeonSuccessModel : UIModalModel, IReputationModalModel
{
	// Token: 0x06004EED RID: 20205 RVA: 0x001962F4 File Offset: 0x001944F4
	public UIModalDungeonSuccessModel()
	{
		this.visualStyle = eModalVisualStyle.Victory;
	}

	// Token: 0x17000CD6 RID: 3286
	// (get) Token: 0x06004EEE RID: 20206 RVA: 0x0019631C File Offset: 0x0019451C
	// (set) Token: 0x06004EEF RID: 20207 RVA: 0x00196324 File Offset: 0x00194524
	public RedeemerItem FactionRepRedeemer
	{
		get
		{
			return this._factionRepRedeemer;
		}
		set
		{
			this._factionRepRedeemer = value;
		}
	}

	// Token: 0x04005341 RID: 21313
	public List<ItemInstance> items = new List<ItemInstance>();

	// Token: 0x04005342 RID: 21314
	public List<SpiritInstance> spirits = new List<SpiritInstance>();

	// Token: 0x04005343 RID: 21315
	public List<int> spiritsSeen;

	// Token: 0x04005344 RID: 21316
	public TaskBase task;

	// Token: 0x04005345 RID: 21317
	public string missionName;

	// Token: 0x04005346 RID: 21318
	private RedeemerItem _factionRepRedeemer;
}
