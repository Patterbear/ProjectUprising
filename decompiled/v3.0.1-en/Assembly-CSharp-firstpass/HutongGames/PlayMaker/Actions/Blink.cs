using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200070A RID: 1802
	[Tooltip("Turns a Game Object on/off in a regular repeating pattern.")]
	[ActionCategory(ActionCategory.Effects)]
	public class Blink : FsmStateAction
	{
		// Token: 0x060032B8 RID: 12984 RVA: 0x000DB76C File Offset: 0x000D996C
		public override void Reset()
		{
			this.gameObject = null;
			this.timeOff = 0.5f;
			this.timeOn = 0.5f;
			this.rendererOnly = true;
			this.startOn = false;
			this.realTime = false;
		}

		// Token: 0x060032B9 RID: 12985 RVA: 0x000DB7BC File Offset: 0x000D99BC
		public override void OnEnter()
		{
			this.startTime = FsmTime.RealtimeSinceStartup;
			this.timer = 0f;
			this.UpdateBlinkState(this.startOn.Value);
		}

		// Token: 0x060032BA RID: 12986 RVA: 0x000DB7E8 File Offset: 0x000D99E8
		public override void OnUpdate()
		{
			if (this.realTime)
			{
				this.timer = FsmTime.RealtimeSinceStartup - this.startTime;
			}
			else
			{
				this.timer += Time.deltaTime;
			}
			if (this.blinkOn && this.timer > this.timeOn.Value)
			{
				this.UpdateBlinkState(false);
			}
			if (!this.blinkOn && this.timer > this.timeOff.Value)
			{
				this.UpdateBlinkState(true);
			}
		}

		// Token: 0x060032BB RID: 12987 RVA: 0x000DB87C File Offset: 0x000D9A7C
		private void UpdateBlinkState(bool state)
		{
			GameObject gameObject = (this.gameObject.OwnerOption != OwnerDefaultOption.UseOwner) ? this.gameObject.GameObject.Value : base.Owner;
			if (gameObject == null)
			{
				return;
			}
			if (this.rendererOnly)
			{
				if (gameObject.GetComponent<Renderer>() != null)
				{
					gameObject.GetComponent<Renderer>().enabled = state;
				}
			}
			else
			{
				gameObject.SetActive(state);
			}
			this.blinkOn = state;
			this.startTime = FsmTime.RealtimeSinceStartup;
			this.timer = 0f;
		}

		// Token: 0x040020D9 RID: 8409
		[Tooltip("The GameObject to blink on/off.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040020DA RID: 8410
		[Tooltip("Time to stay off in seconds.")]
		[HasFloatSlider(0f, 5f)]
		public FsmFloat timeOff;

		// Token: 0x040020DB RID: 8411
		[Tooltip("Time to stay on in seconds.")]
		[HasFloatSlider(0f, 5f)]
		public FsmFloat timeOn;

		// Token: 0x040020DC RID: 8412
		[Tooltip("Should the object start in the active/visible state?")]
		public FsmBool startOn;

		// Token: 0x040020DD RID: 8413
		[Tooltip("Only effect the renderer, keeping other components active.")]
		public bool rendererOnly;

		// Token: 0x040020DE RID: 8414
		[Tooltip("Ignore TimeScale. Useful if the game is paused.")]
		public bool realTime;

		// Token: 0x040020DF RID: 8415
		private float startTime;

		// Token: 0x040020E0 RID: 8416
		private float timer;

		// Token: 0x040020E1 RID: 8417
		private bool blinkOn;
	}
}
