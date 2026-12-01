using System;
using UnityEngine;

// Token: 0x020002F7 RID: 759
public class FXPrewarm : MonoBehaviour
{
	// Token: 0x06001954 RID: 6484 RVA: 0x000AEEF4 File Offset: 0x000AD0F4
	public void Start()
	{
		FXPoolable.PrewarmAndDistanceWorkaround(base.GetComponentsInChildren<ParticleSystem>());
	}
}
