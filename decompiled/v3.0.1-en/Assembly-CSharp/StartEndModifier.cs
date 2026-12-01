using System;
using Pathfinding;
using UnityEngine;

// Token: 0x020000AC RID: 172
[Serializable]
public class StartEndModifier : PathModifier
{
	// Token: 0x170000A9 RID: 169
	// (get) Token: 0x06000662 RID: 1634 RVA: 0x0003CEA0 File Offset: 0x0003B0A0
	public override ModifierData input
	{
		get
		{
			return ModifierData.Vector;
		}
	}

	// Token: 0x170000AA RID: 170
	// (get) Token: 0x06000663 RID: 1635 RVA: 0x0003CEA4 File Offset: 0x0003B0A4
	public override ModifierData output
	{
		get
		{
			return ((!this.addPoints) ? ModifierData.StrictVectorPath : ModifierData.None) | ModifierData.VectorPath;
		}
	}

	// Token: 0x06000664 RID: 1636 RVA: 0x0003CEBC File Offset: 0x0003B0BC
	public override void Apply(Path _p, ModifierData source)
	{
		ABPath abpath = _p as ABPath;
		if (abpath == null)
		{
			return;
		}
		if (abpath.vectorPath.Count == 0)
		{
			return;
		}
		if (abpath.vectorPath.Count < 2 && !this.addPoints)
		{
			abpath.vectorPath.Add(abpath.vectorPath[0]);
		}
		Vector3 vector = Vector3.zero;
		Vector3 vector2 = Vector3.zero;
		if (this.exactStartPoint == StartEndModifier.Exactness.Original)
		{
			vector = this.GetClampedPoint((Vector3)abpath.path[0].position, abpath.originalStartPoint, abpath.path[0], false);
		}
		else if (this.exactStartPoint == StartEndModifier.Exactness.VisibilityCheck)
		{
			vector = this.GetClampedPoint((Vector3)abpath.path[0].position, abpath.originalStartPoint, abpath.path[0], true);
		}
		else if (this.exactStartPoint == StartEndModifier.Exactness.ClosestOnNode)
		{
			vector = this.GetClampedPoint((Vector3)abpath.path[0].position, abpath.startPoint, abpath.path[0], false);
		}
		else if (this.exactStartPoint == StartEndModifier.Exactness.Interpolate)
		{
			vector = this.GetClampedPoint((Vector3)abpath.path[0].position, abpath.originalStartPoint, abpath.path[0], false);
			vector = AstarMath.NearestPointStrict((Vector3)abpath.path[0].position, (Vector3)abpath.path[(1 < abpath.path.Count) ? 1 : 0].position, vector);
		}
		else
		{
			vector = (Vector3)abpath.path[0].position;
		}
		if (this.exactEndPoint == StartEndModifier.Exactness.Original)
		{
			vector2 = this.GetClampedPoint((Vector3)abpath.path[abpath.path.Count - 1].position, abpath.originalEndPoint, abpath.path[abpath.path.Count - 1], false);
		}
		else if (this.exactEndPoint == StartEndModifier.Exactness.VisibilityCheck)
		{
			vector2 = this.GetClampedPoint((Vector3)abpath.path[abpath.path.Count - 1].position, abpath.originalEndPoint, abpath.path[abpath.path.Count - 1], true);
		}
		else if (this.exactEndPoint == StartEndModifier.Exactness.ClosestOnNode)
		{
			vector2 = this.GetClampedPoint((Vector3)abpath.path[abpath.path.Count - 1].position, abpath.endPoint, abpath.path[abpath.path.Count - 1], false);
		}
		else if (this.exactEndPoint == StartEndModifier.Exactness.Interpolate)
		{
			vector2 = this.GetClampedPoint((Vector3)abpath.path[abpath.path.Count - 1].position, abpath.originalEndPoint, abpath.path[abpath.path.Count - 1], false);
			vector2 = AstarMath.NearestPointStrict((Vector3)abpath.path[abpath.path.Count - 1].position, (Vector3)abpath.path[(abpath.path.Count - 2 >= 0) ? (abpath.path.Count - 2) : 0].position, vector2);
		}
		else
		{
			vector2 = (Vector3)abpath.path[abpath.path.Count - 1].position;
		}
		if (!this.addPoints)
		{
			abpath.vectorPath[0] = vector;
			abpath.vectorPath[abpath.vectorPath.Count - 1] = vector2;
		}
		else
		{
			if (this.exactStartPoint != StartEndModifier.Exactness.SnapToNode)
			{
				abpath.vectorPath.Insert(0, vector);
			}
			if (this.exactEndPoint != StartEndModifier.Exactness.SnapToNode)
			{
				abpath.vectorPath.Add(vector2);
			}
		}
	}

	// Token: 0x06000665 RID: 1637 RVA: 0x0003D2DC File Offset: 0x0003B4DC
	public Vector3 GetClampedPoint(Vector3 from, Vector3 to, GraphNode hint, bool useGraphRaycasting = false)
	{
		Vector3 vector = to;
		RaycastHit raycastHit;
		if (this.useRaycasting && Physics.Linecast(from, to, out raycastHit, this.mask))
		{
			vector = raycastHit.point;
		}
		if (useGraphRaycasting && hint != null)
		{
			NavGraph graph = AstarData.GetGraph(hint);
			if (graph != null)
			{
				IRaycastableGraph raycastableGraph = graph as IRaycastableGraph;
				GraphHitInfo graphHitInfo;
				if (raycastableGraph != null && raycastableGraph.Linecast(from, vector, hint, out graphHitInfo))
				{
					vector = graphHitInfo.point;
				}
			}
		}
		return vector;
	}

	// Token: 0x040004ED RID: 1261
	public bool addPoints;

	// Token: 0x040004EE RID: 1262
	public StartEndModifier.Exactness exactStartPoint = StartEndModifier.Exactness.Original;

	// Token: 0x040004EF RID: 1263
	public StartEndModifier.Exactness exactEndPoint;

	// Token: 0x040004F0 RID: 1264
	public bool useRaycasting;

	// Token: 0x040004F1 RID: 1265
	public LayerMask mask = -1;

	// Token: 0x020000AD RID: 173
	public enum Exactness
	{
		// Token: 0x040004F3 RID: 1267
		SnapToNode,
		// Token: 0x040004F4 RID: 1268
		Original,
		// Token: 0x040004F5 RID: 1269
		Interpolate,
		// Token: 0x040004F6 RID: 1270
		ClosestOnNode,
		// Token: 0x040004F7 RID: 1271
		VisibilityCheck
	}
}
