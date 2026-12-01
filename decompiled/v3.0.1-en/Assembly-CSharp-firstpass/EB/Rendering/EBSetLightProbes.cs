using System;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x0200067A RID: 1658
	public class EBSetLightProbes : MonoBehaviour
	{
		// Token: 0x06002DEE RID: 11758 RVA: 0x000C23C4 File Offset: 0x000C05C4
		private void Start()
		{
			LightmapSettings.lightProbes = this.Probes;
		}

		// Token: 0x04001D74 RID: 7540
		public LightProbes Probes;
	}
}
