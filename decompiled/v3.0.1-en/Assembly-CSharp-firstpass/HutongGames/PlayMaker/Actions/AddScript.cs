using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006EB RID: 1771
	[ActionCategory(ActionCategory.ScriptControl)]
	[Tooltip("Adds a Script to a Game Object. Use this to change the behaviour of objects on the fly. Optionally remove the Script on exiting the state.")]
	public class AddScript : FsmStateAction
	{
		// Token: 0x0600321F RID: 12831 RVA: 0x000D5ED4 File Offset: 0x000D40D4
		public override void Reset()
		{
			this.gameObject = null;
			this.script = null;
		}

		// Token: 0x06003220 RID: 12832 RVA: 0x000D5EE4 File Offset: 0x000D40E4
		public override void OnEnter()
		{
			this.DoAddComponent((this.gameObject.OwnerOption != OwnerDefaultOption.UseOwner) ? this.gameObject.GameObject.Value : base.Owner);
			base.Finish();
		}

		// Token: 0x06003221 RID: 12833 RVA: 0x000D5F28 File Offset: 0x000D4128
		public override void OnExit()
		{
			if (this.removeOnExit.Value && this.addedComponent != null)
			{
				UnityEngine.Object.Destroy(this.addedComponent);
			}
		}

		// Token: 0x06003222 RID: 12834 RVA: 0x000D5F64 File Offset: 0x000D4164
		private void DoAddComponent(GameObject go)
		{
			this.addedComponent = go.AddComponent(Type.GetType(this.script.Value));
			if (this.addedComponent == null)
			{
				this.LogError("Can't add script: " + this.script.Value);
			}
		}

		// Token: 0x04001FD5 RID: 8149
		[Tooltip("The GameObject to add the script to.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04001FD6 RID: 8150
		[Tooltip("The Script to add to the GameObject.")]
		[UIHint(UIHint.ScriptComponent)]
		[RequiredField]
		public FsmString script;

		// Token: 0x04001FD7 RID: 8151
		[Tooltip("Remove the script from the GameObject when this State is exited.")]
		public FsmBool removeOnExit;

		// Token: 0x04001FD8 RID: 8152
		private Component addedComponent;
	}
}
