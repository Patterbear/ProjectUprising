using System;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020005F3 RID: 1523
	public class GachaRedeemerTranslator : IRedeemerTranslator
	{
		// Token: 0x06002A48 RID: 10824 RVA: 0x000AB25C File Offset: 0x000A945C
		public GachaRedeemerTranslator(string fallbackTexture)
		{
			this.FallbackTexture = fallbackTexture;
		}

		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x06002A49 RID: 10825 RVA: 0x000AB26C File Offset: 0x000A946C
		// (set) Token: 0x06002A4A RID: 10826 RVA: 0x000AB274 File Offset: 0x000A9474
		public string FallbackTexture { get; private set; }

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x06002A4B RID: 10827 RVA: 0x000AB280 File Offset: 0x000A9480
		public List<IRedeemerDisplayMapping> DisplayMappings
		{
			get
			{
				return new List<IRedeemerDisplayMapping>
				{
					new RedeemerDynamicDisplayMapping("gs", "*", new Function<string, RedeemerItem, string>(this.TokenTextureCallback), new Function<string, RedeemerItem>(this.TokenLabelCallback), null, null, new Color(0.867f, 0.714f, 0f, 1f), new Color(0.867f, 0.714f, 0f, 1f), null, null, null),
					new RedeemerDynamicDisplayMapping("gf", "*", new Function<string, RedeemerItem, string>(this.FragmentTextureCallback), new Function<string, RedeemerItem>(this.FragmentLabelCallback), null, null, new Color(0.867f, 0.714f, 0f, 1f), new Color(0.867f, 0.714f, 0f, 1f), null, new Function<long, RedeemerItem>(this.CurrentTotalCallback), null)
				};
			}
		}

		// Token: 0x06002A4C RID: 10828 RVA: 0x000AB368 File Offset: 0x000A9568
		private string TokenTextureCallback(RedeemerItem item, string tag = null)
		{
			string text = Hub.Instance.GachaManager.GetTokenTexture(item.Data);
			if (string.IsNullOrEmpty(text))
			{
				text = this.FallbackTexture;
			}
			return text;
		}

		// Token: 0x06002A4D RID: 10829 RVA: 0x000AB3A0 File Offset: 0x000A95A0
		private string FragmentTextureCallback(RedeemerItem item, string tag = null)
		{
			string text = Hub.Instance.GachaManager.GetFragmentTexture(item.Data);
			if (string.IsNullOrEmpty(text))
			{
				text = this.FallbackTexture;
			}
			return text;
		}

		// Token: 0x06002A4E RID: 10830 RVA: 0x000AB3D8 File Offset: 0x000A95D8
		private string TokenLabelCallback(RedeemerItem item)
		{
			string text = Hub.Instance.GachaManager.GetTokenLabel(item.Data);
			if (string.IsNullOrEmpty(text))
			{
				text = item.Data;
			}
			return text;
		}

		// Token: 0x06002A4F RID: 10831 RVA: 0x000AB410 File Offset: 0x000A9610
		private string FragmentLabelCallback(RedeemerItem item)
		{
			string text = Hub.Instance.GachaManager.GetFragmentLabel(item.Data);
			if (string.IsNullOrEmpty(text))
			{
				text = item.Data;
			}
			return text;
		}

		// Token: 0x06002A50 RID: 10832 RVA: 0x000AB448 File Offset: 0x000A9648
		private long CurrentTotalCallback(RedeemerItem item)
		{
			if (item != null)
			{
				string type = item.Type;
				if (type != null)
				{
					if (GachaRedeemerTranslator.<>f__switch$map32 == null)
					{
						GachaRedeemerTranslator.<>f__switch$map32 = new Dictionary<string, int>(1)
						{
							{
								"gf",
								0
							}
						};
					}
					int num;
					if (GachaRedeemerTranslator.<>f__switch$map32.TryGetValue(type, out num))
					{
						if (num == 0)
						{
							return (long)Hub.Instance.GachaManager.GetFragmentCount(item.Data);
						}
					}
				}
				return (long)Hub.Instance.GachaManager.GetTokenCount(item.Data);
			}
			return 0L;
		}
	}
}
