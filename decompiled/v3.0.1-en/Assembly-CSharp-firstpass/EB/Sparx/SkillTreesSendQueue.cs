using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020005B0 RID: 1456
	public class SkillTreesSendQueue
	{
		// Token: 0x0600281D RID: 10269 RVA: 0x000A3BD4 File Offset: 0x000A1DD4
		public SkillTreesSendQueue(SkillTreesApi api, SkillTreesDB db)
		{
		}

		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x0600281E RID: 10270 RVA: 0x000A3BDC File Offset: 0x000A1DDC
		public Hashtable SendData
		{
			get
			{
				return this._sendQueue;
			}
		}

		// Token: 0x0600281F RID: 10271 RVA: 0x000A3BE4 File Offset: 0x000A1DE4
		public bool AddNodeLevel(string treeId, string nodeId, int level)
		{
			if (this._sendQueue == null)
			{
				this._sendQueue = new Hashtable();
			}
			string name = treeId + "." + nodeId;
			ArrayList arrayList = Dot.Array(name, this._sendQueue, null);
			if (arrayList == null)
			{
				arrayList = Dot.EmptyArray;
				Dot.Set(treeId + "." + nodeId, this._sendQueue, arrayList);
			}
			if (arrayList.Contains(level))
			{
				return false;
			}
			arrayList.Add(level);
			return true;
		}

		// Token: 0x06002820 RID: 10272 RVA: 0x000A3C68 File Offset: 0x000A1E68
		public void RemoveNode(string treeId, string nodeId)
		{
			if (this._sendQueue == null)
			{
				return;
			}
			Hashtable hashtable = Dot.Object(treeId, this._sendQueue, null);
			if (hashtable == null)
			{
				return;
			}
			hashtable.Remove(nodeId);
		}

		// Token: 0x06002821 RID: 10273 RVA: 0x000A3CA0 File Offset: 0x000A1EA0
		public void Clear()
		{
			this._sendQueue = null;
		}

		// Token: 0x040018B7 RID: 6327
		private Hashtable _sendQueue;

		// Token: 0x040018B8 RID: 6328
		private List<RedeemerItem> _cost;
	}
}
