using System;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020005E2 RID: 1506
	public static class NetworkFactory
	{
		// Token: 0x060029D3 RID: 10707 RVA: 0x000AA138 File Offset: 0x000A8338
		public static void Register(string scheme, Type type)
		{
			NetworkFactory._types.Add(scheme, type);
		}

		// Token: 0x060029D4 RID: 10708 RVA: 0x000AA148 File Offset: 0x000A8348
		public static Network Create(string url)
		{
			Uri uri = new Uri(url);
			Type type = null;
			if (NetworkFactory._types.TryGetValue(uri.Scheme, out type))
			{
				return (Network)Activator.CreateInstance(type);
			}
			throw new Exception("Uknown network type: " + uri.Scheme);
		}

		// Token: 0x060029D5 RID: 10709 RVA: 0x000AA198 File Offset: 0x000A8398
		public static void Unregister(string scheme)
		{
			NetworkFactory._types.Remove(scheme);
		}

		// Token: 0x04001988 RID: 6536
		private static Dictionary<string, Type> _types = new Dictionary<string, Type>();
	}
}
