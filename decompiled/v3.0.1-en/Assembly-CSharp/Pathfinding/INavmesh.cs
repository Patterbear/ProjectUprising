using System;

namespace Pathfinding
{
	// Token: 0x02000069 RID: 105
	public interface INavmesh
	{
		// Token: 0x06000409 RID: 1033
		void GetNodes(GraphNodeDelegateCancelable del);
	}
}
