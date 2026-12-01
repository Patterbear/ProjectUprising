using System;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x0200064E RID: 1614
	public abstract class EBPostFX
	{
		// Token: 0x06002CFE RID: 11518
		public abstract void Init(EBPostFX.Config config);

		// Token: 0x06002CFF RID: 11519
		public abstract void Destroy();

		// Token: 0x06002D00 RID: 11520
		public abstract void Apply(RenderTexture baseTexture, Camera camera);

		// Token: 0x06002D01 RID: 11521
		public abstract void BindMaterial(Material composite, Material lowResComposite);

		// Token: 0x06002D02 RID: 11522 RVA: 0x000B93DC File Offset: 0x000B75DC
		public void UseLowResColor(EBPostFX.LowResColor lowResColorDelegate)
		{
			this.LowResColorHandler = lowResColorDelegate;
		}

		// Token: 0x06002D03 RID: 11523 RVA: 0x000B93E8 File Offset: 0x000B75E8
		public void UseDepth(EBPostFX.Depth depthDelegate)
		{
			this.DepthHandler = depthDelegate;
		}

		// Token: 0x04001BE2 RID: 7138
		public EBPostFX.LowResColor LowResColorHandler;

		// Token: 0x04001BE3 RID: 7139
		public EBPostFX.Depth DepthHandler;

		// Token: 0x04001BE4 RID: 7140
		public Material CompMaterial;

		// Token: 0x0200064F RID: 1615
		public class Config
		{
			// Token: 0x04001BE5 RID: 7141
			public ePOSTFX_QUALITY quality = ePOSTFX_QUALITY.Off;

			// Token: 0x04001BE6 RID: 7142
			public AquireVignetteTexture AquireVignetteTextureHandler;

			// Token: 0x04001BE7 RID: 7143
			public ReleaseVignetteTexture ReleaseVignetteTextureHandler;
		}

		// Token: 0x02000650 RID: 1616
		public enum eRENDER_RESULT
		{
			// Token: 0x04001BE9 RID: 7145
			FirstPass,
			// Token: 0x04001BEA RID: 7146
			Blurred
		}

		// Token: 0x02000941 RID: 2369
		// (Invoke) Token: 0x06003CD5 RID: 15573
		public delegate RenderTexture LowResColor(RenderTexture baseTexture, Camera camera, EBPostFX.eRENDER_RESULT result);

		// Token: 0x02000942 RID: 2370
		// (Invoke) Token: 0x06003CD9 RID: 15577
		public delegate RenderTexture Depth(RenderTexture baseTexture, Camera camera, EBPostFX.eRENDER_RESULT result);
	}
}
