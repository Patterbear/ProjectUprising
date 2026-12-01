using System;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200083A RID: 2106
	public class FusionSector : MapElementBase
	{
		// Token: 0x06003CC8 RID: 15560 RVA: 0x0014E6F4 File Offset: 0x0014C8F4
		public FusionSector()
		{
			this.StarSystems = new List<FusionStarSystem>();
		}

		// Token: 0x17000899 RID: 2201
		// (get) Token: 0x06003CC9 RID: 15561 RVA: 0x0014E708 File Offset: 0x0014C908
		// (set) Token: 0x06003CCA RID: 15562 RVA: 0x0014E710 File Offset: 0x0014C910
		public List<FusionStarSystem> StarSystems { get; set; }
	}
}
