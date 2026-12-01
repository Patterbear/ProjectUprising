using System;
using System.Collections.Generic;
using EB.Sparx;

// Token: 0x02000A1F RID: 2591
public class UIModalSpiritMissionResultsModel : UIModalModel, IReputationModalModel
{
	// Token: 0x06004EF2 RID: 20210 RVA: 0x00196350 File Offset: 0x00194550
	public UIModalSpiritMissionResultsModel()
	{
		this.visualStyle = eModalVisualStyle.SpiritMissionResults;
	}

	// Token: 0x17000CD7 RID: 3287
	// (get) Token: 0x06004EF3 RID: 20211 RVA: 0x00196360 File Offset: 0x00194560
	// (set) Token: 0x06004EF4 RID: 20212 RVA: 0x00196368 File Offset: 0x00194568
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

	// Token: 0x0400534F RID: 21327
	public bool wasSuccess;

	// Token: 0x04005350 RID: 21328
	public float successChance;

	// Token: 0x04005351 RID: 21329
	public string missionName;

	// Token: 0x04005352 RID: 21330
	public List<RedeemerItem> rewards;

	// Token: 0x04005353 RID: 21331
	public List<SpiritInstance> spiritsImproved;

	// Token: 0x04005354 RID: 21332
	private RedeemerItem _factionRepRedeemer;
}
