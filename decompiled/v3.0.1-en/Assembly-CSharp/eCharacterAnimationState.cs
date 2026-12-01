using System;

// Token: 0x0200023C RID: 572
public enum eCharacterAnimationState
{
	// Token: 0x04000F7E RID: 3966
	[AnimationStringValue("Base Layer.Idle")]
	Idle,
	// Token: 0x04000F7F RID: 3967
	[AnimationStringValue("Base Layer.IdleAlertToRelaxed")]
	IdleAlertToRelaxed,
	// Token: 0x04000F80 RID: 3968
	[AnimationStringValue("Base Layer.Attack")]
	Attack,
	// Token: 0x04000F81 RID: 3969
	[AnimationStringValue("Base Layer.Attack Chain")]
	AttackChain,
	// Token: 0x04000F82 RID: 3970
	[AnimationStringValue("Base Layer.Attack States.Combo Attack 1")]
	ComboAttack1,
	// Token: 0x04000F83 RID: 3971
	[AnimationStringValue("Base Layer.Attack States.Attack 02")]
	ComboAttack2,
	// Token: 0x04000F84 RID: 3972
	[AnimationStringValue("Base Layer.Attack States.Attack 03")]
	ComboAttack3,
	// Token: 0x04000F85 RID: 3973
	[AnimationStringValue("Base Layer.Attack States.Attack 04")]
	ComboAttack4,
	// Token: 0x04000F86 RID: 3974
	[AnimationStringValue("Base Layer.Attack States.Attack 05")]
	ComboAttack5,
	// Token: 0x04000F87 RID: 3975
	[AnimationStringValue("Base Layer.Attack States.Idle To Aim")]
	IdleToAim,
	// Token: 0x04000F88 RID: 3976
	[AnimationStringValue("Base Layer.Attack States.Aim To Idle")]
	AimToIdle,
	// Token: 0x04000F89 RID: 3977
	[AnimationStringValue("Base Layer.Attack States.Random Attack")]
	RandomAttack1,
	// Token: 0x04000F8A RID: 3978
	[AnimationStringValue("Base Layer.Attack States.Random Attack 0")]
	RandomAttack2,
	// Token: 0x04000F8B RID: 3979
	[AnimationStringValue("Base Layer.Death")]
	Death,
	// Token: 0x04000F8C RID: 3980
	[AnimationStringValue("Base Layer.Locomotion")]
	Locomotion,
	// Token: 0x04000F8D RID: 3981
	[AnimationStringValue("Base Layer.Transform")]
	Transform,
	// Token: 0x04000F8E RID: 3982
	[AnimationStringValue("Base Layer.Casting States.Cast (Start)")]
	CastStart,
	// Token: 0x04000F8F RID: 3983
	[AnimationStringValue("Base Layer.Casting States.Cast (Loop)")]
	CastLoop,
	// Token: 0x04000F90 RID: 3984
	[AnimationStringValue("Base Layer.Casting States.Cast (End)")]
	CastEnd,
	// Token: 0x04000F91 RID: 3985
	[AnimationStringValue("Base Layer.Strafing States.Strafe")]
	Strafe,
	// Token: 0x04000F92 RID: 3986
	[AnimationStringValue("Base Layer.Strafing States.Attack")]
	StrafeAttack,
	// Token: 0x04000F93 RID: 3987
	[AnimationStringValue("Base Layer.Charge Attack States.Begin Charge")]
	BeginCharge,
	// Token: 0x04000F94 RID: 3988
	[AnimationStringValue("Base Layer.Charge Attack States.Loop Charge")]
	LoopCharge,
	// Token: 0x04000F95 RID: 3989
	[AnimationStringValue("Base Layer.Charge Attack States.Release Charge")]
	ReleaseCharge,
	// Token: 0x04000F96 RID: 3990
	[AnimationStringValue("Base Layer.Interrupt")]
	Interrupt,
	// Token: 0x04000F97 RID: 3991
	[AnimationStringValue("Base Layer.Interact")]
	Interact,
	// Token: 0x04000F98 RID: 3992
	[AnimationStringValue("Base Layer.PostSpawnLoop")]
	PostSpawnLoop,
	// Token: 0x04000F99 RID: 3993
	[AnimationStringValue("Base Layer.PostSpawnToIdle")]
	PostSpawnToIdle,
	// Token: 0x04000F9A RID: 3994
	[AnimationStringValue("Base Layer.Special Animation")]
	SpecialAnimation,
	// Token: 0x04000F9B RID: 3995
	[AnimationStringValue("Base Layer.Special Animation Loop")]
	SpecialAnimationLoop,
	// Token: 0x04000F9C RID: 3996
	[AnimationStringValue("Base Layer.Dodge.Dodge Right")]
	DodgeRight,
	// Token: 0x04000F9D RID: 3997
	[AnimationStringValue("Base Layer.Dodge.Dodge Left")]
	DodgeLeft,
	// Token: 0x04000F9E RID: 3998
	[AnimationStringValue("Base Layer.Dodge.Dodge Forward")]
	DodgeForward,
	// Token: 0x04000F9F RID: 3999
	[AnimationStringValue("Base Layer.Dodge.Dodge Back")]
	DodgeBack,
	// Token: 0x04000FA0 RID: 4000
	[AnimationStringValue("Base Layer.Dialogue.Enter")]
	DialogueEnter,
	// Token: 0x04000FA1 RID: 4001
	[AnimationStringValue("Base Layer.Dialogue.Exit")]
	DialogueExit,
	// Token: 0x04000FA2 RID: 4002
	[AnimationStringValue("Base Layer.Dialogue.Idle")]
	DialogueIdle,
	// Token: 0x04000FA3 RID: 4003
	[AnimationStringValue("Base Layer.Dialogue.FallbackIdle")]
	DialogueFallbackIdle,
	// Token: 0x04000FA4 RID: 4004
	[AnimationStringValue("Base Layer.Dialogue.Calm")]
	DialogueCalm,
	// Token: 0x04000FA5 RID: 4005
	[AnimationStringValue("Base Layer.Dialogue.Aggressive")]
	DialogueAggressive,
	// Token: 0x04000FA6 RID: 4006
	[AnimationStringValue("Base Layer.Dialogue.Persuade")]
	DialoguePersuade,
	// Token: 0x04000FA7 RID: 4007
	[AnimationStringValue("Base Layer.Dialogue.Listen")]
	DialogueListen,
	// Token: 0x04000FA8 RID: 4008
	[AnimationStringValue("Base Layer.Dialogue.Skeptical")]
	DialogueSkeptical,
	// Token: 0x04000FA9 RID: 4009
	[AnimationStringValue("Base Layer.Dialogue.SetAnimation")]
	DialogueSetAnimation,
	// Token: 0x04000FAA RID: 4010
	[AnimationStringValue("Base Layer.Dialogue.SetAnimationB")]
	DialogueSetAnimationB,
	// Token: 0x04000FAB RID: 4011
	[AnimationStringValue("Base Layer.Dialogue.SetAnimationC")]
	DialogueSetAnimationC,
	// Token: 0x04000FAC RID: 4012
	[AnimationStringValue("Base Layer.Dialogue.Communicator.CommunicatorEnter")]
	DialogueCommunicatorCommunicatorEnter,
	// Token: 0x04000FAD RID: 4013
	[AnimationStringValue("Base Layer.Dialogue.Communicator.CommunicatorTalk")]
	DialogueCommunicatorCommunicatorTalk,
	// Token: 0x04000FAE RID: 4014
	[AnimationStringValue("Base Layer.Dialogue.Communicator.CommunicatorListen")]
	DialogueCommunicatorCommunicatorListen,
	// Token: 0x04000FAF RID: 4015
	[AnimationStringValue("Base Layer.Dialogue.Communicator.CommunicatorExit")]
	DialogueCommunicatorCommunicatorExit,
	// Token: 0x04000FB0 RID: 4016
	[AnimationStringValue("Base Layer.SpeciesSelection.End")]
	SpeciesSelectionEnd,
	// Token: 0x04000FB1 RID: 4017
	[AnimationStringValue("Base Layer.Equip")]
	Equip,
	// Token: 0x04000FB2 RID: 4018
	[AnimationStringValue("Base Layer.Flourish")]
	Flourish,
	// Token: 0x04000FB3 RID: 4019
	[AnimationStringValue("Base Layer.Selected")]
	Selected,
	// Token: 0x04000FB4 RID: 4020
	[AnimationStringValue("Base Layer.PortraitPose")]
	Portrait
}
