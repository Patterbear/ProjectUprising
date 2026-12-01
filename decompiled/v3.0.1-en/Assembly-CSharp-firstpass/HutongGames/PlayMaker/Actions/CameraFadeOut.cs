using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000716 RID: 1814
	[Tooltip("Fade to a fullscreen Color. NOTE: Uses OnGUI so requires a PlayMakerGUI component in the scene.")]
	[ActionCategory(ActionCategory.Camera)]
	public class CameraFadeOut : FsmStateAction
	{
		// Token: 0x060032E9 RID: 13033 RVA: 0x000DC0EC File Offset: 0x000DA2EC
		public override void Reset()
		{
			this.color = Color.black;
			this.time = 1f;
			this.finishEvent = null;
		}

		// Token: 0x060032EA RID: 13034 RVA: 0x000DC118 File Offset: 0x000DA318
		public override void OnEnter()
		{
			this.startTime = FsmTime.RealtimeSinceStartup;
			this.currentTime = 0f;
			this.colorLerp = Color.clear;
		}

		// Token: 0x060032EB RID: 13035 RVA: 0x000DC13C File Offset: 0x000DA33C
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
			this.colorLerp = Color.Lerp(Color.clear, this.color.Value, this.currentTime / this.time.Value);
			if (this.currentTime > this.time.Value && this.finishEvent != null)
			{
				base.Fsm.Event(this.finishEvent);
			}
		}

		// Token: 0x060032EC RID: 13036 RVA: 0x000DC1DC File Offset: 0x000DA3DC
		public override void OnGUI()
		{
			Color color = GUI.color;
			GUI.color = this.colorLerp;
			GUI.DrawTexture(new Rect(0f, 0f, (float)Screen.width, (float)Screen.height), ActionHelpers.WhiteTexture);
			GUI.color = color;
		}

		// Token: 0x04002111 RID: 8465
		[RequiredField]
		[Tooltip("Color to fade to. E.g., Fade to black.")]
		public FsmColor color;

		// Token: 0x04002112 RID: 8466
		[Tooltip("Fade out time in seconds.")]
		[RequiredField]
		[HasFloatSlider(0f, 10f)]
		public FsmFloat time;

		// Token: 0x04002113 RID: 8467
		[Tooltip("Event to send when finished.")]
		public FsmEvent finishEvent;

		// Token: 0x04002114 RID: 8468
		[Tooltip("Ignore TimeScale. Useful if the game is paused.")]
		public bool realTime;

		// Token: 0x04002115 RID: 8469
		private float startTime;

		// Token: 0x04002116 RID: 8470
		private float currentTime;

		// Token: 0x04002117 RID: 8471
		private Color colorLerp;
	}
}
