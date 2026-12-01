using System;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020008A9 RID: 2217
	internal class FusionCooldownsManager : Manager
	{
		// Token: 0x060041C1 RID: 16833 RVA: 0x0015A89C File Offset: 0x00158A9C
		public override void Initialize(Config config)
		{
		}

		// Token: 0x060041C2 RID: 16834 RVA: 0x0015A8A0 File Offset: 0x00158AA0
		public override void Async(string message, object payload)
		{
			if (message != null)
			{
				if (FusionCooldownsManager.<>f__switch$map22 == null)
				{
					FusionCooldownsManager.<>f__switch$map22 = new Dictionary<string, int>(1)
					{
						{
							"1",
							0
						}
					};
				}
				int num;
				if (FusionCooldownsManager.<>f__switch$map22.TryGetValue(message, out num))
				{
					if (num == 0)
					{
						this.OnReceiveMessageCooldownsChanged(payload);
					}
				}
			}
		}

		// Token: 0x060041C3 RID: 16835 RVA: 0x0015A904 File Offset: 0x00158B04
		private void OnReceiveMessageCooldownsChanged(object payload)
		{
			if (this.OnCooldownsChanged == null)
			{
				return;
			}
			this.OnCooldownsChanged(new FusionCooldownsChangedData(Dot.Integer("shadowMarketExchange.expiresAt", payload, -1), Dot.Integer("longTermSmugglingContract.expiresAt", payload, -1)));
		}

		// Token: 0x040048D9 RID: 18649
		private const string kNotificationMessageCooldownsChanged = "1";

		// Token: 0x040048DA RID: 18650
		public Action<FusionCooldownsChangedData> OnCooldownsChanged;
	}
}
