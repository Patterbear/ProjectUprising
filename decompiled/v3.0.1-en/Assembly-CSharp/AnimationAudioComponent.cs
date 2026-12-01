using System;
using UnityEngine;

// Token: 0x0200028F RID: 655
public class AnimationAudioComponent : MonoBehaviour
{
	// Token: 0x06001557 RID: 5463 RVA: 0x0009C470 File Offset: 0x0009A670
	public virtual void Awake()
	{
		this._slot2State = AnimationAudioComponent.eSlot2State.Idle;
	}

	// Token: 0x06001558 RID: 5464 RVA: 0x0009C47C File Offset: 0x0009A67C
	public void Start()
	{
		if (this._audioEventSlot1 != FusionAudio.eEvent.None)
		{
			this._gameObjectSlot1 = new GameObject(base.gameObject.name + "_AnimAudioEventInstance1");
			this._gameObjectSlot1.transform.position = base.gameObject.transform.position;
			this._gameObjectSlot1.transform.rotation = base.gameObject.transform.rotation;
			this._gameObjectSlot1.transform.parent = base.transform;
		}
		if (this._audioEventSlot2 != FusionAudio.eEvent.None)
		{
			this._gameObjectSlot2 = new GameObject(base.gameObject.name + "_AnimAudioEventInstance2");
			this._gameObjectSlot2.transform.position = base.gameObject.transform.position;
			this._gameObjectSlot2.transform.rotation = base.gameObject.transform.rotation;
			this._gameObjectSlot2.transform.parent = base.transform;
		}
	}

	// Token: 0x06001559 RID: 5465 RVA: 0x0009C58C File Offset: 0x0009A78C
	private void OnEnable()
	{
		if (this._slot2Mode == AnimationAudioComponent.eSlot2Mode.AnimationEvent && this._audioEventSlot2 != FusionAudio.eEvent.None)
		{
			FusionAudio.PostEvent(this._audioEventSlot2, this._gameObjectSlot2, true);
			this._slot2State = AnimationAudioComponent.eSlot2State.OnLoopPlaying;
		}
	}

	// Token: 0x0600155A RID: 5466 RVA: 0x0009C5CC File Offset: 0x0009A7CC
	private void OnDisable()
	{
		if (this._slot2State == AnimationAudioComponent.eSlot2State.OnLoopPlaying)
		{
			FusionAudio.PostEvent(this._audioEventSlot2, this._gameObjectSlot2, false);
			this._slot2State = AnimationAudioComponent.eSlot2State.Idle;
		}
	}

	// Token: 0x0600155B RID: 5467 RVA: 0x0009C600 File Offset: 0x0009A800
	private void OnDestroy()
	{
		if (this._slot2State == AnimationAudioComponent.eSlot2State.OnLoopPlaying)
		{
			FusionAudio.PostEvent(this._audioEventSlot2, this._gameObjectSlot2, false);
			this._slot2State = AnimationAudioComponent.eSlot2State.Idle;
		}
	}

	// Token: 0x0600155C RID: 5468 RVA: 0x0009C634 File Offset: 0x0009A834
	public void AnimAudioEventSlot1Start(string eventData)
	{
		if (this._audioEventSlot1 != FusionAudio.eEvent.None && this._gameObjectSlot1 != null)
		{
			FusionAudio.PostEvent(this._audioEventSlot1, this._gameObjectSlot1, true);
		}
	}

	// Token: 0x0600155D RID: 5469 RVA: 0x0009C668 File Offset: 0x0009A868
	public void AnimAudioEventSlot1Stop(string eventData)
	{
		if (this._audioEventSlot1 != FusionAudio.eEvent.None && this._gameObjectSlot1 != null)
		{
			FusionAudio.PostEvent(this._audioEventSlot1, this._gameObjectSlot1, false);
		}
	}

	// Token: 0x0600155E RID: 5470 RVA: 0x0009C69C File Offset: 0x0009A89C
	public void AnimAudioEventSlot2Start(string eventData)
	{
		if (this._slot2Mode == AnimationAudioComponent.eSlot2Mode.AnimationEvent && this._audioEventSlot2 != FusionAudio.eEvent.None && this._gameObjectSlot2 != null)
		{
			FusionAudio.PostEvent(this._audioEventSlot2, this._gameObjectSlot2, true);
		}
	}

	// Token: 0x0600155F RID: 5471 RVA: 0x0009C6E4 File Offset: 0x0009A8E4
	public void AnimAudioEventSlot2Stop(string eventData)
	{
		if (this._slot2Mode == AnimationAudioComponent.eSlot2Mode.AnimationEvent && this._audioEventSlot2 != FusionAudio.eEvent.None && this._gameObjectSlot2 != null)
		{
			FusionAudio.PostEvent(this._audioEventSlot2, this._gameObjectSlot2, false);
		}
	}

	// Token: 0x040011D1 RID: 4561
	[HideInInspector]
	public FusionAudio.eEvent _audioEventSlot1;

	// Token: 0x040011D2 RID: 4562
	[HideInInspector]
	public FusionAudio.eEvent _audioEventSlot2;

	// Token: 0x040011D3 RID: 4563
	public AnimationAudioComponent.eSlot2Mode _slot2Mode;

	// Token: 0x040011D4 RID: 4564
	private GameObject _gameObjectSlot1;

	// Token: 0x040011D5 RID: 4565
	private GameObject _gameObjectSlot2;

	// Token: 0x040011D6 RID: 4566
	private AnimationAudioComponent.eSlot2State _slot2State;

	// Token: 0x02000290 RID: 656
	public enum eSlot2Mode
	{
		// Token: 0x040011D8 RID: 4568
		AnimationEvent,
		// Token: 0x040011D9 RID: 4569
		LoopWhileEnabled
	}

	// Token: 0x02000291 RID: 657
	private enum eSlot2State
	{
		// Token: 0x040011DB RID: 4571
		None,
		// Token: 0x040011DC RID: 4572
		Idle,
		// Token: 0x040011DD RID: 4573
		OnLoopPlaying
	}
}
