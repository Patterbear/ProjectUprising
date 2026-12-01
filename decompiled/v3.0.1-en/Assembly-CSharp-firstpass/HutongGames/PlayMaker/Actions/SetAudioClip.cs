using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000869 RID: 2153
	[Tooltip("Sets the Audio Clip played by the AudioSource component on a Game Object.")]
	[ActionCategory(ActionCategory.Audio)]
	public class SetAudioClip : FsmStateAction
	{
		// Token: 0x06003849 RID: 14409 RVA: 0x000EE2A4 File Offset: 0x000EC4A4
		public override void Reset()
		{
			this.gameObject = null;
			this.audioClip = null;
		}

		// Token: 0x0600384A RID: 14410 RVA: 0x000EE2B4 File Offset: 0x000EC4B4
		public override void OnEnter()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget != null)
			{
				AudioSource component = ownerDefaultTarget.GetComponent<AudioSource>();
				if (component != null)
				{
					component.clip = (this.audioClip.Value as AudioClip);
				}
			}
			base.Finish();
		}

		// Token: 0x040026D8 RID: 9944
		[Tooltip("The GameObject with the AudioSource component.")]
		[CheckForComponent(typeof(AudioSource))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040026D9 RID: 9945
		[Tooltip("The AudioClip to set.")]
		[ObjectType(typeof(AudioClip))]
		public FsmObject audioClip;
	}
}
