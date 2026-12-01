using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007E9 RID: 2025
	[Tooltip("Gets the number of vertices in a GameObject's mesh. Useful in conjunction with GetVertexPosition.")]
	[ActionCategory("Mesh")]
	public class GetVertexCount : FsmStateAction
	{
		// Token: 0x06003634 RID: 13876 RVA: 0x000E6D74 File Offset: 0x000E4F74
		public override void Reset()
		{
			this.gameObject = null;
			this.storeCount = null;
			this.everyFrame = false;
		}

		// Token: 0x06003635 RID: 13877 RVA: 0x000E6D8C File Offset: 0x000E4F8C
		public override void OnEnter()
		{
			this.DoGetVertexCount();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003636 RID: 13878 RVA: 0x000E6DA8 File Offset: 0x000E4FA8
		public override void OnUpdate()
		{
			this.DoGetVertexCount();
		}

		// Token: 0x06003637 RID: 13879 RVA: 0x000E6DB0 File Offset: 0x000E4FB0
		private void DoGetVertexCount()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget != null)
			{
				MeshFilter component = ownerDefaultTarget.GetComponent<MeshFilter>();
				if (component == null)
				{
					this.LogError("Missing MeshFilter!");
					return;
				}
				this.storeCount.Value = component.mesh.vertexCount;
			}
		}

		// Token: 0x04002498 RID: 9368
		[Tooltip("The GameObject to check.")]
		[CheckForComponent(typeof(MeshFilter))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002499 RID: 9369
		[Tooltip("Store the vertex count in a variable.")]
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmInt storeCount;

		// Token: 0x0400249A RID: 9370
		public bool everyFrame;
	}
}
