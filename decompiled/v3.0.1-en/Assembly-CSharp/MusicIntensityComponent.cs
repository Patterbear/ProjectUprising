using System;
using UnityEngine;

// Token: 0x02000321 RID: 801
public class MusicIntensityComponent : MonoBehaviour
{
	// Token: 0x06001B42 RID: 6978 RVA: 0x000B7F20 File Offset: 0x000B6120
	public virtual void Awake()
	{
		EventManager.instance.AddListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart), 0);
	}

	// Token: 0x06001B43 RID: 6979 RVA: 0x000B7F3C File Offset: 0x000B613C
	private void OnEnable()
	{
		if (this._setIntensityTriggerType == MusicIntensityComponent.eSetIntensityTriggerType.OnEnable)
		{
			EventManager.instance.Raise(new MusicSetIntensityLevelEvent(this._musicLevel, this.setIntensityAction == MusicIntensityComponent.eSetIntensityAction.PlayMusicIntensityLevel));
		}
	}

	// Token: 0x06001B44 RID: 6980 RVA: 0x000B7F68 File Offset: 0x000B6168
	private void OnDisable()
	{
		if (this._setIntensityTriggerType == MusicIntensityComponent.eSetIntensityTriggerType.OnDisable)
		{
			EventManager.instance.Raise(new MusicSetIntensityLevelEvent(this._musicLevel, this.setIntensityAction == MusicIntensityComponent.eSetIntensityAction.PlayMusicIntensityLevel));
		}
	}

	// Token: 0x06001B45 RID: 6981 RVA: 0x000B7FA0 File Offset: 0x000B61A0
	private void OnDestroy()
	{
		EventManager.instance.RemoveListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart));
	}

	// Token: 0x06001B46 RID: 6982 RVA: 0x000B7FB8 File Offset: 0x000B61B8
	private void OnLevelStart(LevelStartEvent e)
	{
		if (this._setIntensityTriggerType == MusicIntensityComponent.eSetIntensityTriggerType.OnLevelStart && !this._levelStartEventReceived)
		{
			EventManager.instance.Raise(new MusicSetIntensityLevelEvent(this._musicLevel, this.setIntensityAction == MusicIntensityComponent.eSetIntensityAction.PlayMusicIntensityLevel));
		}
		this._levelStartEventReceived = true;
	}

	// Token: 0x04001576 RID: 5494
	[SerializeField]
	public MusicIntensityComponent.eSetIntensityTriggerType _setIntensityTriggerType;

	// Token: 0x04001577 RID: 5495
	[SerializeField]
	public FusionAudio.eDungeonMusicLevel _musicLevel;

	// Token: 0x04001578 RID: 5496
	[SerializeField]
	public MusicIntensityComponent.eSetIntensityAction setIntensityAction;

	// Token: 0x04001579 RID: 5497
	private bool _levelStartEventReceived;

	// Token: 0x02000322 RID: 802
	public enum eSetIntensityTriggerType
	{
		// Token: 0x0400157B RID: 5499
		OnEnable,
		// Token: 0x0400157C RID: 5500
		OnDisable,
		// Token: 0x0400157D RID: 5501
		OnLevelStart
	}

	// Token: 0x02000323 RID: 803
	public enum eSetIntensityAction
	{
		// Token: 0x0400157F RID: 5503
		PlayMusicIntensityLevel,
		// Token: 0x04001580 RID: 5504
		StopMusicIntensityLevel
	}
}
