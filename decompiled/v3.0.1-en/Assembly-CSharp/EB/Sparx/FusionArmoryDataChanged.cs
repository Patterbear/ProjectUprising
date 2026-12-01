using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000806 RID: 2054
	public class FusionArmoryDataChanged
	{
		// Token: 0x06003B6D RID: 15213 RVA: 0x0014B34C File Offset: 0x0014954C
		public FusionArmoryDataChanged(int characterId, ArrayList newSlotsDiscovered, ArrayList newSlotsCompleted, ArrayList newArmorySetIdsCompleted, Hashtable newArmoryRecord)
		{
			this.CharacterId = characterId;
			this.NewArmorySetIdsCompleted = newArmorySetIdsCompleted;
			this.NewArmoryRecord = newArmoryRecord;
			this.NewSlotsDiscovered = new List<FusionArmoryDataChangedSlot>();
			foreach (object obj in newSlotsDiscovered)
			{
				int armorySetId = Dot.Integer("armorySet", obj, 0);
				int slotNumber = Dot.Integer("slot", obj, -1);
				this.NewSlotsDiscovered.Add(new FusionArmoryDataChangedSlot(armorySetId, slotNumber));
			}
			this.NewSlotsCompleted = new List<FusionArmoryDataChangedSlot>();
			foreach (object obj2 in newSlotsDiscovered)
			{
				int armorySetId2 = Dot.Integer("armorySet", obj2, 0);
				int slotNumber2 = Dot.Integer("slot", obj2, -1);
				this.NewSlotsCompleted.Add(new FusionArmoryDataChangedSlot(armorySetId2, slotNumber2));
			}
		}

		// Token: 0x040044FB RID: 17659
		public int CharacterId;

		// Token: 0x040044FC RID: 17660
		public List<FusionArmoryDataChangedSlot> NewSlotsDiscovered;

		// Token: 0x040044FD RID: 17661
		public List<FusionArmoryDataChangedSlot> NewSlotsCompleted;

		// Token: 0x040044FE RID: 17662
		public ArrayList NewArmorySetIdsCompleted;

		// Token: 0x040044FF RID: 17663
		public Hashtable NewArmoryRecord;
	}
}
