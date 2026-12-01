using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020005C2 RID: 1474
public class LevelHelper : GridHelper
{
	// Token: 0x170006C2 RID: 1730
	// (get) Token: 0x06002F02 RID: 12034 RVA: 0x0010F8E8 File Offset: 0x0010DAE8
	public static LevelHelper Instance
	{
		get
		{
			return LevelHelper._internalInstance;
		}
	}

	// Token: 0x06002F03 RID: 12035 RVA: 0x0010F8F0 File Offset: 0x0010DAF0
	public static void ActivateObjectsPreNavMeshGeneration(out List<GameObject> allObjectsActivated, out List<GameObject> allCreated, out List<GameObject> allObjectsInactivated, out List<GameObject> zonesDeactivatedDuringNavMeshGeneration)
	{
		allObjectsActivated = LevelHelper.FindAllObjectsToRenderDuringNavMeshGeneration();
		foreach (GameObject gameObject in allObjectsActivated)
		{
			gameObject.SetActive(true);
		}
		allCreated = LevelHelper.CreateGameObjectsForNavMeshGeneration();
		zonesDeactivatedDuringNavMeshGeneration = new List<GameObject>();
		LevelHelper levelHelper = UnityEngine.Object.FindObjectOfType(typeof(LevelHelper)) as LevelHelper;
		if (null != levelHelper)
		{
			Transform transform = levelHelper.transform.Find(ZoneHelper.ZonesRootName);
			foreach (object obj in transform)
			{
				Transform transform2 = (Transform)obj;
				if (transform2.gameObject.activeSelf && levelHelper.IsZoneExcludedFromNavMesh(transform2.gameObject))
				{
					zonesDeactivatedDuringNavMeshGeneration.Add(transform2.gameObject);
					transform2.gameObject.SetActive(false);
				}
			}
		}
		allObjectsInactivated = LevelHelper.FindAllObjectsToNOTRenderDuringNavMeshGeneration();
		foreach (GameObject gameObject2 in allObjectsInactivated)
		{
			gameObject2.SetActive(false);
		}
	}

	// Token: 0x06002F04 RID: 12036 RVA: 0x0010FA90 File Offset: 0x0010DC90
	public static void ActivateObjectsPostNavMeshGeneration(List<GameObject> allObjectsActivated, List<GameObject> allCreated, List<GameObject> allObjectsInactivated, List<GameObject> zonesDeactivatedDuringNavMeshGeneration)
	{
		foreach (GameObject gameObject in allObjectsInactivated)
		{
			gameObject.SetActive(true);
		}
		foreach (GameObject gameObject2 in zonesDeactivatedDuringNavMeshGeneration)
		{
			gameObject2.SetActive(true);
		}
		LevelHelper.DestroyGameObjectsForNavMeshGeneration(allCreated);
		foreach (GameObject gameObject3 in allObjectsActivated)
		{
			gameObject3.SetActive(false);
		}
	}

	// Token: 0x06002F05 RID: 12037 RVA: 0x0010FB9C File Offset: 0x0010DD9C
	public static void FusionMenuScan(bool ActivateOrDeactivateAppropriateGeo = true)
	{
		if (null == AstarPath.active)
		{
			return;
		}
		List<GameObject> allObjectsActivated = null;
		List<GameObject> allCreated = null;
		List<GameObject> allObjectsInactivated = null;
		List<GameObject> zonesDeactivatedDuringNavMeshGeneration = null;
		if (ActivateOrDeactivateAppropriateGeo)
		{
			LevelHelper.ActivateObjectsPreNavMeshGeneration(out allObjectsActivated, out allCreated, out allObjectsInactivated, out zonesDeactivatedDuringNavMeshGeneration);
		}
		if (ActivateOrDeactivateAppropriateGeo)
		{
			LevelHelper.ActivateObjectsPostNavMeshGeneration(allObjectsActivated, allCreated, allObjectsInactivated, zonesDeactivatedDuringNavMeshGeneration);
		}
	}

	// Token: 0x06002F06 RID: 12038 RVA: 0x0010FBE4 File Offset: 0x0010DDE4
	public static GameObject FindSetDressing(Transform zone)
	{
		Transform transform = zone.FindChild("SetDressing");
		if (transform != null)
		{
			return transform.gameObject;
		}
		return null;
	}

	// Token: 0x06002F07 RID: 12039 RVA: 0x0010FC14 File Offset: 0x0010DE14
	public Transform GetZonesRoot()
	{
		return base.transform.Find(ZoneHelper.ZonesRootName);
	}

