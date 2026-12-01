using System;
using System.Collections;
using EB;

// Token: 0x020009A2 RID: 2466
public struct GuildEmblem
{
	// Token: 0x06004ABF RID: 19135 RVA: 0x001816E4 File Offset: 0x0017F8E4
	public GuildEmblem(Hashtable emblem)
	{
		this.shield = GuildEmblemElementCatalog.Instance.GetModel(Dot.Integer("shield", emblem, 0));
		this.icon = GuildEmblemElementCatalog.Instance.GetModel(Dot.Integer("icon", emblem, 0));
		this.shieldColor = GuildEmblemElementCatalog.Instance.GetModel(Dot.Integer("shieldColor", emblem, 0));
		this.iconColor = GuildEmblemElementCatalog.Instance.GetModel(Dot.Integer("iconColor", emblem, 0));
	}

	// Token: 0x06004AC0 RID: 19136 RVA: 0x00181764 File Offset: 0x0017F964
	public Hashtable ToHashtable()
	{
		Hashtable hashtable = new Hashtable();
		hashtable["shield"] = ((!(this.shield != null)) ? 0 : this.shield.GetId());
		hashtable["icon"] = ((!(this.icon != null)) ? 0 : this.icon.GetId());
		hashtable["shieldColor"] = ((!(this.shieldColor != null)) ? 0 : this.shieldColor.GetId());
		hashtable["iconColor"] = ((!(this.iconColor != null)) ? 0 : this.iconColor.GetId());
		return hashtable;
	}

	// Token: 0x04004FB9 RID: 20409
	public GuildEmblemElementModel shield;

	// Token: 0x04004FBA RID: 20410
	public GuildEmblemElementModel icon;

	// Token: 0x04004FBB RID: 20411
	public GuildEmblemElementModel shieldColor;

	// Token: 0x04004FBC RID: 20412
	public GuildEmblemElementModel iconColor;
}
