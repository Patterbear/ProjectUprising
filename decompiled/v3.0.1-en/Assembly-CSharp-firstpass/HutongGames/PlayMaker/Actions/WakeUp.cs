using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008EA RID: 2282
	[ActionCategory(ActionCategory.Physics)]
	[Tooltip("Forces a Game Object's Rigid Body to wake up.")]
	public class WakeUp : FsmStateAction
	{
		// Token: 0x06003A79 RID: 14969 RVA: 0x000F5BB0 File Offset: 0x000F3DB0
		public override void Reset()
		{
			this.gameObject = null;
		}

		// Token: 0x06003A7A RID: 14970 RVA: 0x000F5BBC File Offset: 0x000F3DBC
		public override void OnEnter()
		{
			this.DoWakeUp();
			base.Finish();
		}

		// Token: 0x06003A7B RID: 14971 RVA: 0x000F5BCC File Offset: 0x000F3DCC
		private void DoWakeUp()
		{
			GameObject gameObject = (this.gameObject.OwnerOption != OwnerDefaultOption.UseOwner) ? this.gameObject.GameObject.Value : base.Owner;
			if (gameObject == null)
			{
				return;
			}
			if (gameObject.GetComponent<Rigidbody>() == null)
			{
				return;
			}
			gameObject.GetComponent<Rigidbody>().WakeUp();
		}

		// Token: 0x04002911 RID: 10513
		[RequiredField]
		[CheckForComponent(typeof(Rigidbody))]
		public FsmOwnerDefault gameObject;
	}
}
