using System;
using System.Collections.Generic;
using Pathfinding;
using Pathfinding.RVO;
using UnityEngine;

// Token: 0x02000289 RID: 649
public class AStarPathfindingUtils
{
	// Token: 0x060014CB RID: 5323 RVA: 0x00098648 File Offset: 0x00096848
	public static bool IsPointOnNavMesh(Vector3 point, Simulator sim, NNInfo? nearestInfo = null, List<ObstacleVertex> obstaclesToTest = null)
	{
		if (null != AstarPath.active)
		{
			NNInfo nninfo = (nearestInfo == null) ? AStarPathfindingUtils.GetNearest(point) : nearestInfo.Value;
			if (nninfo.node != null)
			{
				Vector3 vector = (Vector3)nninfo.node.position;
				if (obstaclesToTest == null)
				{
					AstarPath.active.StartUsingObstaclesScratchList();
					Vector3 vector2 = Vector3.Lerp(vector, point, 0.5f);
					sim.GetStaticAndDynamicObstacles(AstarPath.active.obstaclesScratchList, vector2, (vector - vector2).sqrMagnitude + 0.1f);
					for (int i = 0; i < AstarPath.active.obstaclesScratchList.Count; i++)
					{
						if (Polygon.Intersects(vector, point, AstarPath.active.obstaclesScratchList[i].position, AstarPath.active.obstaclesScratchList[i].next.position))
						{
							AstarPath.active.StopUsingObstaclesScratchList();
							return false;
						}
					}
					AstarPath.active.StopUsingObstaclesScratchList();
				}
				else
				{
					for (int j = 0; j < obstaclesToTest.Count; j++)
					{
						if (Polygon.Intersects(vector, point, obstaclesToTest[j].position, obstaclesToTest[j].next.position))
						{
							return false;
						}
					}
				}
				return true;
			}
		}
		return false;
	}

	// Token: 0x060014CC RID: 5324 RVA: 0x000987B0 File Offset: 0x000969B0
	public static Vector3 CalculatePointOnNavMesh(Vector3 point, Simulator sim, float NudgeIntoNavMesh = 0f, NNInfo? nearestInfo = null, List<ObstacleVertex> obstaclesToTest = null)
	{
		if (null != AstarPath.active)
		{
			NNInfo value = (nearestInfo == null) ? AStarPathfindingUtils.GetNearest(point) : nearestInfo.Value;
			if (AStarPathfindingUtils.IsPointOnNavMesh(point, sim, new NNInfo?(value), obstaclesToTest))
			{
				return point;
			}
			if (value.node != null)
			{
				if (NudgeIntoNavMesh == 0f)
				{
					return value.clampedPosition;
				}
				Vector3 b = (Vector3)value.node.position - value.clampedPosition;
				if (b.sqrMagnitude <= NudgeIntoNavMesh * NudgeIntoNavMesh)
				{
					return value.clampedPosition + b;
				}
				return value.clampedPosition + b.normalized * NudgeIntoNavMesh;
			}
		}
		return point;
	}

	// Token: 0x060014CD RID: 5325 RVA: 0x00098878 File Offset: 0x00096A78
	public static TriangleMeshNode GetNearestNodeOnNavMesh(Vector3 point)
	{
		if (null == AstarPath.active)
		{
			return null;
		}
		return AStarPathfindingUtils.GetNearest(point).node as TriangleMeshNode;
	}

	// Token: 0x060014CE RID: 5326 RVA: 0x000988AC File Offset: 0x00096AAC
	public static Simulator GetSimulator()
	{
		if (null == AstarPath.active)
		{
			return null;
		}
		RVOSimulator component = AstarPath.active.gameObject.GetComponent<RVOSimulator>();
		if (component == null)
		{
			Debug.LogError("No RVOSimulator component found in the scene. Please add one.");
			return null;
		}
		Simulator simulator = component.GetSimulator();
		if (simulator == null)
		{
			Debug.LogError("No Simulator component found in the scene. Please add one.");
			return null;
		}
		return simulator;
	}

	// Token: 0x060014CF RID: 5327 RVA: 0x00098910 File Offset: 0x00096B10
	public static Vector3 CalculateExitPoint(ref Vector3 from, Vector3 to, Simulator sim, bool clampFromInNavMesh = false)
	{
		if (null == AstarPath.active)
		{
			return from;
		}
		AstarPath.active.StartUsingObstaclesScratchList();
		Vector3 start = default(Vector3);
		if (!AStarPathfindingUtils.CalculateNavMeshQueryParams(ref from, to, ref start, ref AstarPath.active.obstaclesScratchList, clampFromInNavMesh, sim))
		{
			AstarPath.active.StopUsingObstaclesScratchList();
			return from;
		}
		float num = float.MaxValue;
		Vector3 result = to;
		if (clampFromInNavMesh)
		{
			for (int i = 0; i < AstarPath.active.obstaclesScratchList.Count; i++)
			{
				bool flag = false;
				Vector3 vector = Polygon.SegmentIntersectionPoint(from, to, AstarPath.active.obstaclesScratchList[i].position, AstarPath.active.obstaclesScratchList[i].next.position, out flag);
				if (flag && (vector - from).sqrMagnitude < num)
				{
					num = (vector - from).sqrMagnitude;
					result = vector;
				}
			}
		}
		else
		{
			for (int j = 0; j < AstarPath.active.obstaclesScratchList.Count; j++)
			{
				if (Polygon.Intersects(start, from, AstarPath.active.obstaclesScratchList[j].position, AstarPath.active.obstaclesScratchList[j].next.position))
				{
					AstarPath.active.StopUsingObstaclesScratchList();
					return from;
				}
				bool flag2 = false;
				Vector3 vector2 = Polygon.SegmentIntersectionPoint(from, to, AstarPath.active.obstaclesScratchList[j].position, AstarPath.active.obstaclesScratchList[j].next.position, out flag2);
				if (flag2 && (vector2 - from).sqrMagnitude < num)
				{
					num = (vector2 - from).sqrMagnitude;
					result = vector2;
				}
			}
		}
		AstarPath.active.StopUsingObstaclesScratchList();
		return result;
	}

