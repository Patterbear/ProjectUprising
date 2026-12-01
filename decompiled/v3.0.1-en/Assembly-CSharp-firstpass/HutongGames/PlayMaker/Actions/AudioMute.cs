using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000704 RID: 1796
	[Tooltip("Mute/unmute the Audio Clip played by an Audio Source component on a Game Object.")]
	[ActionCategory(ActionCategory.Audio)]
	public class AudioMute : FsmStateAction
	{
		// Token: 0x060032A3 RID: 12963 RVA: 0x000DB11C File Offset: 0x000D931C
		public override void Reset()
		{
			this.gameObject = null;
			this.mute = false;
		}

		// Token: 0x060032A4 RID: 12964 RVA: 0x000DB134 File Offset: 0x000D9334
		public override void OnEnter()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget != null)
			{
				AudioSource component = ownerDefaultTarget.GetComponent<AudioSource>();
				if (component != null)
				{
					component.mute = this.mute.Value;
				}
			}
			base.Finish();
		}

		// Token: 0x040020C2 RID: 8386
		[CheckForComponent(typeof(AudioSource))]
		[Tooltip("The GameObject with an Audio Source component.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040020C3 RID: 8387
		[Tooltip("Check to mute, uncheck to unmute.")]
		[RequiredField]
		public FsmBool mute;
	}
}
