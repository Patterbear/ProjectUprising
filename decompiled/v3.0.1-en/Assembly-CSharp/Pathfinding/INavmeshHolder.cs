using System;

namespace Pathfinding
{
	// Token: 0x0200006D RID: 109
	public interface INavmeshHolder
	{
		// Token: 0x0600045F RID: 1119
		Int3 GetVertex(int i);

		// Token: 0x06000460 RID: 1120
		int GetVertexArrayIndex(int index);

		// Token: 0x06000461 RID: 1121
		void GetTileCoordinates(int tileIndex, out int x, out int z);
	}
}
