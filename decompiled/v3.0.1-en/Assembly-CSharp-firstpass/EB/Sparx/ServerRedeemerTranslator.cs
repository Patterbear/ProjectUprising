using System;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020005F4 RID: 1524
	public class ServerRedeemerTranslator : IRedeemerTranslator
	{
		// Token: 0x06002A51 RID: 10833 RVA: 0x000AB4E0 File Offset: 0x000A96E0
		public ServerRedeemerTranslator(List<ServerRedeemerTranslation> translations)
		{
			this.Translations = translations;
			foreach (ServerRedeemerTranslation serverRedeemerTranslation in translations)
			{
				List<ServerRedeemerTranslation> list = null;
				if (!this.TranslationMapper.TryGetValue(serverRedeemerTranslation.Type, out list))
				{
					list = new List<ServerRedeemerTranslation>();
					this.TranslationMapper.Add(serverRedeemerTranslation.Type, new List<ServerRedeemerTranslation>());
				}
				list.Add(serverRedeemerTranslation);
			}
		}

		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x06002A52 RID: 10834 RVA: 0x000AB590 File Offset: 0x000A9790
		public List<IRedeemerDisplayMapping> DisplayMappings
		{
			get
			{
				List<IRedeemerDisplayMapping> list = new List<IRedeemerDisplayMapping>();
				foreach (KeyValuePair<string, List<ServerRedeemerTranslation>> keyValuePair in this.TranslationMapper)
				{
					list.Add(new RedeemerDynamicDisplayMapping(keyValuePair.Key, "*", new Function<string, RedeemerItem, string>(this.TextureCallback), new Function<string, RedeemerItem>(this.LabelCallback), null, null, new Color(0.867f, 0.714f, 0f, 1f), new Color(0.867f, 0.714f, 0f, 1f), null, null, null));
				}
				return list;
			}
		}

		// Token: 0x06002A53 RID: 10835 RVA: 0x000AB65C File Offset: 0x000A985C
		private string TextureCallback(RedeemerItem item, string tag = null)
		{
			string result = string.Empty;
			List<ServerRedeemerTranslation> list = null;
			if (this.TranslationMapper.TryGetValue(item.Type, out list))
			{
				foreach (ServerRedeemerTranslation serverRedeemerTranslation in list)
				{
					if (item.Data == serverRedeemerTranslation.Data)
					{
						result = serverRedeemerTranslation.Texture.GlobalTexture;
						break;
					}
				}
			}
			return result;
		}

		// Token: 0x06002A54 RID: 10836 RVA: 0x000AB700 File Offset: 0x000A9900
		private string LabelCallback(RedeemerItem item)
		{
			string result = string.Empty;
			List<ServerRedeemerTranslation> list = null;
			if (this.TranslationMapper.TryGetValue(item.Type, out list))
			{
				foreach (ServerRedeemerTranslation serverRedeemerTranslation in list)
				{
					if (item.Data == serverRedeemerTranslation.Data)
					{
						result = serverRedeemerTranslation.Label;
						break;
					}
				}
			}
			return result;
		}

		// Token: 0x06002A55 RID: 10837 RVA: 0x000AB7A0 File Offset: 0x000A99A0
		public override string ToString()
		{
			string text = string.Empty;
			if (this.Translations != null)
			{
				foreach (ServerRedeemerTranslation arg in this.Translations)
				{
					text += arg;
				}
			}
			return text;
		}

		// Token: 0x040019B3 RID: 6579
		private List<ServerRedeemerTranslation> Translations;

		// Token: 0x040019B4 RID: 6580
		private Dictionary<string, List<ServerRedeemerTranslation>> TranslationMapper = new Dictionary<string, List<ServerRedeemerTranslation>>();
	}
}
