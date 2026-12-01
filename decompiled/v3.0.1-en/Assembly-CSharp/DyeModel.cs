using System;
using UnityEngine;

// Token: 0x0200056B RID: 1387
[TestWith("DyeModelTests")]
[Serializable]
public class DyeModel : BaseDataModel
{
	// Token: 0x17000624 RID: 1572
	// (get) Token: 0x06002CA6 RID: 11430 RVA: 0x00102BD0 File Offset: 0x00100DD0
	public Texture2D GradientMap
	{
		get
		{
			if (this.gradientMapRef == null)
			{
				return null;
			}
			return this.gradientMapRef.Value as Texture2D;
		}
	}

	// Token: 0x06002CA7 RID: 11431 RVA: 0x00102BF0 File Offset: 0x00100DF0
	public override string GetName()
	{
		return this.dyeName;
	}

	// Token: 0x06002CA8 RID: 11432 RVA: 0x00102BF8 File Offset: 0x00100DF8
	public override void SetName(string newName)
	{
		if (this.dyeName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.dyeName = newName;
	}

	// Token: 0x06002CA9 RID: 11433 RVA: 0x00102C18 File Offset: 0x00100E18
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x06002CAA RID: 11434 RVA: 0x00102C20 File Offset: 0x00100E20
	public override void SetId(int id)
	{
		if (this.id != id)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.id = id;
	}

	// Token: 0x04003574 RID: 13684
	public string dyeName = "New Dye";

	// Token: 0x04003575 RID: 13685
	public int id;

	// Token: 0x04003576 RID: 13686
	public DyeModel.eType type;

	// Token: 0x04003577 RID: 13687
	public Color displayColor;

	// Token: 0x04003578 RID: 13688
	public ResourcesReference gradientMapRef;

	// Token: 0x0200056C RID: 1388
	public enum eType
	{
		// Token: 0x0400357A RID: 13690
		Skin,
		// Token: 0x0400357B RID: 13691
		Hair,
		// Token: 0x0400357C RID: 13692
		Armor,
		// Token: 0x0400357D RID: 13693
		Tattoo
	}
}
