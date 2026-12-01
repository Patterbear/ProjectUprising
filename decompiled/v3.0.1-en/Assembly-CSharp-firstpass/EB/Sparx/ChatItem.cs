using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000514 RID: 1300
	public class ChatItem
	{
		// Token: 0x060021CD RID: 8653 RVA: 0x00089A68 File Offset: 0x00087C68
		public ChatItem(object item)
		{
			this.naid = new Id(Dot.String("uid", item, string.Empty));
			this.id = Dot.String("id", item, string.Empty);
			this.text = Dot.Loc("text", item, string.Empty);
			this.filtered = Dot.Loc("filtered", item, string.Empty);
			this.attributes = Dot.Object("attributes", item, Dot.EmptyObject);
			this.channel = Dot.String("channel", item, string.Empty);
			this.locale = Dot.String("locale", item, string.Empty);
			this.name = Dot.String("name", item, string.Empty);
			this.ts = Dot.Integer("ts", item, 0);
			this.text = Dot.Loc("loc", this.attributes, this.text);
			this.filtered = Dot.Loc("loc", this.attributes, this.filtered);
			this.name = Dot.Loc("loc_name", this.attributes, this.name);
			this.joinChat = false;
			this.clearRoom = Dot.Bool("clearRoom", this.attributes, false);
			this.activityfeed = Dot.Bool("af", this.attributes, false);
			this.clearRoom = Dot.Bool("clearRoom", this.attributes, false);
		}

		// Token: 0x060021CE RID: 8654 RVA: 0x00089C30 File Offset: 0x00087E30
		public ChatItem(object item, bool joinChat) : this(item)
		{
			this.joinChat = joinChat;
		}

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x060021CF RID: 8655 RVA: 0x00089C40 File Offset: 0x00087E40
		public Id uid
		{
			get
			{
				return new Id(Dot.Find("uid", this.attributes));
			}
		}

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x060021D0 RID: 8656 RVA: 0x00089C58 File Offset: 0x00087E58
		public string callToActionUrl
		{
			get
			{
				return Dot.String("url", this.attributes, string.Empty);
			}
		}

		// Token: 0x060021D1 RID: 8657 RVA: 0x00089C70 File Offset: 0x00087E70
		public object ToJson()
		{
			Hashtable hashtable = new Hashtable();
			hashtable["uid"] = this.naid.Value;
			hashtable["id"] = this.id;
			hashtable["text"] = this.text;
			hashtable["filtered"] = this.filtered;
			hashtable["attributes"] = this.attributes;
			hashtable["channel"] = this.channel;
			hashtable["name"] = this.name;
			hashtable["locale"] = this.locale;
			hashtable["ts"] = this.ts;
			hashtable["af"] = this.activityfeed;
			return hashtable;
		}

		// Token: 0x0400156E RID: 5486
		public string id = string.Empty;

		// Token: 0x0400156F RID: 5487
		public string channel = string.Empty;

		// Token: 0x04001570 RID: 5488
		public string text = string.Empty;

		// Token: 0x04001571 RID: 5489
		public string filtered = string.Empty;

		// Token: 0x04001572 RID: 5490
		public object attributes;

		// Token: 0x04001573 RID: 5491
		public string locale = string.Empty;

		// Token: 0x04001574 RID: 5492
		public string name = string.Empty;

		// Token: 0x04001575 RID: 5493
		public Id naid = Id.Null;

		// Token: 0x04001576 RID: 5494
		public int ts;

		// Token: 0x04001577 RID: 5495
		public bool joinChat;

		// Token: 0x04001578 RID: 5496
		public bool activityfeed;

		// Token: 0x04001579 RID: 5497
		public bool clearRoom;
	}
}
