using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000487 RID: 1159
	public class GachaTokenCount : Dot.IDotListItem
	{
		// Token: 0x06001C64 RID: 7268 RVA: 0x00079618 File Offset: 0x00077818
		public GachaTokenCount(Hashtable data = null)
		{
			this.Name = string.Empty;
			this.Count = 0;
			if (data != null)
			{
				this.Name = Dot.String("token", data, string.Empty);
				this.Count = Dot.Integer("count", data, 0);
			}
		}

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06001C65 RID: 7269 RVA: 0x0007966C File Offset: 0x0007786C
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Name);
			}
		}

		// Token: 0x06001C66 RID: 7270 RVA: 0x0007967C File Offset: 0x0007787C
		public override string ToString()
		{
			return string.Format("Name:{0} Count:{1}", this.Name, this.Count);
		}

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06001C67 RID: 7271 RVA: 0x0007969C File Offset: 0x0007789C
		// (set) Token: 0x06001C68 RID: 7272 RVA: 0x000796A4 File Offset: 0x000778A4
		public string Name { get; private set; }

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06001C69 RID: 7273 RVA: 0x000796B0 File Offset: 0x000778B0
		// (set) Token: 0x06001C6A RID: 7274 RVA: 0x000796B8 File Offset: 0x000778B8
		public int Count { get; private set; }
	}
}
