using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008B8 RID: 2232
	[Tooltip("Sets the Scale of a named texture in a Game Object's Material. Useful for special effects.")]
	[ActionCategory(ActionCategory.Material)]
	public class SetTextureScale : FsmStateAction
	{
		// Token: 0x060039A4 RID: 14756 RVA: 0x000F2350 File Offset: 0x000F0550
		public override void Reset()
		{
			this.gameObject = null;
			this.materialIndex = 0;
			this.namedTexture = "_MainTex";
			this.scaleX = 1f;
			this.scaleY = 1f;
			this.everyFrame = false;
		}

		// Token: 0x060039A5 RID: 14757 RVA: 0x000F23A8 File Offset: 0x000F05A8
		public override void OnEnter()
		{
			this.DoSetTextureScale();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060039A6 RID: 14758 RVA: 0x000F23C4 File Offset: 0x000F05C4
		public override void OnUpdate()
		{
			this.DoSetTextureScale();
		}

		// Token: 0x060039A7 RID: 14759 RVA: 0x000F23CC File Offset: 0x000F05CC
		private void DoSetTextureScale()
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
				ownerDefaultTarget.GetComponent<Renderer>().material.SetTextureScale(this.namedTexture.Value, new Vector2(this.scaleX.Value, this.scaleY.Value));
			}
			else if (ownerDefaultTarget.GetComponent<Renderer>().materials.Length > this.materialIndex.Value)
			{
				Material[] materials = ownerDefaultTarget.GetComponent<Renderer>().materials;
				materials[this.materialIndex.Value].SetTextureScale(this.namedTexture.Value, new Vector2(this.scaleX.Value, this.scaleY.Value));
				ownerDefaultTarget.GetComponent<Renderer>().materials = materials;
			}
		}

		// Token: 0x04002811 RID: 10257
		[CheckForComponent(typeof(Renderer))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002812 RID: 10258
		public FsmInt materialIndex;

		// Token: 0x04002813 RID: 10259
		[UIHint(UIHint.NamedColor)]
		public FsmString namedTexture;

		// Token: 0x04002814 RID: 10260
		[RequiredField]
		public FsmFloat scaleX;

		// Token: 0x04002815 RID: 10261
		[RequiredField]
		public FsmFloat scaleY;

		// Token: 0x04002816 RID: 10262
		public bool everyFrame;
	}
}
