using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000318 RID: 792
public class LightningFXController : MonoBehaviour
{
	// Token: 0x06001A8E RID: 6798 RVA: 0x000B4D30 File Offset: 0x000B2F30
	private IEnumerator Start()
	{
		yield return new WaitForSeconds(UnityEngine.Random.Range(0f, 2f));
		this._particleSystem = base.transform.GetComponentInChildren<ParticleSystem>();
		yield break;
	}

	// Token: 0x06001A8F RID: 6799 RVA: 0x000B4D4C File Offset: 0x000B2F4C
	private void Update()
	{
		if (this._particleSystem == null)
		{
			return;
		}
		if (!this._particleSystem.IsAlive())
		{
			this._particleSystem.Play(true);
			FusionAudio.PostEvent(FusionAudio.eEvent.Ambience_SpiritRealm_Lightning, true);
		}
	}

	// Token: 0x040014F9 RID: 5369
	private ParticleSystem _particleSystem;

	// Token: 0x040014FA RID: 5370
	private float _timeStamp;
}
