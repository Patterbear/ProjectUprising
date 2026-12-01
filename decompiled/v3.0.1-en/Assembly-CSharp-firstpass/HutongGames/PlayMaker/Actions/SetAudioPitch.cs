using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200086B RID: 2155
	[Tooltip("Sets the Pitch of the Audio Clip played by the AudioSource component on a Game Object.")]
	[ActionCategory(ActionCategory.Audio)]
	public class SetAudioPitch : FsmStateAction
	{
		// Token: 0x0600384F RID: 14415 RVA: 0x000EE390 File Offset: 0x000EC590
		public override void Reset()
		{
			this.gameObject = null;
			this.pitch = 1f;
			this.everyFrame = false;
		}

		// Token: 0x06003850 RID: 14416 RVA: 0x000EE3B0 File Offset: 0x000EC5B0
		public override void OnEnter()
		{
			this.DoSetAudioPitch();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003851 RID: 14417 RVA: 0x000EE3CC File Offset: 0x000EC5CC
		public override void OnUpdate()
		{
			this.DoSetAudioPitch();
		}

		// Token: 0x06003852 RID: 14418 RVA: 0x000EE3D4 File Offset: 0x000EC5D4
		private void DoSetAudioPitch()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget != null)
			{
				AudioSource component = ownerDefaultTarget.GetComponent<AudioSource>();
				if (component != null && !this.pitch.IsNone)
				{
					component.pitch = this.pitch.Value;
				}
			}
		}

		// Token: 0x040026DC RID: 9948
		[RequiredField]
		[CheckForComponent(typeof(AudioSource))]
		public FsmOwnerDefault gameObject;

		// Token: 0x040026DD RID: 9949
		public FsmFloat pitch;

		// Token: 0x040026DE RID: 9950
		public bool everyFrame;
	}
}
