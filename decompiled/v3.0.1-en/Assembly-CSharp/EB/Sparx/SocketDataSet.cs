using System;
using System.Collections.Generic;
using EB.Replication;

namespace EB.Sparx
{
	// Token: 0x02000895 RID: 2197
	public class SocketDataSet : ISerializable
	{
		// Token: 0x060040D9 RID: 16601 RVA: 0x0015787C File Offset: 0x00155A7C
		public SocketDataSet()
		{
			this.socketData = new List<SocketData>();
		}

		// Token: 0x17000A48 RID: 2632
		// (get) Token: 0x060040DA RID: 16602 RVA: 0x00157890 File Offset: 0x00155A90
		// (set) Token: 0x060040DB RID: 16603 RVA: 0x00157898 File Offset: 0x00155A98
		public int TotalXP
		{
			get
			{
				return this._totalXP;
			}
			set
			{
				this._totalXP = value;
			}
		}

		// Token: 0x17000A49 RID: 2633
		// (get) Token: 0x060040DC RID: 16604 RVA: 0x001578A4 File Offset: 0x00155AA4
		// (set) Token: 0x060040DD RID: 16605 RVA: 0x001578AC File Offset: 0x00155AAC
		public eZoneSet ZoneSet
		{
			get
			{
				return (eZoneSet)this._zoneSet;
			}
			set
			{
				this._zoneSet = (int)value;
			}
		}

		// Token: 0x17000A4A RID: 2634
		// (get) Token: 0x060040DE RID: 16606 RVA: 0x001578B8 File Offset: 0x00155AB8
		// (set) Token: 0x060040DF RID: 16607 RVA: 0x001578C0 File Offset: 0x00155AC0
		public string HostInstanceId
		{
			get
			{
				return this._hostInstanceId;
			}
			set
			{
				this._hostInstanceId = value;
			}
		}

		// Token: 0x060040E0 RID: 16608 RVA: 0x001578CC File Offset: 0x00155ACC
		public void Serialize(BitStream bs)
		{
			bs.Serialize(ref this._hostInstanceId);
			bs.Serialize(ref this._zoneSet);
			bs.Serialize(ref this._totalXP);
			if (bs.isWriting)
			{
				int count = this.socketData.Count;
				bs.Serialize(ref count);
				foreach (SocketData socketData in this.socketData)
				{
					socketData.Serialize(bs);
				}
			}
			else
			{
				int num = 0;
				bs.Serialize(ref num);
				this.socketData = new List<SocketData>();
				for (int i = 0; i < num; i++)
				{
					SocketData socketData2 = new SocketData();
					socketData2.Serialize(bs);
					this.socketData.Add(socketData2);
				}
			}
		}

		// Token: 0x0400484B RID: 18507
		public List<SocketData> socketData;

		// Token: 0x0400484C RID: 18508
		private string _hostInstanceId;

		// Token: 0x0400484D RID: 18509
		private int _totalXP;

		// Token: 0x0400484E RID: 18510
		private int _zoneSet;
	}
}
