using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020005B5 RID: 1461
	public class StatObject
	{
		// Token: 0x06002842 RID: 10306 RVA: 0x000A42FC File Offset: 0x000A24FC
		public StatObject(object data = null)
		{
			this.Id = Dot.String("sid", data, string.Empty);
			this.Name = Dot.Loc("loc_name", data, string.Empty);
			this.DataType = Dot.String("dataType", data, string.Empty);
			this.FakeDataMin = Dot.Single("fmin", data, -1f);
			this.FakeDataMax = Dot.Single("fmax", data, -1f);
			this.FakeDataPlusMinus = Dot.Single("fpm", data, -1f);
			this.Hidden = Dot.Bool("hidden", data, false);
			this.GameCenterLeaderboardId = Dot.String("apple", data, string.Empty);
			this.GooglePlayLeaderboardId = Dot.String("google", data, string.Empty);
			this.SparxLeaderboardId = Dot.String("sparx", data, string.Empty);
			this.ResetInterval = Dot.Integer("r_interval", data, 0);
			this.ResetStartDate = Dot.Integer("r_scheduledDate", data, 0);
			this._defaultValue = Dot.Find("default_value", data);
		}

		// Token: 0x06002843 RID: 10307 RVA: 0x000A441C File Offset: 0x000A261C
		public T GetDefaultValue<T>()
		{
			Type typeFromHandle = typeof(T);
			if (typeFromHandle == typeof(int))
			{
				if (!this.DataType.Equals("integer"))
				{
					Debug.LogWarning("{0} {1} {2}", new object[]
					{
						this.Id,
						this.Name,
						this.DataType
					});
					throw new InvalidOperationException(string.Format("StatObject.GetDefaultValue requested {0} but dataType is {1}", typeFromHandle.Name, this.DataType));
				}
				return (T)((object)Convert.ToInt32(this._defaultValue));
			}
			else if (typeFromHandle == typeof(float))
			{
				if (!this.DataType.Equals("float"))
				{
					throw new InvalidOperationException(string.Format("StatObject.GetDefaultValue requested {0} but dataType is {1}", typeFromHandle.Name, this.DataType));
				}
				return (T)((object)Convert.ToSingle(this._defaultValue));
			}
			else if (typeFromHandle == typeof(string))
			{
				if (!this.DataType.Equals("string"))
				{
					throw new InvalidOperationException(string.Format("StatObject.GetDefaultValue requested {0} but dataType is {1}", typeFromHandle.Name, this.DataType));
				}
				return (T)((object)Convert.ToString(this._defaultValue));
			}
			else
			{
				if (typeFromHandle != typeof(Hashtable))
				{
					throw new InvalidOperationException(string.Format("StatObject.GetDefaultValue called with invalid type {0}", typeFromHandle.Name));
				}
				if (!this.DataType.Equals("json"))
				{
					throw new InvalidOperationException(string.Format("StatObject.GetDefaultValue requested {0} but dataType is {1} (Hashtable)", typeFromHandle.Name, this.DataType));
				}
				object obj = JSON.Parse((string)this._defaultValue);
				if (obj == null)
				{
					return default(T);
				}
				return (T)((object)obj);
			}
		}

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x06002844 RID: 10308 RVA: 0x000A45E0 File Offset: 0x000A27E0
		// (set) Token: 0x06002845 RID: 10309 RVA: 0x000A45E8 File Offset: 0x000A27E8
		public string Id { get; private set; }

		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x06002846 RID: 10310 RVA: 0x000A45F4 File Offset: 0x000A27F4
		// (set) Token: 0x06002847 RID: 10311 RVA: 0x000A45FC File Offset: 0x000A27FC
		public string Name { get; private set; }

		// Token: 0x17000682 RID: 1666
		// (get) Token: 0x06002848 RID: 10312 RVA: 0x000A4608 File Offset: 0x000A2808
		// (set) Token: 0x06002849 RID: 10313 RVA: 0x000A4610 File Offset: 0x000A2810
		public string DataType { get; private set; }

		// Token: 0x17000683 RID: 1667
		// (get) Token: 0x0600284A RID: 10314 RVA: 0x000A461C File Offset: 0x000A281C
		// (set) Token: 0x0600284B RID: 10315 RVA: 0x000A4624 File Offset: 0x000A2824
		public float FakeDataMin { get; private set; }

		// Token: 0x17000684 RID: 1668
		// (get) Token: 0x0600284C RID: 10316 RVA: 0x000A4630 File Offset: 0x000A2830
		// (set) Token: 0x0600284D RID: 10317 RVA: 0x000A4638 File Offset: 0x000A2838
		public float FakeDataMax { get; private set; }

		// Token: 0x17000685 RID: 1669
		// (get) Token: 0x0600284E RID: 10318 RVA: 0x000A4644 File Offset: 0x000A2844
		// (set) Token: 0x0600284F RID: 10319 RVA: 0x000A464C File Offset: 0x000A284C
		public float FakeDataPlusMinus { get; private set; }

		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x06002850 RID: 10320 RVA: 0x000A4658 File Offset: 0x000A2858
		// (set) Token: 0x06002851 RID: 10321 RVA: 0x000A4660 File Offset: 0x000A2860
		public bool Hidden { get; private set; }

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x06002852 RID: 10322 RVA: 0x000A466C File Offset: 0x000A286C
		// (set) Token: 0x06002853 RID: 10323 RVA: 0x000A4674 File Offset: 0x000A2874
		public string GameCenterLeaderboardId { get; private set; }

		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x06002854 RID: 10324 RVA: 0x000A4680 File Offset: 0x000A2880
		// (set) Token: 0x06002855 RID: 10325 RVA: 0x000A4688 File Offset: 0x000A2888
		public string GooglePlayLeaderboardId { get; private set; }

		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x06002856 RID: 10326 RVA: 0x000A4694 File Offset: 0x000A2894
		// (set) Token: 0x06002857 RID: 10327 RVA: 0x000A469C File Offset: 0x000A289C
		public string SparxLeaderboardId { get; private set; }

		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x06002858 RID: 10328 RVA: 0x000A46A8 File Offset: 0x000A28A8
		// (set) Token: 0x06002859 RID: 10329 RVA: 0x000A46B0 File Offset: 0x000A28B0
		public int ResetInterval { get; private set; }

		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x0600285A RID: 10330 RVA: 0x000A46BC File Offset: 0x000A28BC
		// (set) Token: 0x0600285B RID: 10331 RVA: 0x000A46C4 File Offset: 0x000A28C4
		public int ResetStartDate { get; private set; }

		// Token: 0x040018CA RID: 6346
		private object _defaultValue;
	}
}
