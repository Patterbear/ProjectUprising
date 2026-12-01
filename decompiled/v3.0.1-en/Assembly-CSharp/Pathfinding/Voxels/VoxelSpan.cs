using System;

namespace Pathfinding.Voxels
{
	// Token: 0x0200008F RID: 143
	public class VoxelSpan
	{
		// Token: 0x06000577 RID: 1399 RVA: 0x00032108 File Offset: 0x00030308
		public VoxelSpan(uint b, uint t, int area)
		{
			this.bottom = b;
			this.top = t;
			this.area = area;
		}

		// Token: 0x04000425 RID: 1061
		public uint bottom;

		// Token: 0x04000426 RID: 1062
		public uint top;

		// Token: 0x04000427 RID: 1063
		public VoxelSpan next;

		// Token: 0x04000428 RID: 1064
		public int area;
	}
}
