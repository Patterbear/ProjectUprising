using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200086A RID: 2154
	[ActionCategory(ActionCategory.Audio)]
	[Tooltip("Sets looping on the AudioSource component on a Game Object.")]
	public class SetAudioLoop : FsmStateAction
	{
		// Token: 0x0600384C RID: 14412 RVA: 0x000EE318 File Offset: 0x000EC518
		public override void Reset()
		{
			this.gameObject = null;
			this.loop = false;
		}

		// Token: 0x0600384D RID: 14413 RVA: 0x000EE330 File Offset: 0x000EC530
		public override void OnEnter()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget != null)
			{
				AudioSource component = ownerDefaultTarget.GetComponent<AudioSource>();
				if (component != null)
				{
					component.loop = this.loop.Value;
				}
			}
			base.Finish();
		}

		// Token: 0x040026DA RID: 9946
		[RequiredField]
		[CheckForComponent(typeof(AudioSource))]
		public FsmOwnerDefault gameObject;

		// Token: 0x040026DB RID: 9947
		public FsmBool loop;
	}
}
