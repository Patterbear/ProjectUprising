using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000715 RID: 1813
	[ActionCategory(ActionCategory.Camera)]
	[Tooltip("Fade from a fullscreen Color. NOTE: Uses OnGUI so requires a PlayMakerGUI component in the scene.")]
	public class CameraFadeIn : FsmStateAction
	{
		// Token: 0x060032E4 RID: 13028 RVA: 0x000DBF98 File Offset: 0x000DA198
		public override void Reset()
		{
			this.color = Color.black;
			this.time = 1f;
			this.finishEvent = null;
		}

		// Token: 0x060032E5 RID: 13029 RVA: 0x000DBFC4 File Offset: 0x000DA1C4
		public override void OnEnter()
		{
			this.startTime = FsmTime.RealtimeSinceStartup;
			this.currentTime = 0f;
			this.colorLerp = this.color.Value;
		}

		// Token: 0x060032E6 RID: 13030 RVA: 0x000DBFF0 File Offset: 0x000DA1F0
		public override void OnUpdate()
		{
			if (this.realTime)
			{
				this.currentTime = FsmTime.RealtimeSinceStartup - this.startTime;
			}
			else
			{
				this.currentTime += Time.deltaTime;
			}
			this.colorLerp = Color.Lerp(this.color.Value, Color.clear, this.currentTime / this.time.Value);
			if (this.currentTime > this.time.Value)
			{
				if (this.finishEvent != null)
				{
					base.Fsm.Event(this.finishEvent);
				}
				base.Finish();
			}
		}

		// Token: 0x060032E7 RID: 13031 RVA: 0x000DC098 File Offset: 0x000DA298
		public override void OnGUI()
		{
			Color color = GUI.color;
			GUI.color = this.colorLerp;
			GUI.DrawTexture(new Rect(0f, 0f, (float)Screen.width, (float)Screen.height), ActionHelpers.WhiteTexture);
			GUI.color = color;
		}

		// Token: 0x0400210A RID: 8458
		[RequiredField]
		[Tooltip("Color to fade from. E.g., Fade up from black.")]
		public FsmColor color;

		// Token: 0x0400210B RID: 8459
		[Tooltip("Fade in time in seconds.")]
		[RequiredField]
		[HasFloatSlider(0f, 10f)]
		public FsmFloat time;

		// Token: 0x0400210C RID: 8460
		[Tooltip("Event to send when finished.")]
		public FsmEvent finishEvent;

		// Token: 0x0400210D RID: 8461
		[Tooltip("Ignore TimeScale. Useful if the game is paused.")]
		public bool realTime;

		// Token: 0x0400210E RID: 8462
		private float startTime;

		// Token: 0x0400210F RID: 8463
		private float currentTime;

		// Token: 0x04002110 RID: 8464
		private Color colorLerp;
	}
}
