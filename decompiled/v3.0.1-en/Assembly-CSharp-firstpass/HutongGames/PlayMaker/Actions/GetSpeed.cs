using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007D8 RID: 2008
	[Tooltip("Gets the Speed of a Game Object and stores it in a Float Variable. NOTE: The Game Object must have a rigid body.")]
	[ActionCategory(ActionCategory.Physics)]
	public class GetSpeed : FsmStateAction
	{
		// Token: 0x060035E9 RID: 13801 RVA: 0x000E60E0 File Offset: 0x000E42E0
		public override void Reset()
		{
			this.gameObject = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x060035EA RID: 13802 RVA: 0x000E60F8 File Offset: 0x000E42F8
		public override void OnEnter()
		{
			this.DoGetSpeed();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060035EB RID: 13803 RVA: 0x000E6114 File Offset: 0x000E4314
		public override void OnUpdate()
		{
			this.DoGetSpeed();
		}

		// Token: 0x060035EC RID: 13804 RVA: 0x000E611C File Offset: 0x000E431C
		private void DoGetSpeed()
		{
			if (this.storeResult == null)
			{
				return;
			}
			GameObject gameObject = (this.gameObject.OwnerOption != OwnerDefaultOption.UseOwner) ? this.gameObject.GameObject.Value : base.Owner;
			if (gameObject == null)
			{
				return;
			}
			if (gameObject.GetComponent<Rigidbody>() == null)
			{
				return;
			}
			Vector3 velocity = gameObject.GetComponent<Rigidbody>().velocity;
			this.storeResult.Value = velocity.magnitude;
		}

		// Token: 0x0400244F RID: 9295
		[CheckForComponent(typeof(Rigidbody))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002450 RID: 9296
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmFloat storeResult;

		// Token: 0x04002451 RID: 9297
		public bool everyFrame;
	}
}
