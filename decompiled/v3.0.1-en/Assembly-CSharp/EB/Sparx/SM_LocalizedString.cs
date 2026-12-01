using System;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000872 RID: 2162
	public struct SM_LocalizedString
	{
		// Token: 0x06003F57 RID: 16215 RVA: 0x00153BF0 File Offset: 0x00151DF0
		public SM_LocalizedString(string v, bool p)
		{
			this._value = SM_LocalizedString.CacheStringOrReturnFind(v);
			this._processed = p;
		}

		// Token: 0x06003F59 RID: 16217 RVA: 0x00153C14 File Offset: 0x00151E14
		public static string CacheStringOrReturnFind(string value)
		{
			string text = SM_LocalizedString.CachedStrings.Find((string x) => x == value);
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			SM_LocalizedString.CachedStrings.Add(value);
			return value;
		}

		// Token: 0x170009AE RID: 2478
		// (get) Token: 0x06003F5A RID: 16218 RVA: 0x00153C68 File Offset: 0x00151E68
		public string Value
		{
			get
			{
				if (!this._processed && SM_LocalizedString.LocalizationData != null)
				{
					this._value = SM_LocalizedString.LocalizationData.Get(this._value);
					this._processed = true;
				}
				return this._value;
			}
		}

		// Token: 0x170009AF RID: 2479
		// (get) Token: 0x06003F5B RID: 16219 RVA: 0x00153CB0 File Offset: 0x00151EB0
		public static QuestLocalizationData LocalizationData
		{
			get
			{
				if (SM_LocalizedString._localizationData == null)
				{
					SM_LocalizedString._localizationData = Hub.Instance.GetManager<QuestLocalizationManager>().Localization;
				}
				return SM_LocalizedString._localizationData;
			}
		}

		// Token: 0x06003F5C RID: 16220 RVA: 0x00153CD8 File Offset: 0x00151ED8
		public static implicit operator string(SM_LocalizedString s)
		{
			return s.Value;
		}

		// Token: 0x04004760 RID: 18272
		private bool _processed;

		// Token: 0x04004761 RID: 18273
		private string _value;

		// Token: 0x04004762 RID: 18274
		public static List<string> CachedStrings = new List<string>();

		// Token: 0x04004763 RID: 18275
		private static QuestLocalizationData _localizationData;
	}
}
