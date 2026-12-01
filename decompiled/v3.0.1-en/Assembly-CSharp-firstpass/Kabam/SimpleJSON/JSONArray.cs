using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace Kabam.SimpleJSON
{
	// Token: 0x020006CA RID: 1738
	public class JSONArray : JSONNode, IEnumerable
	{
		// Token: 0x170007CC RID: 1996
		public override JSONNode this[int aIndex]
		{
			get
			{
				if (aIndex < 0 || aIndex >= this.m_List.Count)
				{
					return new JSONLazyCreator(this);
				}
				return this.m_List[aIndex];
			}
			set
			{
				if (aIndex < 0 || aIndex >= this.m_List.Count)
				{
					this.m_List.Add(value);
				}
				else
				{
					this.m_List[aIndex] = value;
				}
			}
		}

		// Token: 0x170007CD RID: 1997
		public override JSONNode this[string aKey]
		{
			get
			{
				return new JSONLazyCreator(this);
			}
			set
			{
				this.m_List.Add(value);
			}
		}

		// Token: 0x170007CE RID: 1998
		// (get) Token: 0x06003057 RID: 12375 RVA: 0x000CCAB0 File Offset: 0x000CACB0
		public override int Count
		{
			get
			{
				return this.m_List.Count;
			}
		}

		// Token: 0x06003058 RID: 12376 RVA: 0x000CCAC0 File Offset: 0x000CACC0
		public override void Add(string aKey, JSONNode aItem)
		{
			this.m_List.Add(aItem);
		}

		// Token: 0x06003059 RID: 12377 RVA: 0x000CCAD0 File Offset: 0x000CACD0
		public override JSONNode Remove(int aIndex)
		{
			if (aIndex < 0 || aIndex >= this.m_List.Count)
			{
				return null;
			}
			JSONNode result = this.m_List[aIndex];
			this.m_List.RemoveAt(aIndex);
			return result;
		}

		// Token: 0x0600305A RID: 12378 RVA: 0x000CCB14 File Offset: 0x000CAD14
		public override JSONNode Remove(JSONNode aNode)
		{
			this.m_List.Remove(aNode);
			return aNode;
		}

		// Token: 0x170007CF RID: 1999
		// (get) Token: 0x0600305B RID: 12379 RVA: 0x000CCB24 File Offset: 0x000CAD24
		public override IEnumerable<JSONNode> Childs
		{
			get
			{
				foreach (JSONNode N in this.m_List)
				{
					yield return N;
				}
				yield break;
			}
		}

		// Token: 0x0600305C RID: 12380 RVA: 0x000CCB48 File Offset: 0x000CAD48
		public IEnumerator GetEnumerator()
		{
			foreach (JSONNode N in this.m_List)
			{
				yield return N;
			}
			yield break;
		}

		// Token: 0x0600305D RID: 12381 RVA: 0x000CCB64 File Offset: 0x000CAD64
		public override string ToString()
		{
			string text = "[ ";
			foreach (JSONNode jsonnode in this.m_List)
			{
				if (text.Length > 2)
				{
					text += ", ";
				}
				text += jsonnode.ToString();
			}
			text += " ]";
			return text;
		}

		// Token: 0x0600305E RID: 12382 RVA: 0x000CCBFC File Offset: 0x000CADFC
		public override string ToString(string aPrefix)
		{
			string text = "[ ";
			foreach (JSONNode jsonnode in this.m_List)
			{
				if (text.Length > 3)
				{
					text += ", ";
				}
				text = text + "\n" + aPrefix + "   ";
				text += jsonnode.ToString(aPrefix + "   ");
			}
			text = text + "\n" + aPrefix + "]";
			return text;
		}

		// Token: 0x0600305F RID: 12383 RVA: 0x000CCCB8 File Offset: 0x000CAEB8
		public override void Serialize(BinaryWriter aWriter)
		{
			aWriter.Write(1);
			aWriter.Write(this.m_List.Count);
			for (int i = 0; i < this.m_List.Count; i++)
			{
				this.m_List[i].Serialize(aWriter);
			}
		}

		// Token: 0x04001EC0 RID: 7872
		private List<JSONNode> m_List = new List<JSONNode>();
	}
}
