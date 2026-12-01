using System;

namespace Pathfinding.Voxels
{
	// Token: 0x0200008D RID: 141
	public struct CompactVoxelCell
	{
		// Token: 0x06000573 RID: 1395 RVA: 0x00032090 File Offset: 0x00030290
		public CompactVoxelCell(uint i, uint c)
		{
			this.index = i;
			this.count = c;
		}

		// Token: 0x0400041F RID: 1055
		public uint index;

		// Token: 0x04000420 RID: 1056
		public uint count;
	}
}
