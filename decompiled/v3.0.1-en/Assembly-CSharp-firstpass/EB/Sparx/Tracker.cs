using System;

namespace EB.Sparx
{
	// Token: 0x020005DF RID: 1503
	public struct Tracker
	{
		// Token: 0x060029B3 RID: 10675 RVA: 0x000A9EE4 File Offset: 0x000A80E4
		public void Add(int v)
		{
			this.counter += v;
		}

		// Token: 0x060029B4 RID: 10676 RVA: 0x000A9EF4 File Offset: 0x000A80F4
		public void Update(float dT)
		{
			this.interval += dT;
			if (this.interval > 1f)
			{
				this.rate = (float)this.counter / this.interval;
				this.counter = 0;
				this.interval = 0f;
			}
		}

		// Token: 0x0400197A RID: 6522
		public int counter;

		// Token: 0x0400197B RID: 6523
		public int total;

		// Token: 0x0400197C RID: 6524
		public float interval;

		// Token: 0x0400197D RID: 6525
		public float rate;
	}
}
