using System;

namespace Pathfinding.Voxels
{
	// Token: 0x0200008E RID: 142
	public struct CompactVoxelSpan
	{
		// Token: 0x06000574 RID: 1396 RVA: 0x000320A0 File Offset: 0x000302A0
		public CompactVoxelSpan(ushort bottom, uint height)
		{
			this.con = 24U;
			this.y = bottom;
			this.h = height;
			this.reg = 0;
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x000320C0 File Offset: 0x000302C0
		public void SetConnection(int dir, uint value)
		{
			int num = dir * 6;
			this.con = (uint)(((ulong)this.con & (ulong)(~(63L << (num & 31)))) | (ulong)((ulong)(value & 63U) << num));
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x000320F4 File Offset: 0x000302F4
		public int GetConnection(int dir)
		{
			return (int)this.con >> dir * 6 & 63;
		}

		// Token: 0x04000421 RID: 1057
		public ushort y;

		// Token: 0x04000422 RID: 1058
		public uint con;

		// Token: 0x04000423 RID: 1059
		public uint h;

		// Token: 0x04000424 RID: 1060
		public int reg;
	}
}
