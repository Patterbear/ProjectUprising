using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000739 RID: 1849
	[Tooltip("Destroys a Component of an Object.")]
	[ActionCategory(ActionCategory.GameObject)]
	public class DestroyComponent : FsmStateAction
	{
		// Token: 0x0600337D RID: 13181 RVA: 0x000DDFF4 File Offset: 0x000DC1F4
		public override void Reset()
		{
			this.aComponent = null;
			this.gameObject = null;
			this.component = null;
		}

		// Token: 0x0600337E RID: 13182 RVA: 0x000DE00C File Offset: 0x000DC20C
		public override void OnEnter()
		{
			this.DoDestroyComponent((this.gameObject.OwnerOption != OwnerDefaultOption.UseOwner) ? this.gameObject.GameObject.Value : base.Owner);
			base.Finish();
		}

		// Token: 0x0600337F RID: 13183 RVA: 0x000DE050 File Offset: 0x000DC250
		private void DoDestroyComponent(GameObject go)
		{
			this.aComponent = go.GetComponent(this.component.Value);
			if (this.aComponent == null)
			{
				this.LogError("No such component: " + this.component.Value);
			}
			else
			{
				UnityEngine.Object.Destroy(this.aComponent);
			}
		}

		// Token: 0x040021A2 RID: 8610
		[RequiredField]
		[Tooltip("The GameObject that owns the Component.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040021A3 RID: 8611
		[RequiredField]
		[UIHint(UIHint.ScriptComponent)]
		[Tooltip("The name of the Component to destroy.")]
		public FsmString component;

		// Token: 0x040021A4 RID: 8612
		private Component aComponent;
	}
}
