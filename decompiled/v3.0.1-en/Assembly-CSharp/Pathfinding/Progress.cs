using System;

namespace Pathfinding
{
	// Token: 0x0200004D RID: 77
	public struct Progress
	{
		// Token: 0x06000358 RID: 856 RVA: 0x00018B24 File Offset: 0x00016D24
		public Progress(float p, string d)
		{
			this.progress = p;
			this.description = d;
		}

		// Token: 0x04000264 RID: 612
		public float progress;

		// Token: 0x04000265 RID: 613
		public string description;
	}
}
