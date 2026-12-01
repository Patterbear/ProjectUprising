using System;

namespace EB.Sparx
{
	// Token: 0x020005CD RID: 1485
	public interface Updatable
	{
		// Token: 0x060028E4 RID: 10468
		void Update();

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x060028E5 RID: 10469
		bool UpdateOffline { get; }
	}
}
