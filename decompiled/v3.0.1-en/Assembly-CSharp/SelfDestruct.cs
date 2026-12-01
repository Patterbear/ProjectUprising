using System;
using UnityEngine;

// Token: 0x02000346 RID: 838
public class SelfDestruct : MonoBehaviour
{
	// Token: 0x06001CE0 RID: 7392 RVA: 0x000C1B5C File Offset: 0x000BFD5C
	private void Update()
	{
		if (base.GetComponent<ParticleSystem>() && !base.GetComponent<ParticleSystem>().IsAlive())
		{
			if (this.destroy)
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}
			else
			{
				base.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x040016AD RID: 5805
	public bool destroy;
}
