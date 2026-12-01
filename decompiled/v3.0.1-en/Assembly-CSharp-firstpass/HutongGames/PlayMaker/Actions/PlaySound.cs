using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000836 RID: 2102
	[ActionCategory(ActionCategory.Audio)]
	[Tooltip("Plays an Audio Clip at a position defined by a Game Object or Vector3. If a position is defined, it takes priority over the game object. This action doesn't require an Audio Source component, but offers less control than Audio actions.")]
	public class PlaySound : FsmStateAction
	{
		// Token: 0x06003771 RID: 14193 RVA: 0x000EB0B8 File Offset: 0x000E92B8
		public override void Reset()
		{
			this.gameObject = null;
			this.position = new FsmVector3
			{
				UseVariable = true
			};
			this.clip = null;
			this.volume = 1f;
		}

		// Token: 0x06003772 RID: 14194 RVA: 0x000EB0F8 File Offset: 0x000E92F8
		public override void OnEnter()
		{
			this.DoPlaySound();
			base.Finish();
		}

		// Token: 0x06003773 RID: 14195 RVA: 0x000EB108 File Offset: 0x000E9308
		private void DoPlaySound()
		{
			AudioClip x = this.clip.Value as AudioClip;
			if (x == null)
			{
				this.LogWarning("Missing Audio Clip!");
				return;
			}
			if (!this.position.IsNone)
			{
				AudioSource.PlayClipAtPoint(x, this.position.Value, this.volume.Value);
			}
			else
			{
				GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
				if (ownerDefaultTarget == null)
				{
					return;
				}
				AudioSource.PlayClipAtPoint(x, ownerDefaultTarget.transform.position, this.volume.Value);
			}
		}

		// Token: 0x040025FF RID: 9727
		public FsmOwnerDefault gameObject;

		// Token: 0x04002600 RID: 9728
		public FsmVector3 position;

		// Token: 0x04002601 RID: 9729
		[ObjectType(typeof(AudioClip))]
		[RequiredField]
		[Title("Audio Clip")]
		public FsmObject clip;

		// Token: 0x04002602 RID: 9730
		[HasFloatSlider(0f, 1f)]
		public FsmFloat volume = 1f;
	}
}
