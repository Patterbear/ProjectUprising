using System;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000595 RID: 1429
	public abstract class IRedeemerDisplayMapping
	{
		// Token: 0x0600274C RID: 10060 RVA: 0x000A0790 File Offset: 0x0009E990
		public IRedeemerDisplayMapping(string type, string data)
		{
			this.Type = type;
			this.Data = data;
		}

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x0600274D RID: 10061 RVA: 0x000A07A8 File Offset: 0x0009E9A8
		// (set) Token: 0x0600274E RID: 10062 RVA: 0x000A07B0 File Offset: 0x0009E9B0
		public string Type { get; protected set; }

		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x0600274F RID: 10063 RVA: 0x000A07BC File Offset: 0x0009E9BC
		// (set) Token: 0x06002750 RID: 10064 RVA: 0x000A07C4 File Offset: 0x0009E9C4
		public string Data { get; protected set; }

		// Token: 0x06002751 RID: 10065
		public abstract string GetTexture(RedeemerItem item, string tag = null);

		// Token: 0x06002752 RID: 10066
		public abstract Color GetQuantityColour(RedeemerItem item);

		// Token: 0x06002753 RID: 10067
		public abstract Color GetBackgroundColour(RedeemerItem item);

		// Token: 0x06002754 RID: 10068
		public abstract string GetLabel(RedeemerItem item);

		// Token: 0x06002755 RID: 10069
		public abstract string GetDescription(RedeemerItem item);

		// Token: 0x06002756 RID: 10070
		public abstract string GetTooltip(RedeemerItem item);

		// Token: 0x06002757 RID: 10071
		public abstract string GetNSFErrorMessage(RedeemerItem item);

		// Token: 0x06002758 RID: 10072
		public abstract bool DoVerifyRedeem(RedeemerItem item);

		// Token: 0x06002759 RID: 10073
		public abstract long GetCurrentTotal(RedeemerItem item);

		// Token: 0x0600275A RID: 10074
		public abstract long GetMaxQuantity(RedeemerItem item);

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x0600275B RID: 10075
		public abstract bool IsValid { get; }

		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x0600275C RID: 10076 RVA: 0x000A07D0 File Offset: 0x0009E9D0
		public bool UseForAllData
		{
			get
			{
				return this.Data == "*";
			}
		}
	}
}
