using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000857 RID: 2135
	[ActionCategory(ActionCategory.Input)]
	[Tooltip("Perform a raycast into the scene using screen coordinates and stores the results. Use Ray Distance to set how close the camera must be to pick the object. NOTE: Uses the MainCamera!")]
	public class ScreenPick : FsmStateAction
	{
		// Token: 0x060037FF RID: 14335 RVA: 0x000ECE38 File Offset: 0x000EB038
		public override void Reset()
		{
			this.screenVector = new FsmVector3
			{
				UseVariable = true
			};
			this.screenX = new FsmFloat
			{
				UseVariable = true
			};
			this.screenY = new FsmFloat
			{
				UseVariable = true
			};
			this.normalized = false;
			this.rayDistance = 100f;
			this.storeDidPickObject = null;
			this.storeGameObject = null;
			this.storePoint = null;
			this.storeNormal = null;
			this.storeDistance = null;
			this.layerMask = new FsmInt[0];
			this.invertMask = false;
			this.everyFrame = false;
		}

		// Token: 0x06003800 RID: 14336 RVA: 0x000ECEE0 File Offset: 0x000EB0E0
		public override void OnEnter()
		{
			this.DoScreenPick();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003801 RID: 14337 RVA: 0x000ECEFC File Offset: 0x000EB0FC
		public override void OnUpdate()
		{
			this.DoScreenPick();
		}

		// Token: 0x06003802 RID: 14338 RVA: 0x000ECF04 File Offset: 0x000EB104
		private void DoScreenPick()
		{
			if (Camera.main == null)
			{
				this.LogError("No MainCamera defined!");
				base.Finish();
				return;
			}
			Vector3 position = Vector3.zero;
			if (!this.screenVector.IsNone)
			{
				position = this.screenVector.Value;
			}
			if (!this.screenX.IsNone)
			{
				position.x = this.screenX.Value;
			}
			if (!this.screenY.IsNone)
			{
				position.y = this.screenY.Value;
			}
			if (this.normalized.Value)
			{
				position.x *= (float)Screen.width;
				position.y *= (float)Screen.height;
			}
			Ray ray = Camera.main.ScreenPointToRay(position);
			RaycastHit raycastHit;
			Physics.Raycast(ray, out raycastHit, this.rayDistance.Value, ActionHelpers.LayerArrayToLayerMask(this.layerMask, this.invertMask.Value));
			bool flag = raycastHit.collider != null;
			this.storeDidPickObject.Value = flag;
			if (flag)
			{
				this.storeGameObject.Value = raycastHit.collider.gameObject;
				this.storeDistance.Value = raycastHit.distance;
				this.storePoint.Value = raycastHit.point;
				this.storeNormal.Value = raycastHit.normal;
			}
			else
			{
				this.storeGameObject.Value = null;
				this.storeDistance = float.PositiveInfinity;
				this.storePoint.Value = Vector3.zero;
				this.storeNormal.Value = Vector3.zero;
			}
		}

		// Token: 0x04002683 RID: 9859
		[Tooltip("A Vector3 screen position. Commonly stored by other actions.")]
		public FsmVector3 screenVector;

		// Token: 0x04002684 RID: 9860
		[Tooltip("X position on screen.")]
		public FsmFloat screenX;

		// Token: 0x04002685 RID: 9861
		[Tooltip("Y position on screen.")]
		public FsmFloat screenY;

		// Token: 0x04002686 RID: 9862
		[Tooltip("Are the supplied screen coordinates normalized (0-1), or in pixels.")]
		public FsmBool normalized;

		// Token: 0x04002687 RID: 9863
		[RequiredField]
		public FsmFloat rayDistance = 100f;

		// Token: 0x04002688 RID: 9864
		[UIHint(UIHint.Variable)]
		public FsmBool storeDidPickObject;

		// Token: 0x04002689 RID: 9865
		[UIHint(UIHint.Variable)]
		public FsmGameObject storeGameObject;

		// Token: 0x0400268A RID: 9866
		[UIHint(UIHint.Variable)]
		public FsmVector3 storePoint;

		// Token: 0x0400268B RID: 9867
		[UIHint(UIHint.Variable)]
		public FsmVector3 storeNormal;

		// Token: 0x0400268C RID: 9868
		[UIHint(UIHint.Variable)]
		public FsmFloat storeDistance;

		// Token: 0x0400268D RID: 9869
		[Tooltip("Pick only from these layers.")]
		[UIHint(UIHint.Layer)]
		public FsmInt[] layerMask;

		// Token: 0x0400268E RID: 9870
		[Tooltip("Invert the mask, so you pick from all layers except those defined above.")]
		public FsmBool invertMask;

		// Token: 0x0400268F RID: 9871
		public bool everyFrame;
	}
}
