using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x02000335 RID: 821
public class PlayerUIController : MonoBehaviour
{
	// Token: 0x170003DC RID: 988
	// (get) Token: 0x06001C6A RID: 7274 RVA: 0x000BF844 File Offset: 0x000BDA44
	public CharacterModel CharacterModel
	{
		get
		{
			return this._characterModel;
		}
	}

	// Token: 0x170003DD RID: 989
	// (get) Token: 0x06001C6B RID: 7275 RVA: 0x000BF84C File Offset: 0x000BDA4C
	public GameObject SkinnedRigPrefab
	{
		get
		{
			return this._skinnedRigPrefabInstance;
		}
	}

	// Token: 0x06001C6C RID: 7276 RVA: 0x000BF854 File Offset: 0x000BDA54
	public void SetPlayerUI(CharacterRecord characterRecord)
	{
		this._characterRecord = characterRecord;
		this._characterModel = this._characterRecord.GeneralRecord.CharacterModel;
		if (this._skinnedRigPrefabInstance != null)
		{
			UnityEngine.Object.Destroy(this._skinnedRigPrefabInstance);
		}
		this._skinnedRigPrefabInstance = (UnityEngine.Object.Instantiate(FusionLoader.Load(this._characterModel.ResourcePrefabName, eFileExtension.PREFAB), base.transform.position, Quaternion.identity) as GameObject);
		this._skinnedRigPrefabInstance.name = this._characterModel.ModifiedPrefabName;
		this._skinnedRigPrefabInstance.tag = "CharacterMesh";
		this._skinnedRigPrefabInstance.transform.parent = base.transform;
		this._skinnedRigPrefabInstance.transform.localRotation = Quaternion.identity;
		this._skinnedRigPrefabInstance.transform.localScale = Vector3.one;
		this._itemInventoryComponent = base.GetComponent<ItemInventoryComponent>();
		this._itemInventoryComponent.Initialize(this._characterModel, true, characterRecord, new Hashtable());
		this._spiritInventoryComponent = base.GetComponent<SpiritInventoryComponent>();
		this._spiritInventoryComponent.Initialize(this._characterModel, true, characterRecord, new Hashtable());
		this._skinnedRigPrefabInstance.GetComponent<Animator>().SetInteger("State", 9);
	}

	// Token: 0x04001640 RID: 5696
	private ItemInventoryComponent _itemInventoryComponent;

	// Token: 0x04001641 RID: 5697
	private SpiritInventoryComponent _spiritInventoryComponent;

	// Token: 0x04001642 RID: 5698
	private CharacterRecord _characterRecord;

	// Token: 0x04001643 RID: 5699
	private CharacterModel _characterModel;

	// Token: 0x04001644 RID: 5700
	private GameObject _skinnedRigPrefabInstance;
}
