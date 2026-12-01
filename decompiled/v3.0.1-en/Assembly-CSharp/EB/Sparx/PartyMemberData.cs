using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200086A RID: 2154
	public class PartyMemberData
	{
		// Token: 0x06003F0A RID: 16138 RVA: 0x001528D4 File Offset: 0x00150AD4
		public PartyMemberData(Hashtable data)
		{
			this.UserId = new Id(Dot.Find("uid", data));
			this.Name = Dot.String("name", data, string.Empty);
		}

		// Token: 0x1700099B RID: 2459
		// (get) Token: 0x06003F0B RID: 16139 RVA: 0x00152914 File Offset: 0x00150B14
		// (set) Token: 0x06003F0C RID: 16140 RVA: 0x0015291C File Offset: 0x00150B1C
		public Id UserId { get; private set; }

		// Token: 0x1700099C RID: 2460
		// (get) Token: 0x06003F0D RID: 16141 RVA: 0x00152928 File Offset: 0x00150B28
		// (set) Token: 0x06003F0E RID: 16142 RVA: 0x00152930 File Offset: 0x00150B30
		public string Name { get; private set; }

		// Token: 0x06003F0F RID: 16143 RVA: 0x0015293C File Offset: 0x00150B3C
		public override bool Equals(object obj)
		{
			return obj is PartyMemberData && ((PartyMemberData)obj).UserId == this.UserId;
		}

		// Token: 0x06003F10 RID: 16144 RVA: 0x00152970 File Offset: 0x00150B70
		public override int GetHashCode()
		{
			return this.UserId.GetHashCode();
		}

		// Token: 0x06003F11 RID: 16145 RVA: 0x00152980 File Offset: 0x00150B80
		public override string ToString()
		{
			return string.Concat(new object[]
			{
				this.Name,
				" (",
				this.UserId,
				")"
			});
		}
	}
}
