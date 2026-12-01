using System;
using EB.Sparx;

// Token: 0x020004B3 RID: 1203
public class ShardInstance
{
	// Token: 0x06002716 RID: 10006 RVA: 0x000E9120 File Offset: 0x000E7320
	public ShardInstance(ShardModel model, int quantity)
	{
		this.Model = model;
		this.Quantity = quantity;
	}

	// Token: 0x1700057B RID: 1403
	// (get) Token: 0x06002717 RID: 10007 RVA: 0x000E9138 File Offset: 0x000E7338
	// (set) Token: 0x06002718 RID: 10008 RVA: 0x000E9140 File Offset: 0x000E7340
	public ShardModel Model { get; private set; }

	// Token: 0x1700057C RID: 1404
	// (get) Token: 0x06002719 RID: 10009 RVA: 0x000E914C File Offset: 0x000E734C
	// (set) Token: 0x0600271A RID: 10010 RVA: 0x000E9154 File Offset: 0x000E7354
	public int Quantity { get; set; }

	// Token: 0x0600271B RID: 10011 RVA: 0x000E9160 File Offset: 0x000E7360
	public RedeemerItem GetRedeemer()
	{
		return new RedeemerItem("charactershards", this.Model.GetName(), this.Quantity, null);
	}
}
