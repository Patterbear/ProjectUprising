using System;
using UnityEngine;

// Token: 0x020005B6 RID: 1462
public class FusionAmbientEventTrigger : MonoBehaviour
{
	// Token: 0x06002ED2 RID: 11986 RVA: 0x0010E1C8 File Offset: 0x0010C3C8
	private void OnEnable()
	{
		this.startDelay = 2f;
	}

	// Token: 0x06002ED3 RID: 11987 RVA: 0x0010E1D8 File Offset: 0x0010C3D8
	private void OnDisable()
	{
		if (this.eventType != FusionAudio.eEvent.None)
		{
			FusionAudio.PostEvent(this.eventType, base.gameObject, false);
		}
	}

	// Token: 0x06002ED4 RID: 11988 RVA: 0x0010E1F8 File Offset: 0x0010C3F8
	private void Start()
	{
		AudioManager.Instance.AddLevelEmitter(this);
	}

	// Token: 0x06002ED5 RID: 11989 RVA: 0x0010E208 File Offset: 0x0010C408
	private void OnDestroy()
	{
		AudioManager.Instance.RemoveLevelEmitter(this);
	}

	// Token: 0x06002ED6 RID: 11990 RVA: 0x0010E218 File Offset: 0x0010C418
	private void Update()
	{
		if (this.startDelay > 0f)
		{
			this.startDelay -= Time.deltaTime;
			if (this.startDelay <= 0f && this.eventType != FusionAudio.eEvent.None)
			{
				FusionAudio.PostEvent(this.eventType, base.gameObject, true);
			}
		}
	}

	// Token: 0x06002ED7 RID: 11991 RVA: 0x0010E278 File Offset: 0x0010C478
	public void StopPlaying()
	{
		if (this.eventType != FusionAudio.eEvent.None)
		{
			FusionAudio.PostEvent(this.eventType, base.gameObject, false);
		}
	}

	// Token: 0x04003790 RID: 14224
	public FusionAudio.eEvent eventType;

	// Token: 0x04003791 RID: 14225
	private float startDelay;
}
