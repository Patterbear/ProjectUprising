using System;
using System.Collections.Generic;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000079 RID: 121
	public class BBTree
	{
		// Token: 0x060004FF RID: 1279 RVA: 0x0002BB4C File Offset: 0x00029D4C
		public BBTree(INavmeshHolder graph)
		{
			this.graph = graph;
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x0002BB5C File Offset: 0x00029D5C
		public NNInfo Query(Vector3 p, NNConstraint constraint)
		{
			BBTreeBox bbtreeBox = this.root;
			if (bbtreeBox == null)
			{
				return default(NNInfo);
			}
			NNInfo result = default(NNInfo);
			this.SearchBox(bbtreeBox, p, constraint, ref result);
			result.UpdateInfo();
			return result;
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x0002BB9C File Offset: 0x00029D9C
		public NNInfo QueryCircle(Vector3 p, float radius, NNConstraint constraint)
		{
			BBTreeBox bbtreeBox = this.root;
			if (bbtreeBox == null)
			{
				return default(NNInfo);
			}
			NNInfo result = new NNInfo(null);
			this.SearchBoxCircle(bbtreeBox, p, radius, constraint, ref result);
			result.UpdateInfo();
			return result;
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x0002BBDC File Offset: 0x00029DDC
		public NNInfo QueryClosest(Vector3 p, NNConstraint constraint, out float distance)
		{
			distance = float.PositiveInfinity;
			return this.QueryClosest(p, constraint, ref distance, new NNInfo(null));
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x0002BBF4 File Offset: 0x00029DF4
		public NNInfo QueryClosestXZ(Vector3 p, NNConstraint constraint, ref float distance, NNInfo previous)
		{
			BBTreeBox bbtreeBox = this.root;
			if (bbtreeBox == null)
			{
				return previous;
			}
			this.SearchBoxClosestXZ(bbtreeBox, p, ref distance, constraint, ref previous);
			return previous;
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x0002BC20 File Offset: 0x00029E20
		public NNInfo QueryClosest(Vector3 p, NNConstraint constraint, ref float distance, NNInfo previous)
		{
			BBTreeBox bbtreeBox = this.root;
			if (bbtreeBox == null)
			{
				return previous;
			}
			this.SearchBoxClosest(bbtreeBox, p, ref distance, constraint, ref previous);
			return previous;
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x0002BC4C File Offset: 0x00029E4C
		public void SearchBoxClosest(BBTreeBox box, Vector3 p, ref float closestDist, NNConstraint constraint, ref NNInfo nnInfo)
		{
			if (box.node != null)
			{
				if (this.NodeIntersectsCircle(box.node, p, closestDist))
				{
					Vector3 vector = box.node.ClosestPointOnNode(p);
					float sqrMagnitude = (vector - p).sqrMagnitude;
					if (constraint == null || constraint.Suitable(box.node))
					{
						if (nnInfo.constrainedNode == null)
						{
							nnInfo.constrainedNode = box.node;
							nnInfo.constClampedPosition = vector;
							closestDist = (float)Math.Sqrt((double)sqrMagnitude);
						}
						else if (sqrMagnitude < closestDist * closestDist)
						{
							nnInfo.constrainedNode = box.node;
							nnInfo.constClampedPosition = vector;
							closestDist = (float)Math.Sqrt((double)sqrMagnitude);
						}
					}
				}
			}
			else
			{
				if (this.RectIntersectsCircle(box.c1.rect, p, closestDist))
				{
					this.SearchBoxClosest(box.c1, p, ref closestDist, constraint, ref nnInfo);
				}
				if (this.RectIntersectsCircle(box.c2.rect, p, closestDist))
				{
					this.SearchBoxClosest(box.c2, p, ref closestDist, constraint, ref nnInfo);
				}
			}
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x0002BD68 File Offset: 0x00029F68
		public MeshNode QueryInside(Vector3 p, NNConstraint constraint)
		{
			BBTreeBox bbtreeBox = this.root;
			if (bbtreeBox == null)
			{
				return null;
			}
			return this.SearchBoxInside(bbtreeBox, p, constraint);
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x0002BD90 File Offset: 0x00029F90
		public MeshNode SearchBoxInside(BBTreeBox box, Vector3 p, NNConstraint constraint)
		{
			if (box.node != null)
			{
				if (box.node.ContainsPoint((Int3)p))
				{
					if (constraint == null || constraint.Suitable(box.node))
					{
						return box.node;
					}
				}
			}
			else
			{
				if (box.c1.rect.Contains(new Vector2(p.x, p.z)))
				{
					MeshNode meshNode = this.SearchBoxInside(box.c1, p, constraint);
					if (meshNode != null)
					{
						return meshNode;
					}
				}
				if (box.c2.rect.Contains(new Vector2(p.x, p.z)))
				{
					MeshNode meshNode = this.SearchBoxInside(box.c2, p, constraint);
					if (meshNode != null)
					{
						return meshNode;
					}
				}
			}
			return null;
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x0002BE68 File Offset: 0x0002A068
		public void SearchBoxClosestXZ(BBTreeBox box, Vector3 p, ref float closestDist, NNConstraint constraint, ref NNInfo nnInfo)
		{
			if (box.node != null)
			{
				Vector3 vector = box.node.ClosestPointOnNodeXZ(p);
				float num = (vector.x - p.x) * (vector.x - p.x) + (vector.z - p.z) * (vector.z - p.z);
				if (constraint == null || constraint.Suitable(box.node))
				{
					if (nnInfo.constrainedNode == null)
					{
						nnInfo.constrainedNode = box.node;
						Vector3 constClampedPosition = vector;
						TriangleMeshNode triangleMeshNode = box.node as TriangleMeshNode;
						if (triangleMeshNode != null)
						{
							triangleMeshNode.CalculateTriangleHeightAtGroundPlanePosition(new Vector2(vector.x, vector.z), ref constClampedPosition);
						}
						nnInfo.constClampedPosition = constClampedPosition;
						closestDist = (float)Math.Sqrt((double)num);
					}
					else if (num < closestDist * closestDist)
					{
						nnInfo.constrainedNode = box.node;
						Vector3 constClampedPosition2 = vector;
						TriangleMeshNode triangleMeshNode2 = box.node as TriangleMeshNode;
						if (triangleMeshNode2 != null)
						{
							triangleMeshNode2.CalculateTriangleHeightAtGroundPlanePosition(new Vector2(vector.x, vector.z), ref constClampedPosition2);
						}
						nnInfo.constClampedPosition = constClampedPosition2;
						closestDist = (float)Math.Sqrt((double)num);
					}
				}
			}
			else
			{
				if (this.RectIntersectsCircle(box.c1.rect, p, closestDist))
				{
					this.SearchBoxClosestXZ(box.c1, p, ref closestDist, constraint, ref nnInfo);
				}
				if (this.RectIntersectsCircle(box.c2.rect, p, closestDist))
				{
					this.SearchBoxClosestXZ(box.c2, p, ref closestDist, constraint, ref nnInfo);
				}
			}
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x0002C000 File Offset: 0x0002A200
		public void SearchBoxCircle(BBTreeBox box, Vector3 p, float radius, NNConstraint constraint, ref NNInfo nnInfo)
		{
			if (box.node != null)
			{
				if (this.NodeIntersectsCircle(box.node, p, radius))
				{
					Vector3 vector = box.node.ClosestPointOnNode(p);
					float sqrMagnitude = (vector - p).sqrMagnitude;
					if (nnInfo.node == null)
					{
						nnInfo.node = box.node;
						nnInfo.clampedPosition = vector;
					}
					else if (sqrMagnitude < (nnInfo.clampedPosition - p).sqrMagnitude)
					{
						nnInfo.node = box.node;
						nnInfo.clampedPosition = vector;
					}
					if (constraint == null || constraint.Suitable(box.node))
					{
						if (nnInfo.constrainedNode == null)
						{
							nnInfo.constrainedNode = box.node;
							nnInfo.constClampedPosition = vector;
						}
						else if (sqrMagnitude < (nnInfo.constClampedPosition - p).sqrMagnitude)
						{
							nnInfo.constrainedNode = box.node;
							nnInfo.constClampedPosition = vector;
						}
					}
				}
				return;
			}
			if (this.RectIntersectsCircle(box.c1.rect, p, radius))
			{
				this.SearchBoxCircle(box.c1, p, radius, constraint, ref nnInfo);
			}
			if (this.RectIntersectsCircle(box.c2.rect, p, radius))
			{
				this.SearchBoxCircle(box.c2, p, radius, constraint, ref nnInfo);
			}
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x0002C168 File Offset: 0x0002A368
		public void SearchBox(BBTreeBox box, Vector3 p, NNConstraint constraint, ref NNInfo nnInfo)
		{
			if (box.node != null)
			{
				if (box.node.ContainsPoint((Int3)p))
				{
					if (nnInfo.node == null)
					{
						nnInfo.node = box.node;
					}
					else if (Mathf.Abs(((Vector3)box.node.position).y - p.y) < Mathf.Abs(((Vector3)nnInfo.node.position).y - p.y))
					{
						nnInfo.node = box.node;
					}
					if (constraint.Suitable(box.node))
					{
						if (nnInfo.constrainedNode == null)
						{
							nnInfo.constrainedNode = box.node;
						}
						else if (Mathf.Abs((float)box.node.position.y - p.y) < Mathf.Abs((float)nnInfo.constrainedNode.position.y - p.y))
						{
							nnInfo.constrainedNode = box.node;
						}
					}
				}
				return;
			}
			if (this.RectContains(box.c1.rect, p))
			{
				this.SearchBox(box.c1, p, constraint, ref nnInfo);
			}
			if (this.RectContains(box.c2.rect, p))
			{
				this.SearchBox(box.c2, p, constraint, ref nnInfo);
			}
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x0002C2E0 File Offset: 0x0002A4E0
		public void Insert(MeshNode node)
		{
			BBTreeBox bbtreeBox = new BBTreeBox(this, node);
			if (this.root == null)
			{
				this.root = bbtreeBox;
				return;
			}
			BBTreeBox bbtreeBox2 = this.root;
			for (;;)
			{
				bbtreeBox2.rect = this.ExpandToContain(bbtreeBox2.rect, bbtreeBox.rect);
				if (bbtreeBox2.node != null)
				{
					break;
				}
				float num = this.ExpansionRequired(bbtreeBox2.c1.rect, bbtreeBox.rect);
				float num2 = this.ExpansionRequired(bbtreeBox2.c2.rect, bbtreeBox.rect);
				if (num < num2)
				{
					bbtreeBox2 = bbtreeBox2.c1;
				}
				else if (num2 < num)
				{
					bbtreeBox2 = bbtreeBox2.c2;
				}
				else
				{
					bbtreeBox2 = ((this.RectArea(bbtreeBox2.c1.rect) >= this.RectArea(bbtreeBox2.c2.rect)) ? bbtreeBox2.c2 : bbtreeBox2.c1);
				}
			}
			bbtreeBox2.c1 = bbtreeBox;
			BBTreeBox c = new BBTreeBox(this, bbtreeBox2.node);
			bbtreeBox2.c2 = c;
			bbtreeBox2.node = null;
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x0002C3EC File Offset: 0x0002A5EC
		public void OnDrawGizmos()
		{
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x0002C3F0 File Offset: 0x0002A5F0
		public void OnDrawGizmos(BBTreeBox box)
		{
			if (box == null)
			{
				return;
			}
			Vector3 a = new Vector3(box.rect.xMin, 0f, box.rect.yMin);
			Vector3 vector = new Vector3(box.rect.xMax, 0f, box.rect.yMax);
			Vector3 vector2 = (a + vector) * 0.5f;
			Vector3 size = (vector - vector2) * 2f;
			Gizmos.DrawCube(vector2, size);
			this.OnDrawGizmos(box.c1);
			this.OnDrawGizmos(box.c2);
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x0002C48C File Offset: 0x0002A68C
		public void TestIntersections(Vector3 p, float radius)
		{
			BBTreeBox box = this.root;
			this.TestIntersections(box, p, radius);
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x0002C4AC File Offset: 0x0002A6AC
		public void TestIntersections(BBTreeBox box, Vector3 p, float radius)
		{
			if (box == null)
			{
				return;
			}
			this.RectIntersectsCircle(box.rect, p, radius);
			this.TestIntersections(box.c1, p, radius);
			this.TestIntersections(box.c2, p, radius);
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x0002C4EC File Offset: 0x0002A6EC
		public bool NodeIntersectsCircle(MeshNode node, Vector3 p, float radius)
		{
			return float.IsPositiveInfinity(radius) || (p - node.ClosestPointOnNode(p)).sqrMagnitude < radius * radius;
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x0002C520 File Offset: 0x0002A720
		public bool RectIntersectsCircle(Rect r, Vector3 p, float radius)
		{
			if (float.IsPositiveInfinity(radius))
			{
				return true;
			}
			Vector3 a = p;
			p.x = Math.Max(p.x, r.xMin);
			p.x = Math.Min(p.x, r.xMax);
			p.z = Math.Max(p.z, r.yMin);
			p.z = Math.Min(p.z, r.yMax);
			return (a - p).sqrMagnitude < radius * radius;
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x0002C5B8 File Offset: 0x0002A7B8
		public bool RectContains(Rect r, Vector3 p)
		{
			return p.x >= r.xMin && p.x <= r.xMax && p.z >= r.yMin && p.z <= r.yMax;
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x0002C614 File Offset: 0x0002A814
		public float ExpansionRequired(Rect r, Rect r2)
		{
			float num = Math.Min(r.xMin, r2.xMin);
			float num2 = Math.Max(r.xMax, r2.xMax);
			float num3 = Math.Min(r.yMin, r2.yMin);
			float num4 = Math.Max(r.yMax, r2.yMax);
			return (num2 - num) * (num4 - num3) - this.RectArea(r);
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x0002C680 File Offset: 0x0002A880
		public Rect ExpandToContain(Rect r, Rect r2)
		{
			float xmin = Mathf.Min(r.xMin, r2.xMin);
			float xmax = Mathf.Max(r.xMax, r2.xMax);
			float ymin = Mathf.Min(r.yMin, r2.yMin);
			float ymax = Mathf.Max(r.yMax, r2.yMax);
			return Rect.MinMaxRect(xmin, ymin, xmax, ymax);
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x0002C6E8 File Offset: 0x0002A8E8
		public float RectArea(Rect r)
		{
			return r.width * r.height;
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x0002C6FC File Offset: 0x0002A8FC
		public new void ToString()
		{
			Console.WriteLine("Root " + ((this.root.node == null) ? string.Empty : this.root.node.ToString()));
			BBTreeBox bbtreeBox = this.root;
			Stack<BBTreeBox> stack = new Stack<BBTreeBox>();
			stack.Push(bbtreeBox);
			bbtreeBox.WriteChildren(0);
		}

		// Token: 0x040003B7 RID: 951
		public BBTreeBox root;

		// Token: 0x040003B8 RID: 952
		public INavmeshHolder graph;
	}
}
