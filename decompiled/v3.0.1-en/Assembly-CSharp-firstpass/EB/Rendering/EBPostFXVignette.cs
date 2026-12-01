using System;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x0200065D RID: 1629
	public class EBPostFXVignette : EBPostFX
	{
		// Token: 0x06002D58 RID: 11608 RVA: 0x000BC418 File Offset: 0x000BA618
		public override void BindMaterial(Material composite, Material lowResComposite)
		{
			this.CompMaterial = lowResComposite;
		}

		// Token: 0x06002D59 RID: 11609 RVA: 0x000BC424 File Offset: 0x000BA624
		public void SetVignetteIntensity(float intensity)
		{
			this._VignetteIntensity = intensity;
		}

		// Token: 0x06002D5A RID: 11610 RVA: 0x000BC430 File Offset: 0x000BA630
		public override void Init(EBPostFX.Config config)
		{
			this._AquireVignetteTextureHandler = config.AquireVignetteTextureHandler;
			this._ReleaseVignetteTextureHandler = config.ReleaseVignetteTextureHandler;
			if (this._AquireVignetteTextureHandler != null)
			{
				this._VignetteTexture = this._AquireVignetteTextureHandler();
			}
			else
			{
				this._VignetteTexture = Resources.Load<Texture2D>("Textures/VignetteMask");
			}
			this._VignetteIntensity = 0f;
			this._VignetteTextureProperty = Shader.PropertyToID(this._VignetteTextureName);
			this._VignetteIntensityProperty = Shader.PropertyToID(this._VignetteIntensityName);
		}

		// Token: 0x06002D5B RID: 11611 RVA: 0x000BC4B4 File Offset: 0x000BA6B4
		public override void Destroy()
		{
			if (this._ReleaseVignetteTextureHandler != null)
			{
				this._ReleaseVignetteTextureHandler(this._VignetteTexture);
			}
			else if (this._AquireVignetteTextureHandler != null)
			{
				Debug.LogError("DestoryVignette unable to release texture as the release handler has not been set.", new object[0]);
			}
			else
			{
				Resources.UnloadAsset(this._VignetteTexture);
			}
			this._VignetteTexture = null;
		}

		// Token: 0x06002D5C RID: 11612 RVA: 0x000BC514 File Offset: 0x000BA714
		public override void Apply(RenderTexture baseTexture, Camera camera)
		{
			this.CompMaterial.SetFloat(this._VignetteIntensityProperty, this._VignetteIntensity);
			this.CompMaterial.SetTexture(this._VignetteTextureProperty, this._VignetteTexture);
		}

		// Token: 0x04001C7F RID: 7295
		private string _VignetteTextureName = "_VignetteTex";

		// Token: 0x04001C80 RID: 7296
		private string _VignetteIntensityName = "_PostFXVignetteIntensity";

		// Token: 0x04001C81 RID: 7297
		private int _VignetteTextureProperty = -1;

		// Token: 0x04001C82 RID: 7298
		private int _VignetteIntensityProperty = -1;

		// Token: 0x04001C83 RID: 7299
		private Texture2D _VignetteTexture;

		// Token: 0x04001C84 RID: 7300
		public float _VignetteIntensity;

		// Token: 0x04001C85 RID: 7301
		private AquireVignetteTexture _AquireVignetteTextureHandler;

		// Token: 0x04001C86 RID: 7302
		private ReleaseVignetteTexture _ReleaseVignetteTextureHandler;
	}
}
