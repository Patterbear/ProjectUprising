using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200059E RID: 1438
public class NPCEquipmentSwap : MonoBehaviour
{
	// Token: 0x170006A7 RID: 1703
	// (get) Token: 0x06002E6C RID: 11884 RVA: 0x0010C7BC File Offset: 0x0010A9BC
	// (set) Token: 0x06002E6D RID: 11885 RVA: 0x0010C7EC File Offset: 0x0010A9EC
	public DyeModel SkinDye
	{
		get
		{
			if (this._skinDye == null)
			{
				this._skinDye = DyeCatalog.Instance.GetModel(this._skinDyeID);
			}
			return this._skinDye;
		}
		set
		{
			if (value != null)
			{
				this._skinDyeID = value.GetId();
			}
			this._skinDye = value;
		}
	}

	// Token: 0x170006A8 RID: 1704
	// (get) Token: 0x06002E6E RID: 11886 RVA: 0x0010C810 File Offset: 0x0010AA10
	// (set) Token: 0x06002E6F RID: 11887 RVA: 0x0010C840 File Offset: 0x0010AA40
	public DyeModel HairDye
	{
		get
		{
			if (this._hairDye == null)
			{
				this._hairDye = DyeCatalog.Instance.GetModel(this._hairDyeID);
			}
			return this._hairDye;
		}
		set
		{
			if (value != null)
			{
				this._hairDyeID = value.GetId();
			}
			this._hairDye = value;
		}
	}

	// Token: 0x170006A9 RID: 1705
	// (get) Token: 0x06002E70 RID: 11888 RVA: 0x0010C864 File Offset: 0x0010AA64
	// (set) Token: 0x06002E71 RID: 11889 RVA: 0x0010C894 File Offset: 0x0010AA94
	public DyeModel ArmorDye
	{
		get
		{
			if (this._armorDye == null)
			{
				this._armorDye = DyeCatalog.Instance.GetModel(this._armorDyeID);
			}
			return this._armorDye;
		}
		set
		{
			if (value != null)
			{
				this._armorDyeID = value.GetId();
			}
			this._armorDye = value;
		}
	}

	// Token: 0x06002E72 RID: 11890 RVA: 0x0010C8B8 File Offset: 0x0010AAB8
	private void Awake()
	{
		this.Initialize();
	}

	// Token: 0x06002E73 RID: 11891 RVA: 0x0010C8C0 File Offset: 0x0010AAC0
	public void Initialize()
	{
		foreach (GameObject gameObject in this.equipmentPieces)
		{
			if (!(gameObject == null))
			{
				Equipment.MeshDetail[] array2;
				Equipment.InitMeshDetail(base.transform, gameObject, out array2);
				foreach (Equipment.MeshDetail meshDetail in array2)
				{
					meshDetail.AssignBones(this.rootBone);
					Renderer renderer = meshDetail.renderer;
					if (this._skinDye != null && renderer && renderer.sharedMaterial && renderer.sharedMaterial.HasProperty("_SkinGradient"))
					{
						renderer.material.SetTexture("_SkinGradient", this._skinDye.GradientMap);
						this.AddMaterialInstance(renderer.material);
					}
					if (this._armorDye != null && gameObject != this.hair && renderer && renderer.sharedMaterial && renderer.sharedMaterial.HasProperty("_ClothingGradient"))
					{
						renderer.material.SetTexture("_ClothingGradient", this._armorDye.GradientMap);
						this.AddMaterialInstance(renderer.material);
					}
					if (this._hairDye != null && gameObject == this.hair && renderer && renderer.sharedMaterial && renderer.sharedMaterial.HasProperty("_ClothingGradient"))
					{
						renderer.material.SetTexture("_ClothingGradient", this._hairDye.GradientMap);
						this.AddMaterialInstance(renderer.material);
					}
				}
				gameObject.SetActive(true);
				foreach (object obj in base.transform)
				{
					Transform transform = (Transform)obj;
					if (transform.name == this.rootBone.name && transform != this.rootBone)
					{
						UnityEngine.Object.Destroy(transform.gameObject);
					}
				}
			}
		}
	}

	// Token: 0x06002E74 RID: 11892 RVA: 0x0010CB54 File Offset: 0x0010AD54
	private void OnDestroy()
	{
		for (int i = 0; i < this._materialInstances.Count; i++)
		{
			if (this._materialInstances[i] != null)
			{
				UnityEngine.Object.Destroy(this._materialInstances[i]);
				this._materialInstances[i] = null;
			}
		}
	}

	// Token: 0x06002E75 RID: 11893 RVA: 0x0010CBB4 File Offset: 0x0010ADB4
	private void AddMaterialInstance(Material material)
	{
		if (!this._materialInstances.Contains(material))
		{
			this._materialInstances.Add(material);
		}
	}

	// Token: 0x040036E4 RID: 14052
	private List<Material> _materialInstances = new List<Material>();

	// Token: 0x040036E5 RID: 14053
	public GameObject[] equipmentPieces;

	// Token: 0x040036E6 RID: 14054
	public GameObject hair;

	// Token: 0x040036E7 RID: 14055
	public Transform rootBone;

	// Token: 0x040036E8 RID: 14056
	public Transform rightHand;

	// Token: 0x040036E9 RID: 14057
	public Transform leftHand;

	// Token: 0x040036EA RID: 14058
	[HideInInspector]
	[SerializeField]
	private int _skinDyeID = -1;

	// Token: 0x040036EB RID: 14059
	private DyeModel _skinDye;

	// Token: 0x040036EC RID: 14060
	[SerializeField]
	[HideInInspector]
	private int _hairDyeID = -1;

	// Token: 0x040036ED RID: 14061
	private DyeModel _hairDye;

	// Token: 0x040036EE RID: 14062
	[SerializeField]
	[HideInInspector]
	private int _armorDyeID = -1;

	// Token: 0x040036EF RID: 14063
	private DyeModel _armorDye;
}
