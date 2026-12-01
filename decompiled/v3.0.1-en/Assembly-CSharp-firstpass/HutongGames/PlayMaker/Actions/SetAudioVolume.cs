using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200086C RID: 2156
	[Tooltip("Sets the Volume of the Audio Clip played by the AudioSource component on a Game Object.")]
	[ActionCategory(ActionCategory.Audio)]
	public class SetAudioVolume : FsmStateAction
	{
		// Token: 0x06003854 RID: 14420 RVA: 0x000EE43C File Offset: 0x000EC63C
		public override void Reset()
		{
			this.gameObject = null;
			this.volume = 1f;
			this.everyFrame = false;
		}

		// Token: 0x06003855 RID: 14421 RVA: 0x000EE45C File Offset: 0x000EC65C
		public override void OnEnter()
		{
			this.DoSetAudioVolume();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003856 RID: 14422 RVA: 0x000EE478 File Offset: 0x000EC678
		public override void OnUpdate()
		{
			this.DoSetAudioVolume();
		}

		// Token: 0x06003857 RID: 14423 RVA: 0x000EE480 File Offset: 0x000EC680
		private void DoSetAudioVolume()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget != null)
			{
				AudioSource component = ownerDefaultTarget.GetComponent<AudioSource>();
				if (component != null && !this.volume.IsNone)
				{
					component.volume = this.volume.Value;
				}
			}
		}

		// Token: 0x040026DF RID: 9951
		[RequiredField]
		[CheckForComponent(typeof(AudioSource))]
		public FsmOwnerDefault gameObject;

		// Token: 0x040026E0 RID: 9952
		[HasFloatSlider(0f, 1f)]
		public FsmFloat volume;

		// Token: 0x040026E1 RID: 9953
		public bool everyFrame;
	}
}
