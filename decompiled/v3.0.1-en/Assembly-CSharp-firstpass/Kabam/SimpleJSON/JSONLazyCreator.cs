using System;

namespace Kabam.SimpleJSON
{
	// Token: 0x020006CD RID: 1741
	internal class JSONLazyCreator : JSONNode
	{
		// Token: 0x0600307A RID: 12410 RVA: 0x000CD414 File Offset: 0x000CB614
		public JSONLazyCreator(JSONNode aNode)
		{
			this.m_Node = aNode;
			this.m_Key = null;
		}

		// Token: 0x0600307B RID: 12411 RVA: 0x000CD42C File Offset: 0x000CB62C
		public JSONLazyCreator(JSONNode aNode, string aKey)
		{
			this.m_Node = aNode;
			this.m_Key = aKey;
		}

		// Token: 0x0600307C RID: 12412 RVA: 0x000CD444 File Offset: 0x000CB644
		private void Set(JSONNode aVal)
		{
			if (this.m_Key == null)
			{
				this.m_Node.Add(aVal);
			}
			else
			{
				this.m_Node.Add(this.m_Key, aVal);
			}
			this.m_Node = null;
		}

		// Token: 0x170007D5 RID: 2005
		public override JSONNode this[int aIndex]
		{
			get
			{
				return new JSONLazyCreator(this);
			}
			set
			{
				this.Set(new JSONArray
				{
					value
				});
			}
		}

		// Token: 0x170007D6 RID: 2006
		public override JSONNode this[string aKey]
		{
			get
			{
				return new JSONLazyCreator(this, aKey);
			}
			set
			{
				this.Set(new JSONClass
				{
					{
						aKey,
						value
					}
				});
			}
		}

		// Token: 0x06003081 RID: 12417 RVA: 0x000CD4D8 File Offset: 0x000CB6D8
		public override void Add(JSONNode aItem)
		{
			this.Set(new JSONArray
			{
				aItem
			});
		}

		// Token: 0x06003082 RID: 12418 RVA: 0x000CD4FC File Offset: 0x000CB6FC
		public override void Add(string aKey, JSONNode aItem)
		{
			this.Set(new JSONClass
			{
				{
					aKey,
					aItem
				}
			});
		}

		// Token: 0x06003083 RID: 12419 RVA: 0x000CD520 File Offset: 0x000CB720
		public override bool Equals(object obj)
		{
			return obj == null || object.ReferenceEquals(this, obj);
		}

		// Token: 0x06003084 RID: 12420 RVA: 0x000CD534 File Offset: 0x000CB734
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06003085 RID: 12421 RVA: 0x000CD53C File Offset: 0x000CB73C
		public override string ToString()
		{
			return string.Empty;
		}

		// Token: 0x06003086 RID: 12422 RVA: 0x000CD544 File Offset: 0x000CB744
		public override string ToString(string aPrefix)
		{
			return string.Empty;
		}

		// Token: 0x170007D7 RID: 2007
		// (get) Token: 0x06003087 RID: 12423 RVA: 0x000CD54C File Offset: 0x000CB74C
		// (set) Token: 0x06003088 RID: 12424 RVA: 0x000CD568 File Offset: 0x000CB768
		public override int AsInt
		{
			get
			{
				JSONData aVal = new JSONData(0);
				this.Set(aVal);
				return 0;
			}
			set
			{
				JSONData aVal = new JSONData(value);
				this.Set(aVal);
			}
		}

		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x06003089 RID: 12425 RVA: 0x000CD584 File Offset: 0x000CB784
		// (set) Token: 0x0600308A RID: 12426 RVA: 0x000CD5A4 File Offset: 0x000CB7A4
		public override long AsLong
		{
			get
			{
				JSONData aVal = new JSONData(0L);
				this.Set(aVal);
				return 0L;
			}
			set
			{
				JSONData aVal = new JSONData(value);
				this.Set(aVal);
			}
		}

		// Token: 0x170007D9 RID: 2009
		// (get) Token: 0x0600308B RID: 12427 RVA: 0x000CD5C0 File Offset: 0x000CB7C0
		// (set) Token: 0x0600308C RID: 12428 RVA: 0x000CD5E4 File Offset: 0x000CB7E4
		public override float AsFloat
		{
			get
			{
				JSONData aVal = new JSONData(0f);
				this.Set(aVal);
				return 0f;
			}
			set
			{
				JSONData aVal = new JSONData(value);
				this.Set(aVal);
			}
		}

		// Token: 0x170007DA RID: 2010
		// (get) Token: 0x0600308D RID: 12429 RVA: 0x000CD600 File Offset: 0x000CB800
		// (set) Token: 0x0600308E RID: 12430 RVA: 0x000CD62C File Offset: 0x000CB82C
		public override double AsDouble
		{
			get
			{
				JSONData aVal = new JSONData(0.0);
				this.Set(aVal);
				return 0.0;
			}
			set
			{
				JSONData aVal = new JSONData(value);
				this.Set(aVal);
			}
		}

		// Token: 0x170007DB RID: 2011
		// (get) Token: 0x0600308F RID: 12431 RVA: 0x000CD648 File Offset: 0x000CB848
		// (set) Token: 0x06003090 RID: 12432 RVA: 0x000CD664 File Offset: 0x000CB864
		public override bool AsBool
		{
			get
			{
				JSONData aVal = new JSONData(false);
				this.Set(aVal);
				return false;
			}
			set
			{
				JSONData aVal = new JSONData(value);
				this.Set(aVal);
			}
		}

		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x06003091 RID: 12433 RVA: 0x000CD680 File Offset: 0x000CB880
		public override JSONArray AsArray
		{
			get
			{
				JSONArray jsonarray = new JSONArray();
				this.Set(jsonarray);
				return jsonarray;
			}
		}

		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x06003092 RID: 12434 RVA: 0x000CD69C File Offset: 0x000CB89C
		public override JSONClass AsObject
		{
			get
			{
				JSONClass jsonclass = new JSONClass();
				this.Set(jsonclass);
				return jsonclass;
			}
		}

		// Token: 0x06003093 RID: 12435 RVA: 0x000CD6B8 File Offset: 0x000CB8B8
		public static bool operator ==(JSONLazyCreator a, object b)
		{
			return b == null || object.ReferenceEquals(a, b);
		}

		// Token: 0x06003094 RID: 12436 RVA: 0x000CD6CC File Offset: 0x000CB8CC
		public static bool operator !=(JSONLazyCreator a, object b)
		{
			return !(a == b);
		}

		// Token: 0x04001EC3 RID: 7875
		private JSONNode m_Node;

		// Token: 0x04001EC4 RID: 7876
		private string m_Key;
	}
}
