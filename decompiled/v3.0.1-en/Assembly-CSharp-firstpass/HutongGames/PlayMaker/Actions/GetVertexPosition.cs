using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007EA RID: 2026
	[ActionCategory("Mesh")]
	[Tooltip("Gets the position of a vertex in a GameObject's mesh. Hint: Use GetVertexCount to get the number of vertices in a mesh.")]
	public class GetVertexPosition : FsmStateAction
	{
		// Token: 0x06003639 RID: 13881 RVA: 0x000E6E18 File Offset: 0x000E5018
		public override void Reset()
		{
			this.gameObject = null;
			this.space = Space.World;
			this.storePosition = null;
			this.everyFrame = false;
		}

		// Token: 0x0600363A RID: 13882 RVA: 0x000E6E38 File Offset: 0x000E5038
		public override void OnEnter()
		{
			this.DoGetVertexPosition();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600363B RID: 13883 RVA: 0x000E6E54 File Offset: 0x000E5054
		public override void OnUpdate()
		{
			this.DoGetVertexPosition();
		}

		// Token: 0x0600363C RID: 13884 RVA: 0x000E6E5C File Offset: 0x000E505C
		private void DoGetVertexPosition()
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
				Space space = this.space;
				if (space != Space.World)
				{
					if (space == Space.Self)
					{
						this.storePosition.Value = component.mesh.vertices[this.vertexIndex.Value];
					}
				}
				else
				{
					Vector3 position = component.mesh.vertices[this.vertexIndex.Value];
					this.storePosition.Value = ownerDefaultTarget.transform.TransformPoint(position);
				}
			}
		}

		// Token: 0x0400249B RID: 9371
		[RequiredField]
		[CheckForComponent(typeof(MeshFilter))]
		[Tooltip("The GameObject to check.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400249C RID: 9372
		[Tooltip("The index of the vertex.")]
		[RequiredField]
		public FsmInt vertexIndex;

		// Token: 0x0400249D RID: 9373
		[Tooltip("Coordinate system to use.")]
		public Space space;

		// Token: 0x0400249E RID: 9374
		[Tooltip("Store the vertex position in a variable.")]
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmVector3 storePosition;

		// Token: 0x0400249F RID: 9375
		[Tooltip("Repeat every frame. Useful if the mesh is animated.")]
		public bool everyFrame;
	}
}
