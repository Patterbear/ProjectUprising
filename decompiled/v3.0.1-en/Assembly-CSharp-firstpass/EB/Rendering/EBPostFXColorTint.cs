using System;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x02000653 RID: 1619
	public class EBPostFXColorTint : EBPostFX
	{
		// Token: 0x06002D10 RID: 11536 RVA: 0x000B98A8 File Offset: 0x000B7AA8
		public override void BindMaterial(Material composite, Material lowResComposite)
		{
			this.CompMaterial = composite;
		}

		// Token: 0x06002D11 RID: 11537 RVA: 0x000B98B4 File Offset: 0x000B7AB4
		public void SetColorTintDesaturate(float desaturate)
		{
			this._ColorTintDesaturate = desaturate;
		}

		// Token: 0x06002D12 RID: 11538 RVA: 0x000B98C0 File Offset: 0x000B7AC0
		public void SetColorTintMultiply(Color multiply)
		{
			this._ColorTintMultiply = multiply;
		}

		// Token: 0x06002D13 RID: 11539 RVA: 0x000B98CC File Offset: 0x000B7ACC
		public void SetColorTintAdd(Color add)
		{
			this._ColorTintAdd = add;
		}

		// Token: 0x06002D14 RID: 11540 RVA: 0x000B98D8 File Offset: 0x000B7AD8
		public override void Init(EBPostFX.Config config)
		{
		}

		// Token: 0x06002D15 RID: 11541 RVA: 0x000B98DC File Offset: 0x000B7ADC
		public override void Destroy()
		{
		}

		// Token: 0x06002D16 RID: 11542 RVA: 0x000B98E0 File Offset: 0x000B7AE0
		public override void Apply(RenderTexture baseTexture, Camera camera)
		{
			this.CompMaterial.SetFloat("_Desaturate", this._ColorTintDesaturate);
			Vector4 v = new Vector4(this._ColorTintMultiply.r * 2f, this._ColorTintMultiply.g * 2f, this._ColorTintMultiply.b * 2f, 1f);
			this.CompMaterial.SetColor("_Multiply", v);
			this.CompMaterial.SetColor("_Add", this._ColorTintAdd);
		}

		// Token: 0x04001BF9 RID: 7161
		private float _ColorTintDesaturate;

		// Token: 0x04001BFA RID: 7162
		private Color _ColorTintMultiply = Color.gray;

		// Token: 0x04001BFB RID: 7163
		private Color _ColorTintAdd = Color.black;
	}
}
