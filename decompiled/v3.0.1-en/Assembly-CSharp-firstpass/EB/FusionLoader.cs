using System;
using UnityEngine;

namespace EB
{
	// Token: 0x020003EA RID: 1002
	public static class FusionLoader
	{
		// Token: 0x06001850 RID: 6224 RVA: 0x00066FCC File Offset: 0x000651CC
		private static eFileExtension GetDefaultFileExtensionForType(Type type)
		{
			if (type == typeof(Texture))
			{
				return eFileExtension.PNG;
			}
			if (type == typeof(Texture2D))
			{
				return eFileExtension.PNG;
			}
			if (type == typeof(Material))
			{
				return eFileExtension.MAT;
			}
			if (type == typeof(RuntimeAnimatorController))
			{
				return eFileExtension.CONTROLLER;
			}
			if (type == typeof(Shader))
			{
				return eFileExtension.SHADER;
			}
			if (type == typeof(TextAsset))
			{
				return eFileExtension.TXT;
			}
			if (type == typeof(Font))
			{
				return eFileExtension.TTF;
			}
			if (type == typeof(GameObject) || type.ToString() == "UIAtlas")
			{
				return eFileExtension.PREFAB;
			}
			if (type == typeof(RenderTexture))
			{
				return eFileExtension.RENDERTEXTURE;
			}
			if (type == typeof(AnimatorOverrideController))
			{
				return eFileExtension.OVERRIDECONTROLLER;
			}
			if (type == typeof(AnimationClip))
			{
				return eFileExtension.ANIM;
			}
			return eFileExtension.ASSET;
		}

		// Token: 0x06001851 RID: 6225 RVA: 0x000670B8 File Offset: 0x000652B8
		private static bool ParseExtension(string ext, out eFileExtension returnExt)
		{
			returnExt = eFileExtension.PNG;
			try
			{
				returnExt = (eFileExtension)((int)Enum.Parse(typeof(eFileExtension), ext));
			}
			catch (Exception)
			{
				return false;
			}
			return true;
		}

		// Token: 0x06001852 RID: 6226 RVA: 0x00067110 File Offset: 0x00065310
		private static bool IsExtensionSupported(string ext, out eFileExtension returnExt)
		{
			returnExt = eFileExtension.PNG;
			string text = ext.Replace(".", string.Empty).ToUpper();
			return string.IsNullOrEmpty(text) || FusionLoader.ParseExtension(text, out returnExt);
		}

		// Token: 0x06001853 RID: 6227 RVA: 0x00067154 File Offset: 0x00065354
		public static bool IsExtensionSupported(string ext)
		{
			eFileExtension eFileExtension;
			return FusionLoader.IsExtensionSupported(ext, out eFileExtension);
		}

		// Token: 0x06001854 RID: 6228 RVA: 0x0006716C File Offset: 0x0006536C
		public static eFileExtension ExtensionForString(string ext)
		{
			eFileExtension result;
			if (FusionLoader.IsExtensionSupported(ext, out result))
			{
				return result;
			}
			Debug.LogError("FusionLoader.ExtensionForString() : Extension not supported", new object[0]);
			return eFileExtension.PNG;
		}

		// Token: 0x06001855 RID: 6229 RVA: 0x0006719C File Offset: 0x0006539C
		public static T Load<T>(string path, eFileExtension fileExtension) where T : UnityEngine.Object
		{
			return FusionLoader.Load(path, typeof(T), false, fileExtension) as T;
		}

		// Token: 0x06001856 RID: 6230 RVA: 0x000671BC File Offset: 0x000653BC
		public static T Load<T>(string path, bool bReturnSurrogate, eFileExtension fileExtension) where T : UnityEngine.Object
		{
			return FusionLoader.Load(path, typeof(T), bReturnSurrogate, fileExtension) as T;
		}

		// Token: 0x06001857 RID: 6231 RVA: 0x000671DC File Offset: 0x000653DC
		public static UnityEngine.Object Load(string path, eFileExtension fileExtension)
		{
			return FusionLoader.Load<UnityEngine.Object>(path, false, fileExtension);
		}

		// Token: 0x06001858 RID: 6232 RVA: 0x000671E8 File Offset: 0x000653E8
		public static UnityEngine.Object Load(string path, bool bReturnSurrogate, eFileExtension fileExtension)
		{
			return FusionLoader.Load<UnityEngine.Object>(path, bReturnSurrogate, fileExtension);
		}

		// Token: 0x06001859 RID: 6233 RVA: 0x000671F4 File Offset: 0x000653F4
		public static UnityEngine.Object Load(string path, Type type, eFileExtension fileExtension)
		{
			return FusionLoader.Load(path, type, false, fileExtension);
		}

		// Token: 0x0600185A RID: 6234 RVA: 0x00067200 File Offset: 0x00065400
		public static UnityEngine.Object Load(string path, Type type, bool bReturnSurrogate, eFileExtension fileExtension = eFileExtension.DEFAULT)
		{
			return Assets.Load(path, type, bReturnSurrogate);
		}

		// Token: 0x0600185B RID: 6235 RVA: 0x0006720C File Offset: 0x0006540C
		public static void CallbackAll(string path, Type type, Assets.AssetCallback assetCallback, eFileExtension fileExtension = eFileExtension.DEFAULT, bool track = true)
		{
			Assets.CallbackAll(path, type, assetCallback, track);
		}

		// Token: 0x0600185C RID: 6236 RVA: 0x00067218 File Offset: 0x00065418
		public static T[] LoadAll<T>(string path, eFileExtension fileExtension = eFileExtension.DEFAULT) where T : UnityEngine.Object
		{
			return Assets.LoadAll<T>(path, true);
		}

		// Token: 0x0600185D RID: 6237 RVA: 0x00067224 File Offset: 0x00065424
		public static void Log(string fmt, params object[] args)
		{
		}

		// Token: 0x0400101A RID: 4122
		private const bool DefaultSurrogate = false;
	}
}
