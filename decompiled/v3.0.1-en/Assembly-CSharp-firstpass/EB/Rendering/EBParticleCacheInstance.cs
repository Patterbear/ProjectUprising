using System;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x02000639 RID: 1593
	public class EBParticleCacheInstance : MonoBehaviour
	{
		// Token: 0x06002CCD RID: 11469 RVA: 0x000B7B54 File Offset: 0x000B5D54
		public void Play()
		{
			if (this.ParticleObject == null)
			{
				EBParticleCacheManager.Instance.Aquire(this);
			}
			if (this.ParticleObject != null)
			{
				this.ParticleObject.GetComponent<ParticleSystem>().Simulate(0.001f);
				this.ParticleObject.GetComponent<ParticleSystem>().Play();
			}
		}

		// Token: 0x06002CCE RID: 11470 RVA: 0x000B7BB4 File Offset: 0x000B5DB4
		public void Stop()
		{
			if (this.ParticleObject != null)
			{
				this.ParticleObject.GetComponent<ParticleSystem>().Stop();
				EBParticleCacheManager.Instance.Release(this);
			}
		}

		// Token: 0x04001B70 RID: 7024
		public string CacheReference;

		// Token: 0x04001B71 RID: 7025
		public GameObject ParticleObject;
	}
}
