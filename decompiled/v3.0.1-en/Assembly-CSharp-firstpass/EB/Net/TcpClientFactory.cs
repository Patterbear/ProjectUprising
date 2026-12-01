using System;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Net
{
	// Token: 0x02000407 RID: 1031
	public static class TcpClientFactory
	{
		// Token: 0x060018FD RID: 6397 RVA: 0x0006A534 File Offset: 0x00068734
		public static ITcpClient Create(bool secure)
		{
			return new TcpClientBouncy(secure);
		}

		// Token: 0x060018FE RID: 6398 RVA: 0x0006A53C File Offset: 0x0006873C
		public static void AddCertificate(byte[] data)
		{
			TcpClientBouncy.AddCertificate(data);
		}

		// Token: 0x060018FF RID: 6399 RVA: 0x0006A544 File Offset: 0x00068744
		public static void LoadCertStore(string path)
		{
			foreach (TextAsset textAsset in FusionLoader.LoadAll<TextAsset>(path, eFileExtension.TXT))
			{
				string[] array2 = textAsset.text.Split(new char[]
				{
					'\n',
					'\r'
				}, StringSplitOptions.RemoveEmptyEntries);
				List<byte> list = new List<byte>();
				foreach (string text in array2)
				{
					if (!text.StartsWith("-----"))
					{
						list.AddRange(Encoding.FromBase64String(text.Trim()));
					}
				}
				TcpClientFactory.AddCertificate(list.ToArray());
				Assets.Unload(textAsset);
			}
		}
	}
}
