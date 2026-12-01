using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x0200089A RID: 2202
	public class StoredPlayerAttributesData
	{
		// Token: 0x060040FE RID: 16638 RVA: 0x00157D10 File Offset: 0x00155F10
		public StoredPlayerAttributesData(Hashtable data)
		{
			this.IsNew = (Dot.Integer("n", data, 0) == 1);
			this.Region = Dot.String("r", data, string.Empty);
			this.Position = new Vector3(Dot.Single("x", data, 0f), Dot.Single("y", data, 0f), Dot.Single("z", data, 0f));
		}

		// Token: 0x17000A56 RID: 2646
		// (get) Token: 0x060040FF RID: 16639 RVA: 0x00157D8C File Offset: 0x00155F8C
		// (set) Token: 0x06004100 RID: 16640 RVA: 0x00157D94 File Offset: 0x00155F94
		public bool IsNew { get; set; }

		// Token: 0x17000A57 RID: 2647
		// (get) Token: 0x06004101 RID: 16641 RVA: 0x00157DA0 File Offset: 0x00155FA0
		// (set) Token: 0x06004102 RID: 16642 RVA: 0x00157DA8 File Offset: 0x00155FA8
		public string Region { get; set; }

		// Token: 0x17000A58 RID: 2648
		// (get) Token: 0x06004103 RID: 16643 RVA: 0x00157DB4 File Offset: 0x00155FB4
		// (set) Token: 0x06004104 RID: 16644 RVA: 0x00157DBC File Offset: 0x00155FBC
		public Vector3 Position { get; set; }
	}
}
