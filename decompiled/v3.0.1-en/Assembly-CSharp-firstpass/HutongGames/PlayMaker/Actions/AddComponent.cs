using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006E7 RID: 1767
	[ActionCategory(ActionCategory.GameObject)]
	[Tooltip("Adds a Component to a Game Object. Use this to change the behaviour of objects on the fly. Optionally remove the Component on exiting the state.")]
	public class AddComponent : FsmStateAction
	{
		// Token: 0x0600320A RID: 12810 RVA: 0x000D59CC File Offset: 0x000D3BCC
		public override void Reset()
		{
			this.gameObject = null;
			this.component = null;
			this.storeComponent = null;
		}

		// Token: 0x0600320B RID: 12811 RVA: 0x000D59E4 File Offset: 0x000D3BE4
		public override void OnEnter()
		{
			this.DoAddComponent();
			base.Finish();
		}

		// Token: 0x0600320C RID: 12812 RVA: 0x000D59F4 File Offset: 0x000D3BF4
		public override void OnExit()
		{
			if (this.removeOnExit.Value && this.addedComponent != null)
			{
				UnityEngine.Object.Destroy(this.addedComponent);
			}
		}

		// Token: 0x0600320D RID: 12813 RVA: 0x000D5A30 File Offset: 0x000D3C30
		private void DoAddComponent()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			this.addedComponent = ownerDefaultTarget.AddComponent(Type.GetType(this.component.Value));
			this.storeComponent.Value = this.addedComponent;
			if (this.addedComponent == null)
			{
				this.LogError("Can't add component: " + this.component.Value);
			}
		}

		// Token: 0x04001FBC RID: 8124
		[RequiredField]
		[Tooltip("The GameObject to add the Component to.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04001FBD RID: 8125
		[UIHint(UIHint.ScriptComponent)]
		[Tooltip("The type of Component to add to the Game Object.")]
		[Title("Component Type")]
		[RequiredField]
		public FsmString component;

		// Token: 0x04001FBE RID: 8126
		[Tooltip("Store the component in an Object variable. E.g., to use with Set Property.")]
		[ObjectType(typeof(Component))]
		[UIHint(UIHint.Variable)]
		public FsmObject storeComponent;

		// Token: 0x04001FBF RID: 8127
		[Tooltip("Remove the Component when this State is exited.")]
		public FsmBool removeOnExit;

		// Token: 0x04001FC0 RID: 8128
		private Component addedComponent;
	}
}
