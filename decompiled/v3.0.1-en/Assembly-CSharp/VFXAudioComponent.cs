using System;
using UnityEngine;

// Token: 0x0200036C RID: 876
public class VFXAudioComponent : MonoBehaviour
{
	// Token: 0x06001F46 RID: 8006 RVA: 0x000C9E90 File Offset: 0x000C8090
	private void Awake()
	{
		this._state = VFXAudioComponent.eState.Idle;
		this._firstEnableEventReceived = false;
	}

	// Token: 0x06001F47 RID: 8007 RVA: 0x000C9EA0 File Offset: 0x000C80A0
	private void OnEnable()
	{
		if (this._firstEnableEventReceived || this._dontIgnoreFirstEnable)
		{
			if (this._audioEventStart != FusionAudio.eEvent.None)
			{
				FusionAudio.PostEvent(this._audioEventStart, base.gameObject, true);
			}
			VFXAudioComponent.eState eState = VFXAudioComponent.eState.None;
			if (this._state == VFXAudioComponent.eState.OffLoopPlaying)
			{
				FusionAudio.PostEvent(this._audioEventOffLoop, base.gameObject, false);
				eState = VFXAudioComponent.eState.Idle;
			}
			if (this._audioEventOnLoop != FusionAudio.eEvent.None)
			{
				FusionAudio.PostEvent(this._audioEventOnLoop, base.gameObject, true);
				eState = VFXAudioComponent.eState.OnLoopPlaying;
			}
			if (eState != VFXAudioComponent.eState.None)
			{
				this._state = eState;
			}
		}
		if (!this._firstEnableEventReceived)
		{
			this._firstEnableEventReceived = true;
		}
	}

	// Token: 0x06001F48 RID: 8008 RVA: 0x000C9F48 File Offset: 0x000C8148
	private void OnDisable()
	{
		if (this._audioEventStop != FusionAudio.eEvent.None)
		{
			FusionAudio.PostEvent(this._audioEventStop, base.gameObject, true);
		}
		VFXAudioComponent.eState eState = VFXAudioComponent.eState.None;
		if (this._state == VFXAudioComponent.eState.OnLoopPlaying)
		{
			FusionAudio.PostEvent(this._audioEventOnLoop, base.gameObject, false);
			eState = VFXAudioComponent.eState.Idle;
		}
		if (this._audioEventOffLoop != FusionAudio.eEvent.None)
		{
			FusionAudio.PostEvent(this._audioEventOffLoop, base.gameObject, true);
			eState = VFXAudioComponent.eState.OffLoopPlaying;
		}
		if (eState != VFXAudioComponent.eState.None)
		{
			this._state = eState;
		}
	}

	// Token: 0x06001F49 RID: 8009 RVA: 0x000C9FC4 File Offset: 0x000C81C4
	private void OnDestroy()
	{
		switch (this._state)
		{
		case VFXAudioComponent.eState.OffLoopPlaying:
			FusionAudio.PostEvent(this._audioEventOffLoop, base.gameObject, false);
			break;
		case VFXAudioComponent.eState.OnLoopPlaying:
			FusionAudio.PostEvent(this._audioEventOnLoop, base.gameObject, false);
			break;
		}
	}

	// Token: 0x06001F4A RID: 8010 RVA: 0x000CA028 File Offset: 0x000C8228
	private void Log(string msg)
	{
		string message = string.Format("VFXAudioComponent: {0}({1}) {2}  State={3}", new object[]
		{
			base.gameObject.name,
			base.gameObject.GetInstanceID(),
			msg,
			this._state
		});
		FusionAudio.LogDebugInfo(message);
	}

	// Token: 0x06001F4B RID: 8011 RVA: 0x000CA080 File Offset: 0x000C8280
	private void LogVerbose(string msg)
	{
		if (this._showVerboseLog)
		{
			string message = string.Format("VFXAudioComponent: {0}({1}) {2}  State={3}", new object[]
			{
				base.gameObject.name,
				base.gameObject.GetInstanceID(),
				msg,
				this._state
			});
			FusionAudio.LogDebugInfo(message);
		}
	}

	// Token: 0x040017E0 RID: 6112
	[HideInInspector]
	public FusionAudio.eEvent _audioEventStart;

	// Token: 0x040017E1 RID: 6113
	[HideInInspector]
	public FusionAudio.eEvent _audioEventOnLoop;

	// Token: 0x040017E2 RID: 6114
	[HideInInspector]
	public FusionAudio.eEvent _audioEventOffLoop;

	// Token: 0x040017E3 RID: 6115
	[HideInInspector]
	public FusionAudio.eEvent _audioEventStop;

	// Token: 0x040017E4 RID: 6116
	public bool _dontIgnoreFirstEnable;

	// Token: 0x040017E5 RID: 6117
	public bool _showVerboseLog;

	// Token: 0x040017E6 RID: 6118
	private VFXAudioComponent.eState _state;

	// Token: 0x040017E7 RID: 6119
	private bool _firstEnableEventReceived;

	// Token: 0x0200036D RID: 877
	private enum eState
	{
		// Token: 0x040017E9 RID: 6121
		None,
		// Token: 0x040017EA RID: 6122
		Idle,
		// Token: 0x040017EB RID: 6123
		OffLoopPlaying,
		// Token: 0x040017EC RID: 6124
		OnLoopPlaying
	}
}
