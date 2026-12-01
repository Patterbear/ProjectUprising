using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x020007C2 RID: 1986
[HutongGames.PlayMaker.Tooltip("Get a texture from a material on a GameObject")]
[ActionCategory(ActionCategory.Material)]
public class GetMaterialTexture : FsmStateAction
{
	// Token: 0x06003590 RID: 13712 RVA: 0x000E5240 File Offset: 0x000E3440
	public override void Reset()
	{
		this.gameObject = null;
		this.materialIndex = 0;
		this.namedTexture = "_MainTex";
		this.storedTexture = null;
		this.getFromSharedMaterial = false;
	}

	// Token: 0x06003591 RID: 13713 RVA: 0x000E5274 File Offset: 0x000E3474
	public override void OnEnter()
	{
		this.DoGetMaterialTexture();
		base.Finish();
	}

	// Token: 0x06003592 RID: 13714 RVA: 0x000E5284 File Offset: 0x000E3484
	private void DoGetMaterialTexture()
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
		string text = this.namedTexture.Value;
		if (text == string.Empty)
		{
			text = "_MainTex";
		}
		if (this.materialIndex.Value == 0 && !this.getFromSharedMaterial)
		{
			this.storedTexture.Value = ownerDefaultTarget.GetComponent<Renderer>().material.GetTexture(text);
		}
		else if (this.materialIndex.Value == 0 && this.getFromSharedMaterial)
		{
			this.storedTexture.Value = ownerDefaultTarget.GetComponent<Renderer>().sharedMaterial.GetTexture(text);
		}
		else if (ownerDefaultTarget.GetComponent<Renderer>().materials.Length > this.materialIndex.Value && !this.getFromSharedMaterial)
		{
			Material[] materials = ownerDefaultTarget.GetComponent<Renderer>().materials;
			this.storedTexture.Value = ownerDefaultTarget.GetComponent<Renderer>().materials[this.materialIndex.Value].GetTexture(text);
			ownerDefaultTarget.GetComponent<Renderer>().materials = materials;
		}
		else if (ownerDefaultTarget.GetComponent<Renderer>().materials.Length > this.materialIndex.Value && this.getFromSharedMaterial)
		{
			Material[] sharedMaterials = ownerDefaultTarget.GetComponent<Renderer>().sharedMaterials;
			this.storedTexture.Value = ownerDefaultTarget.GetComponent<Renderer>().sharedMaterials[this.materialIndex.Value].GetTexture(text);
			ownerDefaultTarget.GetComponent<Renderer>().materials = sharedMaterials;
		}
	}

	// Token: 0x04002405 RID: 9221
	[RequiredField]
	[CheckForComponent(typeof(Renderer))]
	public FsmOwnerDefault gameObject;

	// Token: 0x04002406 RID: 9222
	public FsmInt materialIndex;

	// Token: 0x04002407 RID: 9223
	[UIHint(UIHint.NamedTexture)]
	public FsmString namedTexture;

	// Token: 0x04002408 RID: 9224
	[RequiredField]
	[UIHint(UIHint.Variable)]
	public FsmTexture storedTexture;

	// Token: 0x04002409 RID: 9225
	public bool getFromSharedMaterial;
}
