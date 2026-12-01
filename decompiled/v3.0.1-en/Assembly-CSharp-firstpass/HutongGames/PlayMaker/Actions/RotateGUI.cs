using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000852 RID: 2130
	[ActionCategory(ActionCategory.GUI)]
	[Tooltip("Rotates the GUI around a pivot point. By default only effects GUI rendered by this FSM, check Apply Globally to effect all GUI controls.")]
	public class RotateGUI : FsmStateAction
	{
		// Token: 0x060037DB RID: 14299 RVA: 0x000EC7AC File Offset: 0x000EA9AC
		public override void Reset()
		{
			this.angle = 0f;
			this.pivotX = 0.5f;
			this.pivotY = 0.5f;
			this.normalized = true;
			this.applyGlobally = false;
		}

		// Token: 0x060037DC RID: 14300 RVA: 0x000EC7F8 File Offset: 0x000EA9F8
		public override void OnGUI()
		{
			if (this.applied)
			{
				return;
			}
			Vector2 pivotPoint = new Vector2(this.pivotX.Value, this.pivotY.Value);
			if (this.normalized)
			{
				pivotPoint.x *= (float)Screen.width;
				pivotPoint.y *= (float)Screen.height;
			}
			GUIUtility.RotateAroundPivot(this.angle.Value, pivotPoint);
			if (this.applyGlobally)
			{
				PlayMakerGUI.GUIMatrix = GUI.matrix;
				this.applied = true;
			}
		}

		// Token: 0x060037DD RID: 14301 RVA: 0x000EC890 File Offset: 0x000EAA90
		public override void OnUpdate()
		{
			this.applied = false;
		}

		// Token: 0x0400266B RID: 9835
		[RequiredField]
		public FsmFloat angle;

		// Token: 0x0400266C RID: 9836
		[RequiredField]
		public FsmFloat pivotX;

		// Token: 0x0400266D RID: 9837
		[RequiredField]
		public FsmFloat pivotY;

		// Token: 0x0400266E RID: 9838
		public bool normalized;

		// Token: 0x0400266F RID: 9839
		public bool applyGlobally;

		// Token: 0x04002670 RID: 9840
		private bool applied;
	}
}
