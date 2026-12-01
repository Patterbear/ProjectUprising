using System;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x02000659 RID: 1625
	[ExecuteInEditMode]
	public class EBPostFXManagerTrigger : MonoBehaviour
	{
		// Token: 0x06002D3E RID: 11582 RVA: 0x000BB4D0 File Offset: 0x000B96D0
		public void Start()
		{
			base.GetComponent<Camera>().cullingMask &= ~(1 << LayerMask.NameToLayer("Warp"));
			base.GetComponent<Camera>().cullingMask &= ~(1 << LayerMask.NameToLayer("ParticleLowRes"));
		}

		// Token: 0x06002D3F RID: 11583 RVA: 0x000BB528 File Offset: 0x000B9728
		public void OnPostRender()
		{
			EBPostFXManager.Instance.PostRender(base.GetComponent<Camera>(), null, null);
		}
	}
}