	// Token: 0x060014D0 RID: 5328 RVA: 0x00098B28 File Offset: 0x00096D28
	public static bool IsVisible(Vector3 from, Vector3 to, Simulator sim, bool clampFromInNavMesh = false)
	{
		if (null == AstarPath.active)
		{
			return false;
		}
		AstarPath.active.StartUsingObstaclesScratchList();
		Vector3 start = default(Vector3);
		if (!AStarPathfindingUtils.CalculateNavMeshQueryParams(ref from, to, ref start, ref AstarPath.active.obstaclesScratchList, clampFromInNavMesh, sim))
		{
			AstarPath.active.StopUsingObstaclesScratchList();
			return false;
		}
		if (clampFromInNavMesh)
		{
			for (int i = 0; i < AstarPath.active.obstaclesScratchList.Count; i++)
			{
				if (Polygon.Intersects(from, to, AstarPath.active.obstaclesScratchList[i].position, AstarPath.active.obstaclesScratchList[i].next.position))
				{
					AstarPath.active.StopUsingObstaclesScratchList();
					return false;
				}
			}
		}
		else
		{
			for (int j = 0; j < AstarPath.active.obstaclesScratchList.Count; j++)
			{
				if (Polygon.Intersects(start, from, AstarPath.active.obstaclesScratchList[j].position, AstarPath.active.obstaclesScratchList[j].next.position))
				{
					AstarPath.active.StopUsingObstaclesScratchList();
					return false;
				}
				if (Polygon.Intersects(from, to, AstarPath.active.obstaclesScratchList[j].position, AstarPath.active.obstaclesScratchList[j].next.position))
				{
					AstarPath.active.StopUsingObstaclesScratchList();
					return false;
				}
			}
		}
		AstarPath.active.StopUsingObstaclesScratchList();
		return true;
	}

	// Token: 0x060014D1 RID: 5329 RVA: 0x00098CAC File Offset: 0x00096EAC
	private static void CreateAllPointsList()
	{
		if (AStarPathfindingUtils._allPoints == null)
		{
			AStarPathfindingUtils._allPoints = new List<Vector3>(6);
		}
	}

	// Token: 0x060014D2 RID: 5330 RVA: 0x00098CD0 File Offset: 0x00096ED0
	public static bool CalculateNavMeshQueryObstacles(ref List<AStarPathfindingUtils.NavMeshQueryInput> theInput, ref List<ObstacleVertex> obstacles, Simulator sim, bool areFromPointsEqual)
	{
		if (null == AstarPath.active)
		{
			return false;
		}
		AStarPathfindingUtils.CreateAllPointsList();
		AStarPathfindingUtils._allPoints.Clear();
		for (int i = 0; i < theInput.Count; i++)
		{
			AStarPathfindingUtils.NavMeshQueryInput navMeshQueryInput = theInput[i];
			navMeshQueryInput.isInputValid = true;
			AStarPathfindingUtils._allPoints.Add(navMeshQueryInput.from);
			AStarPathfindingUtils._allPoints.Add(navMeshQueryInput.to);
			if (!areFromPointsEqual || i == 0)
			{
				navMeshQueryInput.fromInfo = AStarPathfindingUtils.GetNearest(navMeshQueryInput.from);
			}
			else
			{
				navMeshQueryInput.fromInfo = theInput[0].fromInfo;
			}
			if (navMeshQueryInput.fromInfo.node == null)
			{
				navMeshQueryInput.isInputValid = false;
			}
			else
			{
				navMeshQueryInput.fromNodePos = (Vector3)navMeshQueryInput.fromInfo.node.position;
				AStarPathfindingUtils._allPoints.Add(navMeshQueryInput.fromNodePos);
			}
		}
		Bounds bounds = GameUtils.CalculateBounds(AStarPathfindingUtils._allPoints);
		sim.GetStaticAndDynamicObstacles(obstacles, bounds.center, (bounds.max - bounds.center).sqrMagnitude + 0.1f);
		return true;
	}

