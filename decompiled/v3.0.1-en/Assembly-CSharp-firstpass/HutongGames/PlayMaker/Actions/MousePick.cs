using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000802 RID: 2050
	[Tooltip("Perform a Mouse Pick on the scene and stores the results. Use Ray Distance to set how close the camera must be to pick the object.")]
	[ActionCategory(ActionCategory.Input)]
	public class MousePick : FsmStateAction
	{
		// Token: 0x060036A1 RID: 13985 RVA: 0x000E84A8 File Offset: 0x000E66A8
		public override void Reset()
		{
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

		// Token: 0x060036A2 RID: 13986 RVA: 0x000E8508 File Offset: 0x000E6708
		public override void OnEnter()
		{
			this.DoMousePick();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060036A3 RID: 13987 RVA: 0x000E8524 File Offset: 0x000E6724
		public override void OnUpdate()
		{
			this.DoMousePick();
		}

		// Token: 0x060036A4 RID: 13988 RVA: 0x000E852C File Offset: 0x000E672C
		private void DoMousePick()
		{
			RaycastHit raycastHit = ActionHelpers.MousePick(this.rayDistance.Value, ActionHelpers.LayerArrayToLayerMask(this.layerMask, this.invertMask.Value));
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
				this.storeDistance.Value = float.PositiveInfinity;
				this.storePoint.Value = Vector3.zero;
				this.storeNormal.Value = Vector3.zero;
			}
		}

		// Token: 0x04002517 RID: 9495
		[RequiredField]
		public FsmFloat rayDistance = 100f;

		// Token: 0x04002518 RID: 9496
		[UIHint(UIHint.Variable)]
		public FsmBool storeDidPickObject;

		// Token: 0x04002519 RID: 9497
		[UIHint(UIHint.Variable)]
		public FsmGameObject storeGameObject;

		// Token: 0x0400251A RID: 9498
		[UIHint(UIHint.Variable)]
		public FsmVector3 storePoint;

		// Token: 0x0400251B RID: 9499
		[UIHint(UIHint.Variable)]
		public FsmVector3 storeNormal;

		// Token: 0x0400251C RID: 9500
		[UIHint(UIHint.Variable)]
		public FsmFloat storeDistance;

		// Token: 0x0400251D RID: 9501
		[UIHint(UIHint.Layer)]
		[Tooltip("Pick only from these layers.")]
		public FsmInt[] layerMask;

		// Token: 0x0400251E RID: 9502
		[Tooltip("Invert the mask, so you pick from all layers except those defined above.")]
		public FsmBool invertMask;

		// Token: 0x0400251F RID: 9503
		public bool everyFrame;
	}
}
