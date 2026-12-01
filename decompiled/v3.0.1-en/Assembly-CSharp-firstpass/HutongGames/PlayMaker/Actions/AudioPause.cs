using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000705 RID: 1797
	[ActionCategory(ActionCategory.Audio)]
	[Tooltip("Pauses playing the Audio Clip played by an Audio Source component on a Game Object.")]
	public class AudioPause : FsmStateAction
	{
		// Token: 0x060032A6 RID: 12966 RVA: 0x000DB194 File Offset: 0x000D9394
		public override void Reset()
		{
			this.gameObject = null;
		}

		// Token: 0x060032A7 RID: 12967 RVA: 0x000DB1A0 File Offset: 0x000D93A0
		public override void OnEnter()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget != null)
			{
				AudioSource component = ownerDefaultTarget.GetComponent<AudioSource>();
				if (component != null)
				{
					component.Pause();
				}
			}
			base.Finish();
		}

		// Token: 0x040020C4 RID: 8388
		[Tooltip("The GameObject with an Audio Source component.")]
		[RequiredField]
		[CheckForComponent(typeof(AudioSource))]
		public FsmOwnerDefault gameObject;
	}
}
