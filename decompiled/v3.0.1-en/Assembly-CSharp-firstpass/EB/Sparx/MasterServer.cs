using System;

namespace EB.Sparx
{
	// Token: 0x020005E9 RID: 1513
	public class MasterServer
	{
		// Token: 0x060029FE RID: 10750 RVA: 0x000AA918 File Offset: 0x000A8B18
		public MasterServer(object data)
		{
			this.EndPoint = Dot.String("endpoint", data, string.Empty);
			this.Token = Dot.String("token", data, string.Empty);
			this.Name = Dot.String("name", data, string.Empty);
			this.PingPort = Dot.Integer("pingPort", data, 0);
			this.Ping = 0;
			if (!string.IsNullOrEmpty(this.EndPoint))
			{
				this.Hostname = new Uri(this.EndPoint).Host;
			}
			this.Games = new MasterServerGame[0];
		}

		// Token: 0x170006E5 RID: 1765
		// (get) Token: 0x060029FF RID: 10751 RVA: 0x000AA9B8 File Offset: 0x000A8BB8
		// (set) Token: 0x06002A00 RID: 10752 RVA: 0x000AA9C0 File Offset: 0x000A8BC0
		public string EndPoint { get; private set; }

		// Token: 0x170006E6 RID: 1766
		// (get) Token: 0x06002A01 RID: 10753 RVA: 0x000AA9CC File Offset: 0x000A8BCC
		// (set) Token: 0x06002A02 RID: 10754 RVA: 0x000AA9D4 File Offset: 0x000A8BD4
		public string Token { get; private set; }

		// Token: 0x170006E7 RID: 1767
		// (get) Token: 0x06002A03 RID: 10755 RVA: 0x000AA9E0 File Offset: 0x000A8BE0
		// (set) Token: 0x06002A04 RID: 10756 RVA: 0x000AA9E8 File Offset: 0x000A8BE8
		public string Name { get; private set; }

		// Token: 0x170006E8 RID: 1768
		// (get) Token: 0x06002A05 RID: 10757 RVA: 0x000AA9F4 File Offset: 0x000A8BF4
		// (set) Token: 0x06002A06 RID: 10758 RVA: 0x000AA9FC File Offset: 0x000A8BFC
		public string Hostname { get; private set; }

		// Token: 0x170006E9 RID: 1769
		// (get) Token: 0x06002A07 RID: 10759 RVA: 0x000AAA08 File Offset: 0x000A8C08
		// (set) Token: 0x06002A08 RID: 10760 RVA: 0x000AAA10 File Offset: 0x000A8C10
		public int PingPort { get; set; }

		// Token: 0x170006EA RID: 1770
		// (get) Token: 0x06002A09 RID: 10761 RVA: 0x000AAA1C File Offset: 0x000A8C1C
		// (set) Token: 0x06002A0A RID: 10762 RVA: 0x000AAA24 File Offset: 0x000A8C24
		public int Ping { get; set; }

		// Token: 0x170006EB RID: 1771
		// (get) Token: 0x06002A0B RID: 10763 RVA: 0x000AAA30 File Offset: 0x000A8C30
		public bool Down
		{
			get
			{
				return this.Ping < 0;
			}
		}

		// Token: 0x170006EC RID: 1772
		// (get) Token: 0x06002A0C RID: 10764 RVA: 0x000AAA3C File Offset: 0x000A8C3C
		// (set) Token: 0x06002A0D RID: 10765 RVA: 0x000AAA44 File Offset: 0x000A8C44
		public MasterServerGame[] Games { get; set; }

		// Token: 0x06002A0E RID: 10766 RVA: 0x000AAA50 File Offset: 0x000A8C50
		public EndPoint CreateEndPoint()
		{
			return EndPointFactory.Create(this.EndPoint, new EndPointOptions
			{
				Key = Encoding.GetBytes(this.Token),
				Protocol = "io.sparx.master-client",
				ActivityTimeout = 30000
			});
		}

		// Token: 0x06002A0F RID: 10767 RVA: 0x000AAA9C File Offset: 0x000A8C9C
		public override bool Equals(object obj)
		{
			if (obj is MasterServer)
			{
				MasterServer masterServer = (MasterServer)obj;
				if (masterServer.EndPoint == this.EndPoint)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002A10 RID: 10768 RVA: 0x000AAAD4 File Offset: 0x000A8CD4
		public int CompareTo(MasterServer other)
		{
			if (this.Down != other.Down)
			{
				return (!this.Down) ? -1 : 1;
			}
			if (this.Ping != other.Ping)
			{
				return (this.Ping >= other.Ping) ? 1 : -1;
			}
			return 0;
		}

		// Token: 0x06002A11 RID: 10769 RVA: 0x000AAB30 File Offset: 0x000A8D30
		public override int GetHashCode()
		{
			return this.EndPoint.GetHashCode();
		}

		// Token: 0x06002A12 RID: 10770 RVA: 0x000AAB40 File Offset: 0x000A8D40
		public override string ToString()
		{
			return Debug.Format("[MasterServer: EndPoint={0}, Players={1}, Name={2}, Ping={3}]", new object[]
			{
				this.EndPoint,
				this.PlayerCount,
				this.Name,
				this.Ping
			});
		}

		// Token: 0x04001997 RID: 6551
		public int GameCount;

		// Token: 0x04001998 RID: 6552
		public int PlayerCount;
	}
}
