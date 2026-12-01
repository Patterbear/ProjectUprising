using System;

namespace EB.Sparx
{
	// Token: 0x020008B4 RID: 2228
	public class SpiritStateUpdate
	{
		// Token: 0x0600422D RID: 16941 RVA: 0x0015BEDC File Offset: 0x0015A0DC
		public SpiritStateUpdate(SpiritInventoryComponent.eSpiritState pState, SpiritInstance pSpirit)
		{
			this.spirit = pSpirit;
			this.state = pState;
		}

		// Token: 0x040048FB RID: 18683
		public SpiritInstance spirit;

		// Token: 0x040048FC RID: 18684
		public SpiritInventoryComponent.eSpiritState state;
	}
}
