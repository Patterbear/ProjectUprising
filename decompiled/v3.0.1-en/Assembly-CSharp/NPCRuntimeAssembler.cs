using System;
using UnityEngine;

// Token: 0x02000266 RID: 614
public class NPCRuntimeAssembler : MonoBehaviour
{
	// Token: 0x170002E4 RID: 740
	// (get) Token: 0x06001405 RID: 5125 RVA: 0x00094790 File Offset: 0x00092990
	// (set) Token: 0x06001406 RID: 5126 RVA: 0x000947C8 File Offset: 0x000929C8
	public NPCPrefabRecipeModel NPCPrefabRecipeModel
	{
		get
		{
			if (this._npcPrefabRecipeModelResource != null && this._npcPrefabRecipeModelResource.Value != null)
			{
				return (NPCPrefabRecipeModel)this._npcPrefabRecipeModelResource.Value;
			}
			return null;
		}
		set
		{
		}
	}

	// Token: 0x06001407 RID: 5127 RVA: 0x000947CC File Offset: 0x000929CC
	public void Awake()
	{
		NPCPrefabRecipeModel npcprefabRecipeModel = this.NPCPrefabRecipeModel;
		if (this.NPCPrefabRecipeModel != null)
		{
			EquipmentSwapSystem component = base.GetComponent<EquipmentSwapSystem>();
			if (component)
			{
				component.InitBaseEquipment(npcprefabRecipeModel.gender, npcprefabRecipeModel.characterClass);
				for (int i = 0; i < npcprefabRecipeModel.equipmentNames.Count; i++)
				{
					NPCPrefabRecipeModel.EquipmentNameEntry equipmentNameEntry = npcprefabRecipeModel.equipmentNames[i];
					EquipmentModel model;
					if (equipmentNameEntry.equipmentId != 0)
					{
						model = EquipmentCatalog.Instance.GetModel(equipmentNameEntry.equipmentId);
					}
					else
					{
						model = EquipmentCatalog.Instance.GetModel(equipmentNameEntry.name);
					}
					if (model != null)
					{
						if (model.isHair)
						{
							component.SwapHair(model.id, npcprefabRecipeModel);
						}
						else
						{
							component.SwapEquipment(model.id, equipmentNameEntry.slot);
						}
					}
				}
				DyeModel model2 = DyeCatalog.Instance.GetModel(npcprefabRecipeModel.skinDyeName);
				DyeModel model3 = DyeCatalog.Instance.GetModel(npcprefabRecipeModel.hairDyeName);
				component.SetSkin(model2);
				component.SetHairDye(model3);
				TattooModel model4 = TattooCatalog.Instance.GetModel(npcprefabRecipeModel.tattooName);
				component.SetTattoo(model4);
				component.SetTattooDye(npcprefabRecipeModel.tattooColor);
			}
		}
	}

	// Token: 0x040010B3 RID: 4275
	[SerializeField]
	private ResourcesReference _npcPrefabRecipeModelResource;
}
