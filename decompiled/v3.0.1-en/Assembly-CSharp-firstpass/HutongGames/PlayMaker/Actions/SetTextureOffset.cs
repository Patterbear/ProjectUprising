using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008B7 RID: 2231
	[ActionCategory(ActionCategory.Material)]
	[Tooltip("Sets the Offset of a named texture in a Game Object's Material. Useful for scrolling texture effects.")]
	public class SetTextureOffset : FsmStateAction
	{
		// Token: 0x0600399F RID: 14751 RVA: 0x000F21A8 File Offset: 0x000F03A8
		public override void Reset()
		{
			this.gameObject = null;
			this.materialIndex = 0;
			this.namedTexture = "_MainTex";
			this.offsetX = 0f;
			this.offsetY = 0f;
			this.everyFrame = false;
		}

		// Token: 0x060039A0 RID: 14752 RVA: 0x000F2200 File Offset: 0x000F0400
		public override void OnEnter()
		{
			this.DoSetTextureOffset();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060039A1 RID: 14753 RVA: 0x000F221C File Offset: 0x000F041C
		public override void OnUpdate()
		{
			this.DoSetTextureOffset();
		}

		// Token: 0x060039A2 RID: 14754 RVA: 0x000F2224 File Offset: 0x000F0424
		private void DoSetTextureOffset()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			if (ownerDefaultTarget.GetComponent<Renderer>() == null)
			{
				this.LogError("Missing Renderer!");
				return;
			}
			if (ownerDefaultTarget.GetComponent<Renderer>().material == null)
			{
				this.LogError("Missing Material!");
				return;
			}
			if (this.materialIndex.Value == 0)
			{
				ownerDefaultTarget.GetComponent<Renderer>().material.SetTextureOffset(this.namedTexture.Value, new Vector2(this.offsetX.Value, this.offsetY.Value));
			}
			else if (ownerDefaultTarget.GetComponent<Renderer>().materials.Length > this.materialIndex.Value)
			{
				Material[] materials = ownerDefaultTarget.GetComponent<Renderer>().materials;
				materials[this.materialIndex.Value].SetTextureOffset(this.namedTexture.Value, new Vector2(this.offsetX.Value, this.offsetY.Value));
				ownerDefaultTarget.GetComponent<Renderer>().materials = materials;
			}
		}

		// Token: 0x0400280B RID: 10251
		[CheckForComponent(typeof(Renderer))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400280C RID: 10252
		public FsmInt materialIndex;

		// Token: 0x0400280D RID: 10253
		[RequiredField]
		[UIHint(UIHint.NamedColor)]
		public FsmString namedTexture;

		// Token: 0x0400280E RID: 10254
		[RequiredField]
		public FsmFloat offsetX;

		// Token: 0x0400280F RID: 10255
		[RequiredField]
		public FsmFloat offsetY;

		// Token: 0x04002810 RID: 10256
		public bool everyFrame;
	}
}
