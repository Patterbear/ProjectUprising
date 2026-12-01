using System;
using EB;
using EB.Replication;
using UnityEngine;

// Token: 0x02000402 RID: 1026
public abstract class ReplicatedEvent : GameEvent, EB.Replication.ISerializable
{
	// Token: 0x0600218D RID: 8589 RVA: 0x000D0C14 File Offset: 0x000CEE14
	public ReplicatedEvent(GameObject instigator, GameObject target)
	{
		this.instigator = instigator;
		this.target = target;
	}

	// Token: 0x170004B9 RID: 1209
	// (get) Token: 0x0600218E RID: 8590 RVA: 0x000D0C44 File Offset: 0x000CEE44
	// (set) Token: 0x0600218F RID: 8591 RVA: 0x000D0CC0 File Offset: 0x000CEEC0
	public bool ShouldReplicate
	{
		get
		{
			return this.hostOnly && this._shouldReplicate && (!(this.target != null) || !(this.target.GetComponent<ReplicationView>() == null)) && (!(this.instigator != null) || !(this.instigator.GetComponent<ReplicationView>() == null));
		}
		set
		{
			if (this.hostOnly)
			{
				this._shouldReplicate = value;
			}
		}
	}

	// Token: 0x06002190 RID: 8592 RVA: 0x000D0CD4 File Offset: 0x000CEED4
	public virtual void Serialize(EB.BitStream bs)
	{
		if (bs.isReading)
		{
			bool flag = true;
			bs.Serialize(ref flag);
			if (flag)
			{
				ViewId viewId = default(ViewId);
				bs.Serialize(ref viewId);
				this.instigator = Manager.GetObjectFromViewId(viewId);
			}
			else
			{
				this.instigator = null;
			}
			bool flag2 = true;
			bs.Serialize(ref flag2);
			if (flag2)
			{
				ViewId viewId2 = default(ViewId);
				bs.Serialize(ref viewId2);
				this.target = Manager.GetObjectFromViewId(viewId2);
			}
			else
			{
				this.target = null;
			}
		}
		else
		{
			bool flag3 = this.instigator != null;
			bs.Serialize(ref flag3);
			if (flag3)
			{
				ViewId viewId3 = this.instigator.GetComponent<ReplicationView>().viewId;
				bs.Serialize(ref viewId3);
			}
			bool flag4 = this.target != null;
			bs.Serialize(ref flag4);
			if (flag4)
			{
				ViewId viewId4 = this.target.GetComponent<ReplicationView>().viewId;
				bs.Serialize(ref viewId4);
			}
		}
	}

	// Token: 0x04001977 RID: 6519
	public GameObject instigator;

	// Token: 0x04001978 RID: 6520
	public GameObject target;

	// Token: 0x04001979 RID: 6521
	public bool hostOnly = true;

	// Token: 0x0400197A RID: 6522
	private bool _shouldReplicate = true;
}
