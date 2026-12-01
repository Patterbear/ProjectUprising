using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020005E3 RID: 1507
public class ZoneDescriptor : MonoBehaviour
{
	// Token: 0x06002F8B RID: 12171 RVA: 0x00111BC8 File Offset: 0x0010FDC8
	private void OnDestroy()
	{
		this._indexedComponents = null;
		this.sharedMaterials = null;
	}

	// Token: 0x170006D4 RID: 1748
	// (get) Token: 0x06002F8C RID: 12172 RVA: 0x00111BD8 File Offset: 0x0010FDD8
	// (set) Token: 0x06002F8D RID: 12173 RVA: 0x00111BE0 File Offset: 0x0010FDE0
	public string MostRecentEnvironmentName
	{
		get
		{
			return this._mostRecentEnvironmentName;
		}
		set
		{
			this._mostRecentEnvironmentName = value;
		}
	}

	// Token: 0x170006D5 RID: 1749
	// (get) Token: 0x06002F8E RID: 12174 RVA: 0x00111BEC File Offset: 0x0010FDEC
	// (set) Token: 0x06002F8F RID: 12175 RVA: 0x00111BF4 File Offset: 0x0010FDF4
	public int RuntimeSocketIndex { get; set; }

	// Token: 0x06002F90 RID: 12176 RVA: 0x00111C00 File Offset: 0x0010FE00
	public T FindIndexedComponent<T>(int index) where T : Component
	{
		if (this._indexedComponents == null)
		{
			this._indexedComponents = IndexedZoneComponent.FindIndexedComponents(base.transform);
		}
		if (this._indexedComponents.ContainsKey(index))
		{
			return this._indexedComponents[index].GetComponent<T>();
		}
		return (T)((object)null);
	}

	// Token: 0x06002F91 RID: 12177 RVA: 0x00111C54 File Offset: 0x0010FE54
	public static void CalculateZoneMinAndMax(ref Vector3 refMin, ref Vector3 refMax, Transform zone)
	{
		refMin.x = zone.position.x;
		refMin.y = zone.position.y - (float)(EditorVars.GridSize / 2);
		refMin.z = zone.position.z;
		refMax.x = zone.position.x + (float)EditorVars.GridSize;
		refMax.y = zone.position.y + (float)(EditorVars.GridSize / 2);
		refMax.z = zone.position.z + (float)EditorVars.GridSize;
	}

	// Token: 0x06002F92 RID: 12178 RVA: 0x00111CFC File Offset: 0x0010FEFC
	public void SetEnemiesHaveBeenSpawnedInZone()
	{
		if (!this._haveEnemiesBeenSpawnedInZone)
		{
			EventManager.instance.Raise(new ZoneSpawnedEnemiesEvent(this));
			this._haveEnemiesBeenSpawnedInZone = true;
		}
	}

	// Token: 0x06002F93 RID: 12179 RVA: 0x00111D2C File Offset: 0x0010FF2C
	public void RestoreLightmapOffsetData()
	{
		LightmapMapOffset[] componentsInChildren = base.gameObject.GetComponentsInChildren<LightmapMapOffset>(true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].DeserializeOffset();
		}
	}

	// Token: 0x04003878 RID: 14456
	private const float staticSplitDistance = 32f;

	// Token: 0x04003879 RID: 14457
	[SerializeField]
	public Material[] sharedMaterials;

	// Token: 0x0400387A RID: 14458
	[HideInInspector]
	public string sourceZoneName = string.Empty;

	// Token: 0x0400387B RID: 14459
	[HideInInspector]
	public ZoneDescriptor.eZoneExit zoneExits;

	// Token: 0x0400387C RID: 14460
	public bool isSetDressing;

	// Token: 0x0400387D RID: 14461
	public bool useZoneSetOverride;

	// Token: 0x0400387E RID: 14462
	public eZoneSet overrideZoneSet;

	// Token: 0x0400387F RID: 14463
	public float MergedGroundLightmapScale = 1f;

	// Token: 0x04003880 RID: 14464
	public bool ignoreRotationOnMap;

	// Token: 0x04003881 RID: 14465
	public string overrideMapTile;

	// Token: 0x04003882 RID: 14466
	[HideInInspector]
	public bool useParentEnvironmentType = true;

	// Token: 0x04003883 RID: 14467
	[HideInInspector]
	public eAudioEnvironment environmentType;

	// Token: 0x04003884 RID: 14468
	private Dictionary<int, GameObject> _indexedComponents;

	// Token: 0x04003885 RID: 14469
	private bool _haveEnemiesBeenSpawnedInZone;

	// Token: 0x04003886 RID: 14470
	[HideInInspector]
	[SerializeField]
	private string _mostRecentEnvironmentName;

	// Token: 0x020005E4 RID: 1508
	[Flags]
	public enum eZoneExit
	{
		// Token: 0x04003889 RID: 14473
		North = 1,
		// Token: 0x0400388A RID: 14474
		South = 2,
		// Token: 0x0400388B RID: 14475
		East = 4,
		// Token: 0x0400388C RID: 14476
		West = 8
	}
}
