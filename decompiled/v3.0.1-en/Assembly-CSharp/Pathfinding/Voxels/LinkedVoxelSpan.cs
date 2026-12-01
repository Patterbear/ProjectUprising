using System;

namespace Pathfinding.Voxels
{
	// Token: 0x02000087 RID: 135
	public struct LinkedVoxelSpan
	{
		// Token: 0x0600056C RID: 1388 RVA: 0x00031E3C File Offset: 0x0003003C
		public LinkedVoxelSpan(uint bottom, uint top, int area)
		{
			this.bottom = bottom;
			this.top = top;
			this.area = area;
			this.next = -1;
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x00031E5C File Offset: 0x0003005C
		public LinkedVoxelSpan(uint bottom, uint top, int area, int next)
		{
			this.bottom = bottom;
			this.top = top;
			this.area = area;
			this.next = next;
		}

		// Token: 0x0400040B RID: 1035
		public uint bottom;

		// Token: 0x0400040C RID: 1036
		public uint top;

		// Token: 0x0400040D RID: 1037
		public int next;

		// Token: 0x0400040E RID: 1038
		public int area;
	}
}
