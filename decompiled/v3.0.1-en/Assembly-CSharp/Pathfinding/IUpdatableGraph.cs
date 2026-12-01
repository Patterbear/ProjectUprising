using System;

namespace Pathfinding
{
	// Token: 0x0200004E RID: 78
	public interface IUpdatableGraph
	{
		// Token: 0x06000359 RID: 857
		void UpdateArea(GraphUpdateObject o);

		// Token: 0x0600035A RID: 858
		void UpdateAreaInit(GraphUpdateObject o);

		// Token: 0x0600035B RID: 859
		GraphUpdateThreading CanUpdateAsync(GraphUpdateObject o);
	}
}
