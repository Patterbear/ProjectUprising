using System;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace EB.Sparx
{
	// Token: 0x02000829 RID: 2089
	public class FusionOpportunityCatalog
	{
		// Token: 0x06003C70 RID: 15472 RVA: 0x0014DCA4 File Offset: 0x0014BEA4
		public FusionOpportunityCatalog(Hashtable data)
		{
			this.Opportunities = new Dictionary<string, FusionOpportunity>();
			if (data != null)
			{
				foreach (object obj in data)
				{
					Hashtable data2 = ((DictionaryEntry)obj).Value as Hashtable;
					FusionOpportunity fusionOpportunity = new FusionOpportunity(data2);
					if (fusionOpportunity.Type != eOpportunityType.QuestLine || !(fusionOpportunity.Quest == null))
					{
						this.Opportunities.Add(fusionOpportunity.Id, fusionOpportunity);
					}
				}
			}
		}

		// Token: 0x06003C71 RID: 15473 RVA: 0x0014DD68 File Offset: 0x0014BF68
		public FusionOpportunityCatalog(JsonTextReader jsonTextReader)
		{
			this.Opportunities = new Dictionary<string, FusionOpportunity>();
			while (jsonTextReader.Read())
			{
				if (jsonTextReader.TokenType == JsonToken.StartObject)
				{
					Hashtable data = Response.ParseHashtable(jsonTextReader);
					FusionOpportunity fusionOpportunity = new FusionOpportunity(data);
					if (fusionOpportunity.Type != eOpportunityType.QuestLine || !(fusionOpportunity.Quest == null))
					{
						this.Opportunities.Add(fusionOpportunity.Id, fusionOpportunity);
					}
				}
				else if (jsonTextReader.TokenType == JsonToken.EndObject)
				{
					break;
				}
			}
		}

		// Token: 0x17000875 RID: 2165
		// (get) Token: 0x06003C72 RID: 15474 RVA: 0x0014DDFC File Offset: 0x0014BFFC
		// (set) Token: 0x06003C73 RID: 15475 RVA: 0x0014DE04 File Offset: 0x0014C004
		public Dictionary<string, FusionOpportunity> Opportunities { get; private set; }

		// Token: 0x17000876 RID: 2166
		public FusionOpportunity this[string key]
		{
			get
			{
				if (key == null)
				{
					return null;
				}
				FusionOpportunity result = null;
				this.Opportunities.TryGetValue(key, out result);
				return result;
			}
		}
	}
}
