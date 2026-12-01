using System;

namespace EB.Sparx
{
	// Token: 0x020004E7 RID: 1255
	public interface AppiraterListener
	{
		// Token: 0x06002023 RID: 8227
		void OnDisplay();

		// Token: 0x06002024 RID: 8228
		void OnRated();

		// Token: 0x06002025 RID: 8229
		void OnDeclined();

		// Token: 0x06002026 RID: 8230
		void OnRemind();
	}
}
