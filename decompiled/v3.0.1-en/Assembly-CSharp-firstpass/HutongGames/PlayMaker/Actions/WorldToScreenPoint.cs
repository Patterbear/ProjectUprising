using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008EB RID: 2283
	[ActionCategory(ActionCategory.Camera)]
	[Tooltip("Transforms position from world space into screen space. NOTE: Uses the MainCamera!")]
	public class WorldToScreenPoint : FsmStateAction
	{
		// Token: 0x06003A7D RID: 14973 RVA: 0x000F5C38 File Offset: 0x000F3E38
		public override void Reset()
		{
			this.worldPosition = null;
			this.worldX = new FsmFloat
			{
				UseVariable = true
			};
			this.worldY = new FsmFloat
			{
				UseVariable = true
			};
			this.worldZ = new FsmFloat
			{
				UseVariable = true
			};
			this.storeScreenPoint = null;
			this.storeScreenX = null;
			this.storeScreenY = null;
			this.everyFrame = false;
		}

		// Token: 0x06003A7E RID: 14974 RVA: 0x000F5CA4 File Offset: 0x000F3EA4
		public override void OnEnter()
		{
			this.DoWorldToScreenPoint();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003A7F RID: 14975 RVA: 0x000F5CC0 File Offset: 0x000F3EC0
		public override void OnUpdate()
		{
			this.DoWorldToScreenPoint();
		}

		// Token: 0x06003A80 RID: 14976 RVA: 0x000F5CC8 File Offset: 0x000F3EC8
		private void DoWorldToScreenPoint()
		{
			if (Camera.main == null)
			{
				this.LogError("No MainCamera defined!");
				base.Finish();
				return;
			}
			Vector3 vector = Vector3.zero;
			if (!this.worldPosition.IsNone)
			{
				vector = this.worldPosition.Value;
			}
			if (!this.worldX.IsNone)
			{
				vector.x = this.worldX.Value;
			}
			if (!this.worldY.IsNone)
			{
				vector.y = this.worldY.Value;
			}
			if (!this.worldZ.IsNone)
			{
				vector.z = this.worldZ.Value;
			}
			vector = Camera.main.WorldToScreenPoint(vector);
			if (this.normalize.Value)
			{
				vector.x /= (float)Screen.width;
				vector.y /= (float)Screen.height;
			}
			this.storeScreenPoint.Value = vector;
			this.storeScreenX.Value = vector.x;
			this.storeScreenY.Value = vector.y;
		}

		// Token: 0x04002912 RID: 10514
		[UIHint(UIHint.Variable)]
		[Tooltip("World position to transform into screen coordinates.")]
		public FsmVector3 worldPosition;

		// Token: 0x04002913 RID: 10515
		[Tooltip("World X position.")]
		public FsmFloat worldX;

		// Token: 0x04002914 RID: 10516
		[Tooltip("World Y position.")]
		public FsmFloat worldY;

		// Token: 0x04002915 RID: 10517
		[Tooltip("World Z position.")]
		public FsmFloat worldZ;

		// Token: 0x04002916 RID: 10518
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the screen position in a Vector3 Variable. Z will equal zero.")]
		public FsmVector3 storeScreenPoint;

		// Token: 0x04002917 RID: 10519
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the screen X position in a Float Variable.")]
		public FsmFloat storeScreenX;

		// Token: 0x04002918 RID: 10520
		[Tooltip("Store the screen Y position in a Float Variable.")]
		[UIHint(UIHint.Variable)]
		public FsmFloat storeScreenY;

		// Token: 0x04002919 RID: 10521
		[Tooltip("Normalize screen coordinates (0-1). Otherwise coordinates are in pixels.")]
		public FsmBool normalize;

		// Token: 0x0400291A RID: 10522
		[Tooltip("Repeat every frame")]
		public bool everyFrame;
	}
}
