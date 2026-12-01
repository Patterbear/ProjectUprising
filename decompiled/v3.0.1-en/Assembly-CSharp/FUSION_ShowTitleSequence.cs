using System;
using System.Collections;
using EB;
using EB.Sparx;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x020006AD RID: 1709
[ActionCategory("Fusion")]
public class FUSION_ShowTitleSequence : FsmStateAction
{
	// Token: 0x06003432 RID: 13362 RVA: 0x001277C8 File Offset: 0x001259C8
	public override void OnEnter()
	{
		base.OnEnter();
		GameEngine.Instance.LoginListener.LogoffEvent += this.OnLogoff;
		Coroutines.Run(this.Enter());
	}

	// Token: 0x06003433 RID: 13363 RVA: 0x00127804 File Offset: 0x00125A04
	private void OnLogoff(string error, Response response)
	{
		this.DestroyAndFinish();
	}

	// Token: 0x06003434 RID: 13364 RVA: 0x0012780C File Offset: 0x00125A0C
	private IEnumerator Enter()
	{
		while (UIUtils.IsLoadingScreenUp && !UIUtils.IsInLoadingTransition)
		{
			yield return null;
		}
		StoryQuestGiverManager.Instance.Indicator.HideIndicators(true);
		this.titleSequences = this.sequence.LoadTitleSequencePrefabs();
		this.listeners = new TitleCinematicEventListener[this.titleSequences.Length];
		if (this.titleSequences != null && this.titleSequences[0] != null)
		{
			UIHierarchyHelper.Instance.ShowRegularHUD(false, this.hudFadeOutTime);
			if (OpeningAndClosingSequence.instance != null)
			{
				OpeningAndClosingSequence.instance.shouldShowHUDAfterOpening = false;
			}
			TitleSequence.currentTitleSequence = this.sequence;
			this._ducking = new AudioManager.DuckingSetting();
			this._ducking.folders = (AudioManager.eSoundFolders.Ambience | AudioManager.eSoundFolders.Music);
			this._ducking.Apply();
			for (int i = 0; i < this.titleSequences.Length; i++)
			{
				this.listeners[i] = this.titleSequences[i].GetComponentInChildren<TitleCinematicEventListener>();
				if (this.listeners[i] == null)
				{
					DebugSystem.LogError("Failed to find event listener on title sequence");
					base.Finish();
					yield break;
				}
				this.listeners[i].animActive = true;
				this.listeners[i].AnimationEndEvent += this.OnAnimationEnd;
				this.listeners[i].PlayNextAnimationEvent += this.ActivateNextSequence;
				this.listeners[i].EndAllAnimationEvent += this.OnAnimationEndAll;
			}
			this.titleSequences[0].SetActive(true);
			this.activeSequences = 1;
			this.lastActiveSequence = 0;
			yield break;
		}
		DebugSystem.LogError("Failed to place title sequence");
		base.Finish();
		yield break;
	}

	// Token: 0x06003435 RID: 13365 RVA: 0x00127828 File Offset: 0x00125A28
	private void ActivateNextSequence()
	{
		this.lastActiveSequence++;
		this.ActivateSequence(this.lastActiveSequence);
	}

	// Token: 0x06003436 RID: 13366 RVA: 0x00127844 File Offset: 0x00125A44
	private void ActivateSequence(int index)
	{
		if (index < this.titleSequences.Length)
		{
			this.titleSequences[index].SetActive(true);
			this.lastActiveSequence = ((this.activeSequences > index) ? index : this.activeSequences);
			this.activeSequences++;
		}
		else
		{
			DebugSystem.LogWarning("Trying to play next animation out of range");
		}
	}

	// Token: 0x06003437 RID: 13367 RVA: 0x001278A8 File Offset: 0x00125AA8
	public override void OnExit()
	{
		GameEngine.Instance.LoginListener.LogoffEvent -= this.OnLogoff;
		FusionAudio.PostEvent(TitleSequence.currentTitleSequence.GetSequenceAudioEvent(), false);
		this.DestroyAndFinish();
	}

	// Token: 0x06003438 RID: 13368 RVA: 0x001278E8 File Offset: 0x00125AE8
	public void OnAnimationEndAll()
	{
		this.OnAnimationEnd();
		if (this.activeSequences > 0)
		{
			DebugSystem.LogWarning("Trying to end all sequences when {0} are still playing", new object[]
			{
				this.activeSequences
			});
		}
		OpaqueScreenHUDLogic.Instance().FadeToOpaque(0f, false);
		Leaderboards.ReportStoryProgress((this.sequence != eTitleSequence.Act2Title) ? 1 : 2);
		Coroutines.NextFrame(delegate
		{
			if (this == null)
			{
				return;
			}
			this.DestroyAndFinish();
		});
	}

	// Token: 0x06003439 RID: 13369 RVA: 0x00127960 File Offset: 0x00125B60
	public void OnAnimationEnd()
	{
		this.activeSequences--;
	}

	// Token: 0x0600343A RID: 13370 RVA: 0x00127970 File Offset: 0x00125B70
	private void DestroyAndFinish()
	{
		if (this._wasCleanedUp)
		{
			return;
		}
		this._wasCleanedUp = true;
		if (OpeningAndClosingSequence.instance != null)
		{
			OpeningAndClosingSequence.instance.shouldShowHUDAfterOpening = true;
		}
		this._ducking.Revert();
		for (int i = 0; i < this.titleSequences.Length; i++)
		{
			UnityEngine.Object.Destroy(this.titleSequences[i]);
		}
		if (GameStateManager.Instance.State == eGameState.Overworld)
		{
			OpaqueScreenHUDLogic.Instance().FadeToTransparent(0.5f, true);
		}
		StoryQuestGiverManager.Instance.Indicator.HideIndicators(false);
		UnityEngine.Time.timeScale = 1f;
		base.Finish();
	}

	// Token: 0x04003C4A RID: 15434
	public float hudFadeOutTime;

	// Token: 0x04003C4B RID: 15435
	public float hudFadeInTime;

	// Token: 0x04003C4C RID: 15436
	public eTitleSequence sequence;

	// Token: 0x04003C4D RID: 15437
	private GameObject[] titleSequences;

	// Token: 0x04003C4E RID: 15438
	private TitleCinematicEventListener[] listeners;

	// Token: 0x04003C4F RID: 15439
	private AudioManager.DuckingSetting _ducking;

	// Token: 0x04003C50 RID: 15440
	private GameObject[] sequencePrefabs;

	// Token: 0x04003C51 RID: 15441
	private int activeSequences;

	// Token: 0x04003C52 RID: 15442
	private int lastActiveSequence;

	// Token: 0x04003C53 RID: 15443
	private bool _wasCleanedUp;
}
