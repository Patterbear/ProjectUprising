using System;
using UnityEngine;

// Token: 0x0200058B RID: 1419
[Serializable]
public class ItemTagModel : BaseDataModel
{
	// Token: 0x06002DEE RID: 11758 RVA: 0x00109E0C File Offset: 0x0010800C
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x06002DEF RID: 11759 RVA: 0x00109E14 File Offset: 0x00108014
	public override void SetId(int newId)
	{
		if (this.id != newId)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.id = newId;
	}

	// Token: 0x06002DF0 RID: 11760 RVA: 0x00109E30 File Offset: 0x00108030
	public override string GetName()
	{
		return this.internalName;
	}

	// Token: 0x06002DF1 RID: 11761 RVA: 0x00109E38 File Offset: 0x00108038
	public override void SetName(string newName)
	{
		if (this.internalName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.internalName = newName;
	}

	// Token: 0x0400367A RID: 13946
	[ServerData]
	[Parameter("ID", "Basics")]
	public int id;

	// Token: 0x0400367B RID: 13947
	[ServerData]
	[Parameter("Internal Name", "Basics")]
	public string internalName = "NewTag";

	// Token: 0x0400367C RID: 13948
	[Parameter("Display Name", "Basics")]
	[Localized(false)]
	public string displayName = "New Tag";

	// Token: 0x0400367D RID: 13949
	[Localized(false)]
	[Parameter("Description", "Basics")]
	public string description = "New Tag";

	// Token: 0x0400367E RID: 13950
	[Parameter("Icon", "Basics")]
	[ResourcesReference(typeof(Texture2D), false)]
	public ResourcesReference icon;
}
