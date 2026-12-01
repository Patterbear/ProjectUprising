using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000293 RID: 659
[System.Serializable]
public class AnimationSequence
{
	// Token: 0x17000301 RID: 769
	// (get) Token: 0x06001566 RID: 5478 RVA: 0x0009C7F0 File Offset: 0x0009A9F0
	// (set) Token: 0x06001567 RID: 5479 RVA: 0x0009C7F8 File Offset: 0x0009A9F8
	public bool IsExpanded { get; set; }

	// Token: 0x06001568 RID: 5480 RVA: 0x0009C804 File Offset: 0x0009AA04
	public static void SetAnimationState(eDialogueAnimationSubState animationToPlay, CharacterComponent charTarget, bool loop, bool fastStart, bool commExit, bool doEnterTransition, bool doExitTransition, bool isSequence)
	{
		if (null == charTarget || animationToPlay == eDialogueAnimationSubState.None)
		{
			return;
		}
		if (animationToPlay != eDialogueAnimationSubState.Enter)
		{
			if (animationToPlay != eDialogueAnimationSubState.Exit)
			{
				AnimationSequence.SetAnimationStateInternal(animationToPlay, charTarget, loop, fastStart, commExit, doEnterTransition, doExitTransition, isSequence);
			}
			else
			{
				AnimationSequence.SetAnimationStateInternal(animationToPlay, charTarget, false, false, commExit, doEnterTransition, doExitTransition, false);
				charTarget.State = eCharacterState.Idle;
			}
		}
		else
		{
			AnimationSequence.SetAnimationStateInternal(animationToPlay, charTarget, false, fastStart, false, doEnterTransition, doExitTransition, false);
		}
	}

	// Token: 0x06001569 RID: 5481 RVA: 0x0009C880 File Offset: 0x0009AA80
	public bool ContainsTracks()
	{
		return this.animations.Count > 0;
	}

	// Token: 0x0600156A RID: 5482 RVA: 0x0009C890 File Offset: 0x0009AA90
	public void Execute()
	{
		for (int i = 0; i < this.animations.Count; i++)
		{
			GameObject gameObject = CharacterComponent.FindCharacter(this.animations[i].characterToUse, this.animations[i].characterToUseConversationTag);
			if (null != gameObject)
			{
				CharacterComponent component = gameObject.GetComponent<CharacterComponent>();
				if (null != component && this.animations[i].animationToPlay != eDialogueAnimationSubState.Enter && this.animations[i].animationToPlay != eDialogueAnimationSubState.Exit && this.animations[i].animationToPlay != eDialogueAnimationSubState.None)
				{
					Interaction activeInteraction = Dialogue.GetActiveInteraction();
					if (activeInteraction != null)
					{
						activeInteraction.FlagCharacterAsAnimated(component);
					}
					AnimationSequence.SetAnimationStateInternal(this.animations[i].animationToPlay, component, this.animations[i].doLoop, this.animations[i].doFastStart, this.animations[i].doCommExit, this.animations[i].doEnterTransition, this.animations[i].doExitTransition, this.animations[i].isSequence);
					string empty = string.Empty;
					AnimationClip animationOverrideClip = AnimationSequence.AnimationTrack.GetAnimationOverrideClip(this.animations[i], component.gameObject, ref empty);
					if (animationOverrideClip != null)
					{
						AnimationSequence.SwapAnimation(component.gameObject, animationOverrideClip, empty, this.animations[i].animationToPlay);
					}
				}
			}
		}
	}

	// Token: 0x0600156B RID: 5483 RVA: 0x0009CA24 File Offset: 0x0009AC24
	private static void SetAnimationStateInternal(eDialogueAnimationSubState animationStateToPlay, CharacterComponent charTarget, bool doLoop, bool doFastStart, bool doCommExit, bool doEnterTransition, bool doExitTransition, bool isSequence)
	{
		if (charTarget.State != eCharacterState.Dialogue)
		{
			charTarget.State = eCharacterState.Dialogue;
		}
		DialogueStateHandler specialHandler = charTarget.CurrentHandler as DialogueStateHandler;
		if (specialHandler != null)
		{
			if (specialHandler.AnimController.GetInteger(eCharacterAnimationParameter.DialogueAnimationSubState) == 0 && !doFastStart && !specialHandler.AnimController.IsAnimationDefault("Player_Anim_Dialog_Enter") && !specialHandler.AnimController.IsAnimationOneFrameDefault("Player_Anim_Dialog_Enter"))
			{
				specialHandler.SetAnimationState(eDialogueAnimationSubState.Enter, false, false, false, false, false, false, false);
				Coroutines.NextFrame(delegate
				{
					if (specialHandler == null)
					{
						if (charTarget == null)
						{
							return;
						}
						specialHandler = (charTarget.CurrentHandler as DialogueStateHandler);
					}
					if (specialHandler != null)
					{
						specialHandler.SetAnimationState(animationStateToPlay, doLoop, doFastStart, doCommExit, doEnterTransition, doExitTransition, true, false);
					}
				});
			}
			else
			{
				specialHandler.SetAnimationState(animationStateToPlay, doLoop, doFastStart, doCommExit, doEnterTransition, doExitTransition, isSequence, true);
			}
		}
	}

