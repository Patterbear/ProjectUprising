using System;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

// Token: 0x020000A1 RID: 161
public interface IFunnelGraph
{
	// Token: 0x06000622 RID: 1570
	void BuildFunnelCorridor(List<GraphNode> path, int sIndex, int eIndex, List<Vector3> left, List<Vector3> right);

	// Token: 0x06000623 RID: 1571
	void AddPortal(GraphNode n1, GraphNode n2, List<Vector3> left, List<Vector3> right);
}
