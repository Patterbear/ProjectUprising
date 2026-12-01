using System;

namespace EB.Sparx
{
	// Token: 0x02000865 RID: 2149
	public class PartyGameData
	{
		// Token: 0x06003EDB RID: 16091 RVA: 0x001522CC File Offset: 0x001504CC
		public PartyGameData(string masterServerHostname, int masterServerPort, string key)
		{
			this.MasterServerHostname = masterServerHostname;
			this.MasterServerPort = masterServerPort;
			this.Key = key;
			this.LocalGame = false;
		}

		// Token: 0x06003EDC RID: 16092 RVA: 0x001522FC File Offset: 0x001504FC
		public PartyGameData(object data)
		{
			this.LocalGame = Dot.Bool("localGame", data, false);
			if (!this.LocalGame)
			{
				this.MasterServerHostname = Dot.String("masterHostname", data, string.Empty);
				this.MasterServerPort = Dot.Integer("masterPort", data, 0);
				this.Key = Dot.String("privateKey", data, string.Empty);
			}
		}

		// Token: 0x06003EDD RID: 16093 RVA: 0x0015236C File Offset: 0x0015056C
		public PartyGameData()
		{
			this.LocalGame = true;
		}

		// Token: 0x17000988 RID: 2440
		// (get) Token: 0x06003EDE RID: 16094 RVA: 0x0015237C File Offset: 0x0015057C
		// (set) Token: 0x06003EDF RID: 16095 RVA: 0x00152384 File Offset: 0x00150584
		public bool LocalGame { get; set; }

		// Token: 0x17000989 RID: 2441
		// (get) Token: 0x06003EE0 RID: 16096 RVA: 0x00152390 File Offset: 0x00150590
		// (set) Token: 0x06003EE1 RID: 16097 RVA: 0x00152398 File Offset: 0x00150598
		public string MasterServerHostname { get; set; }

		// Token: 0x1700098A RID: 2442
		// (get) Token: 0x06003EE2 RID: 16098 RVA: 0x001523A4 File Offset: 0x001505A4
		// (set) Token: 0x06003EE3 RID: 16099 RVA: 0x001523AC File Offset: 0x001505AC
		public int MasterServerPort { get; set; }

		// Token: 0x1700098B RID: 2443
		// (get) Token: 0x06003EE4 RID: 16100 RVA: 0x001523B8 File Offset: 0x001505B8
		// (set) Token: 0x06003EE5 RID: 16101 RVA: 0x001523C0 File Offset: 0x001505C0
		public string Key { get; set; }
	}
}
