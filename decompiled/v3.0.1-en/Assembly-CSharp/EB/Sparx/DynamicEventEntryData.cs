using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000803 RID: 2051
	public class DynamicEventEntryData
	{
		// Token: 0x06003B43 RID: 15171 RVA: 0x0014B038 File Offset: 0x00149238
		public DynamicEventEntryData(string cdn, Hashtable data)
		{
			this.Cdn = cdn;
			this.TemplateName = Dot.String("template", data, null);
			if (this.TemplateName == null)
			{
				return;
			}
			this.StartTime = Dot.Integer("startTime", data, -1);
			this.EndTime = Dot.Integer("endTime", data, -1);
			string typeString = Dot.String("type", data, null);
			this.Type = DynamicEventData.ParseEventType(typeString);
			this.Data = Dot.Object("data", data, null);
			this.IsInMotd = Dot.Bool("isInMotd", data, false);
			this.HideMotdTimer = Dot.Bool("hideMotdTimer", data, false);
			this.IsSetupLocalNotification = Dot.Bool("isSetupLocalNotification", data, false);
		}

		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x06003B44 RID: 15172 RVA: 0x0014B0F8 File Offset: 0x001492F8
		// (set) Token: 0x06003B45 RID: 15173 RVA: 0x0014B100 File Offset: 0x00149300
		public bool IsInMotd { get; set; }

		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x06003B46 RID: 15174 RVA: 0x0014B10C File Offset: 0x0014930C
		// (set) Token: 0x06003B47 RID: 15175 RVA: 0x0014B114 File Offset: 0x00149314
		public bool HideMotdTimer { get; set; }

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x06003B48 RID: 15176 RVA: 0x0014B120 File Offset: 0x00149320
		// (set) Token: 0x06003B49 RID: 15177 RVA: 0x0014B128 File Offset: 0x00149328
		public bool IsSetupLocalNotification { get; set; }

		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x06003B4A RID: 15178 RVA: 0x0014B134 File Offset: 0x00149334
		// (set) Token: 0x06003B4B RID: 15179 RVA: 0x0014B13C File Offset: 0x0014933C
		public string Cdn { get; set; }

		// Token: 0x170007FC RID: 2044
		// (get) Token: 0x06003B4C RID: 15180 RVA: 0x0014B148 File Offset: 0x00149348
		// (set) Token: 0x06003B4D RID: 15181 RVA: 0x0014B150 File Offset: 0x00149350
		public string TemplateName { get; set; }

		// Token: 0x170007FD RID: 2045
		// (get) Token: 0x06003B4E RID: 15182 RVA: 0x0014B15C File Offset: 0x0014935C
		// (set) Token: 0x06003B4F RID: 15183 RVA: 0x0014B164 File Offset: 0x00149364
		public int StartTime { get; set; }

		// Token: 0x170007FE RID: 2046
		// (get) Token: 0x06003B50 RID: 15184 RVA: 0x0014B170 File Offset: 0x00149370
		// (set) Token: 0x06003B51 RID: 15185 RVA: 0x0014B178 File Offset: 0x00149378
		public int EndTime { get; set; }

		// Token: 0x170007FF RID: 2047
		// (get) Token: 0x06003B52 RID: 15186 RVA: 0x0014B184 File Offset: 0x00149384
		// (set) Token: 0x06003B53 RID: 15187 RVA: 0x0014B18C File Offset: 0x0014938C
		public DynamicEventData.eEventType Type { get; set; }

		// Token: 0x17000800 RID: 2048
		// (get) Token: 0x06003B54 RID: 15188 RVA: 0x0014B198 File Offset: 0x00149398
		// (set) Token: 0x06003B55 RID: 15189 RVA: 0x0014B1A0 File Offset: 0x001493A0
		public Hashtable Data { get; set; }

		// Token: 0x06003B56 RID: 15190 RVA: 0x0014B1AC File Offset: 0x001493AC
		public static bool HasEventEnded(int theEnd)
		{
			return theEnd != -1 && Time.ToPosixTime(DateTime.UtcNow) > theEnd;
		}

		// Token: 0x06003B57 RID: 15191 RVA: 0x0014B1C8 File Offset: 0x001493C8
		public bool HasEventEnded()
		{
			return DynamicEventEntryData.HasEventEnded(this.EndTime);
		}

		// Token: 0x06003B58 RID: 15192 RVA: 0x0014B1D8 File Offset: 0x001493D8
		public string GetDataString(string key, string defaultValue = "")
		{
			return Dot.String(key, this.Data, defaultValue);
		}

		// Token: 0x06003B59 RID: 15193 RVA: 0x0014B1E8 File Offset: 0x001493E8
		public int GetDataInt(string key, int defaultValue = 0)
		{
			return Dot.Integer(key, this.Data, defaultValue);
		}

		// Token: 0x06003B5A RID: 15194 RVA: 0x0014B1F8 File Offset: 0x001493F8
		public float GetDataFloat(string key, float defaultValue = 0f)
		{
			return Dot.Single(key, this.Data, defaultValue);
		}

		// Token: 0x06003B5B RID: 15195 RVA: 0x0014B208 File Offset: 0x00149408
		public Hashtable GetDataObject(string key, Hashtable defaultValue = null)
		{
			return Dot.Object(key, this.Data, defaultValue);
		}

		// Token: 0x06003B5C RID: 15196 RVA: 0x0014B218 File Offset: 0x00149418
		public ArrayList GetDataArrayList(string key, ArrayList defaultValue = null)
		{
			return Dot.Array(key, this.Data, defaultValue);
		}

		// Token: 0x040044E4 RID: 17636
		public const string KeyOverworldPOI = "overworldPoi";

		// Token: 0x040044E5 RID: 17637
		public const string KeyDungeonGroup = "dungeonGroup";

		// Token: 0x040044E6 RID: 17638
		public const string KeyEntryPointPOI = "poi";

		// Token: 0x040044E7 RID: 17639
		public const string KeyEntryPointRegion = "region";

		// Token: 0x040044E8 RID: 17640
		public const int LastForever = -1;
	}
}
