using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200034F RID: 847
public class SocialSpaceLayeringPrefabSpawner : SocialSpaceLayeringSpawner
{
	// Token: 0x06001D05 RID: 7429 RVA: 0x000C2524 File Offset: 0x000C0724
	protected override void SpawnInternal()
	{
		this.LoadInstantiateAddPrefabChild();
		this.RestoreLightMapData();
	}

	// Token: 0x06001D06 RID: 7430 RVA: 0x000C2534 File Offset: 0x000C0734
	private void LoadInstantiateAddPrefabChild()
	{
		GameUtils.LoadInstantiateAddPrefabChild(this.prefab.Value, base.transform);
	}

	// Token: 0x06001D07 RID: 7431 RVA: 0x000C2550 File Offset: 0x000C0750
	private void OnEnable()
	{
	}

	// Token: 0x06001D08 RID: 7432 RVA: 0x000C2554 File Offset: 0x000C0754
	private void OnDisable()
	{
	}

	// Token: 0x06001D09 RID: 7433 RVA: 0x000C2558 File Offset: 0x000C0758
	private bool HasLightMapDataBeenSaved()
	{
		return null != this._lightMappingRestorationData;
	}

	// Token: 0x06001D0A RID: 7434 RVA: 0x000C2568 File Offset: 0x000C0768
	private void RestoreLightMapData()
	{
		if (!this.HasLightMapDataBeenSaved())
		{
			return;
		}
		Renderer[] componentsInChildren = base.gameObject.GetComponentsInChildren<Renderer>();
		if (componentsInChildren.Length != this._lightMappingRestorationData.Count)
		{
			return;
		}
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].lightmapScaleOffset = this._lightMappingRestorationData[i].lightmapTilingOffset;
		}
	}

	// Token: 0x040016C8 RID: 5832
	public ResourcesReference prefab = new ResourcesReference();

	// Token: 0x040016C9 RID: 5833
	[SerializeField]
	private List<SocialSpaceLayeringPrefabSpawner.LightMappingData> _lightMappingRestorationData;

	// Token: 0x02000350 RID: 848
	[Serializable]
	private class LightMappingData
	{
		// Token: 0x040016CA RID: 5834
		public Vector4 lightmapTilingOffset = Vector4.zero;
	}
}
