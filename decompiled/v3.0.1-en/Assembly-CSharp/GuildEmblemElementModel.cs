using System;
using System.IO;
using UnityEngine;

// Token: 0x020009A4 RID: 2468
[Serializable]
public class GuildEmblemElementModel : BaseDataModel
{
	// Token: 0x17000C4C RID: 3148
	// (get) Token: 0x06004AC5 RID: 19141 RVA: 0x001818A0 File Offset: 0x0017FAA0
	public string SmallSprite
	{
		get
		{
			return Path.GetDirectoryName(this.sprite.fileName) + "/Small/" + Path.GetFileName(this.sprite.fileName);
		}
	}

	// Token: 0x06004AC6 RID: 19142 RVA: 0x001818D8 File Offset: 0x0017FAD8
	public override string GetName()
	{
		return this.elementName;
	}

	// Token: 0x06004AC7 RID: 19143 RVA: 0x001818E0 File Offset: 0x0017FAE0
	public override void SetName(string newName)
	{
		if (this.elementName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.elementName = newName;
	}

	// Token: 0x06004AC8 RID: 19144 RVA: 0x00181900 File Offset: 0x0017FB00
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x06004AC9 RID: 19145 RVA: 0x00181908 File Offset: 0x0017FB08
	public override void SetId(int id)
	{
		if (this.id != id)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.id = id;
	}

	// Token: 0x04004FBE RID: 20414
	[Parameter("Name", "Basics")]
	public string elementName = "New Element";

	// Token: 0x04004FBF RID: 20415
	public int id;

	// Token: 0x04004FC0 RID: 20416
	[Parameter("Type", "Basics")]
	public GuildEmblemElementModel.eElementType elementType = GuildEmblemElementModel.eElementType.Color;

	// Token: 0x04004FC1 RID: 20417
	[Parameter("Sort Index", "Basics")]
	public int sortIndex;

	// Token: 0x04004FC2 RID: 20418
	public ResourcesReference sprite;

	// Token: 0x04004FC3 RID: 20419
	public Color color = Color.white;

	// Token: 0x020009A5 RID: 2469
	public enum eElementType
	{
		// Token: 0x04004FC5 RID: 20421
		Shield,
		// Token: 0x04004FC6 RID: 20422
		Icon,
		// Token: 0x04004FC7 RID: 20423
		Color
	}
}
