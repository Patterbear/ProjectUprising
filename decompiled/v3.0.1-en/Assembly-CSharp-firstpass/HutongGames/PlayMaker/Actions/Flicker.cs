using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000750 RID: 1872
	[Tooltip("Randomly flickers a Game Object on/off.")]
	[ActionCategory(ActionCategory.Effects)]
	public class Flicker : FsmStateAction
	{
		// Token: 0x060033D6 RID: 13270 RVA: 0x000DF198 File Offset: 0x000DD398
		public override void Reset()
		{
			this.gameObject = null;
			this.frequency = 0.1f;
			this.amountOn = 0.5f;
			this.rendererOnly = true;
			this.realTime = false;
		}

		// Token: 0x060033D7 RID: 13271 RVA: 0x000DF1D0 File Offset: 0x000DD3D0
		public override void OnEnter()
		{
			this.startTime = FsmTime.RealtimeSinceStartup;
			this.timer = 0f;
		}

		// Token: 0x060033D8 RID: 13272 RVA: 0x000DF1E8 File Offset: 0x000DD3E8
		public override void OnUpdate()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			if (this.realTime)
			{
				this.timer = FsmTime.RealtimeSinceStartup - this.startTime;
			}
			else
			{
				this.timer += Time.deltaTime;
			}
			if (this.timer > this.frequency.Value)
			{
				bool flag = UnityEngine.Random.Range(0f, 1f) < this.amountOn.Value;
				if (this.rendererOnly)
				{
					if (ownerDefaultTarget.GetComponent<Renderer>() != null)
					{
						ownerDefaultTarget.GetComponent<Renderer>().enabled = flag;
					}
				}
				else
				{
					ownerDefaultTarget.SetActive(flag);
				}
				this.startTime = this.timer;
				this.timer = 0f;
			}
		}

		// Token: 0x040021EF RID: 8687
		[Tooltip("The GameObject to flicker.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040021F0 RID: 8688
		[Tooltip("The frequency of the flicker in seconds.")]
		[HasFloatSlider(0f, 1f)]
		public FsmFloat frequency;

		// Token: 0x040021F1 RID: 8689
		[Tooltip("Amount of time flicker is On (0-1). E.g. Use 0.95 for an occasional flicker.")]
		[HasFloatSlider(0f, 1f)]
		public FsmFloat amountOn;

		// Token: 0x040021F2 RID: 8690
		[Tooltip("Only effect the renderer, leaving other components active.")]
		public bool rendererOnly;

		// Token: 0x040021F3 RID: 8691
		[Tooltip("Ignore time scale. Useful if flickering UI when the game is paused.")]
		public bool realTime;

		// Token: 0x040021F4 RID: 8692
		private float startTime;

		// Token: 0x040021F5 RID: 8693
		private float timer;
	}
}
