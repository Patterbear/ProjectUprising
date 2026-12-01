using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200025F RID: 607
[Serializable]
public class NPCPrefabRecipeModel : BaseDataModel
{
	// Token: 0x170002E3 RID: 739
	// (get) Token: 0x060013EE RID: 5102 RVA: 0x00093E68 File Offset: 0x00092068
	// (set) Token: 0x060013EF RID: 5103 RVA: 0x00093E88 File Offset: 0x00092088
	public Color tattooColor
	{
		get
		{
			return new Color(this.r, this.g, this.b, this.a);
		}
		set
		{
			this.r = value.r;
			this.g = value.g;
			this.b = value.b;
			this.a = value.a;
		}
	}

	// Token: 0x060013F0 RID: 5104 RVA: 0x00093ECC File Offset: 0x000920CC
	public override void OnCreated()
	{
		List<string> list = new List<string>(Enum.GetNames(typeof(eClass)));
		if (list.Contains("Barbarian"))
		{
			this.characterClass = (eClass)((int)Enum.Parse(typeof(eClass), "Barbarian", true));
		}
		else if (list.Contains("Player"))
		{
			this.characterClass = (eClass)((int)Enum.Parse(typeof(eClass), "Player", true));
		}
		else
		{
			this.characterClass = eClass.Invalid;
		}
		this._hairOverrideEntry = new NPCPrefabRecipeModel.EquipmentNameEntry(Equipment.eSlot.Helm)
		{
			name = "notSet",
			equipmentId = 0,
			slot = Equipment.eSlot.Helm
		};
		if (this.enabledSlots == null)
		{
			List<Equipment.eSlot> list2 = new List<Equipment.eSlot>(Enum.GetValues(typeof(Equipment.eSlot)) as Equipment.eSlot[]);
			int num = list2.IndexOf(Equipment.eSlot.CodeEnd);
			if (!CharacterConstants.CharactersHaveBackpack)
			{
				num--;
			}
			this.enabledSlots = new Equipment.eSlot[num];
			for (int i = 0; i < num; i++)
			{
				this.enabledSlots[i] = list2[i];
				this.equipmentTexturePaths.Add(new NPCPrefabRecipeModel.SlotTextureList(list2[i]));
				this.equipmentNames.Add(new NPCPrefabRecipeModel.EquipmentNameEntry(list2[i]));
			}
		}
		if (this.internalName.ToLower().Contains("crew"))
		{
			this.portraitType = NPCPrefabRecipeModel.ePortraitType.Square;
		}
	}

	// Token: 0x060013F1 RID: 5105 RVA: 0x00094048 File Offset: 0x00092248
	public override string GetName()
	{
		return this.internalName;
	}

