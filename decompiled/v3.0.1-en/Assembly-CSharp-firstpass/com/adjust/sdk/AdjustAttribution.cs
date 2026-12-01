using System;
using SimpleJSON;

namespace com.adjust.sdk
{
	// Token: 0x02000011 RID: 17
	public class AdjustAttribution
	{
		// Token: 0x060000A4 RID: 164 RVA: 0x000041A8 File Offset: 0x000023A8
		public AdjustAttribution()
		{
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x000041B0 File Offset: 0x000023B0
		public AdjustAttribution(string jsonString)
		{
			JSONNode jsonnode = JSON.Parse(jsonString);
			if (jsonnode == null)
			{
				return;
			}
			this.trackerName = this.getJsonString(jsonnode, "trackerName");
			this.trackerToken = this.getJsonString(jsonnode, "trackerToken");
			this.network = this.getJsonString(jsonnode, "network");
			this.campaign = this.getJsonString(jsonnode, "campaign");
			this.adgroup = this.getJsonString(jsonnode, "adgroup");
			this.creative = this.getJsonString(jsonnode, "creative");
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x00004244 File Offset: 0x00002444
		// (set) Token: 0x060000A7 RID: 167 RVA: 0x0000424C File Offset: 0x0000244C
		public string trackerToken { get; set; }

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x00004258 File Offset: 0x00002458
		// (set) Token: 0x060000A9 RID: 169 RVA: 0x00004260 File Offset: 0x00002460
		public string trackerName { get; set; }

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000AA RID: 170 RVA: 0x0000426C File Offset: 0x0000246C
		// (set) Token: 0x060000AB RID: 171 RVA: 0x00004274 File Offset: 0x00002474
		public string network { get; set; }

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000AC RID: 172 RVA: 0x00004280 File Offset: 0x00002480
		// (set) Token: 0x060000AD RID: 173 RVA: 0x00004288 File Offset: 0x00002488
		public string campaign { get; set; }

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000AE RID: 174 RVA: 0x00004294 File Offset: 0x00002494
		// (set) Token: 0x060000AF RID: 175 RVA: 0x0000429C File Offset: 0x0000249C
		public string adgroup { get; set; }

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x000042A8 File Offset: 0x000024A8
		// (set) Token: 0x060000B1 RID: 177 RVA: 0x000042B0 File Offset: 0x000024B0
		public string creative { get; set; }

		// Token: 0x060000B2 RID: 178 RVA: 0x000042BC File Offset: 0x000024BC
		private string getJsonString(JSONNode node, string key)
		{
			JSONNode jsonValue = this.getJsonValue(node, key);
			if (jsonValue == null)
			{
				return null;
			}
			return jsonValue.Value;
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x000042E8 File Offset: 0x000024E8
		private JSONNode getJsonValue(JSONNode node, string key)
		{
			if (node == null)
			{
				return null;
			}
			JSONNode jsonnode = node[key];
			if (jsonnode.GetType() == typeof(JSONLazyCreator))
			{
				return null;
			}
			return jsonnode;
		}
	}
}
