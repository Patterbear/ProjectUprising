using System;
using UnityEngine;

namespace EB
{
	// Token: 0x02000393 RID: 915
	public static class TextureUtils
	{
		// Token: 0x060016A1 RID: 5793 RVA: 0x0005EFA0 File Offset: 0x0005D1A0
		public static Texture2D GetFader(Color color)
		{
			Texture2D texture2D = new Texture2D(1, 1);
			texture2D.SetPixel(0, 0, color);
			texture2D.Apply();
			UnityEngine.Object.DontDestroyOnLoad(texture2D);
			return texture2D;
		}

		// Token: 0x060016A2 RID: 5794 RVA: 0x0005EFCC File Offset: 0x0005D1CC
		public static Texture2D FromRenderTexture(RenderTexture rt, bool mipMaps = false, bool readable = true)
		{
			Texture2D texture = new Texture2D(rt.width, rt.height, TextureFormat.ARGB32, mipMaps);
			return TextureUtils.FromRenderTexture(rt, texture, mipMaps, readable);
		}

		// Token: 0x060016A3 RID: 5795 RVA: 0x0005EFF8 File Offset: 0x0005D1F8
		public static Texture2D FromRenderTexture(RenderTexture rt, Texture2D texture, bool mipMaps = false, bool readable = true)
		{
			RenderTexture active = RenderTexture.active;
			RenderTexture.active = rt;
			texture.ReadPixels(new Rect(0f, 0f, (float)rt.width, (float)rt.height), 0, 0);
			RenderTexture.active = active;
			texture.Apply(mipMaps, !readable);
			return texture;
		}

		// Token: 0x060016A4 RID: 5796 RVA: 0x0005F048 File Offset: 0x0005D248
		public static byte[] ToPNG(RenderTexture rt)
		{
			Texture2D texture2D = TextureUtils.FromRenderTexture(rt, false, true);
			byte[] result = TextureUtils.ToPNG(texture2D);
			UnityEngine.Object.Destroy(texture2D);
			return result;
		}

		// Token: 0x060016A5 RID: 5797 RVA: 0x0005F06C File Offset: 0x0005D26C
		public static byte[] ToPNG(Texture2D texture)
		{
			return texture.EncodeToPNG();
		}

		// Token: 0x060016A6 RID: 5798 RVA: 0x0005F074 File Offset: 0x0005D274
		public static byte[] ToJPG(RenderTexture rt, float quality)
		{
			Texture2D texture2D = TextureUtils.FromRenderTexture(rt, false, true);
			byte[] result = TextureUtils.ToJPG(texture2D, quality);
			UnityEngine.Object.Destroy(texture2D);
			return result;
		}

		// Token: 0x060016A7 RID: 5799 RVA: 0x0005F09C File Offset: 0x0005D29C
		public static byte[] ToJPG(Texture2D texture, float quality)
		{
			JPGEncoder jpgencoder = new JPGEncoder(texture, quality);
			return jpgencoder.GetBytes();
		}
	}
}
