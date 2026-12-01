using System;

namespace Pathfinding
{
	// Token: 0x02000052 RID: 82
	public struct PathThreadInfo
	{
		// Token: 0x06000369 RID: 873 RVA: 0x00018D50 File Offset: 0x00016F50
		public PathThreadInfo(int index, AstarPath astar, PathHandler runData)
		{
			this.threadIndex = index;
			this.astar = astar;
			this.runData = runData;
			this._lock = new object();
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600036A RID: 874 RVA: 0x00018D80 File Offset: 0x00016F80
		public object Lock
		{
			get
			{
				return this._lock;
			}
		}

		// Token: 0x04000278 RID: 632
		public int threadIndex;

		// Token: 0x04000279 RID: 633
		public AstarPath astar;

		// Token: 0x0400027A RID: 634
		public PathHandler runData;

		// Token: 0x0400027B RID: 635
		private object _lock;
	}
}