	// Token: 0x060014D3 RID: 5331 RVA: 0x00098E00 File Offset: 0x00097000
	public static bool IsVisible(AStarPathfindingUtils.NavMeshQueryInput input, List<ObstacleVertex> obstacles, Simulator sim)
	{
		if (!input.isInputValid)
		{
			return false;
		}
		if (input.clampFromInNavMesh)
		{
			input.from = AStarPathfindingUtils.CalculatePointOnNavMesh(input.from, sim, 0.1f, new NNInfo?(input.fromInfo), obstacles);
			int count = obstacles.Count;
			for (int i = 0; i < count; i++)
			{
				if (Polygon.Intersects(input.from, input.to, obstacles[i].position, obstacles[i].next.position))
				{
					return false;
				}
			}
		}
		else
		{
			int count2 = obstacles.Count;
			for (int j = 0; j < count2; j++)
			{
				if (Polygon.Intersects(input.fromNodePos, input.from, obstacles[j].position, obstacles[j].next.position))
				{
					return false;
				}
				if (Polygon.Intersects(input.from, input.to, obstacles[j].position, obstacles[j].next.position))
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x060014D4 RID: 5332 RVA: 0x00098F20 File Offset: 0x00097120
	public static List<Vector3> GetRandomPointsOnNavmesh(Vector3 origin, int count, float maxRadius, float minRadius = 0f, float minRange = 0f)
	{
		List<TriangleMeshNode> allNodesInRadius = AStarPathfindingUtils.GetAllNodesInRadius(origin, maxRadius);
		if (minRadius > 0f)
		{
			List<TriangleMeshNode> allNodesInRadius2 = AStarPathfindingUtils.GetAllNodesInRadius(origin, minRadius);
			for (int i = 0; i < allNodesInRadius2.Count; i++)
			{
				allNodesInRadius.Remove(allNodesInRadius2[i]);
			}
		}
		List<Vector3> list = new List<Vector3>();
		int num = 0;
		while (allNodesInRadius.Count > 0 && list.Count < count)
		{
			TriangleMeshNode triangleMeshNode = allNodesInRadius[UnityEngine.Random.Range(0, allNodesInRadius.Count)];
			Vector3 vector = AStarPathfindingUtils.RandomPointInTrangle((Vector3)triangleMeshNode.GetVertex(0), (Vector3)triangleMeshNode.GetVertex(1), (Vector3)triangleMeshNode.GetVertex(2));
			float distSqXZ = GameUtils.GetDistSqXZ(vector, origin);
			if ((distSqXZ > maxRadius * maxRadius || distSqXZ <= minRadius * minRadius) && num < 50)
			{
				num++;
			}
			else
			{
				if (num < 50)
				{
					bool flag = true;
					foreach (Vector3 a in list)
					{
						flag &= ((a - vector).sqrMagnitude > minRange * minRange);
					}
					if (flag)
					{
						list.Add(vector);
					}
				}
				else
				{
					list.Add(vector);
				}
				num++;
			}
		}
		return list;
	}

	// Token: 0x060014D5 RID: 5333 RVA: 0x000990A4 File Offset: 0x000972A4
	public static List<TriangleMeshNode> GetAllNodesInRadius(Vector3 origin, float radius)
	{
		TriangleMeshNode nearestNodeOnNavMesh = AStarPathfindingUtils.GetNearestNodeOnNavMesh(origin);
		List<TriangleMeshNode> list = new List<TriangleMeshNode>();
		Queue<TriangleMeshNode> queue = new Queue<TriangleMeshNode>();
		HashSet<TriangleMeshNode> hashSet = new HashSet<TriangleMeshNode>();
		if (nearestNodeOnNavMesh != null)
		{
			queue.Enqueue(nearestNodeOnNavMesh);
			while (queue.Count > 0)
			{
				TriangleMeshNode triangleMeshNode = queue.Dequeue();
				if (AStarPathfindingUtils.SphereXZTriangleIntersect(origin, radius, (Vector3)triangleMeshNode.GetVertex(0), (Vector3)triangleMeshNode.GetVertex(1), (Vector3)triangleMeshNode.GetVertex(2)))
				{
					list.Add(triangleMeshNode);
					for (int i = 0; i < triangleMeshNode.connections.Length; i++)
					{
						TriangleMeshNode item = triangleMeshNode.connections[i] as TriangleMeshNode;
						if (!hashSet.Contains(item))
						{
							queue.Enqueue(item);
						}
					}
				}
				hashSet.Add(triangleMeshNode);
			}
		}
		return list;
	}

	// Token: 0x060014D6 RID: 5334 RVA: 0x0009917C File Offset: 0x0009737C
	public static bool IsPointOnRecastGraph(Vector3 point, NNInfo? nearestInfo = null)
	{
		NNInfo nninfo = (nearestInfo == null) ? AStarPathfindingUtils.GetNearest(point) : nearestInfo.Value;
		NavGraph graph = AstarData.GetGraph(nninfo.node);
		if (graph != null)
		{
			IRaycastableGraph raycastableGraph = graph as IRaycastableGraph;
			GraphHitInfo graphHitInfo;
			return raycastableGraph != null && !raycastableGraph.Linecast((Vector3)nninfo.node.position, point, nninfo.node, out graphHitInfo);
		}
		return false;
	}

	// Token: 0x060014D7 RID: 5335 RVA: 0x000991F0 File Offset: 0x000973F0
	public static Vector3 CalculatePointOnRecastGraph(Vector3 point, float NudgeIntoNavMesh = 0f, NNInfo? nearestInfo = null)
	{
		if (null != AstarPath.active)
		{
			NNInfo value = (nearestInfo == null) ? AStarPathfindingUtils.GetNearest(point) : nearestInfo.Value;
			if (AStarPathfindingUtils.IsPointOnRecastGraph(point, new NNInfo?(value)))
			{
				return point;
			}
			if (value.node != null)
			{
				if (NudgeIntoNavMesh == 0f)
				{
					return value.clampedPosition;
				}
				Vector3 b = (Vector3)value.node.position - value.clampedPosition;
				if (b.sqrMagnitude <= NudgeIntoNavMesh * NudgeIntoNavMesh)
				{
					return value.clampedPosition + b;
				}
				return value.clampedPosition + b.normalized * NudgeIntoNavMesh;
			}
		}
		return point;
	}

	// Token: 0x060014D8 RID: 5336 RVA: 0x000992B4 File Offset: 0x000974B4
	public static Vector3 CalculateExitPointOfRecastGraph(ref Vector3 from, Vector3 to, bool clampFromInNavMesh = false)
	{
		NNInfo nearest = AStarPathfindingUtils.GetNearest(from);
		if (nearest.node == null)
		{
			return from;
		}
		if (clampFromInNavMesh)
		{
			from = AStarPathfindingUtils.CalculatePointOnRecastGraph(from, 0.1f, new NNInfo?(nearest));
		}
		NavGraph graph = AstarData.GetGraph(nearest.node);
		if (graph == null)
		{
			return from;
		}
		IRaycastableGraph raycastableGraph = graph as IRaycastableGraph;
		if (raycastableGraph == null)
		{
			return from;
		}
		GraphHitInfo graphHitInfo;
		if (raycastableGraph.Linecast(from, to, nearest.node, out graphHitInfo))
		{
			return graphHitInfo.point;
		}
		return to;
	}

	// Token: 0x060014D9 RID: 5337 RVA: 0x00099354 File Offset: 0x00097554
	public static bool IsVisibleOnRecastGraph(Vector3 from, Vector3 to, bool clampFromInNavMesh = false, NNInfo? nearestInfo = null)
	{
		if (null == AstarPath.active)
		{
			return false;
		}
		NNInfo value = (nearestInfo == null) ? AStarPathfindingUtils.GetNearest(from) : nearestInfo.Value;
		if (value.node == null)
		{
			return false;
		}
		if (clampFromInNavMesh)
		{
			from = AStarPathfindingUtils.CalculatePointOnRecastGraph(from, 0.1f, new NNInfo?(value));
		}
		NavGraph graph = AstarData.GetGraph(value.node);
		if (graph != null)
		{
			IRaycastableGraph raycastableGraph = graph as IRaycastableGraph;
			GraphHitInfo graphHitInfo;
			return raycastableGraph != null && !raycastableGraph.Linecast(from, to, value.node, out graphHitInfo);
		}
		return false;
	}

	// Token: 0x060014DA RID: 5338 RVA: 0x000993F8 File Offset: 0x000975F8
	public static bool IsPointOnNavMeshOptimized(Vector3 point, NNInfo? nearestInfo = null)
	{
		if (null != AstarPath.active)
		{
			TriangleMeshNode triangleMeshNode = ((nearestInfo == null) ? AStarPathfindingUtils.GetNearest(point) : nearestInfo.Value).node as TriangleMeshNode;
			if (triangleMeshNode != null)
			{
				return triangleMeshNode.ContainsPoint((Int3)point);
			}
		}
		return false;
	}

	// Token: 0x060014DB RID: 5339 RVA: 0x00099458 File Offset: 0x00097658
	public static float CalculateDistanceToNavMeshOptimized(Vector3 point, bool is2dCalculationRequired)
	{
		Vector3 vector = AStarPathfindingUtils.CalculatePointOnNavMeshOptimized(point, 0f, null);
		if (is2dCalculationRequired)
		{
			return GameUtils.GetDistXZ(point, vector);
		}
		return (point - vector).magnitude;
	}

	// Token: 0x060014DC RID: 5340 RVA: 0x00099498 File Offset: 0x00097698
	public static Vector3 CalculatePointOnNavMeshOptimized(Vector3 point, float NudgeIntoNavMesh = 0f, NNInfo? nearestInfo = null)
	{
		if (null != AstarPath.active)
		{
			NNInfo value = (nearestInfo == null) ? AStarPathfindingUtils.GetNearest(point) : nearestInfo.Value;
			if (AStarPathfindingUtils.IsPointOnNavMeshOptimized(point, new NNInfo?(value)))
			{
				return point;
			}
			if (value.node != null)
			{
				if (NudgeIntoNavMesh == 0f)
				{
					return value.clampedPosition;
				}
				Vector3 b = (Vector3)value.node.position - value.clampedPosition;
				if (b.sqrMagnitude <= NudgeIntoNavMesh * NudgeIntoNavMesh)
				{
					return value.clampedPosition + b;
				}
				return value.clampedPosition + b.normalized * NudgeIntoNavMesh;
			}
		}
		return point;
	}

	// Token: 0x060014DD RID: 5341 RVA: 0x0009955C File Offset: 0x0009775C
	public static Vector3 CalculateProjectedPointOnNavMesh(Vector3 point, NNInfo? nearestInfo = null)
	{
		if (AstarPath.active != null)
		{
			NNInfo nninfo = (nearestInfo == null) ? AStarPathfindingUtils.GetNearest(point) : nearestInfo.Value;
			if (nninfo.node != null)
			{
				return nninfo.clampedPosition;
			}
		}
		return Vector3.zero;
	}

	// Token: 0x060014DE RID: 5342 RVA: 0x000995B4 File Offset: 0x000977B4
	public static Vector3 CalculateExitPointOfNavMeshOptimized(ref Vector3 from, Vector3 to, bool clampFromInNavMesh, NNInfo? nearestInfo)
	{
		Vector3 zero = Vector3.zero;
		AStarPathfindingUtils.IsVisibleOnNavMeshOptimized(ref from, to, clampFromInNavMesh, nearestInfo, ref zero, null);
		return zero;
	}

	// Token: 0x060014DF RID: 5343 RVA: 0x000995D8 File Offset: 0x000977D8
	public static bool IsVisibleOnNavMeshOptimized(Vector3 from, Vector3 to)
	{
		Vector3 zero = Vector3.zero;
		return AStarPathfindingUtils.IsVisibleOnNavMeshOptimized(ref from, to, false, null, ref zero, null);
	}

	// Token: 0x060014E0 RID: 5344 RVA: 0x00099600 File Offset: 0x00097800
	public static bool IsVisibleOnNavMeshOptimized(ref Vector3 from, Vector3 to, bool clampFromInNavMesh, NNInfo? nearestInfo, ref Vector3 endPoint, List<TriangleMeshNode> outList)
	{
		endPoint = from;
		if (null == AstarPath.active)
		{
			return false;
		}
		NNInfo value = (nearestInfo == null) ? AStarPathfindingUtils.GetNearest(from) : nearestInfo.Value;
		TriangleMeshNode triangleMeshNode = value.node as TriangleMeshNode;
		if (triangleMeshNode == null)
		{
			return false;
		}
		if (clampFromInNavMesh)
		{
			endPoint = (from = AStarPathfindingUtils.CalculatePointOnNavMeshOptimized(from, 0.1f, new NNInfo?(value)));
		}
		else if (!triangleMeshNode.ContainsPoint((Int3)from))
		{
			return false;
		}
		bool result = false;
		AstarPath.active.StartUsingTriangleScratchList();
		while (triangleMeshNode != null)
		{
			if (outList != null)
			{
				outList.Add(triangleMeshNode);
			}
			TriangleMeshNode triangleMeshNode2 = null;
			if (AStarPathfindingUtils.DoesLineExitTriangle(from, to, triangleMeshNode, ref AstarPath.active.trianglesHashSet, ref triangleMeshNode2, ref endPoint))
			{
				if (triangleMeshNode2 == null)
				{
					triangleMeshNode.CalculateTriangleHeightAtGroundPlanePosition(new Vector2(endPoint.x, endPoint.z), ref endPoint);
					result = false;
				}
			}
			else
			{
				triangleMeshNode.CalculateTriangleHeightAtGroundPlanePosition(new Vector2(to.x, to.z), ref endPoint);
				result = true;
			}
			AstarPath.active.trianglesHashSet.Add(triangleMeshNode);
			triangleMeshNode = triangleMeshNode2;
		}
		AstarPath.active.StopUsingTriangleScratchList();
		return result;
	}

	// Token: 0x060014E1 RID: 5345 RVA: 0x00099760 File Offset: 0x00097960
	public static bool HasNavMeshBeenCorrectlyAutoGenerated()
	{
		if (null != AstarPath.active && AstarPath.active.graphs.Length == 1 && AstarPath.active.graphs[0] is RecastGraph)
		{
			RecastGraph recastGraph = AstarPath.active.graphs[0] as RecastGraph;
			if (!recastGraph.generateFromInputMesh && AstarPath.active.astarData.cacheStartup && AstarPath.active.astarData.data_cachedStartup != null && AstarPath.active.astarData.data_cachedStartup.Length > 0)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060014E2 RID: 5346 RVA: 0x00099804 File Offset: 0x00097A04
	public static bool WillNavMeshBeBuiltFromInputMeshOnLevelBegin()
	{
		return null != AstarPath.active && (AstarPath.active.graphs == null || AstarPath.active.graphs.Length == 0) && !AstarPath.active.astarData.cacheStartup && (AstarPath.active.astarData.data_cachedStartup == null || AstarPath.active.astarData.data_cachedStartup.Length == 0);
	}

	// Token: 0x060014E3 RID: 5347 RVA: 0x00099884 File Offset: 0x00097A84
	public static bool CreateRecastNavMeshForInputMeshes(Transform zonesRootTransform, bool singleInput)
	{
		if (AStarPathfindingUtils.CreateMultiZoneAPPNavMesh(false, zonesRootTransform, 0f, false))
		{
			AStarPathfindingUtils.SetAPPToUseInputMesh(singleInput);
			return true;
		}
		return false;
	}

	// Token: 0x060014E4 RID: 5348 RVA: 0x000998A4 File Offset: 0x00097AA4
	public static void SetAPPToUseInputMesh(bool singleInput)
	{
		if (AstarPath.active == null)
		{
			Debug.LogError("LevelHelperEditor::SetAPPToUseInputMesh AStar object not found!");
			return;
		}
		AstarPath.active.astarData.data_cachedStartup = null;
		AstarPath.active.astarData.cacheStartup = false;
		AstarPath.active.showNavGraphs = false;
		RecastGraph recastGraph = (RecastGraph)AstarPath.active.astarData.FindGraphOfType(typeof(RecastGraph));
		if (recastGraph != null)
		{
			recastGraph.generateFromInputMesh = true;
			recastGraph.isSingleInputMesh = singleInput;
		}
	}

	// Token: 0x060014E5 RID: 5349 RVA: 0x0009992C File Offset: 0x00097B2C
	public static bool CreateSingleZoneAPPNavMesh(Transform singleZone)
	{
		if (AstarPath.active == null)
		{
			Debug.LogError("LevelHelperEditor::ExportLevel AStar object not found!");
			return false;
		}
		AstarPath.active.graphs = new NavGraph[0];
		AstarPath.active.astarData.FindGraphTypes();
		RecastGraph recastGraph = (RecastGraph)AstarPath.active.astarData.AddGraph(typeof(RecastGraph));
		Vector3 center = new Vector3(singleZone.position.x + (float)EditorVars.GridSize / 2f, 0f, singleZone.position.z + (float)EditorVars.GridSize / 2f);
		Vector3 zero = Vector3.zero;
		zero = new Vector3((float)EditorVars.GridSize * 3f, 200f, (float)EditorVars.GridSize * 3f);
		AStarPathfindingUtils.SetNavMeshDefaults(recastGraph, center, zero, true);
		recastGraph.editorTileSize = (int)((float)EditorVars.GridSize / recastGraph.cellSize);
		recastGraph.UseCenterTileOnly(true);
		AstarPath.active.astarData.data_cachedStartup = null;
		AstarPath.active.astarData.cacheStartup = false;
		recastGraph.generateFromInputMesh = false;
		AstarPath.active.showNavGraphs = true;
		LevelHelper.FusionMenuScan(false);
		recastGraph.UseCenterTileOnly(false);
		return true;
	}

	// Token: 0x060014E6 RID: 5350 RVA: 0x00099A68 File Offset: 0x00097C68
	public static bool CreateMultiZoneAPPNavMesh(bool multiTile, Transform zonesRootTransform, float navBoundsOffset, bool doScan)
	{
		if (AstarPath.active == null)
		{
			Debug.LogError("LevelHelperEditor::ExportLevel AStar object not found!");
			return false;
		}
		AstarPath.active.graphs = new NavGraph[0];
		if (zonesRootTransform == null)
		{
			Debug.LogError("LevelHelperEditor::Zones gameObject not found!");
			return false;
		}
		AstarPath.active.astarData.FindGraphTypes();
		Vector3 vector = new Vector3(float.MaxValue, -50f, float.MaxValue);
		Vector3 vector2 = new Vector3(float.MinValue, 50f, float.MinValue);
		foreach (object obj in zonesRootTransform)
		{
			Transform transform = (Transform)obj;
			float num = transform.position.x + navBoundsOffset;
			float num2 = transform.position.x + (float)EditorVars.GridSize + navBoundsOffset;
			float num3 = transform.position.z + navBoundsOffset;
			float num4 = transform.position.z + (float)EditorVars.GridSize + navBoundsOffset;
			vector.x = ((num >= vector.x) ? vector.x : num);
			vector2.x = ((num2 <= vector2.x) ? vector2.x : num2);
			vector.z = ((num3 >= vector.z) ? vector.z : num3);
			vector2.z = ((num4 <= vector2.z) ? vector2.z : num4);
		}
		Vector3 center = Vector3.Lerp(vector, vector2, 0.5f);
		Vector3 boundingBox = vector2 - vector;
		RecastGraph recastGraph = (RecastGraph)AstarPath.active.astarData.AddGraph(typeof(RecastGraph));
		AStarPathfindingUtils.SetNavMeshDefaults(recastGraph, center, boundingBox, multiTile);
		AstarPath.active.astarData.data_cachedStartup = null;
		AstarPath.active.astarData.cacheStartup = false;
		recastGraph.generateFromInputMesh = false;
		AstarPath.active.showNavGraphs = true;
		if (doScan)
		{
			LevelHelper.FusionMenuScan(true);
		}
		recastGraph.UseCenterTileOnly(false);
		return true;
	}

	// Token: 0x060014E7 RID: 5351 RVA: 0x00099CC4 File Offset: 0x00097EC4
	private static LayerMask GetNavMeshDefaultLayerMask()
	{
		return 1 << LayerMask.NameToLayer("Ground") | 1 << LayerMask.NameToLayer("Obstacle");
	}

	// Token: 0x060014E8 RID: 5352 RVA: 0x00099CF8 File Offset: 0x00097EF8
	private static void SetNavMeshDefaults(RecastGraph recastGraph, Vector3 center, Vector3 boundingBox, bool isMultiTileRequired)
	{
		recastGraph.characterRadius = 0.3f;
		recastGraph.cellSize = 0.5f;
		recastGraph.walkableClimb = 1f;
		recastGraph.maxSlope = 45f;
		recastGraph.showMeshOutline = true;
		recastGraph.contourMaxError = 1f;
		recastGraph.mask = AStarPathfindingUtils.GetNavMeshDefaultLayerMask();
		recastGraph.excludeMask = 1 << LayerMask.NameToLayer("Obstacle");
		recastGraph.forcedBoundsCenter = center;
		recastGraph.forcedBoundsSize = boundingBox;
		if (!isMultiTileRequired)
		{
			recastGraph.SetUpNavMeshToFitOnOneTile();
		}
	}

	// Token: 0x060014E9 RID: 5353 RVA: 0x00099D84 File Offset: 0x00097F84
	private static bool DoesLineExitTriangle(Vector3 from, Vector3 to, TriangleMeshNode currentTriangle, ref HashSet<TriangleMeshNode> previousTriangles, ref TriangleMeshNode nextTriangle, ref Vector3 exitPoint)
	{
		if (currentTriangle.ContainsPoint((Int3)to))
		{
			return false;
		}
		if (currentTriangle.connections != null)
		{
			for (int i = 0; i < currentTriangle.connections.Length; i++)
			{
				TriangleMeshNode triangleMeshNode = currentTriangle.connections[i] as TriangleMeshNode;
				int num = -1;
				int num2 = -1;
				if (triangleMeshNode != null && !previousTriangles.Contains(triangleMeshNode) && currentTriangle.SharedEdge(triangleMeshNode, ref num, ref num2))
				{
					bool flag = false;
					bool flag2 = true;
					exitPoint = Polygon.SegmentIntersectionPoint(from, to, (Vector3)currentTriangle.GetVertex(num), (Vector3)currentTriangle.GetVertex((num + 1) % 3), out flag);
					int num3 = currentTriangle.GetVertexIndex(0) >> 12 & 524287;
					int num4 = triangleMeshNode.GetVertexIndex(0) >> 12 & 524287;
					if (num3 != num4)
					{
						exitPoint = Polygon.SegmentIntersectionPoint(from, to, (Vector3)triangleMeshNode.GetVertex(num2), (Vector3)triangleMeshNode.GetVertex((num2 + 1) % 3), out flag2);
					}
					if (flag && flag2)
					{
						nextTriangle = triangleMeshNode;
						return true;
					}
				}
			}
		}
		Vector3 start = (Vector3)currentTriangle.GetVertex(0);
		float num5 = -1f;
		for (int j = 1; j <= 3; j++)
		{
			Vector3 vector = (Vector3)currentTriangle.GetVertex(j % 3);
			bool flag3 = false;
			Vector3 vector2 = Polygon.SegmentIntersectionPoint(from, to, start, vector, out flag3);
			if (flag3)
			{
				float sqrMagnitude = (vector2 - from).sqrMagnitude;
				if (sqrMagnitude > num5)
				{
					num5 = sqrMagnitude;
					exitPoint = vector2;
				}
			}
			start = vector;
		}
		return num5 > 0f;
	}

	// Token: 0x060014EA RID: 5354 RVA: 0x00099F2C File Offset: 0x0009812C
	public static NNInfo GetNearest(Vector3 pos)
	{
		if (AStarPathfindingUtils._constraint == null)
		{
			AStarPathfindingUtils._constraint = NNConstraint.None;
			AStarPathfindingUtils._constraint.distanceXZ = true;
		}
		return AstarPath.active.GetNearest(pos, AStarPathfindingUtils._constraint);
	}

	// Token: 0x060014EB RID: 5355 RVA: 0x00099F60 File Offset: 0x00098160
	public static bool CanPathBetween(Vector3 start, Vector3 dest)
	{
		NNInfo nearest = AStarPathfindingUtils.GetNearest(start);
		NNInfo nearest2 = AStarPathfindingUtils.GetNearest(dest);
		return nearest.node != null && nearest2.node != null && nearest.node.Area == nearest2.node.Area && AStarPathfindingUtils.IsPointOnNavMeshOptimized(start, new NNInfo?(nearest)) && AStarPathfindingUtils.IsPointOnNavMeshOptimized(dest, new NNInfo?(nearest2));
	}

	// Token: 0x060014EC RID: 5356 RVA: 0x00099FD0 File Offset: 0x000981D0
	private static bool CalculateNavMeshQueryParams(ref Vector3 from, Vector3 to, ref Vector3 fromNodePos, ref List<ObstacleVertex> obstacles, bool clampFromInNavMesh, Simulator sim)
	{
		if (null == AstarPath.active)
		{
			return false;
		}
		AStarPathfindingUtils.CreateAllPointsList();
		AStarPathfindingUtils._allPoints.Clear();
		AStarPathfindingUtils._allPoints.Add(from);
		AStarPathfindingUtils._allPoints.Add(to);
		NNInfo nearest = AStarPathfindingUtils.GetNearest(from);
		if (nearest.node == null)
		{
			return false;
		}
		fromNodePos = (Vector3)nearest.node.position;
		AStarPathfindingUtils._allPoints.Add(fromNodePos);
		Bounds bounds = GameUtils.CalculateBounds(AStarPathfindingUtils._allPoints);
		sim.GetStaticAndDynamicObstacles(obstacles, bounds.center, (bounds.max - bounds.center).sqrMagnitude + 0.1f);
		if (clampFromInNavMesh)
		{
			from = AStarPathfindingUtils.CalculatePointOnNavMesh(from, sim, 0.1f, new NNInfo?(nearest), obstacles);
		}
		return true;
	}

	// Token: 0x060014ED RID: 5357 RVA: 0x0009A0C0 File Offset: 0x000982C0
	private static Vector3 GetNodeCenterPoint(TriangleMeshNode node)
	{
		Vector3 a = (Vector3)node.GetVertex(0) + (Vector3)node.GetVertex(1) + (Vector3)node.GetVertex(2);
		return a / 3f;
	}

	// Token: 0x060014EE RID: 5358 RVA: 0x0009A10C File Offset: 0x0009830C
	private static Vector3 RandomPointInTrangle(Vector3 v0, Vector3 v1, Vector3 v2)
	{
		v1 -= v0;
		v2 -= v0;
		float value = UnityEngine.Random.value;
		float value2 = UnityEngine.Random.value;
		return value * v1 + (1f - value) * value2 * v2 + v0;
	}

	// Token: 0x060014EF RID: 5359 RVA: 0x0009A158 File Offset: 0x00098358
	private static bool SphereXZTriangleIntersect(Vector3 origin, float radius, Vector3 a, Vector3 b, Vector3 c)
	{
		return AStarPathfindingUtils.IsPointInCircle(a, origin, radius) || AStarPathfindingUtils.IsPointInCircle(b, origin, radius) || AStarPathfindingUtils.IsPointInCircle(c, origin, radius) || AStarPathfindingUtils.IsPointInCircle(AStarPathfindingUtils.ClosestPointOnSegment(origin, a, b), origin, radius) || AStarPathfindingUtils.IsPointInCircle(AStarPathfindingUtils.ClosestPointOnSegment(origin, b, c), origin, radius) || AStarPathfindingUtils.IsPointInCircle(AStarPathfindingUtils.ClosestPointOnSegment(origin, a, c), origin, radius) || MeshUtils.IsPointInsideTriangle(origin, a, b, c);
	}

	// Token: 0x060014F0 RID: 5360 RVA: 0x0009A1E4 File Offset: 0x000983E4
	private static bool IsPointInCircle(Vector3 point, Vector3 origin, float radius)
	{
		return (origin - point).sqrMagnitude <= radius * radius;
	}

	// Token: 0x060014F1 RID: 5361 RVA: 0x0009A208 File Offset: 0x00098408
	private static Vector3 ClosestPointOnSegment(Vector3 p, Vector3 segStart, Vector3 segEnd)
	{
		Vector3 vector = segEnd - segStart;
		float num = Vector3.Dot(p - segStart, vector) / Vector3.Dot(vector, vector);
		if (num < 0f)
		{
			num = 0f;
		}
		if (num > 1f)
		{
			num = 1f;
		}
		return Vector3.Lerp(segStart, segEnd, num);
	}

	// Token: 0x040011A6 RID: 4518
	public const float NavMeshCharacterRadius = 0.3f;

	// Token: 0x040011A7 RID: 4519
	private static List<Vector3> _allPoints;

	// Token: 0x040011A8 RID: 4520
	private static NNConstraint _constraint;

	// Token: 0x0200028A RID: 650
	public class NavMeshQueryInput
	{
		// Token: 0x060014F2 RID: 5362 RVA: 0x0009A260 File Offset: 0x00098460
		public NavMeshQueryInput(Vector3 from, Vector3 to)
		{
			this.Reset(from, to);
		}

		// Token: 0x060014F3 RID: 5363 RVA: 0x0009A270 File Offset: 0x00098470
		public NavMeshQueryInput()
		{
		}

		// Token: 0x060014F4 RID: 5364 RVA: 0x0009A278 File Offset: 0x00098478
		public void Reset(Vector3 from, Vector3 to)
		{
			this.from = from;
			this.to = to;
			this.clampFromInNavMesh = false;
			this.fromInfo.node = null;
			this.fromInfo.constrainedNode = null;
			this.isInputValid = false;
		}

		// Token: 0x040011A9 RID: 4521
		public Vector3 from;

		// Token: 0x040011AA RID: 4522
		public Vector3 to;

		// Token: 0x040011AB RID: 4523
		public bool clampFromInNavMesh;

		// Token: 0x040011AC RID: 4524
		public Vector3 fromNodePos;

		// Token: 0x040011AD RID: 4525
		public NNInfo fromInfo;

		// Token: 0x040011AE RID: 4526
		public bool isInputValid;
	}
}
