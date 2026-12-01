using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200055C RID: 1372
	public class LoginRewardsState
	{
		// Token: 0x060024AC RID: 9388 RVA: 0x0009725C File Offset: 0x0009545C
		public LoginRewardsState(Hashtable data = null)
		{
			this.Consecutive = 0;
			this.Nonconsecutive = 0;
			if (data != null)
			{
				this.Consecutive = Dot.Integer("consecutive", data, 0);
				this.Nonconsecutive = Dot.Integer("nonconsecutive", data, 0);
			}
		}

		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x060024AD RID: 9389 RVA: 0x000972A8 File Offset: 0x000954A8
		// (set) Token: 0x060024AE RID: 9390 RVA: 0x000972B0 File Offset: 0x000954B0
		public int Consecutive { get; private set; }

		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x060024AF RID: 9391 RVA: 0x000972BC File Offset: 0x000954BC
		// (set) Token: 0x060024B0 RID: 9392 RVA: 0x000972C4 File Offset: 0x000954C4
		public int Nonconsecutive { get; private set; }
	}
}
