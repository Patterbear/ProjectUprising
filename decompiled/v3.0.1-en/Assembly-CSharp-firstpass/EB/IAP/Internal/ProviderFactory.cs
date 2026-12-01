using System;
using System.Collections.Generic;
using EB.Sparx;

namespace EB.IAP.Internal
{
	// Token: 0x020003FD RID: 1021
	internal class ProviderFactory
	{
		// Token: 0x060018C2 RID: 6338 RVA: 0x00068984 File Offset: 0x00066B84
		public static Provider Create(Config config)
		{
			string mobilePlatform = Device.MobilePlatform;
			if (mobilePlatform != null)
			{
				if (ProviderFactory.<>f__switch$map6 == null)
				{
					ProviderFactory.<>f__switch$map6 = new Dictionary<string, int>(2)
					{
						{
							"amazonapp",
							0
						},
						{
							"samsung",
							1
						}
					};
				}
				int num;
				if (ProviderFactory.<>f__switch$map6.TryGetValue(mobilePlatform, out num))
				{
					if (num == 0)
					{
						return GoogleProvider.Create(config);
					}
					if (num == 1)
					{
						return SamsungProvider.Create(config);
					}
				}
			}
			return GoogleProvider.Create(config);
		}
	}
}
