using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008A6 RID: 2214
	[Tooltip("Sets a named texture in a game object's material.")]
	[ActionCategory(ActionCategory.Material)]
	public class SetMaterialTexture : FsmStateAction
	{
		// Token: 0x06003955 RID: 14677 RVA: 0x000F1190 File Offset: 0x000EF390
		public override void Reset()
		{
			this.gameObject = null;
			this.materialIndex = 0;
			this.material = null;
			this.namedTexture = "_MainTex";
			this.texture = null;
		}

		// Token: 0x06003956 RID: 14678 RVA: 0x000F11C4 File Offset: 0x000EF3C4
		public override void OnEnter()
		{
			this.DoSetMaterialTexture();
			base.Finish();
		}

		// Token: 0x06003957 RID: 14679 RVA: 0x000F11D4 File Offset: 0x000EF3D4
		private void DoSetMaterialTexture()
		{
			string text = this.namedTexture.Value;
			if (text == string.Empty)
			{
				text = "_MainTex";
			}
			if (this.material.Value != null)
			{
				this.material.Value.SetTexture(text, this.texture.Value);
				return;
			}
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
				ownerDefaultTarget.GetComponent<Renderer>().material.SetTexture(text, this.texture.Value);
			}
			else if (ownerDefaultTarget.GetComponent<Renderer>().materials.Length > this.materialIndex.Value)
			{
				Material[] materials = ownerDefaultTarget.GetComponent<Renderer>().materials;
				materials[this.materialIndex.Value].SetTexture(text, this.texture.Value);
				ownerDefaultTarget.GetComponent<Renderer>().materials = materials;
			}
		}

		// Token: 0x040027C5 RID: 10181
		[CheckForComponent(typeof(Renderer))]
		[Tooltip("The GameObject that the material is applied to.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040027C6 RID: 10182
		[Tooltip("GameObjects can have multiple materials. Specify an index to target a specific material.")]
		public FsmInt materialIndex;

		// Token: 0x040027C7 RID: 10183
		[Tooltip("Alternatively specify a Material instead of a GameObject and Index.")]
		public FsmMaterial material;

		// Token: 0x040027C8 RID: 10184
		[Tooltip("A named parameter in the shader.")]
		[UIHint(UIHint.NamedTexture)]
		public FsmString namedTexture;

		// Token: 0x040027C9 RID: 10185
		public FsmTexture texture;
	}
}