	// Token: 0x06002F08 RID: 12040 RVA: 0x0010FC28 File Offset: 0x0010DE28
	private void Awake()
	{
		LevelHelper._internalInstance = this;
		GameObject gameObject = GameObject.Find("Main Camera");
		if (gameObject != null)
		{
			AudioListener component = gameObject.GetComponent<AudioListener>();
			if (component != null)
			{
				UnityEngine.Object.Destroy(component);
			}
		}
	}

	// Token: 0x06002F09 RID: 12041 RVA: 0x0010FC6C File Offset: 0x0010DE6C
	private bool IsZoneExcludedFromNavMesh(GameObject zone)
	{
		foreach (string b in this.zonesExcludedFromNavMesh)
		{
			if (zone.name == b)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06002F0A RID: 12042 RVA: 0x0010FCE8 File Offset: 0x0010DEE8
	private static List<GameObject> FindAllObjectsToRenderDuringNavMeshGeneration()
	{
		List<GameObject> list = new List<GameObject>();
		PermeableObstacle[] array = UnityEngine.Object.FindObjectsOfType(typeof(PermeableObstacle)) as PermeableObstacle[];
		foreach (PermeableObstacle permeableObstacle in array)
		{
			if (permeableObstacle.renderOnlyDuringNavGeneration != null)
			{
				list.Add(permeableObstacle.renderOnlyDuringNavGeneration);
			}
		}
		return list;
	}

	// Token: 0x06002F0B RID: 12043 RVA: 0x0010FD50 File Offset: 0x0010DF50
	private static List<GameObject> CreateGameObjectsForNavMeshGeneration()
	{
		List<GameObject> list = new List<GameObject>();
		if (!Application.isPlaying)
		{
			LayerMask obstacleLayer = LayerMask.NameToLayer("Obstacle");
			AStarPathfindingRecastCut[] array = UnityEngine.Object.FindObjectsOfType(typeof(AStarPathfindingRecastCut)) as AStarPathfindingRecastCut[];
			foreach (AStarPathfindingRecastCut astarPathfindingRecastCut in array)
			{
				list.Add(astarPathfindingRecastCut.CreateTempGameObject(obstacleLayer));
			}
			LayerMask obstacleLayer2 = LayerMask.NameToLayer("Ground");
			AStarPathfindingGenerationTimeGeo[] array3 = UnityEngine.Object.FindObjectsOfType(typeof(AStarPathfindingGenerationTimeGeo)) as AStarPathfindingGenerationTimeGeo[];
			foreach (AStarPathfindingGenerationTimeGeo astarPathfindingGenerationTimeGeo in array3)
			{
				GameObject gameObject = astarPathfindingGenerationTimeGeo.CreateTempGameObject(obstacleLayer2);
				if (null != gameObject)
				{
					list.Add(gameObject);
				}
			}
		}
		return list;
	}

	// Token: 0x06002F0C RID: 12044 RVA: 0x0010FE30 File Offset: 0x0010E030
	private static void DestroyGameObjectsForNavMeshGeneration(List<GameObject> navMeshGenerationGameObjects)
	{
		foreach (GameObject obj in navMeshGenerationGameObjects)
		{
			UnityEngine.Object.DestroyImmediate(obj);
		}
	}

	// Token: 0x06002F0D RID: 12045 RVA: 0x0010FE90 File Offset: 0x0010E090
	private static List<GameObject> FindAllObjectsToNOTRenderDuringNavMeshGeneration()
	{
		List<GameObject> list = new List<GameObject>();
		Transform transform = (!(null != AstarPath.active.transform.parent)) ? null : AstarPath.active.transform.parent.Find(ZoneHelper.ZonesRootName);
		if (null != transform)
		{
			foreach (object obj in transform)
			{
				Transform transform2 = (Transform)obj;
				if (transform2.gameObject.activeSelf)
				{
					GameObject gameObject = LevelHelper.FindSetDressing(transform2);
					if (gameObject != null)
					{
						list.Add(gameObject);
					}
				}
			}
		}
		return list;
	}

	// Token: 0x040037C9 RID: 14281
	public string LevelName;

	// Token: 0x040037CA RID: 14282
	[SerializeField]
	public float navBoundsOffset;

	// Token: 0x040037CB RID: 14283
	public List<string> zonesExcludedFromNavMesh = new List<string>();

	// Token: 0x040037CC RID: 14284
	public bool isOverworldNavMeshRequired;

	// Token: 0x040037CD RID: 14285
	private static LevelHelper _internalInstance;
}
