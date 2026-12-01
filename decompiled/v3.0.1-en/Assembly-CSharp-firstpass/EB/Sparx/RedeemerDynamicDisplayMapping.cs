using System;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000597 RID: 1431
	public class RedeemerDynamicDisplayMapping : IRedeemerDisplayMapping
	{
		// Token: 0x0600276C RID: 10092 RVA: 0x000A0A24 File Offset: 0x0009EC24
		public RedeemerDynamicDisplayMapping(string type, string data, Function<string, RedeemerItem, string> texture, Function<string, RedeemerItem> label) : base(type, data)
		{
			this.Texture = texture;
			this.Label = label;
		}

		// Token: 0x0600276D RID: 10093 RVA: 0x000A0A40 File Offset: 0x0009EC40
		public RedeemerDynamicDisplayMapping(string type, string data, Function<string, RedeemerItem, string> texture, Function<string, RedeemerItem> label, Function<string, RedeemerItem> description, Function<string, RedeemerItem> nsfErrorMessage, Color quantityColour, Color backgroundColour, Function<bool, RedeemerItem> verifyRedeem = null, Function<long, RedeemerItem> currentTotal = null, Function<long, RedeemerItem> maxQuantity = null) : base(type, data)
		{
			this.Texture = texture;
			this.QuantityColour = quantityColour;
			this.BackgroundColour = backgroundColour;
			this.Label = label;
			this.Description = description;
			this.NSFErrorMessage = nsfErrorMessage;
			this.VerifyRedeem = verifyRedeem;
			this.CurrentTotal = currentTotal;
			this.MaxQuantity = maxQuantity;
		}

		// Token: 0x0600276E RID: 10094 RVA: 0x000A0A9C File Offset: 0x0009EC9C
		public override string GetTexture(RedeemerItem item, string tag = null)
		{
			return (this.Texture == null) ? string.Empty : this.Texture(item, tag);
		}

		// Token: 0x0600276F RID: 10095 RVA: 0x000A0ACC File Offset: 0x0009ECCC
		public override Color GetQuantityColour(RedeemerItem item)
		{
			return this.QuantityColour;
		}

		// Token: 0x06002770 RID: 10096 RVA: 0x000A0AD4 File Offset: 0x0009ECD4
		public override Color GetBackgroundColour(RedeemerItem item)
		{
			return this.BackgroundColour;
		}

		// Token: 0x06002771 RID: 10097 RVA: 0x000A0ADC File Offset: 0x0009ECDC
		public override string GetLabel(RedeemerItem item)
		{
			return (this.Label == null) ? string.Empty : this.Label(item);
		}

		// Token: 0x06002772 RID: 10098 RVA: 0x000A0B00 File Offset: 0x0009ED00
		public override string GetDescription(RedeemerItem item)
		{
			return (this.Description == null) ? string.Empty : this.Description(item);
		}

		// Token: 0x06002773 RID: 10099 RVA: 0x000A0B24 File Offset: 0x0009ED24
		public override string GetTooltip(RedeemerItem item)
		{
			return (this.Tooltip == null) ? string.Empty : this.Tooltip(item);
		}

		// Token: 0x06002774 RID: 10100 RVA: 0x000A0B48 File Offset: 0x0009ED48
		public override string GetNSFErrorMessage(RedeemerItem item)
		{
			return (this.NSFErrorMessage == null) ? "nsf" : this.NSFErrorMessage(item);
		}

		// Token: 0x06002775 RID: 10101 RVA: 0x000A0B6C File Offset: 0x0009ED6C
		public override bool DoVerifyRedeem(RedeemerItem item)
		{
			return this.VerifyRedeem == null || this.VerifyRedeem(item);
		}

		// Token: 0x06002776 RID: 10102 RVA: 0x000A0B8C File Offset: 0x0009ED8C
		public override long GetCurrentTotal(RedeemerItem item)
		{
			return (this.CurrentTotal == null) ? -1L : this.CurrentTotal(item);
		}

		// Token: 0x06002777 RID: 10103 RVA: 0x000A0BAC File Offset: 0x0009EDAC
		public override long GetMaxQuantity(RedeemerItem item)
		{
			return (this.MaxQuantity == null) ? -1L : this.MaxQuantity(item);
		}

		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x06002778 RID: 10104 RVA: 0x000A0BCC File Offset: 0x0009EDCC
		public override bool IsValid
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0400183C RID: 6204
		public readonly Color QuantityColour;

		// Token: 0x0400183D RID: 6205
		public readonly Color BackgroundColour;

		// Token: 0x0400183E RID: 6206
		public Function<string, RedeemerItem, string> Texture;

		// Token: 0x0400183F RID: 6207
		public Function<string, RedeemerItem> Label;

		// Token: 0x04001840 RID: 6208
		public Function<string, RedeemerItem> Description;

		// Token: 0x04001841 RID: 6209
		public Function<string, RedeemerItem> Tooltip;

		// Token: 0x04001842 RID: 6210
		public Function<string, RedeemerItem> NSFErrorMessage;

		// Token: 0x04001843 RID: 6211
		public Function<bool, RedeemerItem> VerifyRedeem;

		// Token: 0x04001844 RID: 6212
		public Function<long, RedeemerItem> CurrentTotal;

		// Token: 0x04001845 RID: 6213
		public Function<long, RedeemerItem> MaxQuantity;
	}
}
