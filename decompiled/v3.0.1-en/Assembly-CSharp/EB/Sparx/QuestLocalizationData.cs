using System;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace EB.Sparx
{
	// Token: 0x0200088A RID: 2186
	public class QuestLocalizationData
	{
		// Token: 0x0600407E RID: 16510 RVA: 0x0015683C File Offset: 0x00154A3C
		public QuestLocalizationData()
		{
			this.LocalizedQuestData = new Dictionary<string, string>();
		}

		// Token: 0x0600407F RID: 16511 RVA: 0x00156850 File Offset: 0x00154A50
		public QuestLocalizationData(Hashtable data)
		{
			this.LocalizedQuestData = new Dictionary<string, string>();
			if (data != null)
			{
				foreach (object obj in data)
				{
					Hashtable data2 = ((DictionaryEntry)obj).Value as Hashtable;
					this.AddEntry(data2);
				}
			}
		}

		// Token: 0x06004080 RID: 16512 RVA: 0x001568E0 File Offset: 0x00154AE0
		public QuestLocalizationData(JsonTextReader jsonTextReader)
		{
			this.LocalizedQuestData = new Dictionary<string, string>();
			while (jsonTextReader.Read())
			{
				if (jsonTextReader.TokenType == JsonToken.StartObject)
				{
					Hashtable data = Response.ParseHashtable(jsonTextReader);
					this.AddEntry(data);
				}
				else if (jsonTextReader.TokenType == JsonToken.EndArray)
				{
					break;
				}
			}
		}

		// Token: 0x06004081 RID: 16513 RVA: 0x00156940 File Offset: 0x00154B40
		public string Get(string key)
		{
			if (key == null)
			{
				Debug.LogWarning("QuestLocalizationData has a null key", new object[0]);
				return null;
			}
			string result;
			if (this.LocalizedQuestData.TryGetValue(key, out result))
			{
				return result;
			}
			return key;
		}

		// Token: 0x06004082 RID: 16514 RVA: 0x0015697C File Offset: 0x00154B7C
		private void AddEntry(Hashtable data)
		{
			string text = Dot.String("id", data, string.Empty);
			string text2 = Dot.Loc("text", data, "MS_<undefined>");
			if (text2 == "MS_<undefined>")
			{
				text2 = string.Format("MS_{0} ({1})", Localizer.GetLanguageCode(Localizer.Current), text);
			}
			this.LocalizedQuestData.Add(text, text2);
		}

		// Token: 0x04004826 RID: 18470
		private Dictionary<string, string> LocalizedQuestData;
	}
}
