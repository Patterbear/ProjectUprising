using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008A2 RID: 2210
	[Tooltip("Sets the Mass of a Game Object's Rigid Body.")]
	[ActionCategory(ActionCategory.Physics)]
	public class SetMass : FsmStateAction
	{
		// Token: 0x06003943 RID: 14659 RVA: 0x000F0C80 File Offset: 0x000EEE80
		public override void Reset()
		{
			this.gameObject = null;
			this.mass = 1f;
		}

		// Token: 0x06003944 RID: 14660 RVA: 0x000F0C9C File Offset: 0x000EEE9C
		public override void OnEnter()
		{
			this.DoSetMass();
			base.Finish();
		}

		// Token: 0x06003945 RID: 14661 RVA: 0x000F0CAC File Offset: 0x000EEEAC
		private void DoSetMass()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			if (ownerDefaultTarget.GetComponent<Rigidbody>() == null)
			{
				return;
			}
			ownerDefaultTarget.GetComponent<Rigidbody>().mass = this.mass.Value;
		}

		// Token: 0x040027B4 RID: 10164
		[CheckForComponent(typeof(Rigidbody))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040027B5 RID: 10165
		[RequiredField]
		[HasFloatSlider(0.1f, 10f)]
		public FsmFloat mass;
	}
}
