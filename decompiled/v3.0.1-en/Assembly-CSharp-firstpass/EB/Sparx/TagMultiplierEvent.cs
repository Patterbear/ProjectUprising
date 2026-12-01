using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020005D9 RID: 1497
	public class TagMultiplierEvent : EventsEvent
	{
		// Token: 0x06002977 RID: 10615 RVA: 0x000A8FC0 File Offset: 0x000A71C0
		public TagMultiplierEvent(Hashtable data = null) : base(data)
		{
			this.LongDesc = string.Empty;
			this.HowDesc = new List<TagMultiplierEvent.PointDesc>();
			if (data != null)
			{
				Hashtable hashtable = Dot.Object("tag_multiplier", data, null);
				if (hashtable != null)
				{
					this.LongDesc = Dot.Loc("longDesc", hashtable, string.Empty);
					this.HowDesc = Dot.List<TagMultiplierEvent.PointDesc>("howDesc", hashtable, new List<TagMultiplierEvent.PointDesc>(), false);
					this.CallToActionScheme = Dot.String("cta_prefix", hashtable, string.Empty);
				}
			}
		}

		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x06002978 RID: 10616 RVA: 0x000A9048 File Offset: 0x000A7248
		// (set) Token: 0x06002979 RID: 10617 RVA: 0x000A9050 File Offset: 0x000A7250
		public string LongDesc { get; private set; }

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x0600297A RID: 10618 RVA: 0x000A905C File Offset: 0x000A725C
		// (set) Token: 0x0600297B RID: 10619 RVA: 0x000A9064 File Offset: 0x000A7264
		public List<TagMultiplierEvent.PointDesc> HowDesc { get; private set; }

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x0600297C RID: 10620 RVA: 0x000A9070 File Offset: 0x000A7270
		// (set) Token: 0x0600297D RID: 10621 RVA: 0x000A9078 File Offset: 0x000A7278
		public string CallToActionScheme { get; private set; }

		// Token: 0x0600297E RID: 10622 RVA: 0x000A9084 File Offset: 0x000A7284
		public static TagMultiplierEvent GetActiveEvent(bool findAllianceEvent)
		{
			TagMultiplierEvent tagMultiplierEvent = null;
			List<TagMultiplierEvent> allEvents = Hub.Instance.EventsManager.GetAllEvents<TagMultiplierEvent>();
			List<TagMultiplierEvent> list = new List<TagMultiplierEvent>();
			foreach (TagMultiplierEvent tagMultiplierEvent2 in allEvents)
			{
				if (findAllianceEvent)
				{
					if (tagMultiplierEvent2.CompType == EventsEvent.CompetitionType.alliances)
					{
						list.Add(tagMultiplierEvent2);
					}
				}
				else if (tagMultiplierEvent2.CompType == EventsEvent.CompetitionType.users)
				{
					list.Add(tagMultiplierEvent2);
				}
			}
			int now = Time.Now;
			foreach (TagMultiplierEvent tagMultiplierEvent3 in list)
			{
				if (now > tagMultiplierEvent3.Start && now < tagMultiplierEvent3.End)
				{
					tagMultiplierEvent = tagMultiplierEvent3;
					break;
				}
			}
			if (tagMultiplierEvent == null)
			{
				foreach (TagMultiplierEvent tagMultiplierEvent4 in list)
				{
					if (now > tagMultiplierEvent4.Start)
					{
						tagMultiplierEvent = tagMultiplierEvent4;
						break;
					}
				}
			}
			if (tagMultiplierEvent == null)
			{
				using (List<TagMultiplierEvent>.Enumerator enumerator4 = list.GetEnumerator())
				{
					if (enumerator4.MoveNext())
					{
						TagMultiplierEvent tagMultiplierEvent5 = enumerator4.Current;
						tagMultiplierEvent = tagMultiplierEvent5;
					}
				}
			}
			return tagMultiplierEvent;
		}

		// Token: 0x0600297F RID: 10623 RVA: 0x000A9264 File Offset: 0x000A7464
		public bool IsPlayerEligible()
		{
			if (Hub.Instance.AlliancesManager.DB.currentAlliance == null)
			{
				return false;
			}
			List<AllianceMember> members = Hub.Instance.AlliancesManager.DB.currentAlliance.members;
			bool result = false;
			for (int i = 0; i < members.Count; i++)
			{
				AllianceMember allianceMember = members[i];
				if (allianceMember.IsLocal())
				{
					result = base.IsAllianceMemberEligible(allianceMember);
					break;
				}
			}
			return result;
		}

		// Token: 0x020005DA RID: 1498
		public class PointDesc : IComparable, Dot.IDotListItem
		{
			// Token: 0x06002980 RID: 10624 RVA: 0x000A92E8 File Offset: 0x000A74E8
			public PointDesc(Hashtable data = null)
			{
				if (data != null)
				{
					this.Desc = Dot.Loc("desc", data, string.Empty);
					this.Points = Dot.Integer("p", data, 0);
					this.CallToAction = Dot.String("cta", data, this.CallToAction);
					this.ActionText = Dot.Loc("cta_text", data, string.Empty);
					this.ActionTextUpper = this.ActionText.ToUpper();
					this.Featured = Dot.Bool("f", data, false);
				}
			}

			// Token: 0x170006C2 RID: 1730
			// (get) Token: 0x06002981 RID: 10625 RVA: 0x000A937C File Offset: 0x000A757C
			// (set) Token: 0x06002982 RID: 10626 RVA: 0x000A9384 File Offset: 0x000A7584
			public string Desc { get; private set; }

			// Token: 0x170006C3 RID: 1731
			// (get) Token: 0x06002983 RID: 10627 RVA: 0x000A9390 File Offset: 0x000A7590
			// (set) Token: 0x06002984 RID: 10628 RVA: 0x000A9398 File Offset: 0x000A7598
			public int Points { get; private set; }

			// Token: 0x170006C4 RID: 1732
			// (get) Token: 0x06002985 RID: 10629 RVA: 0x000A93A4 File Offset: 0x000A75A4
			// (set) Token: 0x06002986 RID: 10630 RVA: 0x000A93AC File Offset: 0x000A75AC
			public string CallToAction { get; private set; }

			// Token: 0x170006C5 RID: 1733
			// (get) Token: 0x06002987 RID: 10631 RVA: 0x000A93B8 File Offset: 0x000A75B8
			// (set) Token: 0x06002988 RID: 10632 RVA: 0x000A93C0 File Offset: 0x000A75C0
			public string ActionText { get; private set; }

			// Token: 0x170006C6 RID: 1734
			// (get) Token: 0x06002989 RID: 10633 RVA: 0x000A93CC File Offset: 0x000A75CC
			// (set) Token: 0x0600298A RID: 10634 RVA: 0x000A93D4 File Offset: 0x000A75D4
			public string ActionTextUpper { get; private set; }

			// Token: 0x170006C7 RID: 1735
			// (get) Token: 0x0600298B RID: 10635 RVA: 0x000A93E0 File Offset: 0x000A75E0
			// (set) Token: 0x0600298C RID: 10636 RVA: 0x000A93E8 File Offset: 0x000A75E8
			public bool Featured { get; private set; }

			// Token: 0x170006C8 RID: 1736
			// (get) Token: 0x0600298D RID: 10637 RVA: 0x000A93F4 File Offset: 0x000A75F4
			public bool IsValid
			{
				get
				{
					return true;
				}
			}

			// Token: 0x0600298E RID: 10638 RVA: 0x000A93F8 File Offset: 0x000A75F8
			public int CompareTo(object obj)
			{
				TagMultiplierEvent.PointDesc pointDesc = obj as TagMultiplierEvent.PointDesc;
				if (pointDesc == null)
				{
					return -1;
				}
				return this.Points.CompareTo(pointDesc.Points);
			}

			// Token: 0x0600298F RID: 10639 RVA: 0x000A942C File Offset: 0x000A762C
			public override string ToString()
			{
				return string.Format("[PointDesc: Desc={0}, Points={1}, CallToAction={2}, ActionText={3}, ActionTextUpper={4}, IsValid={5}]", new object[]
				{
					this.Desc,
					this.Points,
					this.CallToAction,
					this.ActionText,
					this.ActionTextUpper,
					this.IsValid
				});
			}
		}
	}
}
