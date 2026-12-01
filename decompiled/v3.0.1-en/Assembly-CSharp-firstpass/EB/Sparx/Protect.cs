using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000607 RID: 1543
	public static class Protect
	{
		// Token: 0x06002B17 RID: 11031 RVA: 0x000AD504 File Offset: 0x000AB704
		public static IEnumerator CalculateSha1(Action<string> cb)
		{
			if (!string.IsNullOrEmpty(Protect._sha1))
			{
				cb(Protect._sha1);
				yield break;
			}
			cb(Protect._sha1);
			yield break;
		}

		// Token: 0x06002B18 RID: 11032 RVA: 0x000AD528 File Offset: 0x000AB728
		public static IEnumerator CalculateHmac(string salt, Action<string> cb)
		{
			string chal = string.Empty;
			string jarPath = Application.dataPath.Replace("jar:file://", string.Empty).Split(new char[]
			{
				'!'
			})[0];
			yield return Coroutines.Run(APKSignature.SyncGenerateHMACSignatureFromAPK(jarPath, salt, delegate(string hmac)
			{
				chal = hmac;
			}));
			cb(chal);
			yield break;
		}

		// Token: 0x06002B19 RID: 11033 RVA: 0x000AD558 File Offset: 0x000AB758
		private static string GetNativeLibrarySignature()
		{
			string empty = string.Empty;
			return APKSignature.GetNativeLibrarySignature();
		}

		// Token: 0x06002B1A RID: 11034 RVA: 0x000AD574 File Offset: 0x000AB774
		public static Hashtable BuildLoginData(Hashtable preloginData)
		{
			Hashtable hashtable = new Hashtable();
			if (preloginData == null)
			{
				return hashtable;
			}
			string value = Dot.String("ch", preloginData, string.Empty);
			List<string> list = Dot.StringList("tocheck", preloginData, Dot.EmptyStringList);
			bool flag = Dot.Bool("cass", preloginData, false);
			bool flag2 = Dot.Bool("cnav", preloginData, false);
			hashtable["hash"] = value;
			Hashtable hashtable2 = new Hashtable();
			hashtable["types"] = hashtable2;
			foreach (string text in list)
			{
				try
				{
					Type type = Type.GetType(text);
					if (type == null)
					{
						hashtable2[text] = "Missing";
					}
					else
					{
						hashtable2[text] = ((type.Assembly == null) ? "Unknown" : type.Assembly.FullName);
					}
				}
				catch (Exception ex)
				{
					Debug.LogError("[Protect] Error finding type: " + ex.Message, new object[0]);
				}
			}
			if (flag)
			{
				ArrayList loadedAssemblies = Protect.GetLoadedAssemblies();
				if (loadedAssemblies != null)
				{
					hashtable["loaded"] = loadedAssemblies;
				}
			}
			if (flag2)
			{
				string nativeLibrarySignature = Protect.GetNativeLibrarySignature();
				if (nativeLibrarySignature != null)
				{
					hashtable["native"] = nativeLibrarySignature;
				}
			}
			return hashtable;
		}

		// Token: 0x06002B1B RID: 11035 RVA: 0x000AD710 File Offset: 0x000AB910
		public static ArrayList GetLoadedAssemblies()
		{
			ArrayList arrayList = new ArrayList();
			try
			{
				Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
				foreach (Assembly assembly in assemblies)
				{
					arrayList.Add(assembly.FullName);
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("[Protect] Error while reading dlls from the AppDomain: " + ex.Message, new object[0]);
			}
			return arrayList;
		}

		// Token: 0x04001A06 RID: 6662
		private static string _sha1 = string.Empty;
	}
}
