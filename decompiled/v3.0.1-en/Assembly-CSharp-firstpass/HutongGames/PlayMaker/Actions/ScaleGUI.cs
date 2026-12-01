using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000855 RID: 2133
	[ActionCategory(ActionCategory.GUI)]
	[Tooltip("Scales the GUI around a pivot point. By default only effects GUI rendered by this FSM, check Apply Globally to effect all GUI controls.")]
	public class ScaleGUI : FsmStateAction
	{
		// Token: 0x060037F6 RID: 14326 RVA: 0x000ECC38 File Offset: 0x000EAE38
		public override void Reset()
		{
			this.scaleX = 1f;
			this.scaleY = 1f;
			this.pivotX = 0.5f;
			this.pivotY = 0.5f;
			this.normalized = true;
			this.applyGlobally = false;
		}

		// Token: 0x060037F7 RID: 14327 RVA: 0x000ECC94 File Offset: 0x000EAE94
		public override void OnGUI()
		{
			if (this.applied)
			{
				return;
			}
			Vector2 scale = new Vector2(this.scaleX.Value, this.scaleY.Value);
			if (object.Equals(scale.x, 0))
			{
				scale.x = 0.0001f;
			}
			if (object.Equals(scale.y, 0))
			{
				scale.x = 0.0001f;
			}
			Vector2 pivotPoint = new Vector2(this.pivotX.Value, this.pivotY.Value);
			if (this.normalized)
			{
				pivotPoint.x *= (float)Screen.width;
				pivotPoint.y *= (float)Screen.height;
			}
			GUIUtility.ScaleAroundPivot(scale, pivotPoint);
			if (this.applyGlobally)
			{
				PlayMakerGUI.GUIMatrix = GUI.matrix;
				this.applied = true;
			}
		}

		// Token: 0x060037F8 RID: 14328 RVA: 0x000ECD90 File Offset: 0x000EAF90
		public override void OnUpdate()
		{
			this.applied = false;
		}

		// Token: 0x04002679 RID: 9849
		[RequiredField]
		public FsmFloat scaleX;

		// Token: 0x0400267A RID: 9850
		[RequiredField]
		public FsmFloat scaleY;

		// Token: 0x0400267B RID: 9851
		[RequiredField]
		public FsmFloat pivotX;

		// Token: 0x0400267C RID: 9852
		[RequiredField]
		public FsmFloat pivotY;

		// Token: 0x0400267D RID: 9853
		[Tooltip("Pivot point uses normalized coordinates. E.g. 0.5 is the center of the screen.")]
		public bool normalized;

		// Token: 0x0400267E RID: 9854
		public bool applyGlobally;

		// Token: 0x0400267F RID: 9855
		private bool applied;
	}
}
