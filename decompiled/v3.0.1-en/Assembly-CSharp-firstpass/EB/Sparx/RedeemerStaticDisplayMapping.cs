using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000596 RID: 1430
	public class RedeemerStaticDisplayMapping : IRedeemerDisplayMapping
	{
		// Token: 0x0600275D RID: 10077 RVA: 0x000A07E4 File Offset: 0x0009E9E4
		public RedeemerStaticDisplayMapping(Hashtable data = null) : base(string.Empty, string.Empty)
		{
			this.Texture = string.Empty;
			this.QuantityColour = Color.white;
			this.BackgroundColour = Color.white;
			this.Label = string.Empty;
			if (data != null)
			{
				base.Type = Dot.String("type", data, string.Empty);
				base.Data = Dot.String("data", data, string.Empty);
				this.Texture = Dot.String("texture", data, string.Empty);
				this.QuantityColour = Dot.Colour("color_quantity", data, Color.white);
				this.BackgroundColour = Dot.Colour("color_background", data, Color.white);
				this.Label = Dot.String("label", data, string.Empty);
			}
		}

		// Token: 0x0600275E RID: 10078 RVA: 0x000A08B8 File Offset: 0x0009EAB8
		public RedeemerStaticDisplayMapping(string type, string data, string texture, string label) : base(type, data)
		{
			this.Texture = texture;
			this.QuantityColour = Color.white;
			this.BackgroundColour = Color.white;
			this.Label = label;
		}

		// Token: 0x0600275F RID: 10079 RVA: 0x000A08E8 File Offset: 0x0009EAE8
		public RedeemerStaticDisplayMapping(string type, string data, string texture, string label, string description, string nsfErrorMessage) : base(type, data)
		{
			this.Texture = texture;
			this.QuantityColour = Color.white;
			this.BackgroundColour = Color.white;
			this.Label = label;
			this.Description = description;
			this.NSFErrorMessage = nsfErrorMessage;
		}

		// Token: 0x06002760 RID: 10080 RVA: 0x000A0928 File Offset: 0x0009EB28
		public RedeemerStaticDisplayMapping(string type, string data, string texture, string label, string description, string nsfErrorMessage, Color quantityColour, Color backgroundColour, bool verifyRedeem, long currentTotal, long maxQuantity) : base(type, data)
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

		// Token: 0x06002761 RID: 10081 RVA: 0x000A0984 File Offset: 0x0009EB84
		public override string GetTexture(RedeemerItem item, string tag)
		{
			return this.Texture;
		}

		// Token: 0x06002762 RID: 10082 RVA: 0x000A098C File Offset: 0x0009EB8C
		public override Color GetQuantityColour(RedeemerItem item)
		{
			return this.QuantityColour;
		}

		// Token: 0x06002763 RID: 10083 RVA: 0x000A0994 File Offset: 0x0009EB94
		public override Color GetBackgroundColour(RedeemerItem item)
		{
			return this.BackgroundColour;
		}

		// Token: 0x06002764 RID: 10084 RVA: 0x000A099C File Offset: 0x0009EB9C
		public override string GetLabel(RedeemerItem item)
		{
			return this.Label;
		}

		// Token: 0x06002765 RID: 10085 RVA: 0x000A09A4 File Offset: 0x0009EBA4
		public override string GetDescription(RedeemerItem item)
		{
			return this.Description;
		}

		// Token: 0x06002766 RID: 10086 RVA: 0x000A09AC File Offset: 0x0009EBAC
		public override string GetTooltip(RedeemerItem item)
		{
			return this.Tooltip;
		}

		// Token: 0x06002767 RID: 10087 RVA: 0x000A09B4 File Offset: 0x0009EBB4
		public override string GetNSFErrorMessage(RedeemerItem item)
		{
			return this.NSFErrorMessage;
		}

		// Token: 0x06002768 RID: 10088 RVA: 0x000A09BC File Offset: 0x0009EBBC
		public override bool DoVerifyRedeem(RedeemerItem item)
		{
			return this.VerifyRedeem;
		}

		// Token: 0x06002769 RID: 10089 RVA: 0x000A09C4 File Offset: 0x0009EBC4
		public override long GetCurrentTotal(RedeemerItem item)
		{
			return this.CurrentTotal;
		}

		// Token: 0x0600276A RID: 10090 RVA: 0x000A09CC File Offset: 0x0009EBCC
		public override long GetMaxQuantity(RedeemerItem item)
		{
			return this.MaxQuantity;
		}

		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x0600276B RID: 10091 RVA: 0x000A09D4 File Offset: 0x0009EBD4
		public override bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Texture) && !string.IsNullOrEmpty(this.Label) && !string.IsNullOrEmpty(base.Type) && !string.IsNullOrEmpty(base.Data);
			}
		}

		// Token: 0x04001832 RID: 6194
		public readonly string Texture;

		// Token: 0x04001833 RID: 6195
		public readonly Color QuantityColour;

		// Token: 0x04001834 RID: 6196
		public readonly Color BackgroundColour;

		// Token: 0x04001835 RID: 6197
		public readonly string Label;

		// Token: 0x04001836 RID: 6198
		public readonly string Description;

		// Token: 0x04001837 RID: 6199
		public readonly string Tooltip;

		// Token: 0x04001838 RID: 6200
		public readonly string NSFErrorMessage;

		// Token: 0x04001839 RID: 6201
		public readonly bool VerifyRedeem;

		// Token: 0x0400183A RID: 6202
		public readonly long CurrentTotal;

		// Token: 0x0400183B RID: 6203
		public readonly long MaxQuantity;
	}
}
