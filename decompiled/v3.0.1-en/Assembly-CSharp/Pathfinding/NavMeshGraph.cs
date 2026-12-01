using System;
using System.Collections.Generic;
using System.IO;
using Pathfinding.Serialization;
using Pathfinding.Serialization.JsonFx;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x0200006A RID: 106
	[JsonOptIn]
	[Serializable]
	public class NavMeshGraph : NavGraph, IUpdatableGraph, IRaycastableGraph, INavmesh, INavmeshHolder, IFunnelGraph
	{
		// Token: 0x0600040B RID: 1035 RVA: 0x000204CC File Offset: 0x0001E6CC
		public override void CreateNodes(int number)
		{
			TriangleMeshNode[] array = new TriangleMeshNode[number];
			for (int i = 0; i < number; i++)
			{
				array[i] = new TriangleMeshNode(this.active);
				array[i].Penalty = this.initialPenalty;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x0600040C RID: 1036 RVA: 0x00020510 File Offset: 0x0001E710
		public TriangleMeshNode[] TriNodes
		{
			get
			{
				return this.nodes;
			}
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x00020518 File Offset: 0x0001E718
		public override void GetNodes(GraphNodeDelegateCancelable del)
		{
			if (this.nodes == null)
			{
				return;
			}
			int num = 0;
			while (num < this.nodes.Length && del(this.nodes[num]))
			{
				num++;
			}
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x00020560 File Offset: 0x0001E760
		public override void OnDestroy()
		{
			base.OnDestroy();
			TriangleMeshNode.SetNavmeshHolder(this.active.astarData.GetGraphIndex(this), null);
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x00020580 File Offset: 0x0001E780
		public Int3 GetVertex(int index)
		{
			return this.vertices[index];
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x00020594 File Offset: 0x0001E794
		public int GetVertexArrayIndex(int index)
		{
			return index;
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x00020598 File Offset: 0x0001E798
		public void GetTileCoordinates(int tileIndex, out int x, out int z)
		{
			x = (z = 0);
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000412 RID: 1042 RVA: 0x000205B0 File Offset: 0x0001E7B0
		// (set) Token: 0x06000413 RID: 1043 RVA: 0x000205B8 File Offset: 0x0001E7B8
		public BBTree bbTree
		{
			get
			{
				return this._bbTree;
			}
			set
			{
				this._bbTree = value;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000414 RID: 1044 RVA: 0x000205C4 File Offset: 0x0001E7C4
		// (set) Token: 0x06000415 RID: 1045 RVA: 0x000205CC File Offset: 0x0001E7CC
		public Int3[] vertices
		{
			get
			{
				return this._vertices;
			}
			set
			{
				this._vertices = value;
			}
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x000205D8 File Offset: 0x0001E7D8
		public void GenerateMatrix()
		{
			base.SetMatrix(Matrix4x4.TRS(this.offset, Quaternion.Euler(this.rotation), new Vector3(this.scale, this.scale, this.scale)));
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x00020610 File Offset: 0x0001E810
		public override void RelocateNodes(Matrix4x4 oldMatrix, Matrix4x4 newMatrix)
		{
			if (this.vertices == null || this.vertices.Length == 0 || this.originalVertices == null || this.originalVertices.Length != this.vertices.Length)
			{
				return;
			}
			for (int i = 0; i < this._vertices.Length; i++)
			{
				this._vertices[i] = (Int3)newMatrix.MultiplyPoint3x4(this.originalVertices[i]);
			}
			for (int j = 0; j < this.nodes.Length; j++)
			{
				TriangleMeshNode triangleMeshNode = this.nodes[j];
				triangleMeshNode.UpdatePositionFromVertices();
				if (triangleMeshNode.connections != null)
				{
					for (int k = 0; k < triangleMeshNode.connections.Length; k++)
					{
						triangleMeshNode.connectionCosts[k] = (uint)(triangleMeshNode.position - triangleMeshNode.connections[k].position).costMagnitude;
					}
				}
			}
			base.SetMatrix(newMatrix);
			this.bbTree = new BBTree(this);
			for (int l = 0; l < this.nodes.Length; l++)
			{
				this.bbTree.Insert(this.nodes[l]);
			}
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x00020758 File Offset: 0x0001E958
		public static NNInfo GetNearest(NavMeshGraph graph, GraphNode[] nodes, Vector3 position, NNConstraint constraint, bool accurateNearestNode)
		{
			if (nodes == null || nodes.Length == 0)
			{
				Debug.LogError("NavGraph hasn't been generated yet or does not contain any nodes");
				return default(NNInfo);
			}
			if (constraint == null)
			{
				constraint = NNConstraint.None;
			}
			Int3[] vertices = graph.vertices;
			if (graph.bbTree == null)
			{
				return NavMeshGraph.GetNearestForce(graph, graph, position, constraint, accurateNearestNode);
			}
			float num = (graph.bbTree.root.rect.width + graph.bbTree.root.rect.height) * 0.5f * 0.02f;
			NNInfo result = graph.bbTree.QueryCircle(position, num, constraint);
			if (result.node == null)
			{
				for (int i = 1; i <= 8; i++)
				{
					result = graph.bbTree.QueryCircle(position, (float)(i * i) * num, constraint);
					if (result.node != null || (float)((i - 1) * (i - 1)) * num > AstarPath.active.maxNearestNodeDistance * 2f)
					{
						break;
					}
				}
			}
			if (result.node != null)
			{
				result.clampedPosition = NavMeshGraph.ClosestPointOnNode(result.node as TriangleMeshNode, vertices, position);
			}
			if (result.constrainedNode != null)
			{
				if (constraint.constrainDistance && ((Vector3)result.constrainedNode.position - position).sqrMagnitude > AstarPath.active.maxNearestNodeDistanceSqr)
				{
					result.constrainedNode = null;
				}
				else
				{
					result.constClampedPosition = NavMeshGraph.ClosestPointOnNode(result.constrainedNode as TriangleMeshNode, vertices, position);
				}
			}
			return result;
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x000208F0 File Offset: 0x0001EAF0
		public override NNInfo GetNearest(Vector3 position, NNConstraint constraint, GraphNode hint)
		{
			return NavMeshGraph.GetNearest(this, this.nodes, position, constraint, this.accurateNearestNode);
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x00020908 File Offset: 0x0001EB08
		public override NNInfo GetNearestForce(Vector3 position, NNConstraint constraint)
		{
			return NavMeshGraph.GetNearestForce(this, this, position, constraint, this.accurateNearestNode);
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x0002091C File Offset: 0x0001EB1C
		public static NNInfo GetNearestForce(NavGraph graph, INavmeshHolder navmesh, Vector3 position, NNConstraint constraint, bool accurateNearestNode)
		{
			NNInfo nearestForceBoth = NavMeshGraph.GetNearestForceBoth(graph, navmesh, position, constraint, accurateNearestNode);
			nearestForceBoth.node = nearestForceBoth.constrainedNode;
			nearestForceBoth.clampedPosition = nearestForceBoth.constClampedPosition;
			return nearestForceBoth;
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x00020954 File Offset: 0x0001EB54
		public static NNInfo GetNearestForceBoth(NavGraph graph, INavmeshHolder navmesh, Vector3 position, NNConstraint constraint, bool accurateNearestNode)
		{
			Int3 pos = (Int3)position;
			float minDist = -1f;
			GraphNode minNode = null;
			float minConstDist = -1f;
			GraphNode minConstNode = null;
			float maxDistSqr = (!constraint.constrainDistance) ? float.PositiveInfinity : AstarPath.active.maxNearestNodeDistanceSqr;
			GraphNodeDelegateCancelable del = delegate(GraphNode _node)
			{
				TriangleMeshNode triangleMeshNode3 = _node as TriangleMeshNode;
				if (accurateNearestNode)
				{
					Vector3 b = triangleMeshNode3.ClosestPointOnNode(position);
					float sqrMagnitude = ((Vector3)pos - b).sqrMagnitude;
					if (minNode == null || sqrMagnitude < minDist)
					{
						minDist = sqrMagnitude;
						minNode = triangleMeshNode3;
					}
					if (sqrMagnitude < maxDistSqr && constraint.Suitable(triangleMeshNode3) && (minConstNode == null || sqrMagnitude < minConstDist))
					{
						minConstDist = sqrMagnitude;
						minConstNode = triangleMeshNode3;
					}
				}
				else if (!triangleMeshNode3.ContainsPoint((Int3)position))
				{
					float sqrMagnitude2 = (triangleMeshNode3.position - pos).sqrMagnitude;
					if (minNode == null || sqrMagnitude2 < minDist)
					{
						minDist = sqrMagnitude2;
						minNode = triangleMeshNode3;
					}
					if (sqrMagnitude2 < maxDistSqr && constraint.Suitable(triangleMeshNode3) && (minConstNode == null || sqrMagnitude2 < minConstDist))
					{
						minConstDist = sqrMagnitude2;
						minConstNode = triangleMeshNode3;
					}
				}
				else
				{
					int num = AstarMath.Abs(triangleMeshNode3.position.y - pos.y);
					if (minNode == null || (float)num < minDist)
					{
						minDist = (float)num;
						minNode = triangleMeshNode3;
					}
					if ((float)num < maxDistSqr && constraint.Suitable(triangleMeshNode3) && (minConstNode == null || (float)num < minConstDist))
					{
						minConstDist = (float)num;
						minConstNode = triangleMeshNode3;
					}
				}
				return true;
			};
			graph.GetNodes(del);
			NNInfo result = new NNInfo(minNode);
			if (result.node != null)
			{
				TriangleMeshNode triangleMeshNode = result.node as TriangleMeshNode;
				Vector3 clampedPosition = triangleMeshNode.ClosestPointOnNode(position);
				result.clampedPosition = clampedPosition;
			}
			result.constrainedNode = minConstNode;
			if (result.constrainedNode != null)
			{
				TriangleMeshNode triangleMeshNode2 = result.constrainedNode as TriangleMeshNode;
				Vector3 constClampedPosition = triangleMeshNode2.ClosestPointOnNode(position);
				result.constClampedPosition = constClampedPosition;
			}
			return result;
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x00020A7C File Offset: 0x0001EC7C
		public void BuildFunnelCorridor(List<GraphNode> path, int startIndex, int endIndex, List<Vector3> left, List<Vector3> right)
		{
			NavMeshGraph.BuildFunnelCorridor(this, path, startIndex, endIndex, left, right);
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x00020A8C File Offset: 0x0001EC8C
		public static void BuildFunnelCorridor(INavmesh graph, List<GraphNode> path, int startIndex, int endIndex, List<Vector3> left, List<Vector3> right)
		{
			if (graph == null)
			{
				Debug.LogError("Couldn't cast graph to the appropriate type (graph isn't a Navmesh type graph, it doesn't implement the INavmesh interface)");
				return;
			}
			for (int i = startIndex; i < endIndex; i++)
			{
				TriangleMeshNode triangleMeshNode = path[i] as TriangleMeshNode;
				TriangleMeshNode triangleMeshNode2 = path[i + 1] as TriangleMeshNode;
				bool flag = true;
				int j;
				for (j = 0; j < 3; j++)
				{
					for (int k = 0; k < 3; k++)
					{
						if (triangleMeshNode.GetVertexIndex(j) == triangleMeshNode2.GetVertexIndex((k + 1) % 3) && triangleMeshNode.GetVertexIndex((j + 1) % 3) == triangleMeshNode2.GetVertexIndex(k))
						{
							flag = false;
							break;
						}
					}
					if (!flag)
					{
						break;
					}
				}
				if (j == 3)
				{
					left.Add((Vector3)triangleMeshNode.position);
					right.Add((Vector3)triangleMeshNode.position);
					left.Add((Vector3)triangleMeshNode2.position);
					right.Add((Vector3)triangleMeshNode2.position);
				}
				else
				{
					left.Add((Vector3)triangleMeshNode.GetVertex(j));
					right.Add((Vector3)triangleMeshNode.GetVertex((j + 1) % 3));
				}
			}
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x00020BC8 File Offset: 0x0001EDC8
		public void AddPortal(GraphNode n1, GraphNode n2, List<Vector3> left, List<Vector3> right)
		{
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x00020BCC File Offset: 0x0001EDCC
		public bool Linecast(Vector3 origin, Vector3 end)
		{
			return this.Linecast(origin, end, base.GetNearest(origin, NNConstraint.None).node);
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x00020BF8 File Offset: 0x0001EDF8
		public bool Linecast(Vector3 origin, Vector3 end, GraphNode hint, out GraphHitInfo hit)
		{
			return NavMeshGraph.Linecast(this, origin, end, hint, out hit, null);
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x00020C08 File Offset: 0x0001EE08
		public bool Linecast(Vector3 origin, Vector3 end, GraphNode hint)
		{
			GraphHitInfo graphHitInfo;
			return NavMeshGraph.Linecast(this, origin, end, hint, out graphHitInfo, null);
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x00020C24 File Offset: 0x0001EE24
		public bool Linecast(Vector3 origin, Vector3 end, GraphNode hint, out GraphHitInfo hit, List<GraphNode> trace)
		{
			return NavMeshGraph.Linecast(this, origin, end, hint, out hit, trace);
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x00020C34 File Offset: 0x0001EE34
		public static bool Linecast(INavmesh graph, Vector3 tmp_origin, Vector3 tmp_end, GraphNode hint, out GraphHitInfo hit)
		{
			return NavMeshGraph.Linecast(graph, tmp_origin, tmp_end, hint, out hit, null);
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x00020C44 File Offset: 0x0001EE44
		public static bool Linecast(INavmesh graph, Vector3 tmp_origin, Vector3 tmp_end, GraphNode hint, out GraphHitInfo hit, List<GraphNode> trace)
		{
			Int3 @int = (Int3)tmp_end;
			Int3 int2 = (Int3)tmp_origin;
			hit = default(GraphHitInfo);
			if (float.IsNaN(tmp_origin.x + tmp_origin.y + tmp_origin.z))
			{
				throw new ArgumentException("origin is NaN");
			}
			if (float.IsNaN(tmp_end.x + tmp_end.y + tmp_end.z))
			{
				throw new ArgumentException("end is NaN");
			}
			TriangleMeshNode triangleMeshNode = hint as TriangleMeshNode;
			if (triangleMeshNode == null)
			{
				triangleMeshNode = ((graph as NavGraph).GetNearest(tmp_origin, NNConstraint.None).node as TriangleMeshNode);
				if (triangleMeshNode == null)
				{
					Debug.LogError("Could not find a valid node to start from");
					hit.point = tmp_origin;
					return true;
				}
			}
			if (int2 == @int)
			{
				hit.node = triangleMeshNode;
				return false;
			}
			hit.origin = triangleMeshNode.ClosestPointOnNode((Vector3)int2);
			int2 = (Int3)hit.origin;
			if (!triangleMeshNode.Walkable)
			{
				hit.point = (Vector3)int2;
				hit.tangentOrigin = (Vector3)int2;
				return true;
			}
			List<Vector3> list = ListPool<Vector3>.Claim();
			List<Vector3> list2 = ListPool<Vector3>.Claim();
			HashSet<GraphNode> hashSet = new HashSet<GraphNode>();
			while (!hashSet.Contains(triangleMeshNode))
			{
				hashSet.Add(triangleMeshNode);
				TriangleMeshNode triangleMeshNode2 = null;
				if (trace != null)
				{
					trace.Add(triangleMeshNode);
				}
				if (triangleMeshNode.ContainsPoint(@int))
				{
					ListPool<Vector3>.Release(list);
					ListPool<Vector3>.Release(list2);
					return false;
				}
				for (int i = 0; i < triangleMeshNode.connections.Length; i++)
				{
					if (triangleMeshNode.connections[i].GraphIndex == triangleMeshNode.GraphIndex)
					{
						list.Clear();
						list2.Clear();
						if (triangleMeshNode.GetPortal(triangleMeshNode.connections[i], list, list2, false))
						{
							if (list.Count != 0 && list2.Count != 0)
							{
								Vector3 vector = list[0];
								Vector3 vector2 = list2[0];
								if (Polygon.LeftNotColinear(vector, vector2, hit.origin) || !Polygon.LeftNotColinear(vector, vector2, tmp_end))
								{
									float num;
									float num2;
									if (Polygon.IntersectionFactor(vector, vector2, hit.origin, tmp_end, out num, out num2))
									{
										if (num2 >= -0.001f)
										{
											if (num >= -0.001f && num <= 1f)
											{
												triangleMeshNode2 = (triangleMeshNode.connections[i] as TriangleMeshNode);
												break;
											}
										}
									}
								}
							}
						}
					}
				}
				if (triangleMeshNode2 == null)
				{
					int vertexCount = triangleMeshNode.GetVertexCount();
					for (int j = 0; j < vertexCount; j++)
					{
						Vector3 vector3 = (Vector3)triangleMeshNode.GetVertex(j);
						Vector3 vector4 = (Vector3)triangleMeshNode.GetVertex((j + 1) % vertexCount);
						if (Polygon.LeftNotColinear(vector3, vector4, hit.origin) || !Polygon.LeftNotColinear(vector3, vector4, tmp_end))
						{
							float num3;
							float num4;
							if (Polygon.IntersectionFactor(vector3, vector4, hit.origin, tmp_end, out num3, out num4))
							{
								if (num4 >= -0.001f)
								{
									if (num3 >= -0.001f && num3 <= 1f)
									{
										Vector3 point = vector3 + (vector4 - vector3) * num3;
										hit.point = point;
										hit.node = triangleMeshNode;
										hit.tangent = vector4 - vector3;
										hit.tangentOrigin = vector3;
										ListPool<Vector3>.Release(list);
										ListPool<Vector3>.Release(list2);
										return true;
									}
								}
							}
						}
					}
					Debug.LogWarning("Linecast failing because point not inside node, and line does not hit any edges of it");
					ListPool<Vector3>.Release(list);
					ListPool<Vector3>.Release(list2);
					return false;
				}
				triangleMeshNode = triangleMeshNode2;
			}
			Debug.LogError(string.Concat(new object[]
			{
				"NavMeshGenerator.Linecast() : Badly formed nav mesh causing a potential infinate loop. Cast from ",
				tmp_origin,
				", to ",
				tmp_end
			}));
			return false;
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x0002102C File Offset: 0x0001F22C
		public GraphUpdateThreading CanUpdateAsync(GraphUpdateObject o)
		{
			return GraphUpdateThreading.UnityThread;
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x00021030 File Offset: 0x0001F230
		public void UpdateAreaInit(GraphUpdateObject o)
		{
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x00021034 File Offset: 0x0001F234
		public void UpdateArea(GraphUpdateObject o)
		{
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x00021038 File Offset: 0x0001F238
		public static void UpdateArea(GraphUpdateObject o, INavmesh graph)
		{
			Bounds bounds = o.bounds;
			Rect r = Rect.MinMaxRect(bounds.min.x, bounds.min.z, bounds.max.x, bounds.max.z);
			IntRect r2 = new IntRect(Mathf.FloorToInt(bounds.min.x * 1000f), Mathf.FloorToInt(bounds.min.z * 1000f), Mathf.FloorToInt(bounds.max.x * 1000f), Mathf.FloorToInt(bounds.max.z * 1000f));
			Int3 a = new Int3(r2.xmin, 0, r2.ymin);
			Int3 b = new Int3(r2.xmin, 0, r2.ymax);
			Int3 c = new Int3(r2.xmax, 0, r2.ymin);
			Int3 d = new Int3(r2.xmax, 0, r2.ymax);
			Int3 ia = a;
			Int3 ib = b;
			Int3 ic = c;
			Int3 id = d;
			graph.GetNodes(delegate(GraphNode _node)
			{
				TriangleMeshNode triangleMeshNode = _node as TriangleMeshNode;
				bool flag = false;
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				for (int i = 0; i < 3; i++)
				{
					Int3 vertex = triangleMeshNode.GetVertex(i);
					Vector3 vector = (Vector3)vertex;
					if (r2.Contains(vertex.x, vertex.z))
					{
						flag = true;
						break;
					}
					if (vector.x < r.xMin)
					{
						num++;
					}
					if (vector.x > r.xMax)
					{
						num2++;
					}
					if (vector.z < r.yMin)
					{
						num3++;
					}
					if (vector.z > r.yMax)
					{
						num4++;
					}
				}
				if (!flag && (num == 3 || num2 == 3 || num3 == 3 || num4 == 3))
				{
					return true;
				}
				for (int j = 0; j < 3; j++)
				{
					int i2 = (j <= 1) ? (j + 1) : 0;
					Int3 vertex2 = triangleMeshNode.GetVertex(j);
					Int3 vertex3 = triangleMeshNode.GetVertex(i2);
					if (Polygon.Intersects(a, b, vertex2, vertex3))
					{
						flag = true;
						break;
					}
					if (Polygon.Intersects(a, c, vertex2, vertex3))
					{
						flag = true;
						break;
					}
					if (Polygon.Intersects(c, d, vertex2, vertex3))
					{
						flag = true;
						break;
					}
					if (Polygon.Intersects(d, b, vertex2, vertex3))
					{
						flag = true;
						break;
					}
				}
				if (triangleMeshNode.ContainsPoint(ia) || triangleMeshNode.ContainsPoint(ib) || triangleMeshNode.ContainsPoint(ic) || triangleMeshNode.ContainsPoint(id))
				{
					flag = true;
				}
				if (!flag)
				{
					return true;
				}
				o.WillUpdateNode(triangleMeshNode);
				o.Apply(triangleMeshNode);
				return true;
			});
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x000211E8 File Offset: 0x0001F3E8
		public static Vector3 ClosestPointOnNode(TriangleMeshNode node, Int3[] vertices, Vector3 pos)
		{
			return Polygon.ClosestPointOnTriangle((Vector3)vertices[node.v0], (Vector3)vertices[node.v1], (Vector3)vertices[node.v2], pos);
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x00021240 File Offset: 0x0001F440
		public bool ContainsPoint(TriangleMeshNode node, Vector3 pos)
		{
			return Polygon.IsClockwise((Vector3)this.vertices[node.v0], (Vector3)this.vertices[node.v1], pos) && Polygon.IsClockwise((Vector3)this.vertices[node.v1], (Vector3)this.vertices[node.v2], pos) && Polygon.IsClockwise((Vector3)this.vertices[node.v2], (Vector3)this.vertices[node.v0], pos);
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x00021314 File Offset: 0x0001F514
		public static bool ContainsPoint(TriangleMeshNode node, Vector3 pos, Int3[] vertices)
		{
			if (!Polygon.IsClockwiseMargin((Vector3)vertices[node.v0], (Vector3)vertices[node.v1], (Vector3)vertices[node.v2]))
			{
				Debug.LogError("Noes!");
			}
			return Polygon.IsClockwiseMargin((Vector3)vertices[node.v0], (Vector3)vertices[node.v1], pos) && Polygon.IsClockwiseMargin((Vector3)vertices[node.v1], (Vector3)vertices[node.v2], pos) && Polygon.IsClockwiseMargin((Vector3)vertices[node.v2], (Vector3)vertices[node.v0], pos);
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x00021420 File Offset: 0x0001F620
		public void ScanInternal(string objMeshPath)
		{
			Mesh x = ObjImporter.ImportFile(objMeshPath);
			if (x == null)
			{
				Debug.LogError("Couldn't read .obj file at '" + objMeshPath + "'");
				return;
			}
			this.sourceMesh = x;
			base.ScanInternal();
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x00021464 File Offset: 0x0001F664
		public override void ScanInternal(OnScanStatus statusCallback)
		{
			if (this.sourceMesh == null)
			{
				return;
			}
			this.GenerateMatrix();
			Vector3[] vertices = this.sourceMesh.vertices;
			this.triangles = this.sourceMesh.triangles;
			TriangleMeshNode.SetNavmeshHolder(this.active.astarData.GetGraphIndex(this), this);
			this.GenerateNodes(vertices, this.triangles, out this.originalVertices, out this._vertices);
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x000214D8 File Offset: 0x0001F6D8
		public void GenerateNodes(Vector3[] vectorVertices, int[] triangles, out Vector3[] originalVertices, out Int3[] vertices)
		{
			if (vectorVertices.Length == 0 || triangles.Length == 0)
			{
				originalVertices = vectorVertices;
				vertices = new Int3[0];
				this.nodes = new TriangleMeshNode[0];
				return;
			}
			vertices = new Int3[vectorVertices.Length];
			int num = 0;
			for (int i = 0; i < vertices.Length; i++)
			{
				vertices[i] = (Int3)this.matrix.MultiplyPoint3x4(vectorVertices[i]);
			}
			Dictionary<Int3, int> dictionary = new Dictionary<Int3, int>();
			int[] array = new int[vertices.Length];
			for (int j = 0; j < vertices.Length - 1; j++)
			{
				if (!dictionary.ContainsKey(vertices[j]))
				{
					array[num] = j;
					dictionary.Add(vertices[j], num);
					num++;
				}
			}
			array[num] = vertices.Length - 1;
			if (!dictionary.ContainsKey(vertices[array[num]]))
			{
				dictionary.Add(vertices[array[num]], num);
				num++;
			}
			for (int k = 0; k < triangles.Length; k++)
			{
				Int3 key = vertices[triangles[k]];
				triangles[k] = dictionary[key];
			}
			Int3[] array2 = vertices;
			vertices = new Int3[num];
			originalVertices = new Vector3[num];
			for (int l = 0; l < num; l++)
			{
				vertices[l] = array2[array[l]];
				originalVertices[l] = vectorVertices[array[l]];
			}
			this.nodes = new TriangleMeshNode[triangles.Length / 3];
			for (int m = 0; m < this.nodes.Length; m++)
			{
				this.nodes[m] = new TriangleMeshNode(this.active);
				TriangleMeshNode triangleMeshNode = this.nodes[m];
				triangleMeshNode.Penalty = this.initialPenalty;
				triangleMeshNode.Walkable = true;
				triangleMeshNode.v0 = triangles[m * 3];
				triangleMeshNode.v1 = triangles[m * 3 + 1];
				triangleMeshNode.v2 = triangles[m * 3 + 2];
				if (!Polygon.IsClockwise(vertices[triangleMeshNode.v0], vertices[triangleMeshNode.v1], vertices[triangleMeshNode.v2]))
				{
					int v = triangleMeshNode.v0;
					triangleMeshNode.v0 = triangleMeshNode.v2;
					triangleMeshNode.v2 = v;
				}
				if (Polygon.IsColinear(vertices[triangleMeshNode.v0], vertices[triangleMeshNode.v1], vertices[triangleMeshNode.v2]))
				{
					Debug.DrawLine((Vector3)vertices[triangleMeshNode.v0], (Vector3)vertices[triangleMeshNode.v1], Color.red);
					Debug.DrawLine((Vector3)vertices[triangleMeshNode.v1], (Vector3)vertices[triangleMeshNode.v2], Color.red);
					Debug.DrawLine((Vector3)vertices[triangleMeshNode.v2], (Vector3)vertices[triangleMeshNode.v0], Color.red);
				}
				triangleMeshNode.UpdatePositionFromVertices();
			}
			List<MeshNode> list = new List<MeshNode>();
			List<uint> list2 = new List<uint>();
			int num2 = 0;
			for (int n = 0; n < triangles.Length; n += 3)
			{
				list.Clear();
				list2.Clear();
				TriangleMeshNode triangleMeshNode2 = this.nodes[n / 3];
				for (int num3 = 0; num3 < triangles.Length; num3 += 3)
				{
					if (num3 != n)
					{
						int num4 = 0;
						if (triangles[num3] == triangles[n])
						{
							num4++;
						}
						if (triangles[num3 + 1] == triangles[n])
						{
							num4++;
						}
						if (triangles[num3 + 2] == triangles[n])
						{
							num4++;
						}
						if (triangles[num3] == triangles[n + 1])
						{
							num4++;
						}
						if (triangles[num3 + 1] == triangles[n + 1])
						{
							num4++;
						}
						if (triangles[num3 + 2] == triangles[n + 1])
						{
							num4++;
						}
						if (triangles[num3] == triangles[n + 2])
						{
							num4++;
						}
						if (triangles[num3 + 1] == triangles[n + 2])
						{
							num4++;
						}
						if (triangles[num3 + 2] == triangles[n + 2])
						{
							num4++;
						}
						if (num4 >= 3)
						{
							num2++;
							Debug.DrawLine((Vector3)vertices[triangles[num3]], (Vector3)vertices[triangles[num3 + 1]], Color.red);
							Debug.DrawLine((Vector3)vertices[triangles[num3]], (Vector3)vertices[triangles[num3 + 2]], Color.red);
							Debug.DrawLine((Vector3)vertices[triangles[num3 + 2]], (Vector3)vertices[triangles[num3 + 1]], Color.red);
						}
						if (num4 == 2)
						{
							GraphNode graphNode = this.nodes[num3 / 3];
							list.Add(graphNode as MeshNode);
							list2.Add((uint)(triangleMeshNode2.position - graphNode.position).costMagnitude);
						}
					}
				}
				triangleMeshNode2.connections = list.ToArray();
				triangleMeshNode2.connectionCosts = list2.ToArray();
			}
			if (num2 > 0)
			{
				Debug.LogError("One or more triangles are identical to other triangles, this is not a good thing to have in a navmesh\nIncreasing the scale of the mesh might help\nNumber of triangles with error: " + num2 + "\n");
			}
			NavMeshGraph.RebuildBBTree(this);
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x00021B08 File Offset: 0x0001FD08
		public static void RebuildBBTree(NavMeshGraph graph)
		{
			BBTree bbtree = new BBTree(graph);
			TriangleMeshNode[] triNodes = graph.TriNodes;
			for (int i = triNodes.Length - 1; i >= 0; i--)
			{
				bbtree.Insert(triNodes[i]);
			}
			graph.bbTree = bbtree;
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x00021B4C File Offset: 0x0001FD4C
		public void PostProcess()
		{
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x00021B50 File Offset: 0x0001FD50
		public void Sort(Vector3[] a)
		{
			bool flag = true;
			while (flag)
			{
				flag = false;
				for (int i = 0; i < a.Length - 1; i++)
				{
					if (a[i].x > a[i + 1].x || (a[i].x == a[i + 1].x && (a[i].y > a[i + 1].y || (a[i].y == a[i + 1].y && a[i].z > a[i + 1].z))))
					{
						Vector3 vector = a[i];
						a[i] = a[i + 1];
						a[i + 1] = vector;
						flag = true;
					}
				}
			}
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x00021C58 File Offset: 0x0001FE58
		public override void OnDrawGizmos(bool drawNodes)
		{
			if (!drawNodes)
			{
				return;
			}
			Matrix4x4 matrix = this.matrix;
			this.GenerateMatrix();
			if (this.nodes == null)
			{
			}
			if (this.nodes == null)
			{
				return;
			}
			if (matrix != this.matrix)
			{
				this.RelocateNodes(matrix, this.matrix);
			}
			PathHandler debugPathData = AstarPath.active.debugPathData;
			for (int i = 0; i < this.nodes.Length; i++)
			{
				TriangleMeshNode triangleMeshNode = this.nodes[i];
				Gizmos.color = this.NodeColor(triangleMeshNode, AstarPath.active.debugPathData);
				if (triangleMeshNode.Walkable)
				{
					if (AstarPath.active.showSearchTree && debugPathData != null && debugPathData.GetPathNode(triangleMeshNode).parent != null)
					{
						Gizmos.DrawLine((Vector3)triangleMeshNode.position, (Vector3)debugPathData.GetPathNode(triangleMeshNode).parent.node.position);
					}
					else
					{
						for (int j = 0; j < triangleMeshNode.connections.Length; j++)
						{
							Gizmos.DrawLine((Vector3)triangleMeshNode.position, (Vector3)triangleMeshNode.connections[j].position);
						}
					}
					Gizmos.color = AstarColor.MeshEdgeColor;
				}
				else
				{
					Gizmos.color = Color.red;
				}
				Gizmos.DrawLine((Vector3)this.vertices[triangleMeshNode.v0], (Vector3)this.vertices[triangleMeshNode.v1]);
				Gizmos.DrawLine((Vector3)this.vertices[triangleMeshNode.v1], (Vector3)this.vertices[triangleMeshNode.v2]);
				Gizmos.DrawLine((Vector3)this.vertices[triangleMeshNode.v2], (Vector3)this.vertices[triangleMeshNode.v0]);
			}
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x00021E5C File Offset: 0x0002005C
		public override void DeserializeExtraInfo(GraphSerializationContext ctx)
		{
			uint graphIndex = (uint)this.active.astarData.GetGraphIndex(this);
			TriangleMeshNode.SetNavmeshHolder((int)graphIndex, this);
			int num = ctx.reader.ReadInt32();
			int num2 = ctx.reader.ReadInt32();
			if (num == -1)
			{
				this.nodes = new TriangleMeshNode[0];
				this._vertices = new Int3[0];
				this.originalVertices = new Vector3[0];
			}
			this.nodes = new TriangleMeshNode[num];
			this._vertices = new Int3[num2];
			this.originalVertices = new Vector3[num2];
			for (int i = 0; i < num2; i++)
			{
				this._vertices[i] = new Int3(ctx.reader.ReadInt32(), ctx.reader.ReadInt32(), ctx.reader.ReadInt32());
				this.originalVertices[i] = new Vector3(ctx.reader.ReadSingle(), ctx.reader.ReadSingle(), ctx.reader.ReadSingle());
			}
			this.bbTree = new BBTree(this);
			for (int j = 0; j < num; j++)
			{
				this.nodes[j] = new TriangleMeshNode(this.active);
				TriangleMeshNode triangleMeshNode = this.nodes[j];
				triangleMeshNode.DeserializeNode(ctx);
				triangleMeshNode.GraphIndex = graphIndex;
				triangleMeshNode.UpdatePositionFromVertices();
				this.bbTree.Insert(triangleMeshNode);
			}
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x00021FD0 File Offset: 0x000201D0
		public override void SerializeExtraInfo(GraphSerializationContext ctx)
		{
			if (this.nodes == null || this.originalVertices == null || this._vertices == null || this.originalVertices.Length != this._vertices.Length)
			{
				ctx.writer.Write(-1);
				ctx.writer.Write(-1);
				return;
			}
			ctx.writer.Write(this.nodes.Length);
			ctx.writer.Write(this._vertices.Length);
			for (int i = 0; i < this._vertices.Length; i++)
			{
				ctx.writer.Write(this._vertices[i].x);
				ctx.writer.Write(this._vertices[i].y);
				ctx.writer.Write(this._vertices[i].z);
				ctx.writer.Write(this.originalVertices[i].x);
				ctx.writer.Write(this.originalVertices[i].y);
				ctx.writer.Write(this.originalVertices[i].z);
			}
			for (int j = 0; j < this.nodes.Length; j++)
			{
				this.nodes[j].SerializeNode(ctx);
			}
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x0002213C File Offset: 0x0002033C
		public static void DeserializeMeshNodes(NavMeshGraph graph, GraphNode[] nodes, byte[] bytes)
		{
			MemoryStream input = new MemoryStream(bytes);
			BinaryReader binaryReader = new BinaryReader(input);
			for (int i = 0; i < nodes.Length; i++)
			{
				TriangleMeshNode triangleMeshNode = nodes[i] as TriangleMeshNode;
				if (triangleMeshNode == null)
				{
					Debug.LogError("Serialization Error : Couldn't cast the node to the appropriate type - NavMeshGenerator");
					return;
				}
				triangleMeshNode.v0 = binaryReader.ReadInt32();
				triangleMeshNode.v1 = binaryReader.ReadInt32();
				triangleMeshNode.v2 = binaryReader.ReadInt32();
			}
			int num = binaryReader.ReadInt32();
			graph.vertices = new Int3[num];
			for (int j = 0; j < num; j++)
			{
				int x = binaryReader.ReadInt32();
				int y = binaryReader.ReadInt32();
				int z = binaryReader.ReadInt32();
				graph.vertices[j] = new Int3(x, y, z);
			}
			NavMeshGraph.RebuildBBTree(graph);
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x00022210 File Offset: 0x00020410
		public static byte[] SerializeMeshNodes(NavMeshGraph graph, GraphNode[] nodes)
		{
			MemoryStream memoryStream = new MemoryStream();
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			for (int i = 0; i < nodes.Length; i++)
			{
				TriangleMeshNode triangleMeshNode = nodes[i] as TriangleMeshNode;
				if (triangleMeshNode == null)
				{
					Debug.LogError("Serialization Error : Couldn't cast the node to the appropriate type - NavMeshGenerator. Omitting node data.");
					return null;
				}
				binaryWriter.Write(triangleMeshNode.v0);
				binaryWriter.Write(triangleMeshNode.v1);
				binaryWriter.Write(triangleMeshNode.v2);
			}
			Int3[] array = graph.vertices;
			if (array == null)
			{
				array = new Int3[0];
			}
			binaryWriter.Write(array.Length);
			for (int j = 0; j < array.Length; j++)
			{
				binaryWriter.Write(array[j].x);
				binaryWriter.Write(array[j].y);
				binaryWriter.Write(array[j].z);
			}
			binaryWriter.Close();
			return memoryStream.ToArray();
		}

		// Token: 0x04000325 RID: 805
		[JsonMember]
		public Mesh sourceMesh;

		// Token: 0x04000326 RID: 806
		[JsonMember]
		public Vector3 offset;

		// Token: 0x04000327 RID: 807
		[JsonMember]
		public Vector3 rotation;

		// Token: 0x04000328 RID: 808
		[JsonMember]
		public float scale = 1f;

		// Token: 0x04000329 RID: 809
		[JsonMember]
		public bool accurateNearestNode = true;

		// Token: 0x0400032A RID: 810
		public TriangleMeshNode[] nodes;

		// Token: 0x0400032B RID: 811
		private BBTree _bbTree;

		// Token: 0x0400032C RID: 812
		[NonSerialized]
		private Int3[] _vertices;

		// Token: 0x0400032D RID: 813
		[NonSerialized]
		private Vector3[] originalVertices;

		// Token: 0x0400032E RID: 814
		[NonSerialized]
		public int[] triangles;
	}
}
