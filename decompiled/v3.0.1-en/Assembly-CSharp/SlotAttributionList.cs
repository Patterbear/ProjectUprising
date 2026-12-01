using System;
using System.Collections.Generic;
using EB;
using EB.Replication;
using UnityEngine;

// Token: 0x020004A3 RID: 1187
public class SlotAttributionList : EB.Replication.ISerializable
{
	// Token: 0x060026AD RID: 9901 RVA: 0x000E757C File Offset: 0x000E577C
	public SlotAttributionList()
	{
		this.SlotAttributions = new Dictionary<Controller, SlotAttributionList.SlotInfo>();
	}

	// Token: 0x17000567 RID: 1383
	// (get) Token: 0x060026AE RID: 9902 RVA: 0x000E7590 File Offset: 0x000E5790
	// (set) Token: 0x060026AF RID: 9903 RVA: 0x000E7598 File Offset: 0x000E5798
	public Dictionary<Controller, SlotAttributionList.SlotInfo> SlotAttributions { get; private set; }

	// Token: 0x060026B0 RID: 9904 RVA: 0x000E75A4 File Offset: 0x000E57A4
	public void SetAttributions(Dictionary<Controller, SlotAttributionList.SlotInfo> attributions)
	{
		this.SlotAttributions = attributions;
	}

	// Token: 0x060026B1 RID: 9905 RVA: 0x000E75B0 File Offset: 0x000E57B0
	public void Serialize(EB.BitStream bs)
	{
		if (bs.isWriting)
		{
			if (this.SlotAttributions == null || this.SlotAttributions.Count == 0)
			{
				return;
			}
			int count = this.SlotAttributions.Count;
			bs.Serialize(ref count);
			foreach (KeyValuePair<Controller, SlotAttributionList.SlotInfo> keyValuePair in this.SlotAttributions)
			{
				ViewId viewId = keyValuePair.Key.GetComponent<ReplicationView>().viewId;
				int slotStartIndex = keyValuePair.Value.slotStartIndex;
				int size = keyValuePair.Value.size;
				bs.Serialize(ref viewId);
				bs.Serialize(ref slotStartIndex);
				bs.Serialize(ref size);
			}
		}
		else
		{
			int num = 0;
			bs.Serialize(ref num);
			for (int i = 0; i < num; i++)
			{
				ViewId id = default(ViewId);
				bs.Serialize(ref id);
				int slotStartIndex2 = -1;
				bs.Serialize(ref slotStartIndex2);
				int size2 = -1;
				bs.Serialize(ref size2);
				GameObject @object = Manager.GetObject(id);
				if (@object != null)
				{
					SlotAttributionList.SlotInfo slotInfo = new SlotAttributionList.SlotInfo();
					slotInfo.slotStartIndex = slotStartIndex2;
					slotInfo.size = size2;
					Controller component = @object.GetComponent<Controller>();
					this.SlotAttributions[component] = slotInfo;
				}
			}
		}
	}

	// Token: 0x020004A4 RID: 1188
	public class SlotInfo
	{
		// Token: 0x04003136 RID: 12598
		public int slotStartIndex;

		// Token: 0x04003137 RID: 12599
		public int size;
	}
}