	// Token: 0x060013F2 RID: 5106 RVA: 0x00094050 File Offset: 0x00092250
	public override void SetName(string newName)
	{
		if (this.internalName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.internalName = newName;
	}

	// Token: 0x060013F3 RID: 5107 RVA: 0x00094070 File Offset: 0x00092270
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x060013F4 RID: 5108 RVA: 0x00094078 File Offset: 0x00092278
	public override void SetId(int id)
	{
		if (this.id != id)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.id = id;
	}

	// Token: 0x060013F5 RID: 5109 RVA: 0x00094094 File Offset: 0x00092294
	public void SetEquipmentModel(Equipment.eSlot eType, EquipmentModel equipmentModel)
	{
		foreach (NPCPrefabRecipeModel.EquipmentNameEntry equipmentNameEntry in this.equipmentNames)
		{
			if (equipmentNameEntry.slot == eType)
			{
				equipmentNameEntry.name = equipmentModel.equipmentName;
				equipmentNameEntry.equipmentId = equipmentModel.id;
			}
		}
	}

	// Token: 0x060013F6 RID: 5110 RVA: 0x00094118 File Offset: 0x00092318
	public void SetEquipmentName(Equipment.eSlot eType, string name)
	{
		foreach (NPCPrefabRecipeModel.EquipmentNameEntry equipmentNameEntry in this.equipmentNames)
		{
			if (equipmentNameEntry.slot == eType)
			{
				equipmentNameEntry.name = name;
			}
		}
	}

	// Token: 0x060013F7 RID: 5111 RVA: 0x0009418C File Offset: 0x0009238C
	public bool HasEquipmentForSlot(Equipment.eSlot eType)
	{
		foreach (NPCPrefabRecipeModel.EquipmentNameEntry equipmentNameEntry in this.equipmentNames)
		{
			if (equipmentNameEntry.slot == eType && equipmentNameEntry.name.Length > 1)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060013F8 RID: 5112 RVA: 0x00094214 File Offset: 0x00092414
	public string GetEquipmentName(Equipment.eSlot eType)
	{
		foreach (NPCPrefabRecipeModel.EquipmentNameEntry equipmentNameEntry in this.equipmentNames)
		{
			if (equipmentNameEntry.slot == eType)
			{
				return equipmentNameEntry.name;
			}
		}
		return null;
	}

	// Token: 0x060013F9 RID: 5113 RVA: 0x00094290 File Offset: 0x00092490
	public void SetTexturesForEquipment(Equipment.eSlot eType, List<string> texturePaths, bool pauldrons = false, List<Texture> textures = null, List<string> texturePropertyNames = null)
	{
		if (texturePaths != null)
		{
			List<string> list = (!pauldrons) ? this.textureNameListForSlot(eType) : this.pauldronTexturePaths;
			list.Clear();
			foreach (string item in texturePaths)
			{
				list.Add(item);
			}
		}
		if (textures != null && texturePropertyNames != null)
		{
			NPCPrefabRecipeModel.SlotTextureList slotTextureList = this.SlotTextureListForSlot(eType);
			if (slotTextureList != null)
			{
				slotTextureList.materialTextures.Clear();
				int num = Mathf.Min(textures.Count, texturePropertyNames.Count);
				for (int i = 0; i < num; i++)
				{
					string propertyName = texturePropertyNames[i];
					Texture texture = textures[i];
					slotTextureList.materialTextures.Add(new NPCPrefabRecipeModel.MaterialTextureProperty(propertyName, texture));
				}
			}
		}
	}

	// Token: 0x060013FA RID: 5114 RVA: 0x00094394 File Offset: 0x00092594
	public bool HasTexturesForEquipment(Equipment.eSlot eType, bool pauldrons = false)
	{
		if (pauldrons)
		{
			return this.pauldronTexturePaths.Count > 0;
		}
		return this.textureNameListForSlot(eType).Count > 0;
	}

	// Token: 0x060013FB RID: 5115 RVA: 0x000943C8 File Offset: 0x000925C8
	public string GetTexturePathForEquipment(Equipment.eSlot eType, int index, bool pauldrons = false)
	{
		if (pauldrons)
		{
			return this.TranslatePath(this.pauldronTexturePaths[index]);
		}
		List<string> list = this.textureNameListForSlot(eType);
		for (int i = 0; i < list.Count; i++)
		{
			list[i] = this.TranslatePath(list[i]);
		}
		return (list.Count <= index) ? string.Empty : list[index];
	}

	// Token: 0x060013FC RID: 5116 RVA: 0x00094440 File Offset: 0x00092640
	private string TranslatePath(string path)
	{
		if (path.Contains("GameAssets"))
		{
			string[] array = path.Split(new char[]
			{
				'/'
			});
			if (array[5].Contains("Helm"))
			{
				path = "Assets/Bundles/Equipment/Helm/Textures/" + array[5];
			}
			else if (array[5].Contains("Chest") || array[5].Contains("Pauldron"))
			{
				path = "Assets/Bundles/Equipment/Torso/Textures/" + array[5];
			}
			else if (array[5].Contains("Lowerbody"))
			{
				path = "Assets/Bundles/Equipment/Lowerbody/Textures/" + array[5];
			}
			else if (array[5].Contains("Glove"))
			{
				path = "Assets/Bundles/Equipment/Gloves/Textures/" + array[5];
			}
			else if (array[5].Contains("Hair"))
			{
				path = "Assets/Bundles/Equipment/Hair/Textures/" + array[5];
			}
			else if (array[5].Contains("Head"))
			{
				path = "Assets/Bundles/Equipment/Head/Textures/" + array[5];
			}
			else if (array[5].Contains("Back"))
			{
				path = "Assets/Bundles/Equipment/Backpack/Textures/" + array[5];
			}
			else
			{
				path = "Assets/Bundles/Equipment/Weapon/Textures/" + array[5];
			}
			return path;
		}
		return path;
	}

	// Token: 0x060013FD RID: 5117 RVA: 0x000945A0 File Offset: 0x000927A0
	public void ClearTexturesForEquipment(Equipment.eSlot eType, bool pauldrons = false)
	{
		if (pauldrons)
		{
			this.pauldronTexturePaths.Clear();
		}
		if (this.textureNameListForSlot(eType) != null)
		{
			this.textureNameListForSlot(eType).Clear();
		}
	}

	// Token: 0x060013FE RID: 5118 RVA: 0x000945CC File Offset: 0x000927CC
	private List<string> textureNameListForSlot(Equipment.eSlot eType)
	{
		foreach (NPCPrefabRecipeModel.SlotTextureList slotTextureList in this.equipmentTexturePaths)
		{
			if (slotTextureList.slot == eType)
			{
				return slotTextureList.list;
			}
		}
		return null;
	}

	// Token: 0x060013FF RID: 5119 RVA: 0x00094648 File Offset: 0x00092848
	private NPCPrefabRecipeModel.SlotTextureList SlotTextureListForSlot(Equipment.eSlot eType)
	{
		foreach (NPCPrefabRecipeModel.SlotTextureList slotTextureList in this.equipmentTexturePaths)
		{
			if (slotTextureList.slot == eType)
			{
				return slotTextureList;
			}
		}
		return null;
	}

	// Token: 0x06001400 RID: 5120 RVA: 0x000946C0 File Offset: 0x000928C0
	public ResourcesReference GetMaterialTextureForSlot(Equipment.eSlot eType, string propertyName)
	{
		NPCPrefabRecipeModel.SlotTextureList slotTextureList = this.SlotTextureListForSlot(eType);
		if (slotTextureList != null && slotTextureList.materialTextures != null)
		{
			for (int i = 0; i < slotTextureList.materialTextures.Count; i++)
			{
				NPCPrefabRecipeModel.MaterialTextureProperty materialTextureProperty = slotTextureList.materialTextures[i];
				if (materialTextureProperty.PropertyName == propertyName)
				{
					return materialTextureProperty.ResourceRef;
				}
			}
		}
		return null;
	}

	// Token: 0x0400107E RID: 4222
	public Equipment.eSlot[] enabledSlots;

	// Token: 0x0400107F RID: 4223
	public List<string> pauldronTexturePaths = new List<string>();

	// Token: 0x04001080 RID: 4224
	public List<NPCPrefabRecipeModel.SlotTextureList> equipmentTexturePaths = new List<NPCPrefabRecipeModel.SlotTextureList>();

	// Token: 0x04001081 RID: 4225
	public List<NPCPrefabRecipeModel.EquipmentNameEntry> equipmentNames = new List<NPCPrefabRecipeModel.EquipmentNameEntry>();

	// Token: 0x04001082 RID: 4226
	public List<string> enabledBones = new List<string>();

	// Token: 0x04001083 RID: 4227
	public int id;

	// Token: 0x04001084 RID: 4228
	public string internalName = "New Recipe";

	// Token: 0x04001085 RID: 4229
	public eGender gender;

	// Token: 0x04001086 RID: 4230
	public eClass characterClass;

	// Token: 0x04001087 RID: 4231
	public string animatorControllerPath = string.Empty;

	// Token: 0x04001088 RID: 4232
	public bool isEnemy;

	// Token: 0x04001089 RID: 4233
	public string skinDyeName = "Default Skin";

	// Token: 0x0400108A RID: 4234
	public string hairDyeName = "Hair Platinum Blonde";

	// Token: 0x0400108B RID: 4235
	public string tattooName = "No Tattoo";

	// Token: 0x0400108C RID: 4236
	public RaceModel race;

	// Token: 0x0400108D RID: 4237
	public bool globalArmorDye;

	// Token: 0x0400108E RID: 4238
	public bool supportsFacialExpressions;

	// Token: 0x0400108F RID: 4239
	public float r = 1f;

	// Token: 0x04001090 RID: 4240
	public float g = 1f;

	// Token: 0x04001091 RID: 4241
	public float b = 1f;

	// Token: 0x04001092 RID: 4242
	public float a = 1f;

	// Token: 0x04001093 RID: 4243
	public bool isCrew;

	// Token: 0x04001094 RID: 4244
	public bool exportPortrait = true;

	// Token: 0x04001095 RID: 4245
	public bool useDye;

	// Token: 0x04001096 RID: 4246
	public NPCPrefabRecipeModel.eExportType exportSetting;

	// Token: 0x04001097 RID: 4247
	public NPCPrefabRecipeModel.eBasePrefabType baseModelType;

	// Token: 0x04001098 RID: 4248
	public NPCPrefabRecipeModel.ePortraitType portraitType;

	// Token: 0x04001099 RID: 4249
	public bool useEquipmentSwap;

	// Token: 0x0400109A RID: 4250
	public bool assembleAtRuntime;

	// Token: 0x0400109B RID: 4251
	public bool exportAdditionalNoBone;

	// Token: 0x0400109C RID: 4252
	public bool _enableHairOverride;

	// Token: 0x0400109D RID: 4253
	public NPCPrefabRecipeModel.EquipmentNameEntry _hairOverrideEntry;

	// Token: 0x0400109E RID: 4254
	public float _animationTime;

	// Token: 0x0400109F RID: 4255
	public int _selectedAnimationIndex;

	// Token: 0x02000260 RID: 608
	[Serializable]
	public class MaterialTextureProperty
	{
		// Token: 0x06001401 RID: 5121 RVA: 0x00094728 File Offset: 0x00092928
		public MaterialTextureProperty(string propertyName, Texture texture)
		{
			this.PropertyName = propertyName;
		}

		// Token: 0x040010A0 RID: 4256
		public string PropertyName = string.Empty;

		// Token: 0x040010A1 RID: 4257
		public ResourcesReference ResourceRef;
	}

	// Token: 0x02000261 RID: 609
	[Serializable]
	public class SlotTextureList
	{
		// Token: 0x06001402 RID: 5122 RVA: 0x00094744 File Offset: 0x00092944
		public SlotTextureList(Equipment.eSlot s)
		{
			this.slot = s;
		}

		// Token: 0x040010A2 RID: 4258
		public Equipment.eSlot slot;

		// Token: 0x040010A3 RID: 4259
		public List<string> list = new List<string>();

		// Token: 0x040010A4 RID: 4260
		public List<NPCPrefabRecipeModel.MaterialTextureProperty> materialTextures = new List<NPCPrefabRecipeModel.MaterialTextureProperty>();
	}

	// Token: 0x02000262 RID: 610
	[Serializable]
	public class EquipmentNameEntry
	{
		// Token: 0x06001403 RID: 5123 RVA: 0x0009476C File Offset: 0x0009296C
		public EquipmentNameEntry(Equipment.eSlot s)
		{
			this.slot = s;
		}

		// Token: 0x040010A5 RID: 4261
		public Equipment.eSlot slot;

		// Token: 0x040010A6 RID: 4262
		public string name = string.Empty;

		// Token: 0x040010A7 RID: 4263
		public int equipmentId;
	}

	// Token: 0x02000263 RID: 611
	public enum eExportType
	{
		// Token: 0x040010A9 RID: 4265
		CombinedFullRig,
		// Token: 0x040010AA RID: 4266
		CombinedSelectedBones,
		// Token: 0x040010AB RID: 4267
		StaticNoWeapon
	}

	// Token: 0x02000264 RID: 612
	public enum ePortraitType
	{
		// Token: 0x040010AD RID: 4269
		Cirlce,
		// Token: 0x040010AE RID: 4270
		Square,
		// Token: 0x040010AF RID: 4271
		BigSquare
	}

	// Token: 0x02000265 RID: 613
	public enum eBasePrefabType
	{
		// Token: 0x040010B1 RID: 4273
		Base,
		// Token: 0x040010B2 RID: 4274
		LittleBase
	}
}
