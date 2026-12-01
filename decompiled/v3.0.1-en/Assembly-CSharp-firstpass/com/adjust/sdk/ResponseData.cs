using System;
using SimpleJSON;

namespace com.adjust.sdk
{
	// Token: 0x0200000F RID: 15
	public class ResponseData
	{
		// Token: 0x06000089 RID: 137 RVA: 0x00003ED4 File Offset: 0x000020D4
		public ResponseData(string jsonString)
		{
			JSONNode jsonnode = JSON.Parse(jsonString);
			if (jsonnode == null)
			{
				return;
			}
			this.activityKind = new ResponseData.ActivityKind?(this.ParseActivityKind(this.getJsonString(jsonnode, "activityKind")));
			this.activityKindString = this.activityKind.ToString().ToLower();
			this.success = this.getJsonBool(jsonnode, "success");
			this.willRetry = this.getJsonBool(jsonnode, "willRetry");
			this.error = this.getJsonString(jsonnode, "error");
			this.trackerName = this.getJsonString(jsonnode, "trackerName");
			this.trackerToken = this.getJsonString(jsonnode, "trackerToken");
			this.network = this.getJsonString(jsonnode, "network");
			this.campaign = this.getJsonString(jsonnode, "campaign");
			this.adgroup = this.getJsonString(jsonnode, "adgroup");
			this.creative = this.getJsonString(jsonnode, "creative");
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600008A RID: 138 RVA: 0x00003FD4 File Offset: 0x000021D4
		// (set) Token: 0x0600008B RID: 139 RVA: 0x00003FDC File Offset: 0x000021DC
		public ResponseData.ActivityKind? activityKind { get; private set; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600008C RID: 140 RVA: 0x00003FE8 File Offset: 0x000021E8
		// (set) Token: 0x0600008D RID: 141 RVA: 0x00003FF0 File Offset: 0x000021F0
		public string activityKindString { get; private set; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00003FFC File Offset: 0x000021FC
		// (set) Token: 0x0600008F RID: 143 RVA: 0x00004004 File Offset: 0x00002204
		public bool? success { get; private set; }

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00004010 File Offset: 0x00002210
		// (set) Token: 0x06000091 RID: 145 RVA: 0x00004018 File Offset: 0x00002218
		public bool? willRetry { get; private set; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00004024 File Offset: 0x00002224
		// (set) Token: 0x06000093 RID: 147 RVA: 0x0000402C File Offset: 0x0000222C
		public string error { get; private set; }

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00004038 File Offset: 0x00002238
		// (set) Token: 0x06000095 RID: 149 RVA: 0x00004040 File Offset: 0x00002240
		public string trackerToken { get; private set; }

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000096 RID: 150 RVA: 0x0000404C File Offset: 0x0000224C
		// (set) Token: 0x06000097 RID: 151 RVA: 0x00004054 File Offset: 0x00002254
		public string trackerName { get; private set; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00004060 File Offset: 0x00002260
		// (set) Token: 0x06000099 RID: 153 RVA: 0x00004068 File Offset: 0x00002268
		public string network { get; private set; }

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600009A RID: 154 RVA: 0x00004074 File Offset: 0x00002274
		// (set) Token: 0x0600009B RID: 155 RVA: 0x0000407C File Offset: 0x0000227C
		public string campaign { get; private set; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600009C RID: 156 RVA: 0x00004088 File Offset: 0x00002288
		// (set) Token: 0x0600009D RID: 157 RVA: 0x00004090 File Offset: 0x00002290
		public string adgroup { get; private set; }

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600009E RID: 158 RVA: 0x0000409C File Offset: 0x0000229C
		// (set) Token: 0x0600009F RID: 159 RVA: 0x000040A4 File Offset: 0x000022A4
		public string creative { get; private set; }

		// Token: 0x060000A0 RID: 160 RVA: 0x000040B0 File Offset: 0x000022B0
		private string getJsonString(JSONNode node, string key)
		{
			JSONNode jsonValue = this.getJsonValue(node, key);
			if (jsonValue == null)
			{
				return null;
			}
			return jsonValue.Value;
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x000040DC File Offset: 0x000022DC
		private bool? getJsonBool(JSONNode node, string key)
		{
			JSONNode jsonValue = this.getJsonValue(node, key);
			if (jsonValue == null)
			{
				return null;
			}
			return new bool?(jsonValue.AsBool);
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00004114 File Offset: 0x00002314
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

		// Token: 0x060000A3 RID: 163 RVA: 0x00004150 File Offset: 0x00002350
		private ResponseData.ActivityKind ParseActivityKind(string sActivityKind)
		{
			if ("session" == sActivityKind)
			{
				return ResponseData.ActivityKind.SESSION;
			}
			if ("event" == sActivityKind)
			{
				return ResponseData.ActivityKind.EVENT;
			}
			if ("revenue" == sActivityKind)
			{
				return ResponseData.ActivityKind.REVENUE;
			}
			if ("reattribution" == sActivityKind)
			{
				return ResponseData.ActivityKind.REATTRIBUTION;
			}
			return ResponseData.ActivityKind.UNKNOWN;
		}

		// Token: 0x02000010 RID: 16
		public enum ActivityKind
		{
			// Token: 0x04000032 RID: 50
			UNKNOWN,
			// Token: 0x04000033 RID: 51
			SESSION,
			// Token: 0x04000034 RID: 52
			EVENT,
			// Token: 0x04000035 RID: 53
			REVENUE,
			// Token: 0x04000036 RID: 54
			REATTRIBUTION
		}
	}
}
