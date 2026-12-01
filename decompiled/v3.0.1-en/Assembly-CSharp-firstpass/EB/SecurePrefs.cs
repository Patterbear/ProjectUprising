using System;
using UnityEngine;

namespace EB
{
	// Token: 0x02000386 RID: 902
	public static class SecurePrefs
	{
		// Token: 0x06001646 RID: 5702 RVA: 0x0005D05C File Offset: 0x0005B25C
		private static string GetKey(string key)
		{
			return key;
		}

		// Token: 0x06001647 RID: 5703 RVA: 0x0005D060 File Offset: 0x0005B260
		private static byte[] Get(string key)
		{
			string @string = PlayerPrefs.GetString(SecurePrefs.GetKey(key), string.Empty);
			if (!string.IsNullOrEmpty(@string))
			{
				return SignedRequest.Parse(@string, SecurePrefs.Key);
			}
			return null;
		}

		// Token: 0x06001648 RID: 5704 RVA: 0x0005D098 File Offset: 0x0005B298
		private static void Set(string key, byte[] data)
		{
			if (data != null)
			{
				PlayerPrefs.SetString(SecurePrefs.GetKey(key), SignedRequest.Stringify(data, SecurePrefs.Key));
			}
			else
			{
				PlayerPrefs.DeleteKey(SecurePrefs.GetKey(key));
			}
			SecurePrefs.Save();
		}

		// Token: 0x06001649 RID: 5705 RVA: 0x0005D0CC File Offset: 0x0005B2CC
		public static void Save()
		{
			PlayerPrefs.Save();
		}

		// Token: 0x0600164A RID: 5706 RVA: 0x0005D0D4 File Offset: 0x0005B2D4
		public static void DeleteKey(params string[] keys)
		{
			foreach (string key in keys)
			{
				PlayerPrefs.DeleteKey(SecurePrefs.GetKey(key));
			}
			SecurePrefs.Save();
		}

		// Token: 0x0600164B RID: 5707 RVA: 0x0005D10C File Offset: 0x0005B30C
		public static int GetInt(string key, int defaultValue)
		{
			byte[] array = SecurePrefs.Get(key);
			if (array != null)
			{
				return BitConverter.ToInt32(array, 0);
			}
			return defaultValue;
		}

		// Token: 0x0600164C RID: 5708 RVA: 0x0005D130 File Offset: 0x0005B330
		public static void SetInt(string key, int value)
		{
			SecurePrefs.Set(key, BitConverter.GetBytes(value));
		}

		// Token: 0x0600164D RID: 5709 RVA: 0x0005D140 File Offset: 0x0005B340
		public static float GetFloat(string key, float defaultValue)
		{
			byte[] array = SecurePrefs.Get(key);
			if (array != null)
			{
				return BitConverter.ToSingle(array, 0);
			}
			return defaultValue;
		}

		// Token: 0x0600164E RID: 5710 RVA: 0x0005D164 File Offset: 0x0005B364
		public static void SetFloat(string key, float value)
		{
			SecurePrefs.Set(key, BitConverter.GetBytes(value));
		}

		// Token: 0x0600164F RID: 5711 RVA: 0x0005D174 File Offset: 0x0005B374
		public static string GetString(string key, string defaultValue)
		{
			byte[] array = SecurePrefs.Get(key);
			if (array != null)
			{
				return Encoding.GetString(array);
			}
			return defaultValue;
		}

		// Token: 0x06001650 RID: 5712 RVA: 0x0005D198 File Offset: 0x0005B398
		public static void SetString(string key, string value)
		{
			SecurePrefs.Set(key, Encoding.GetBytes(value));
		}

		// Token: 0x06001651 RID: 5713 RVA: 0x0005D1A8 File Offset: 0x0005B3A8
		public static object GetJSON(string key)
		{
			string @string = SecurePrefs.GetString(key, string.Empty);
			if (!string.IsNullOrEmpty(@string))
			{
				return JSON.Parse(@string);
			}
			return null;
		}

		// Token: 0x06001652 RID: 5714 RVA: 0x0005D1D4 File Offset: 0x0005B3D4
		public static string SetJSON(string key, object json)
		{
			string text = JSON.Stringify(json);
			SecurePrefs.SetString(key, text);
			return text;
		}

		// Token: 0x04000E82 RID: 3714
		public static Hmac Key = Hmac.Sha1(Crypto.CreateKey("3498=32wcqeDS#!wfad93r2/3tf"));
	}
}
