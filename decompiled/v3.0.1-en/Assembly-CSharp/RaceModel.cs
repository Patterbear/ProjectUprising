using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000269 RID: 617
[Serializable]
public class RaceModel : BaseDataModel
{
	// Token: 0x170002E6 RID: 742
	// (get) Token: 0x06001410 RID: 5136 RVA: 0x00094BBC File Offset: 0x00092DBC
	public bool IsTwilek
	{
		get
		{
			return this.internalName == "Twilek";
		}
	}

	// Token: 0x06001411 RID: 5137 RVA: 0x00094BD0 File Offset: 0x00092DD0
	public List<Color> GetTattooColors()
	{
		List<Color> list = new List<Color>();
		for (int i = 0; i < this.tattooColors.Count; i++)
		{
			list.Add(this.tattooColors[i].ToColor());
		}
		return list;
	}

	// Token: 0x06001412 RID: 5138 RVA: 0x00094C18 File Offset: 0x00092E18
	public List<TattooModel> GetTattoos(eGender gender)
	{
		List<TattooModel> list = new List<TattooModel>();
		for (int i = 0; i < this.tattoos.Count; i++)
		{
			if (this.tattoos[i].gender == gender && !this.tattoos[i].hideFromCustomization)
			{
				list.Add(this.tattoos[i]);
			}
		}
		return list;
	}

	// Token: 0x06001413 RID: 5139 RVA: 0x00094C88 File Offset: 0x00092E88
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x06001414 RID: 5140 RVA: 0x00094C90 File Offset: 0x00092E90
	public override void SetId(int id)
	{
		if (this.id != id)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.id = id;
	}

	// Token: 0x06001415 RID: 5141 RVA: 0x00094CAC File Offset: 0x00092EAC
	public override string GetName()
	{
		return this.internalName;
	}

	// Token: 0x06001416 RID: 5142 RVA: 0x00094CB4 File Offset: 0x00092EB4
	public override void SetName(string newName)
	{
		if (this.internalName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.internalName = newName;
	}

	// Token: 0x06001417 RID: 5143 RVA: 0x00094CD4 File Offset: 0x00092ED4
	public string DyeModelToName(DyeModel dyeModel)
	{
		if (this.hasSingleRiley)
		{
			return string.Empty;
		}
		if (dyeModel == null)
		{
			return string.Empty;
		}
		for (int i = 0; i < this.skinDyes.Count; i++)
		{
			if (dyeModel.GetId() == this.skinDyes[i].GetId())
			{
				return Convert.ToString(i + 1);
			}
		}
		return string.Empty;
	}

	// Token: 0x040010B9 RID: 4281
	[Parameter("Internal Name", "")]
	public string internalName = "New_Race";

	// Token: 0x040010BA RID: 4282
	[Parameter("Display Name", "")]
	[Localized(false)]
	public string displayName;

	// Token: 0x040010BB RID: 4283
	[Parameter("Is Player Race", "")]
	public bool isPlayerRace;

	// Token: 0x040010BC RID: 4284
	[Parameter("Char Create Male Prefab", "")]
	public ResourcesReference charCreateMalePrefab;

	// Token: 0x040010BD RID: 4285
	[Parameter("Char Create Female Prefab", "")]
	public ResourcesReference charCreateFemalePrefab;

	// Token: 0x040010BE RID: 4286
	[Parameter("Has Single Riley", "")]
	public bool hasSingleRiley;

	// Token: 0x040010BF RID: 4287
	public int id;

	// Token: 0x040010C0 RID: 4288
	public string[] customizationOptionStrings = new string[]
	{
		"ID_UI_FACE",
		"ID_UI_HAIR",
		"ID_UI_HAIR_COLOR",
		"ID_UI_SKIN_COLOR",
		"ID_UI_FaceDetails",
		"ID_UI_TATTOO_COLOR",
		"ID_UI_HEAD"
	};

	// Token: 0x040010C1 RID: 4289
	public List<RaceModel.SerializedColor> tattooColors = new List<RaceModel.SerializedColor>();

	// Token: 0x040010C2 RID: 4290
	public List<DyeModel> skinDyes = new List<DyeModel>();

	// Token: 0x040010C3 RID: 4291
	public List<DyeModel> hairDyes = new List<DyeModel>();

	// Token: 0x040010C4 RID: 4292
	public List<EquipmentModel> hairParts = new List<EquipmentModel>();

	// Token: 0x040010C5 RID: 4293
	public List<EquipmentModel> headParts = new List<EquipmentModel>();

	// Token: 0x040010C6 RID: 4294
	public List<TattooModel> tattoos = new List<TattooModel>();

	// Token: 0x040010C7 RID: 4295
	public List<EquipmentModel> defaultEquipment = new List<EquipmentModel>();

	// Token: 0x040010C8 RID: 4296
	public EquipmentModel defaultHead;

	// Token: 0x040010C9 RID: 4297
	public EquipmentModel defaultHair;

	// Token: 0x040010CA RID: 4298
	public DyeModel defaultSkinDye;

	// Token: 0x040010CB RID: 4299
	public DyeModel defaultHairDye;

	// Token: 0x040010CC RID: 4300
	public TattooModel defaultMaleTattoo;

	// Token: 0x040010CD RID: 4301
	public TattooModel defaultFemaleTattoo;

	// Token: 0x040010CE RID: 4302
	public Color defaultTattooColor;

	// Token: 0x0200026A RID: 618
	[Serializable]
	public class SerializedColor
	{
		// Token: 0x06001418 RID: 5144 RVA: 0x00094D4C File Offset: 0x00092F4C
		public SerializedColor()
		{
		}

		// Token: 0x06001419 RID: 5145 RVA: 0x00094D54 File Offset: 0x00092F54
		public SerializedColor(float _r, float _g, float _b)
		{
			this.r = (byte)(_r * 255f);
			this.g = (byte)(_g * 255f);
			this.b = (byte)(_b * 255f);
		}

		// Token: 0x0600141A RID: 5146 RVA: 0x00094D94 File Offset: 0x00092F94
		public Color ToColor()
		{
			Color result = new Color((float)this.r / 255f, (float)this.g / 255f, (float)this.b / 255f, 1f);
			return result;
		}

		// Token: 0x040010CF RID: 4303
		public byte r;

		// Token: 0x040010D0 RID: 4304
		public byte g;

		// Token: 0x040010D1 RID: 4305
		public byte b;
	}
}
