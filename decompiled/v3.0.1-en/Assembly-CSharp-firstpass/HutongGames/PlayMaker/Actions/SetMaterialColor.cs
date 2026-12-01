using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008A4 RID: 2212
	[ActionCategory(ActionCategory.Material)]
	[Tooltip("Sets a named color value in a game object's material.")]
	public class SetMaterialColor : FsmStateAction
	{
		// Token: 0x0600394B RID: 14667 RVA: 0x000F0E00 File Offset: 0x000EF000
		public override void Reset()
		{
			this.gameObject = null;
			this.materialIndex = 0;
			this.material = null;
			this.namedColor = "_Color";
			this.color = Color.black;
			this.everyFrame = false;
		}

		// Token: 0x0600394C RID: 14668 RVA: 0x000F0E50 File Offset: 0x000EF050
		public override void OnEnter()
		{
			this.DoSetMaterialColor();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600394D RID: 14669 RVA: 0x000F0E6C File Offset: 0x000EF06C
		public override void OnUpdate()
		{
			this.DoSetMaterialColor();
		}

		// Token: 0x0600394E RID: 14670 RVA: 0x000F0E74 File Offset: 0x000EF074
		private void DoSetMaterialColor()
		{
			if (this.color.IsNone)
			{
				return;
			}
			string text = this.namedColor.Value;
			if (text == string.Empty)
			{
				text = "_Color";
			}
			if (this.material.Value != null)
			{
				this.material.Value.SetColor(text, this.color.Value);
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
				ownerDefaultTarget.GetComponent<Renderer>().material.SetColor(text, this.color.Value);
			}
			else if (ownerDefaultTarget.GetComponent<Renderer>().materials.Length > this.materialIndex.Value)
			{
				Material[] materials = ownerDefaultTarget.GetComponent<Renderer>().materials;
				materials[this.materialIndex.Value].SetColor(text, this.color.Value);
				ownerDefaultTarget.GetComponent<Renderer>().materials = materials;
			}
		}

		// Token: 0x040027B9 RID: 10169
		[CheckForComponent(typeof(Renderer))]
		[Tooltip("The GameObject that the material is applied to.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040027BA RID: 10170
		[Tooltip("GameObjects can have multiple materials. Specify an index to target a specific material.")]
		public FsmInt materialIndex;

		// Token: 0x040027BB RID: 10171
		[Tooltip("Alternatively specify a Material instead of a GameObject and Index.")]
		public FsmMaterial material;

		// Token: 0x040027BC RID: 10172
		[UIHint(UIHint.NamedColor)]
		[Tooltip("A named color parameter in the shader.")]
		public FsmString namedColor;

		// Token: 0x040027BD RID: 10173
		[RequiredField]
		[Tooltip("Set the parameter value.")]
		public FsmColor color;

		// Token: 0x040027BE RID: 10174
		[Tooltip("Repeat every frame. Useful if the value is animated.")]
		public bool everyFrame;
	}
}
