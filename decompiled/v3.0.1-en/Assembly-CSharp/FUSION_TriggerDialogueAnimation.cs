using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x020006C1 RID: 1729
[ActionCategory("Fusion")]
public class FUSION_TriggerDialogueAnimation : FsmStateAction
{
	// Token: 0x0600346F RID: 13423 RVA: 0x001287E8 File Offset: 0x001269E8
	public override void OnEnter()
	{
		base.OnEnter();
		GameObject gameObject = CharacterComponent.FindCharacter(this.animationTrack.characterToUse, SpawnerLocationComponent.eConversationTag.None);
		if (null != gameObject)
		{
			string empty = string.Empty;
			AnimationClip animationOverrideClip = AnimationSequence.AnimationTrack.GetAnimationOverrideClip(this.animationTrack, gameObject, ref empty);
			AnimationSequence.SetAnimationState(this.animationTrack.animationToPlay, gameObject.GetComponent<CharacterComponent>(), this.animationTrack.doLoop, this.animationTrack.doFastStart, this.animationTrack.doCommExit, this.animationTrack.doEnterTransition, this.animationTrack.doExitTransition, this.animationTrack.isSequence);
			if (animationOverrideClip != null)
			{
				AnimationSequence.SwapAnimation(gameObject, animationOverrideClip, empty, this.animationTrack.animationToPlay);
			}
		}
		base.Finish();
	}

	// Token: 0x04003C82 RID: 15490
	public AnimationSequence.AnimationTrack animationTrack = new AnimationSequence.AnimationTrack();
}