	// Token: 0x0600156C RID: 5484 RVA: 0x0009CB60 File Offset: 0x0009AD60
	public void CharactersUsed(HashSet<CharacterModel> charactersOut)
	{
		if (charactersOut == null || this.animations == null || this.animations.Count < 1)
		{
			return;
		}
		for (int i = 0; i < this.animations.Count; i++)
		{
			if (this.animations[i].characterToUse != null)
			{
				charactersOut.Add(this.animations[i].characterToUse);
			}
		}
	}

	// Token: 0x0600156D RID: 5485 RVA: 0x0009CBE0 File Offset: 0x0009ADE0
	public static void SwapAnimation(GameObject target, AnimationClip clip, string clipName, eDialogueAnimationSubState dialogueState = eDialogueAnimationSubState.None)
	{
		if (clip != null && target != null)
		{
			AnimationController component = target.GetComponent<AnimationController>();
			if (component != null)
			{
				AnimationSwapSystem componentInChildren = component.GetComponentInChildren<AnimationSwapSystem>();
				if (componentInChildren != null)
				{
					if (dialogueState != eDialogueAnimationSubState.SetAnimationB)
					{
						if (dialogueState != eDialogueAnimationSubState.SetAnimationC)
						{
							if (dialogueState != eDialogueAnimationSubState.SetAnimation)
							{
							}
							componentInChildren.SetDialogueSpecificSpecialAnimation(clip, clipName, eDialogueAnimationSubState.SetAnimation);
						}
						else
						{
							componentInChildren.SetDialogueSpecificSpecialAnimation(clip, clipName, eDialogueAnimationSubState.SetAnimationC);
						}
					}
					else
					{
						componentInChildren.SetDialogueSpecificSpecialAnimation(clip, clipName, eDialogueAnimationSubState.SetAnimationB);
					}
				}
				else
				{
					UnityEngine.Debug.LogWarning("Target: " + target.name + " has no AnimationSwapSystem component attached to it and cannot use custom animation: " + clipName);
				}
			}
		}
	}

	// Token: 0x040011E1 RID: 4577
	private const string _enterAnim = "Player_Anim_Dialog_Enter";

	// Token: 0x040011E2 RID: 4578
	public List<AnimationSequence.AnimationTrack> animations = new List<AnimationSequence.AnimationTrack>();

	// Token: 0x02000294 RID: 660
	[System.Serializable]
	public class AnimationTrack
	{
		// Token: 0x17000302 RID: 770
		// (get) Token: 0x0600156F RID: 5487 RVA: 0x0009CCC8 File Offset: 0x0009AEC8
		// (set) Token: 0x06001570 RID: 5488 RVA: 0x0009CCD0 File Offset: 0x0009AED0
		public bool IsExpanded { get; set; }

		// Token: 0x06001571 RID: 5489 RVA: 0x0009CCDC File Offset: 0x0009AEDC
		public static AnimationClip GetAnimationOverrideClip(AnimationSequence.AnimationTrack animationTrack, GameObject gameObjectTarget, ref string customAnimClipFileName)
		{
			AnimationClip animationClip = null;
			if (animationTrack.animationClipToUse != null && animationTrack.animationClipToUse.Value != null)
			{
				animationClip = (animationTrack.animationClipToUse.Value as AnimationClip);
				customAnimClipFileName = animationTrack.animationClipToUse.fileName;
			}
			if (animationClip == null)
			{
				Controller component = gameObjectTarget.GetComponent<Controller>();
				if (component != null)
				{
					if (component.CharacterModel.gender == eGender.Female && animationTrack.femaleAnimationClipToUse != null && animationTrack.femaleAnimationClipToUse.Value != null)
					{
						animationClip = (animationTrack.femaleAnimationClipToUse.Value as AnimationClip);
						customAnimClipFileName = animationTrack.femaleAnimationClipToUse.fileName;
					}
					else if (component.CharacterModel.gender == eGender.Male && animationTrack.maleAnimationClipToUse != null && animationTrack.maleAnimationClipToUse.Value != null)
					{
						animationClip = (animationTrack.maleAnimationClipToUse.Value as AnimationClip);
						customAnimClipFileName = animationTrack.maleAnimationClipToUse.fileName;
					}
				}
			}
			return animationClip;
		}

		// Token: 0x040011E4 RID: 4580
		public CharacterModel characterToUse;

		// Token: 0x040011E5 RID: 4581
		public SpawnerLocationComponent.eConversationTag characterToUseConversationTag;

		// Token: 0x040011E6 RID: 4582
		public eDialogueAnimationSubState animationToPlay;

		// Token: 0x040011E7 RID: 4583
		public ResourcesReference animationClipToUse = new ResourcesReference();

		// Token: 0x040011E8 RID: 4584
		public ResourcesReference maleAnimationClipToUse = new ResourcesReference();

		// Token: 0x040011E9 RID: 4585
		public ResourcesReference femaleAnimationClipToUse = new ResourcesReference();

		// Token: 0x040011EA RID: 4586
		public bool doLoop;

		// Token: 0x040011EB RID: 4587
		public bool doFastStart;

		// Token: 0x040011EC RID: 4588
		public bool doCommExit;

		// Token: 0x040011ED RID: 4589
		public bool doEnterTransition;

		// Token: 0x040011EE RID: 4590
		public bool doExitTransition;

		// Token: 0x040011EF RID: 4591
		public bool isSequence;
	}
}
