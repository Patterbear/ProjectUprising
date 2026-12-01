using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020004F5 RID: 1269
	public class AllianceStatValue
	{
		// Token: 0x060020A9 RID: 8361 RVA: 0x00084B3C File Offset: 0x00082D3C
		public AllianceStatValue(Hashtable data, string key)
		{
			this.ParseData(data, key);
		}

		// Token: 0x060020AA RID: 8362 RVA: 0x00084B4C File Offset: 0x00082D4C
		public void ParseData(Hashtable data, string key)
		{
			this.intValue = Dot.Integer(key, data, 0);
			this.floatValue = Dot.Single(key, data, 0f);
			this.stringValue = Dot.String(key, data, string.Empty);
			this.jsonValue = Dot.Object(key, data, null);
		}

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x060020AB RID: 8363 RVA: 0x00084B9C File Offset: 0x00082D9C
		// (set) Token: 0x060020AC RID: 8364 RVA: 0x00084BA4 File Offset: 0x00082DA4
		public int intValue { get; private set; }

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x060020AD RID: 8365 RVA: 0x00084BB0 File Offset: 0x00082DB0
		// (set) Token: 0x060020AE RID: 8366 RVA: 0x00084BB8 File Offset: 0x00082DB8
		public float floatValue { get; private set; }

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x060020AF RID: 8367 RVA: 0x00084BC4 File Offset: 0x00082DC4
		// (set) Token: 0x060020B0 RID: 8368 RVA: 0x00084BCC File Offset: 0x00082DCC
		public string stringValue { get; private set; }

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x060020B1 RID: 8369 RVA: 0x00084BD8 File Offset: 0x00082DD8
		// (set) Token: 0x060020B2 RID: 8370 RVA: 0x00084BE0 File Offset: 0x00082DE0
		public Hashtable jsonValue { get; private set; }
	}
}
