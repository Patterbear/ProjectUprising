using System;

namespace EB.Sparx
{
	// Token: 0x02000526 RID: 1318
	public class GachaConfig
	{
		// Token: 0x040015DC RID: 5596
		public Action<GachaBox, int> JumpToPick;

		// Token: 0x040015DD RID: 5597
		public Action<GachaBox> JumpToStore;

		// Token: 0x040015DE RID: 5598
		public Type BoxGameSpecificClass = typeof(DefaultGachaBoxData);
	}
}
