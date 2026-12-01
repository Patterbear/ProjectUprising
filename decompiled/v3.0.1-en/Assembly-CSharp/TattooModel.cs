using System;
using UnityEngine;

// Token: 0x02000274 RID: 628
public class TattooModel : BaseDataModel
{
	// Token: 0x170002ED RID: 749
	// (get) Token: 0x06001456 RID: 5206 RVA: 0x00095C10 File Offset: 0x00093E10
	public Texture2D TextureRef
	{
		get
		{
			if (this.textureRef == null)
			{
				return null;
			}
			return this.textureRef.Value as Texture2D;
		}
	}

	// Token: 0x06001457 RID: 5207 RVA: 0x00095C30 File Offset: 0x00093E30
	public override string GetName()
	{
		return this.tattooName;
	}

	// Token: 0x06001458 RID: 5208 RVA: 0x00095C38 File Offset: 0x00093E38
	public override void SetName(string newName)
	{
		if (this.tattooName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.tattooName = newName;
	}

	// Token: 0x06001459 RID: 5209 RVA: 0x00095C58 File Offset: 0x00093E58
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x0600145A RID: 5210 RVA: 0x00095C60 File Offset: 0x00093E60
	public override void SetId(int id)
	{
		if (this.id != id)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.id = id;
	}

	// Token: 0x04001117 RID: 4375
	public string tattooName = "New Tattoo";

	// Token: 0x04001118 RID: 4376
	public int id;

	// Token: 0x04001119 RID: 4377
	public eGender gender;

	// Token: 0x0400111A RID: 4378
	public bool hideFromCustomization;

	// Token: 0x0400111B RID: 4379
	public ResourcesReference textureRef;
}
