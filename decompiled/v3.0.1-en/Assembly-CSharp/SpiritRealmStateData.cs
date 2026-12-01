using System;
using EB.Sparx;

// Token: 0x020004B6 RID: 1206
public class SpiritRealmStateData
{
	// Token: 0x0600272E RID: 10030 RVA: 0x000E941C File Offset: 0x000E761C
	public SpiritRealmStateData(SpiritRealmTrack track, SpiritRealmNode node)
	{
		this.track = track;
		this.node = node;
		this.previousXP = SpiritRealmHelper.GetXPForNode(node);
	}

	// Token: 0x17000583 RID: 1411
	// (get) Token: 0x0600272F RID: 10031 RVA: 0x000E944C File Offset: 0x000E764C
	// (set) Token: 0x06002730 RID: 10032 RVA: 0x000E9454 File Offset: 0x000E7654
	public static SpiritRealmStateData CurrentData { get; set; }

	// Token: 0x04003176 RID: 12662
	public SpiritRealmTrack track;

	// Token: 0x04003177 RID: 12663
	public SpiritRealmNode node;

	// Token: 0x04003178 RID: 12664
	public int previousXP;
}
