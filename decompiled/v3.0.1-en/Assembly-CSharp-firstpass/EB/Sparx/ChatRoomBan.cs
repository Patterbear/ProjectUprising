using System;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000517 RID: 1303
	public class ChatRoomBan
	{
		// Token: 0x060021D9 RID: 8665 RVA: 0x00089E30 File Offset: 0x00088030
		public ChatRoomBan(string _type, int _expiry)
		{
			this.type = _type;
			this.expiry = _expiry;
		}

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x060021DA RID: 8666 RVA: 0x00089E48 File Offset: 0x00088048
		// (set) Token: 0x060021DB RID: 8667 RVA: 0x00089E50 File Offset: 0x00088050
		public string type { get; private set; }

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x060021DC RID: 8668 RVA: 0x00089E5C File Offset: 0x0008805C
		// (set) Token: 0x060021DD RID: 8669 RVA: 0x00089E64 File Offset: 0x00088064
		public int expiry { get; private set; }

		// Token: 0x060021DE RID: 8670 RVA: 0x00089E70 File Offset: 0x00088070
		public bool IsBanActive()
		{
			return this.expiry < 0 || (this.expiry != 0 && this.expiry >= Time.Now);
		}

		// Token: 0x060021DF RID: 8671 RVA: 0x00089EAC File Offset: 0x000880AC
		public bool IsBanPermanent()
		{
			return this.expiry < 0;
		}

		// Token: 0x060021E0 RID: 8672 RVA: 0x00089EC0 File Offset: 0x000880C0
		public int GetExpiryCountdown()
		{
			if (this.expiry == 0)
			{
				return 0;
			}
			int a = this.expiry - Time.Now;
			return Mathf.Max(a, 0);
		}
	}
}
