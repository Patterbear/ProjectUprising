using System;

namespace EB.Sparx
{
	// Token: 0x02000807 RID: 2055
	public class FusionArmoryDataChangedSlot
	{
		// Token: 0x06003B6E RID: 15214 RVA: 0x0014B494 File Offset: 0x00149694
		public FusionArmoryDataChangedSlot(int armorySetId, int slotNumber)
		{
			this.ArmorySetId = armorySetId;
			this.SlotNumber = slotNumber;
		}

		// Token: 0x04004500 RID: 17664
		public int ArmorySetId;

		// Token: 0x04004501 RID: 17665
		public int SlotNumber;
	}
}
