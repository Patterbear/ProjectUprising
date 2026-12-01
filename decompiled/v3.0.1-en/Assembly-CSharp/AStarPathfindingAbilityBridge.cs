using System;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

// Token: 0x02000284 RID: 644
[ExecuteInEditMode]
public class AStarPathfindingAbilityBridge : BaseComponent
{
	// Token: 0x060014B1 RID: 5297 RVA: 0x00097D44 File Offset: 0x00095F44
	public static bool IsLinked(uint startRegion, uint destRegion)
	{
		AStarPathfindingAbilityBridge.RecalculateAll();
		HashSet<uint> hashSet;
		return AStarPathfindingAbilityBridge._bridgeLinks != null && AStarPathfindingAbilityBridge._bridgeLinks.TryGetValue(startRegion, out hashSet) && hashSet.Contains(destRegion);
	}

	// Token: 0x060014B2 RID: 5298 RVA: 0x00097D80 File Offset: 0x00095F80
	public static void NavMeshHasBeenUpdated()
	{
		AStarPathfindingAbilityBridge._recalculationRequired = true;
	}

	// Token: 0x060014B3 RID: 5299 RVA: 0x00097D88 File Offset: 0x00095F88
	private static void RecalculateAll()
	{
		if (AStarPathfindingAbilityBridge._recalculationRequired)
		{
			AStarPathfindingAbilityBridge._recalculationRequired = false;
			if (AStarPathfindingAbilityBridge._allAbilityBridges != null)
			{
				AStarPathfindingAbilityBridge._bridgeLinks = new Dictionary<uint, HashSet<uint>>();
				for (int i = 0; i < AStarPathfindingAbilityBridge._allAbilityBridges.Count; i++)
				{
					AStarPathfindingAbilityBridge._allAbilityBridges[i].Recalculate();
				}
			}
		}
	}

	// Token: 0x060014B4 RID: 5300 RVA: 0x00097DE4 File Offset: 0x00095FE4
	private Vector3 CalculateDestLocation(BoxCollider collider)
	{
		if (null != collider)
		{
			return base.transform.position + collider.center + collider.size.z * base.transform.localScale.z * 0.5f * base.transform.forward;
		}
		return base.transform.position + base.transform.localScale.z * 0.5f * base.transform.forward;
	}

	// Token: 0x060014B5 RID: 5301 RVA: 0x00097E8C File Offset: 0x0009608C
	private Vector3 CalculateStartLocation(BoxCollider collider)
	{
		if (null != collider)
		{
			return base.transform.position + collider.center - collider.size.z * base.transform.localScale.z * 0.5f * base.transform.forward;
		}
		return base.transform.position - base.transform.localScale.z * 0.5f * base.transform.forward;
	}

	// Token: 0x060014B6 RID: 5302 RVA: 0x00097F34 File Offset: 0x00096134
	private void OnLevelStart(LevelStartEvent evt)
	{
		if (AStarPathfindingAbilityBridge._bridgeLinks == null)
		{
			AStarPathfindingAbilityBridge._bridgeLinks = new Dictionary<uint, HashSet<uint>>();
			AStarPathfindingAbilityBridge._allAbilityBridges = new List<AStarPathfindingAbilityBridge>();
			AStarPathfindingAbilityBridge._recalculationRequired = false;
		}
		AStarPathfindingAbilityBridge._allAbilityBridges.Add(this);
		this.Recalculate();
	}

	// Token: 0x060014B7 RID: 5303 RVA: 0x00097F6C File Offset: 0x0009616C
	private void Recalculate()
	{
		BoxCollider component = base.GetComponent<BoxCollider>();
		NNInfo nearest = AStarPathfindingUtils.GetNearest(this.CalculateStartLocation(component));
		NNInfo nearest2 = AStarPathfindingUtils.GetNearest(this.CalculateDestLocation(component));
		if (nearest.node == null || nearest2.node == null || nearest.node.Area == nearest2.node.Area)
		{
			return;
		}
		HashSet<uint> hashSet;
		if (!AStarPathfindingAbilityBridge._bridgeLinks.TryGetValue(nearest.node.Area, out hashSet))
		{
			hashSet = new HashSet<uint>();
			AStarPathfindingAbilityBridge._bridgeLinks[nearest.node.Area] = hashSet;
		}
		hashSet.Add(nearest2.node.Area);
		HashSet<uint> hashSet2;
		if (!AStarPathfindingAbilityBridge._bridgeLinks.TryGetValue(nearest2.node.Area, out hashSet2))
		{
			hashSet2 = new HashSet<uint>();
			AStarPathfindingAbilityBridge._bridgeLinks[nearest2.node.Area] = hashSet2;
		}
		hashSet2.Add(nearest.node.Area);
	}

	// Token: 0x060014B8 RID: 5304 RVA: 0x00098070 File Offset: 0x00096270
	private void OnEnable()
	{
		EventManager.instance.AddListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart), 0);
	}

	// Token: 0x060014B9 RID: 5305 RVA: 0x0009808C File Offset: 0x0009628C
	private void OnDisable()
	{
		EventManager.instance.RemoveListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart));
	}

	// Token: 0x060014BA RID: 5306 RVA: 0x000980A4 File Offset: 0x000962A4
	private void OnDestroy()
	{
		if (AStarPathfindingAbilityBridge._bridgeLinks != null)
		{
			AStarPathfindingAbilityBridge._bridgeLinks = null;
			AStarPathfindingAbilityBridge._allAbilityBridges = null;
		}
	}

	// Token: 0x0400118F RID: 4495
	private static Dictionary<uint, HashSet<uint>> _bridgeLinks;

	// Token: 0x04001190 RID: 4496
	private static List<AStarPathfindingAbilityBridge> _allAbilityBridges;

	// Token: 0x04001191 RID: 4497
	private static bool _recalculationRequired;
}
