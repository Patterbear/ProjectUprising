using System;
using System.Collections.Generic;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000051 RID: 81
	public interface IRaycastableGraph
	{
		// Token: 0x06000365 RID: 869
		bool Linecast(Vector3 start, Vector3 end);

		// Token: 0x06000366 RID: 870
		bool Linecast(Vector3 start, Vector3 end, GraphNode hint);

		// Token: 0x06000367 RID: 871
		bool Linecast(Vector3 start, Vector3 end, GraphNode hint, out GraphHitInfo hit);

		// Token: 0x06000368 RID: 872
		bool Linecast(Vector3 start, Vector3 end, GraphNode hint, out GraphHitInfo hit, List<GraphNode> trace);
	}
}
