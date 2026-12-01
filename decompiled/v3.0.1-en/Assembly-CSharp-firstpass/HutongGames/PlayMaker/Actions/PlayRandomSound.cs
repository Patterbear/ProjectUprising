using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000835 RID: 2101
	[Tooltip("Plays a Random Audio Clip at a position defined by a Game Object or a Vector3. If a position is defined, it takes priority over the game object. You can set the relative weight of the clips to control how often they are selected.")]
	[ActionCategory(ActionCategory.Audio)]
	public class PlayRandomSound : FsmStateAction
	{
		// Token: 0x0600376D RID: 14189 RVA: 0x000EAF68 File Offset: 0x000E9168
		public override void Reset()
		{
			this.gameObject = null;
			this.position = new FsmVector3
			{
				UseVariable = true
			};
			this.audioClips = new AudioClip[3];
			this.weights = new FsmFloat[]
			{
				1f,
				1f,
				1f
			};
			this.volume = 1f;
		}

		// Token: 0x0600376E RID: 14190 RVA: 0x000EAFE0 File Offset: 0x000E91E0
		public override void OnEnter()
		{
			this.DoPlayRandomClip();
			base.Finish();
		}

		// Token: 0x0600376F RID: 14191 RVA: 0x000EAFF0 File Offset: 0x000E91F0
		private void DoPlayRandomClip()
		{
			if (this.audioClips.Length == 0)
			{
				return;
			}
			int randomWeightedIndex = ActionHelpers.GetRandomWeightedIndex(this.weights);
			if (randomWeightedIndex != -1)
			{
				AudioClip audioClip = this.audioClips[randomWeightedIndex];
				if (audioClip != null)
				{
					if (!this.position.IsNone)
					{
						AudioSource.PlayClipAtPoint(audioClip, this.position.Value, this.volume.Value);
					}
					else
					{
						GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
						if (ownerDefaultTarget == null)
						{
							return;
						}
						AudioSource.PlayClipAtPoint(audioClip, ownerDefaultTarget.transform.position, this.volume.Value);
					}
				}
			}
		}

		// Token: 0x040025FA RID: 9722
		public FsmOwnerDefault gameObject;

		// Token: 0x040025FB RID: 9723
		public FsmVector3 position;

		// Token: 0x040025FC RID: 9724
		[CompoundArray("Audio Clips", "Audio Clip", "Weight")]
		public AudioClip[] audioClips;

		// Token: 0x040025FD RID: 9725
		[HasFloatSlider(0f, 1f)]
		public FsmFloat[] weights;

		// Token: 0x040025FE RID: 9726
		[HasFloatSlider(0f, 1f)]
		public FsmFloat volume = 1f;
	}
}
