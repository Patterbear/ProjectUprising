using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020005B1 RID: 1457
[ExecuteInEditMode]
public class EnvironmentHelper : GridHelper
{
	// Token: 0x170006B8 RID: 1720
	// (get) Token: 0x06002EBD RID: 11965 RVA: 0x0010DE54 File Offset: 0x0010C054
	// (set) Token: 0x06002EBE RID: 11966 RVA: 0x0010DE5C File Offset: 0x0010C05C
	public static bool AlwaysSelectParent
	{
		get
		{
			return EnvironmentHelper._alwaysSelectParent;
		}
		set
		{
			EnvironmentHelper._alwaysSelectParent = value;
		}
	}

	// Token: 0x170006B9 RID: 1721
	// (get) Token: 0x06002EBF RID: 11967 RVA: 0x0010DE64 File Offset: 0x0010C064
	// (set) Token: 0x06002EC0 RID: 11968 RVA: 0x0010DE6C File Offset: 0x0010C06C
	public static Transform ActiveZone
	{
		get
		{
			return EnvironmentHelper._activeZone;
		}
		set
		{
			EnvironmentHelper._activeZone = value;
		}
	}

	// Token: 0x170006BA RID: 1722
	// (get) Token: 0x06002EC1 RID: 11969 RVA: 0x0010DE74 File Offset: 0x0010C074
	// (set) Token: 0x06002EC2 RID: 11970 RVA: 0x0010DE98 File Offset: 0x0010C098
	public string OutputPath
	{
		get
		{
			return this._environmentName.Replace("\\", "/");
		}
		set
		{
			string environmentName = value.Replace("\\", "/");
			this._environmentName = environmentName;
		}
	}

	// Token: 0x06002EC3 RID: 11971 RVA: 0x0010DEC0 File Offset: 0x0010C0C0
	private void Awake()
	{
	}

	// Token: 0x06002EC4 RID: 11972 RVA: 0x0010DEC4 File Offset: 0x0010C0C4
	public List<GameObject> GetCategory(EnvironmentHelper.eCategory inCategory)
	{
		if (this.placementList == null)
		{
			return null;
		}
		switch (inCategory)
		{
		case EnvironmentHelper.eCategory.Interactive:
			return this.placementList.interactiveObjects;
		case EnvironmentHelper.eCategory.Ground:
			return this.placementList.groundObjects;
		case EnvironmentHelper.eCategory.Column:
			return this.placementList.columnObjects;
		case EnvironmentHelper.eCategory.Wall:
			return this.placementList.wallObjects;
		case EnvironmentHelper.eCategory.Miscellaneous:
			return this.placementList.miscellaneousObjects;
		default:
			return null;
		}
	}

	// Token: 0x06002EC5 RID: 11973 RVA: 0x0010DF44 File Offset: 0x0010C144
	public List<GameObject> CurrentCategory()
	{
		return this.GetCategory(this.useCategory);
	}

	// Token: 0x06002EC6 RID: 11974 RVA: 0x0010DF54 File Offset: 0x0010C154
	public static bool IsEnvironment()
	{
		return null != UnityEngine.Object.FindObjectOfType(typeof(EnvironmentHelper)) as EnvironmentHelper;
	}

	// Token: 0x06002EC7 RID: 11975 RVA: 0x0010DF70 File Offset: 0x0010C170
	public static void RenderAllAStarPathfindingWalkableAreas(bool turnOn)
	{
		AStarPathfindingWalkableArea[] array = UnityEngine.Object.FindObjectsOfType(typeof(AStarPathfindingWalkableArea)) as AStarPathfindingWalkableArea[];
		foreach (AStarPathfindingWalkableArea astarPathfindingWalkableArea in array)
		{
			astarPathfindingWalkableArea.EnableRendererComponent(turnOn);
		}
	}

	// Token: 0x0400376E RID: 14190
	public static LightingProfileModel ActiveLightingProfile;

	// Token: 0x0400376F RID: 14191
	public static readonly string EnvironmentRootName = "Environment Root";

	// Token: 0x04003770 RID: 14192
	public eAudioEnvironment EnvironmentType;

	// Token: 0x04003771 RID: 14193
	public EnvironmentHelper.eCategory useCategory;

	// Token: 0x04003772 RID: 14194
	public EnvironmentPlacement placementList;

	// Token: 0x04003773 RID: 14195
	public float wiggleSpeed = 0.5f;

	// Token: 0x04003774 RID: 14196
	private static bool _alwaysSelectParent = true;

	// Token: 0x04003775 RID: 14197
	[HideInInspector]
	public bool expandLighting;

	// Token: 0x04003776 RID: 14198
	private static Transform _activeZone;

	// Token: 0x04003777 RID: 14199
	[HideInInspector]
	[SerializeField]
	private string _environmentName;

	// Token: 0x020005B2 RID: 1458
	public enum eCategory
	{
		// Token: 0x04003779 RID: 14201
		Interactive,
		// Token: 0x0400377A RID: 14202
		Ground,
		// Token: 0x0400377B RID: 14203
		Column,
		// Token: 0x0400377C RID: 14204
		Wall,
		// Token: 0x0400377D RID: 14205
		Miscellaneous
	}

	// Token: 0x020005B3 RID: 1459
	public enum eMode
	{
		// Token: 0x0400377F RID: 14207
		None,
		// Token: 0x04003780 RID: 14208
		Add,
		// Token: 0x04003781 RID: 14209
		Rotate,
		// Token: 0x04003782 RID: 14210
		Elevate
	}
}
