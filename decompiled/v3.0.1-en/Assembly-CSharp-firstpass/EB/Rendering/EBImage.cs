using System;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x0200066E RID: 1646
	public class EBImage
	{
		// Token: 0x06002DB5 RID: 11701 RVA: 0x000BFD38 File Offset: 0x000BDF38
		static EBImage()
		{
			EBImage.Initialize();
		}

		// Token: 0x06002DB6 RID: 11702 RVA: 0x000BFD40 File Offset: 0x000BDF40
		private static void Initialize()
		{
			if (EBImage._BlitShader == null)
			{
				EBImage._BlitShader = Shader.Find("EBG/Effects/Blit");
				if (EBImage._BlitShader == null)
				{
					Debug.LogError("Could not find EBG/Effects/Blit", new object[0]);
					return;
				}
			}
			if (EBImage.NativeViewportRect == null)
			{
				EBImage.NativeViewportRect = new Rect?(new Rect(0f, 0f, (float)Screen.width, (float)Screen.height));
			}
			if (EBImage._BlitMaterial == null)
			{
				EBImage._BlitMaterial = new Material(EBImage._BlitShader);
			}
			if (EBImage.WhiteTexture == null)
			{
				EBImage.WhiteTexture = new Texture2D(1, 1);
				EBImage.WhiteTexture.SetPixels(new Color[]
				{
					Color.white
				});
				EBImage.WhiteTexture.Apply();
			}
			if (EBImage.BlackTexture == null)
			{
				EBImage.BlackTexture = new Texture2D(1, 1);
				EBImage.BlackTexture.SetPixels(new Color[]
				{
					Color.black
				});
				EBImage.BlackTexture.Apply();
			}
		}

		// Token: 0x06002DB7 RID: 11703 RVA: 0x000BFE70 File Offset: 0x000BE070
		public static void Blit(Texture src, RenderTexture dst, Material materialOverride = null)
		{
			Material material = (!(materialOverride == null)) ? materialOverride : EBImage._BlitMaterial;
			RenderTexture active = RenderTexture.active;
			Graphics.Blit(src, dst, material, 0);
			RenderTexture.active = active;
			material.SetTexture("_MainTex", null);
		}

		// Token: 0x06002DB8 RID: 11704 RVA: 0x000BFEB8 File Offset: 0x000BE0B8
		public static void BlitToNative(RenderTexture texture, Material mat = null, int pass = 0, Rect? restoreViewport = null)
		{
			RenderTexture.active = null;
			if (mat)
			{
				mat.SetTexture("_MainTex", texture);
				mat.SetPass(pass);
			}
			GL.Viewport(EBImage.NativeViewportRect.Value);
			GL.PushMatrix();
			GL.LoadOrtho();
			GL.Begin(7);
			GL.MultiTexCoord2(0, 0f, 0f);
			GL.Vertex3(0f, 0f, 0.1f);
			GL.MultiTexCoord2(0, 1f, 0f);
			GL.Vertex3(1f, 0f, 0.1f);
			GL.MultiTexCoord2(0, 1f, 1f);
			GL.Vertex3(1f, 1f, 0.1f);
			GL.MultiTexCoord2(0, 0f, 1f);
			GL.Vertex3(0f, 1f, 0.1f);
			GL.End();
			GL.PopMatrix();
			if (restoreViewport != null)
			{
				GL.Viewport(restoreViewport.Value);
			}
		}

		// Token: 0x04001D49 RID: 7497
		private static Shader _BlitShader;

		// Token: 0x04001D4A RID: 7498
		private static Material _BlitMaterial;

		// Token: 0x04001D4B RID: 7499
		public static Texture2D BlackTexture;

		// Token: 0x04001D4C RID: 7500
		public static Texture2D WhiteTexture;

		// Token: 0x04001D4D RID: 7501
		public static Rect? NativeViewportRect;
	}
}
