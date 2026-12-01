using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020005E6 RID: 1510
	public class Player
	{
		// Token: 0x060029ED RID: 10733 RVA: 0x000AA7B4 File Offset: 0x000A89B4
		public Player(Id uid, uint connId)
		{
			this.UserId = uid;
			this.PlayerId = connId;
			this.Attributes = new Hashtable();
		}

		// Token: 0x060029EE RID: 10734 RVA: 0x000AA7E0 File Offset: 0x000A89E0
		public Player(object obj)
		{
			this.Attributes = new Hashtable();
			this.UserId = new Id(Dot.Find("uid", obj));
			this.PlayerId = Dot.UInteger("id", obj, this.PlayerId);
			this.Update(obj);
		}

		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x060029EF RID: 10735 RVA: 0x000AA834 File Offset: 0x000A8A34
		// (set) Token: 0x060029F0 RID: 10736 RVA: 0x000AA83C File Offset: 0x000A8A3C
		public Id UserId { get; private set; }

		// Token: 0x170006DF RID: 1759
		// (get) Token: 0x060029F1 RID: 10737 RVA: 0x000AA848 File Offset: 0x000A8A48
		// (set) Token: 0x060029F2 RID: 10738 RVA: 0x000AA850 File Offset: 0x000A8A50
		public uint PlayerId { get; private set; }

		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x060029F3 RID: 10739 RVA: 0x000AA85C File Offset: 0x000A8A5C
		// (set) Token: 0x060029F4 RID: 10740 RVA: 0x000AA864 File Offset: 0x000A8A64
		public Hashtable Attributes { get; private set; }

		// Token: 0x170006E1 RID: 1761
		// (get) Token: 0x060029F5 RID: 10741 RVA: 0x000AA870 File Offset: 0x000A8A70
		// (set) Token: 0x060029F6 RID: 10742 RVA: 0x000AA878 File Offset: 0x000A8A78
		public int Index { get; set; }

		// Token: 0x170006E2 RID: 1762
		// (get) Token: 0x060029F7 RID: 10743 RVA: 0x000AA884 File Offset: 0x000A8A84
		public bool IsHost
		{
			get
			{
				return this.Index == 0;
			}
		}

		// Token: 0x060029F8 RID: 10744 RVA: 0x000AA890 File Offset: 0x000A8A90
		public void Update(object obj)
		{
			this.Attributes = Dot.Object("attributes", obj, this.Attributes);
		}

		// Token: 0x060029F9 RID: 10745 RVA: 0x000AA8AC File Offset: 0x000A8AAC
		public override string ToString()
		{
			return Debug.Format("[Player: Id={0}, ConnId={1}, Index={2}, Attributes={3}]", new object[]
			{
				this.UserId,
				this.PlayerId,
				this.Index,
				this.Attributes
			});
		}
	}
}
