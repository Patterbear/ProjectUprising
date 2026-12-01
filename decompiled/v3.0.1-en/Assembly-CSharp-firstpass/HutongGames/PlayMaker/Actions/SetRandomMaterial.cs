using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008AD RID: 2221
	[Tooltip("Sets a Game Object's material randomly from an array of Materials.")]
	[ActionCategory(ActionCategory.Material)]
	public class SetRandomMaterial : FsmStateAction
	{
		// Token: 0x06003971 RID: 14705 RVA: 0x000F1814 File Offset: 0x000EFA14
		public override void Reset()
		{
			this.gameObject = null;
			this.materialIndex = 0;
			this.materials = new FsmMaterial[3];
		}

		// Token: 0x06003972 RID: 14706 RVA: 0x000F1838 File Offset: 0x000EFA38
		public override void OnEnter()
		{
			this.DoSetRandomMaterial();
			base.Finish();
		}

		// Token: 0x06003973 RID: 14707 RVA: 0x000F1848 File Offset: 0x000EFA48
		private void DoSetRandomMaterial()
		{
			if (this.materials == null)
			{
				return;
			}
			if (this.materials.Length == 0)
			{
				return;
			}
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			if (ownerDefaultTarget.GetComponent<Renderer>() == null)
			{
				this.LogError("SetMaterial: Missing Renderer!");
				return;
			}
			if (this.materialIndex.Value == 0)
			{
				ownerDefaultTarget.GetComponent<Renderer>().material = this.materials[UnityEngine.Random.Range(0, this.materials.Length)].Value;
			}
			else if (ownerDefaultTarget.GetComponent<Renderer>().materials.Length > this.materialIndex.Value)
			{
				Material[] array = ownerDefaultTarget.GetComponent<Renderer>().materials;
				array[this.materialIndex.Value] = this.materials[UnityEngine.Random.Range(0, this.materials.Length)].Value;
				ownerDefaultTarget.GetComponent<Renderer>().materials = array;
			}
		}

		// Token: 0x040027E1 RID: 10209
		[CheckForComponent(typeof(Renderer))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040027E2 RID: 10210
		public FsmInt materialIndex;

		// Token: 0x040027E3 RID: 10211
		public FsmMaterial[] materials;
	}
}
