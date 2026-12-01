using System;

namespace EB.Sparx
{
	// Token: 0x020008A5 RID: 2213
	public class FusionChatRoom
	{
		// Token: 0x0600417B RID: 16763 RVA: 0x001593F4 File Offset: 0x001575F4
		public FusionChatRoom(string name, string type)
		{
			this.Name = name;
			this.Type = type;
		}

		// Token: 0x040048A4 RID: 18596
		public string Name;

		// Token: 0x040048A5 RID: 18597
		public string Type;

		// Token: 0x040048A6 RID: 18598
		public string LastChatId = string.Empty;
	}
}
