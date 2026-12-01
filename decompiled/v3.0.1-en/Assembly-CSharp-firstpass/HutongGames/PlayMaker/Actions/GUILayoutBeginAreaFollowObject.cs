using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200076D RID: 1901
	[Tooltip("Begin a GUILayout area that follows the specified game object. Useful for overlays (e.g., playerName). NOTE: Block must end with a corresponding GUILayoutEndArea.")]
	[ActionCategory(ActionCategory.GUILayout)]
	public class GUILayoutBeginAreaFollowObject : FsmStateAction
	{
		// Token: 0x06003447 RID: 13383 RVA: 0x000E0A44 File Offset: 0x000DEC44
		public override void Reset()
		{
			this.gameObject = null;
			this.offsetLeft = 0f;
			this.offsetTop = 0f;
			this.width = 1f;
			this.height = 1f;
			this.normalized = true;
			this.style = string.Empty;
		}

		// Token: 0x06003448 RID: 13384 RVA: 0x000E0AB4 File Offset: 0x000DECB4
		public override void OnGUI()
		{
			GameObject value = this.gameObject.Value;
			if (value == null || Camera.main == null)
			{
				GUILayoutBeginAreaFollowObject.DummyBeginArea();
				return;
			}
			Vector3 position = value.transform.position;
			if (Camera.main.transform.InverseTransformPoint(position).z < 0f)
			{
				GUILayoutBeginAreaFollowObject.DummyBeginArea();
				return;
			}
			Vector2 vector = Camera.main.WorldToScreenPoint(position);
			float x = vector.x + ((!this.normalized.Value) ? this.offsetLeft.Value : (this.offsetLeft.Value * (float)Screen.width));
			float y = vector.y + ((!this.normalized.Value) ? this.offsetTop.Value : (this.offsetTop.Value * (float)Screen.width));
			Rect screenRect = new Rect(x, y, this.width.Value, this.height.Value);
			if (this.normalized.Value)
			{
				screenRect.width *= (float)Screen.width;
				screenRect.height *= (float)Screen.height;
			}
			screenRect.y = (float)Screen.height - screenRect.y;
			GUILayout.BeginArea(screenRect, this.style.Value);
		}

		// Token: 0x06003449 RID: 13385 RVA: 0x000E0C2C File Offset: 0x000DEE2C
		private static void DummyBeginArea()
		{
			GUILayout.BeginArea(default(Rect));
		}

		// Token: 0x0400227A RID: 8826
		[Tooltip("The GameObject to follow.")]
		[RequiredField]
		public FsmGameObject gameObject;

		// Token: 0x0400227B RID: 8827
		[RequiredField]
		public FsmFloat offsetLeft;

		// Token: 0x0400227C RID: 8828
		[RequiredField]
		public FsmFloat offsetTop;

		// Token: 0x0400227D RID: 8829
		[RequiredField]
		public FsmFloat width;

		// Token: 0x0400227E RID: 8830
		[RequiredField]
		public FsmFloat height;

		// Token: 0x0400227F RID: 8831
		[Tooltip("Use normalized screen coordinates (0-1).")]
		public FsmBool normalized;

		// Token: 0x04002280 RID: 8832
		[Tooltip("Optional named style in the current GUISkin")]
		public FsmString style;
	}
}
