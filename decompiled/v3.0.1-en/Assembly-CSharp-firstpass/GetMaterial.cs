using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x020007C1 RID: 1985
[ActionCategory(ActionCategory.Material)]
[HutongGames.PlayMaker.Tooltip("Get a material at index on a gameObject and store it in a variable")]
public class GetMaterial : FsmStateAction
{
	// Token: 0x0600358C RID: 13708 RVA: 0x000E5098 File Offset: 0x000E3298
	public override void Reset()
	{
		this.gameObject = null;
		this.material = null;
		this.materialIndex = 0;
		this.getSharedMaterial = false;
	}

	// Token: 0x0600358D RID: 13709 RVA: 0x000E50BC File Offset: 0x000E32BC
	public override void OnEnter()
	{
		this.DoGetMaterial();
		base.Finish();
	}

	// Token: 0x0600358E RID: 13710 RVA: 0x000E50CC File Offset: 0x000E32CC
	private void DoGetMaterial()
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
		if (this.materialIndex.Value == 0 && !this.getSharedMaterial)
		{
			this.material.Value = ownerDefaultTarget.GetComponent<Renderer>().material;
		}
		else if (this.materialIndex.Value == 0 && this.getSharedMaterial)
		{
			this.material.Value = ownerDefaultTarget.GetComponent<Renderer>().sharedMaterial;
		}
		else if (ownerDefaultTarget.GetComponent<Renderer>().materials.Length > this.materialIndex.Value && !this.getSharedMaterial)
		{
			Material[] materials = ownerDefaultTarget.GetComponent<Renderer>().materials;
			this.material.Value = materials[this.materialIndex.Value];
			ownerDefaultTarget.GetComponent<Renderer>().materials = materials;
		}
		else if (ownerDefaultTarget.GetComponent<Renderer>().materials.Length > this.materialIndex.Value && this.getSharedMaterial)
		{
			Material[] sharedMaterials = ownerDefaultTarget.GetComponent<Renderer>().sharedMaterials;
			this.material.Value = sharedMaterials[this.materialIndex.Value];
			ownerDefaultTarget.GetComponent<Renderer>().sharedMaterials = sharedMaterials;
		}
	}

	// Token: 0x04002401 RID: 9217
	[CheckForComponent(typeof(Renderer))]
	[RequiredField]
	public FsmOwnerDefault gameObject;

	// Token: 0x04002402 RID: 9218
	public FsmInt materialIndex;

	// Token: 0x04002403 RID: 9219
	[UIHint(UIHint.Variable)]
	[RequiredField]
	public FsmMaterial material;

	// Token: 0x04002404 RID: 9220
	[HutongGames.PlayMaker.Tooltip("Get the shared material of this object. NOTE: Modifying the shared material will change the appearance of all objects using this material, and change material settings that are stored in the project too.")]
	public bool getSharedMaterial;
}
