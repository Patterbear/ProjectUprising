using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x0200050D RID: 1293
	public class Buff : Dot.IDotListItem
	{
		// Token: 0x06002189 RID: 8585 RVA: 0x00088A20 File Offset: 0x00086C20
		public Buff(Hashtable data, string id, BuffsDB db = null)
		{
			if (string.IsNullOrEmpty(id))
			{
				this.id = Dot.String("id", data, string.Empty);
			}
			else
			{
				this.id = id;
			}
			Buff buff = (db == null) ? null : db.GetBuffDetails(this.id);
			this.localizedName = Dot.Loc("loc_name", data, (buff == null) ? string.Empty : buff.localizedName);
			this.localizedDesc = Dot.Loc("loc_desc", data, (buff == null) ? string.Empty : buff.localizedDesc);
			this._imagePath = Dot.String("image", data, (buff == null) ? string.Empty : buff._imagePath);
			this._imageS3 = Dot.Bool("images3", data, buff != null && buff._imageS3);
			string a = Dot.String("scope", data, string.Empty);
			if (a == "global")
			{
				this.scope = Buff.Scope.Global;
			}
			if (a == "user")
			{
				this.scope = Buff.Scope.User;
			}
			this.value = ((buff == null) ? 0f : buff.value);
			this.valueStr = ((buff == null) ? null : buff.valueStr);
			this.valueType = ((buff == null) ? Buff.ValueType.Unknown : buff.valueType);
			string text = Dot.String("valueType", data, string.Empty);
			if (text != string.Empty)
			{
				string text2 = text;
				switch (text2)
				{
				case "pct":
					this.valueType = Buff.ValueType.Percent;
					this.value = Dot.Single("value", data, (buff == null) ? 0f : buff.value);
					goto IL_2D1;
				case "abs":
					this.valueType = Buff.ValueType.Absolute;
					this.value = Dot.Single("value", data, (buff == null) ? 0f : buff.value);
					goto IL_2D1;
				case "str":
					this.valueType = Buff.ValueType.String;
					this.valueStr = Dot.StringList("valueStr", data, (buff == null) ? new List<string>() : buff.valueStr);
					goto IL_2D1;
				}
				this.valueType = Buff.ValueType.Unknown;
				this.value = Dot.Single("value", data, (buff == null) ? 0f : buff.value);
			}
			IL_2D1:
			this.buffType = Dot.String("buffType", data, (buff == null) ? string.Empty : buff.buffType);
			this.buffParams = Dot.Object("p", data, (buff == null) ? Dot.EmptyObject : buff.buffParams);
			this.group = Dot.String("group", data, (buff == null) ? string.Empty : buff.group);
			this.hasDuration = Dot.Bool("hasDuration", data, buff == null || buff.hasDuration);
			this.expiry = Dot.Integer("e", data, 0);
			this.duration = 0;
			Hashtable hashtable = Dot.Object("time", data, null);
			if (hashtable != null)
			{
				this.duration = Dot.Integer("amount", hashtable, 0);
			}
		}

		// Token: 0x0600218A RID: 8586 RVA: 0x00088DD4 File Offset: 0x00086FD4
		public Buff(Hashtable data, Buff.Scope defaultScope, string id) : this(data, id, null)
		{
			if (this.scope == Buff.Scope.Unknown)
			{
				this.scope = defaultScope;
			}
		}

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x0600218B RID: 8587 RVA: 0x00088DF4 File Offset: 0x00086FF4
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.id);
			}
		}

		// Token: 0x0600218C RID: 8588 RVA: 0x00088E04 File Offset: 0x00087004
		public bool IsSameItem(Buff candidate)
		{
			return this.id == candidate.id && this.expiry == candidate.expiry;
		}

		// Token: 0x0600218D RID: 8589 RVA: 0x00088E38 File Offset: 0x00087038
		public bool IsExpired()
		{
			return this.hasDuration && this.expiry != 0 && this.expiry <= Time.Now;
		}

		// Token: 0x0600218E RID: 8590 RVA: 0x00088E70 File Offset: 0x00087070
		public int GetExpiryCountdown()
		{
			if (!this.hasDuration)
			{
				return -1;
			}
			if (this.expiry == 0)
			{
				return 0;
			}
			int a = this.expiry - Time.Now;
			return Mathf.Max(a, 0);
		}

		// Token: 0x0600218F RID: 8591 RVA: 0x00088EAC File Offset: 0x000870AC
		public string GetParamValue(string key)
		{
			return Dot.String(key, this.buffParams, string.Empty);
		}

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x06002190 RID: 8592 RVA: 0x00088ECC File Offset: 0x000870CC
		// (set) Token: 0x06002191 RID: 8593 RVA: 0x00088ED4 File Offset: 0x000870D4
		public string id { get; set; }

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x06002192 RID: 8594 RVA: 0x00088EE0 File Offset: 0x000870E0
		// (set) Token: 0x06002193 RID: 8595 RVA: 0x00088EE8 File Offset: 0x000870E8
		public string localizedName { get; private set; }

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x06002194 RID: 8596 RVA: 0x00088EF4 File Offset: 0x000870F4
		// (set) Token: 0x06002195 RID: 8597 RVA: 0x00088EFC File Offset: 0x000870FC
		public string localizedDesc { get; private set; }

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x06002196 RID: 8598 RVA: 0x00088F08 File Offset: 0x00087108
		public string image
		{
			get
			{
				if (this._imageS3)
				{
					return Uri.Combine(Hub.Instance.BuffsManager.cdn, this._imagePath);
				}
				return this._imagePath;
			}
		}

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x06002197 RID: 8599 RVA: 0x00088F44 File Offset: 0x00087144
		// (set) Token: 0x06002198 RID: 8600 RVA: 0x00088F4C File Offset: 0x0008714C
		public Buff.Scope scope { get; private set; }

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x06002199 RID: 8601 RVA: 0x00088F58 File Offset: 0x00087158
		// (set) Token: 0x0600219A RID: 8602 RVA: 0x00088F60 File Offset: 0x00087160
		public float value { get; private set; }

		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x0600219B RID: 8603 RVA: 0x00088F6C File Offset: 0x0008716C
		// (set) Token: 0x0600219C RID: 8604 RVA: 0x00088F74 File Offset: 0x00087174
		public List<string> valueStr { get; private set; }

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x0600219D RID: 8605 RVA: 0x00088F80 File Offset: 0x00087180
		// (set) Token: 0x0600219E RID: 8606 RVA: 0x00088F88 File Offset: 0x00087188
		public Buff.ValueType valueType { get; private set; }

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x0600219F RID: 8607 RVA: 0x00088F94 File Offset: 0x00087194
		// (set) Token: 0x060021A0 RID: 8608 RVA: 0x00088F9C File Offset: 0x0008719C
		public string buffType { get; private set; }

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x060021A1 RID: 8609 RVA: 0x00088FA8 File Offset: 0x000871A8
		// (set) Token: 0x060021A2 RID: 8610 RVA: 0x00088FB0 File Offset: 0x000871B0
		public Hashtable buffParams { get; private set; }

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x060021A3 RID: 8611 RVA: 0x00088FBC File Offset: 0x000871BC
		// (set) Token: 0x060021A4 RID: 8612 RVA: 0x00088FC4 File Offset: 0x000871C4
		public string group { get; private set; }

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x060021A5 RID: 8613 RVA: 0x00088FD0 File Offset: 0x000871D0
		// (set) Token: 0x060021A6 RID: 8614 RVA: 0x00088FD8 File Offset: 0x000871D8
		public bool hasDuration { get; private set; }

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x060021A7 RID: 8615 RVA: 0x00088FE4 File Offset: 0x000871E4
		// (set) Token: 0x060021A8 RID: 8616 RVA: 0x00088FEC File Offset: 0x000871EC
		public int duration { get; private set; }

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x060021A9 RID: 8617 RVA: 0x00088FF8 File Offset: 0x000871F8
		// (set) Token: 0x060021AA RID: 8618 RVA: 0x00089000 File Offset: 0x00087200
		public int expiry { get; private set; }

		// Token: 0x04001549 RID: 5449
		private bool _imageS3;

		// Token: 0x0400154A RID: 5450
		private string _imagePath;

		// Token: 0x0200050E RID: 1294
		public enum Scope
		{
			// Token: 0x0400155A RID: 5466
			Unknown,
			// Token: 0x0400155B RID: 5467
			Global,
			// Token: 0x0400155C RID: 5468
			User
		}

		// Token: 0x0200050F RID: 1295
		public enum ValueType
		{
			// Token: 0x0400155E RID: 5470
			Unknown,
			// Token: 0x0400155F RID: 5471
			Percent,
			// Token: 0x04001560 RID: 5472
			Absolute,
			// Token: 0x04001561 RID: 5473
			String
		}
	}
}
