using System;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020005F7 RID: 1527
	public static class EndPointFactory
	{
		// Token: 0x06002A6D RID: 10861 RVA: 0x000AB9C0 File Offset: 0x000A9BC0
		public static EndPoint Create(string url, EndPointOptions options)
		{
			Uri uri = new Uri(url);
			string scheme = uri.Scheme;
			if (scheme != null)
			{
				if (EndPointFactory.<>f__switch$map33 == null)
				{
					EndPointFactory.<>f__switch$map33 = new Dictionary<string, int>(4)
					{
						{
							"http",
							0
						},
						{
							"https",
							0
						},
						{
							"ws",
							1
						},
						{
							"wss",
							1
						}
					};
				}
				int num;
				if (EndPointFactory.<>f__switch$map33.TryGetValue(scheme, out num))
				{
					if (num == 0)
					{
						return new HttpEndPoint(url, options);
					}
					if (num == 1)
					{
						return new WebSocketEndPoint(url, options);
					}
				}
			}
			throw new ArgumentException("Unknown scheme " + uri.Scheme);
		}
	}
}
