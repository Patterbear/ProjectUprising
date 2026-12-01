using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000476 RID: 1142
	public class EventsEvent
	{
		// Token: 0x06001B81 RID: 7041 RVA: 0x00076728 File Offset: 0x00074928
		public EventsEvent(Hashtable data = null)
		{
			if (EventsEvent.DebugLogging)
			{
				Debug.Log("EventsEvent: " + JSON.Stringify(data), new object[0]);
			}
			this.Id = string.Empty;
			this.ServerName = string.Empty;
			this.Type = string.Empty;
			this.CompType = EventsEvent.CompetitionType.users;
			this.Priority = 0;
			this.ShowScores = false;
			this.UnlockItem = string.Empty;
			this.UnqiueUnlockItem = false;
			this.State = EventsEvent.EventState.Unknown;
			this.Start = -1;
			this.End = -1;
			this.Final = -1;
			this.EstimatedPayoutCompletion = -1;
			this.ExpireSoon = -1;
			this.FeaturedPrizes = null;
			this.TopContenders = null;
			this.LocalContenders = null;
			this.PageContenders = null;
			this.TotalContenders = -1;
			this.AllianceMembershipJoinedByTime = -1;
			this.MustContributeForAwards = false;
			Hashtable data2 = null;
			Hashtable data3 = null;
			Hashtable data4 = null;
			Hashtable data5 = null;
			if (data != null)
			{
				this.Id = Dot.String("_id", data, string.Empty);
				this.ServerName = Dot.String("name", data, string.Empty);
				this.Type = Dot.String("eventtype", data, string.Empty);
				this.CompType = Dot.Enum<EventsEvent.CompetitionType>("comptype", data, EventsEvent.CompetitionType.users);
				this.Priority = Dot.Integer("priority", data, 0);
				this.ShowScores = Dot.Bool("showscores", data, false);
				this.UnlockItem = Dot.String("unlock_inv_item", data, this.UnlockItem);
				this.UnqiueUnlockItem = Dot.Bool("unique_unlock", data, this.UnqiueUnlockItem);
				this.State = Dot.Enum<EventsEvent.EventState>("state", data, EventsEvent.EventState.Unknown);
				this.Start = Dot.Integer("start", data, -1);
				this.End = Dot.Integer("end", data, -1);
				this.Final = Dot.Integer("final", data, -1);
				this.EstimatedPayoutCompletion = Dot.Integer("estPayoutCompletion", data, -1);
				this.ExpireSoon = Dot.Integer("expSoon", data, -1);
				data2 = Dot.Object("messaging", data, null);
				data3 = Dot.Object("milestones", data, null);
				data4 = Dot.Object("rankedprizes", data, null);
				this.FeaturedPrizes = Dot.List<RedeemerItem>("featured", data, null, false);
				this.TopContenders = Dot.List<EventsEvent.CompetitorRank>("top", data, null, false);
				this.LocalContenders = Dot.List<EventsEvent.CompetitorRank>("local", data, null, false);
				this.TotalContenders = Dot.Integer("total", data, this.TotalContenders);
				this.MustContributeForAwards = Dot.Bool("mustContribute", data, this.MustContributeForAwards);
				int num = Dot.Integer("minAllianceMembership", data, 0);
				this.AllianceMembershipJoinedByTime = this.End - num;
				data5 = Dot.Object("report", data, null);
				this.CDN = Dot.String("cdn", data, string.Empty);
				string text = Dot.String("lb", data, this.LeaderboardURL);
				if (!string.IsNullOrEmpty(this.CDN) && !string.IsNullOrEmpty(text))
				{
					this.LeaderboardURL = this.CDN + text;
				}
				this.LeaderboardRefreshInterval = Dot.Integer("lr", data, -1);
			}
			this.SubEvents = new List<EventsEvent>();
			Hashtable hashtable = Dot.Object("sub_events", data, Dot.EmptyObject);
			foreach (object obj in hashtable)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				Hashtable hashtable2 = dictionaryEntry.Value as Hashtable;
				if (hashtable2 != null)
				{
					this.AddSubEvent(dictionaryEntry.Key.ToString(), data, hashtable2);
				}
			}
			this.Description = new EventsEvent.Messaging(data2);
			this.Milestones = new EventsEvent.MilestoneInfo(data3);
			this.RankedRanges = new EventsEvent.RankedRangesInfo(data4);
			if (this.FeaturedPrizes == null)
			{
				this.FeaturedPrizes = new List<RedeemerItem>();
			}
			if (this.TopContenders == null)
			{
				this.TopContenders = new List<EventsEvent.CompetitorRank>();
			}
			if (this.LocalContenders == null)
			{
				this.LocalContenders = new List<EventsEvent.CompetitorRank>();
			}
			if (this.PageContenders == null)
			{
				this.PageContenders = new List<EventsEvent.CompetitorRank>();
			}
			this.UpdateReport(data5);
		}

		// Token: 0x06001B83 RID: 7043 RVA: 0x00076B74 File Offset: 0x00074D74
		public bool Update()
		{
			bool result = false;
			int now = Time.Now;
			if (now > this.Final && (this.State == EventsEvent.EventState.Pending || this.State == EventsEvent.EventState.Running || this.State == EventsEvent.EventState.Finalizing))
			{
				this.State = EventsEvent.EventState.Ended;
				result = true;
			}
			else if (now > this.End && (this.State == EventsEvent.EventState.Pending || this.State == EventsEvent.EventState.Running))
			{
				this.State = EventsEvent.EventState.Finalizing;
				result = true;
			}
			else if (now > this.Start && this.State == EventsEvent.EventState.Pending)
			{
				this.State = EventsEvent.EventState.Running;
				result = true;
			}
			return result;
		}

		// Token: 0x06001B84 RID: 7044 RVA: 0x00076C1C File Offset: 0x00074E1C
		public void AddSubEvent(string name, Hashtable eventData, Hashtable subEventData)
		{
			subEventData["_id"] = Dot.String("_id", eventData, string.Empty);
			subEventData["messaging"] = Dot.Object("messaging", eventData, null);
			EventsEvent eventsEvent = EventsEvent.CreateEvent(subEventData);
			if (eventsEvent != null)
			{
				eventsEvent.ServerName = name;
				eventsEvent.ParentEvent = this;
				this.SubEvents.Add(eventsEvent);
			}
		}

		// Token: 0x06001B85 RID: 7045 RVA: 0x00076C84 File Offset: 0x00074E84
		public void UpdateReport(Hashtable data)
		{
			int num = (this.Report == null) ? -1 : this.Report.Rank;
			if (this.Report == null)
			{
				this.Report = new EventsEvent.ScoreReport(data);
			}
			else
			{
				this.Report.Update(data);
			}
			if (num != -1)
			{
				this.Report.Rank = num;
			}
			this.Milestones.UpdateStatus(this.Report.AwardedMilestones);
			this.RankedRanges.UpdateStatus(this.Report.AwardedRanked);
		}

		// Token: 0x06001B86 RID: 7046 RVA: 0x00076D18 File Offset: 0x00074F18
		public void UpdateLeaderboardPage(Hashtable data)
		{
			this.PageContenders = Dot.List<EventsEvent.CompetitorRank>("page", data, null, false);
		}

		// Token: 0x06001B87 RID: 7047 RVA: 0x00076D30 File Offset: 0x00074F30
		private IEnumerator RefreshLeaderboardCacheAsync()
		{
			if (string.IsNullOrEmpty(this.LeaderboardURL))
			{
				yield break;
			}
			WWW www = new WWW(this.LeaderboardURL);
			for (int i = 0; i < 5; i++)
			{
				yield return www;
				if (www.isDone || string.IsNullOrEmpty(www.error))
				{
					break;
				}
				Debug.LogWarning("resource: " + this.LeaderboardURL + " hasn't finished downloading yet", new object[0]);
				yield return new WaitForSeconds(0.5f * (float)i);
			}
			if (www != null && string.IsNullOrEmpty(www.error))
			{
				object obj = JSON.Parse(www.text);
				if (obj == null)
				{
					Debug.LogError("Failed to decode json: " + www.text, new object[0]);
				}
				else if (obj is Hashtable)
				{
					this.TopContenders = Dot.List<EventsEvent.CompetitorRank>("top", obj, this.TopContenders, false);
				}
				else
				{
					Debug.LogError("Failed to decode json as Hashtable: " + obj.ToString(), new object[0]);
				}
			}
			if (www != null)
			{
				www.Dispose();
			}
			yield break;
		}

		// Token: 0x06001B88 RID: 7048 RVA: 0x00076D4C File Offset: 0x00074F4C
		public bool RefreshLeaderboardData()
		{
			if (this.LeaderboardRefreshInterval < 0)
			{
				return false;
			}
			if (string.IsNullOrEmpty(this.LeaderboardURL))
			{
				return false;
			}
			int now = Time.Now;
			int num = (this.LeaderboardRefreshInterval < 0) ? 0 : this.LeaderboardRefreshInterval;
			if (now <= this._lastCheckedLeaderboard + num)
			{
				return false;
			}
			this._lastCheckedLeaderboard = now;
			Coroutines.Run(this.RefreshLeaderboardCacheAsync());
			return true;
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06001B89 RID: 7049 RVA: 0x00076DBC File Offset: 0x00074FBC
		public virtual bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Id) && this.Start != -1 && this.End != -1 && this.Final != -1 && this.State != EventsEvent.EventState.Unknown && this.Description.IsValid;
			}
		}

		// Token: 0x06001B8A RID: 7050 RVA: 0x00076E1C File Offset: 0x0007501C
		public override string ToString()
		{
			string text = string.Empty;
			text = text + "Id:" + this.Id + "\n";
			text = text + "ServerName:" + this.ServerName + "\n";
			text = text + "Type:" + this.Type + "\n";
			text = text + "CompType:" + this.CompType.ToString() + "\n";
			string text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"Priority:",
				this.Priority,
				"\n"
			});
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"ShowScores:",
				this.ShowScores,
				"\n"
			});
			text = text + "UnlockItem:" + this.UnlockItem + "\n";
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"UniqueUnlockItem:",
				this.UnqiueUnlockItem,
				"\n"
			});
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"State:",
				this.State,
				"\n"
			});
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"Start:",
				this.Start,
				"\n"
			});
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"End:",
				this.End,
				"\n"
			});
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"Final:",
				this.Final,
				"\n"
			});
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"EstimatedPayoutCompletion:",
				this.EstimatedPayoutCompletion,
				"\n"
			});
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"ExpireSoon:",
				this.ExpireSoon,
				"\n"
			});
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"Messaging:",
				this.Description,
				"\n"
			});
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"Milestones:",
				this.Milestones,
				"\n"
			});
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"RankedRanges:",
				this.RankedRanges,
				"\n"
			});
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"Featured Prizes:",
				this.FeaturedPrizes.Count,
				"\n"
			});
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"TopContenders:",
				this.TopContenders.Count,
				"\n"
			});
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"LocalContenders:",
				this.LocalContenders.Count,
				"\n"
			});
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"PageContenders:",
				this.PageContenders.Count,
				"\n"
			});
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"TotalContenders:",
				this.TotalContenders,
				"\n"
			});
			text2 = text;
			return string.Concat(new object[]
			{
				text2,
				"Report:\n",
				this.Report,
				"\n"
			});
		}

		// Token: 0x06001B8B RID: 7051 RVA: 0x00077210 File Offset: 0x00075410
		public bool IsMainEvent()
		{
			return this.ParentEvent == null;
		}

		// Token: 0x06001B8C RID: 7052 RVA: 0x0007721C File Offset: 0x0007541C
		public bool IsSubEvent()
		{
			return this.ParentEvent != null;
		}

		// Token: 0x06001B8D RID: 7053 RVA: 0x0007722C File Offset: 0x0007542C
		public List<T> GetSubEvents<T>() where T : EventsEvent
		{
			List<T> list = new List<T>();
			foreach (EventsEvent eventsEvent in this.SubEvents)
			{
				T t = eventsEvent as T;
				if (t != null)
				{
					list.Add(t);
				}
			}
			return list;
		}

		// Token: 0x06001B8E RID: 7054 RVA: 0x000772B0 File Offset: 0x000754B0
		public T GetSubEventByName<T>(string _name) where T : EventsEvent
		{
			foreach (EventsEvent eventsEvent in this.SubEvents)
			{
				T t = eventsEvent as T;
				if (t != null && t.ServerName == _name)
				{
					return t;
				}
			}
			return (T)((object)null);
		}

		// Token: 0x06001B8F RID: 7055 RVA: 0x00077350 File Offset: 0x00075550
		public T GetParentEvent<T>() where T : EventsEvent
		{
			return this.ParentEvent as T;
		}

		// Token: 0x06001B90 RID: 7056 RVA: 0x00077364 File Offset: 0x00075564
		public bool IsAllianceMemberEligible(AllianceMember mem)
		{
			if (this.IsSubEvent())
			{
				return this.ParentEvent.IsAllianceMemberEligible(mem);
			}
			return mem != null && mem.joinTime <= this.AllianceMembershipJoinedByTime;
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06001B91 RID: 7057 RVA: 0x000773A4 File Offset: 0x000755A4
		// (set) Token: 0x06001B92 RID: 7058 RVA: 0x000773AC File Offset: 0x000755AC
		public string Id { get; private set; }

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06001B93 RID: 7059 RVA: 0x000773B8 File Offset: 0x000755B8
		// (set) Token: 0x06001B94 RID: 7060 RVA: 0x000773C0 File Offset: 0x000755C0
		public string ServerName { get; private set; }

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06001B95 RID: 7061 RVA: 0x000773CC File Offset: 0x000755CC
		// (set) Token: 0x06001B96 RID: 7062 RVA: 0x000773D4 File Offset: 0x000755D4
		public string Type { get; private set; }

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06001B97 RID: 7063 RVA: 0x000773E0 File Offset: 0x000755E0
		// (set) Token: 0x06001B98 RID: 7064 RVA: 0x000773E8 File Offset: 0x000755E8
		public EventsEvent.CompetitionType CompType { get; private set; }

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06001B99 RID: 7065 RVA: 0x000773F4 File Offset: 0x000755F4
		// (set) Token: 0x06001B9A RID: 7066 RVA: 0x000773FC File Offset: 0x000755FC
		public int Priority { get; private set; }

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06001B9B RID: 7067 RVA: 0x00077408 File Offset: 0x00075608
		// (set) Token: 0x06001B9C RID: 7068 RVA: 0x00077410 File Offset: 0x00075610
		public bool ShowScores { get; private set; }

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06001B9D RID: 7069 RVA: 0x0007741C File Offset: 0x0007561C
		// (set) Token: 0x06001B9E RID: 7070 RVA: 0x00077424 File Offset: 0x00075624
		public EventsEvent.EventState State { get; private set; }

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06001B9F RID: 7071 RVA: 0x00077430 File Offset: 0x00075630
		// (set) Token: 0x06001BA0 RID: 7072 RVA: 0x00077438 File Offset: 0x00075638
		public int Start { get; private set; }

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06001BA1 RID: 7073 RVA: 0x00077444 File Offset: 0x00075644
		// (set) Token: 0x06001BA2 RID: 7074 RVA: 0x0007744C File Offset: 0x0007564C
		public int End { get; private set; }

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06001BA3 RID: 7075 RVA: 0x00077458 File Offset: 0x00075658
		// (set) Token: 0x06001BA4 RID: 7076 RVA: 0x00077460 File Offset: 0x00075660
		public int Final { get; private set; }

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06001BA5 RID: 7077 RVA: 0x0007746C File Offset: 0x0007566C
		// (set) Token: 0x06001BA6 RID: 7078 RVA: 0x00077474 File Offset: 0x00075674
		public int EstimatedPayoutCompletion { get; private set; }

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06001BA7 RID: 7079 RVA: 0x00077480 File Offset: 0x00075680
		// (set) Token: 0x06001BA8 RID: 7080 RVA: 0x00077488 File Offset: 0x00075688
		public int ExpireSoon { get; private set; }

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06001BA9 RID: 7081 RVA: 0x00077494 File Offset: 0x00075694
		// (set) Token: 0x06001BAA RID: 7082 RVA: 0x0007749C File Offset: 0x0007569C
		public int AllianceMembershipJoinedByTime { get; private set; }

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06001BAB RID: 7083 RVA: 0x000774A8 File Offset: 0x000756A8
		// (set) Token: 0x06001BAC RID: 7084 RVA: 0x000774B0 File Offset: 0x000756B0
		public string CDN { get; private set; }

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06001BAD RID: 7085 RVA: 0x000774BC File Offset: 0x000756BC
		// (set) Token: 0x06001BAE RID: 7086 RVA: 0x000774C4 File Offset: 0x000756C4
		public string LeaderboardURL { get; private set; }

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06001BAF RID: 7087 RVA: 0x000774D0 File Offset: 0x000756D0
		// (set) Token: 0x06001BB0 RID: 7088 RVA: 0x000774D8 File Offset: 0x000756D8
		public int LeaderboardRefreshInterval { get; private set; }

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06001BB1 RID: 7089 RVA: 0x000774E4 File Offset: 0x000756E4
		// (set) Token: 0x06001BB2 RID: 7090 RVA: 0x000774EC File Offset: 0x000756EC
		public EventsEvent.Messaging Description { get; private set; }

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06001BB3 RID: 7091 RVA: 0x000774F8 File Offset: 0x000756F8
		// (set) Token: 0x06001BB4 RID: 7092 RVA: 0x00077500 File Offset: 0x00075700
		public EventsEvent.MilestoneInfo Milestones { get; private set; }

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06001BB5 RID: 7093 RVA: 0x0007750C File Offset: 0x0007570C
		// (set) Token: 0x06001BB6 RID: 7094 RVA: 0x00077514 File Offset: 0x00075714
		public EventsEvent.RankedRangesInfo RankedRanges { get; private set; }

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06001BB7 RID: 7095 RVA: 0x00077520 File Offset: 0x00075720
		// (set) Token: 0x06001BB8 RID: 7096 RVA: 0x00077528 File Offset: 0x00075728
		public List<RedeemerItem> FeaturedPrizes { get; private set; }

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06001BB9 RID: 7097 RVA: 0x00077534 File Offset: 0x00075734
		// (set) Token: 0x06001BBA RID: 7098 RVA: 0x0007753C File Offset: 0x0007573C
		public List<EventsEvent.CompetitorRank> TopContenders { get; private set; }

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06001BBB RID: 7099 RVA: 0x00077548 File Offset: 0x00075748
		// (set) Token: 0x06001BBC RID: 7100 RVA: 0x00077550 File Offset: 0x00075750
		public List<EventsEvent.CompetitorRank> LocalContenders { get; private set; }

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06001BBD RID: 7101 RVA: 0x0007755C File Offset: 0x0007575C
		// (set) Token: 0x06001BBE RID: 7102 RVA: 0x00077564 File Offset: 0x00075764
		public List<EventsEvent.CompetitorRank> PageContenders { get; private set; }

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06001BBF RID: 7103 RVA: 0x00077570 File Offset: 0x00075770
		// (set) Token: 0x06001BC0 RID: 7104 RVA: 0x00077578 File Offset: 0x00075778
		public int TotalContenders { get; private set; }

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06001BC1 RID: 7105 RVA: 0x00077584 File Offset: 0x00075784
		// (set) Token: 0x06001BC2 RID: 7106 RVA: 0x0007758C File Offset: 0x0007578C
		public EventsEvent.ScoreReport Report { get; private set; }

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x06001BC3 RID: 7107 RVA: 0x00077598 File Offset: 0x00075798
		// (set) Token: 0x06001BC4 RID: 7108 RVA: 0x000775A0 File Offset: 0x000757A0
		public bool MustContributeForAwards { get; private set; }

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06001BC5 RID: 7109 RVA: 0x000775AC File Offset: 0x000757AC
		// (set) Token: 0x06001BC6 RID: 7110 RVA: 0x000775B4 File Offset: 0x000757B4
		public List<EventsEvent> SubEvents { get; private set; }

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06001BC7 RID: 7111 RVA: 0x000775C0 File Offset: 0x000757C0
		// (set) Token: 0x06001BC8 RID: 7112 RVA: 0x000775C8 File Offset: 0x000757C8
		public EventsEvent ParentEvent { get; private set; }

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06001BC9 RID: 7113 RVA: 0x000775D4 File Offset: 0x000757D4
		// (set) Token: 0x06001BCA RID: 7114 RVA: 0x000775DC File Offset: 0x000757DC
		public string UnlockItem { get; private set; }

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06001BCB RID: 7115 RVA: 0x000775E8 File Offset: 0x000757E8
		// (set) Token: 0x06001BCC RID: 7116 RVA: 0x000775F0 File Offset: 0x000757F0
		public bool UnqiueUnlockItem { get; private set; }

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06001BCD RID: 7117 RVA: 0x000775FC File Offset: 0x000757FC
		public bool Unlocked
		{
			get
			{
				if (string.IsNullOrEmpty(this.UnlockItem))
				{
					return true;
				}
				string item = (!this.UnqiueUnlockItem) ? this.UnlockItem : (this.UnlockItem + "_" + this.Id);
				int count = Hub.Instance.InventoryManager.GetCount(item);
				return count > 0;
			}
		}

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06001BCE RID: 7118 RVA: 0x00077660 File Offset: 0x00075860
		public List<RedeemerItem> UnlockCost
		{
			get
			{
				List<RedeemerItem> list = new List<RedeemerItem>();
				if (this.Unlocked)
				{
					return list;
				}
				GameStoreItem item = Hub.Instance.GameStoreManager.GetItem(this.UnlockItem);
				foreach (GameStorePricing gameStorePricing in item.Pricings)
				{
					list.AddRange(gameStorePricing.Buy);
				}
				return list;
			}
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06001BCF RID: 7119 RVA: 0x000776F8 File Offset: 0x000758F8
		public List<GameStorePricing> UnlockPricings
		{
			get
			{
				List<GameStorePricing> result = new List<GameStorePricing>();
				if (this.Unlocked)
				{
					return result;
				}
				GameStoreItem item = Hub.Instance.GameStoreManager.GetItem(this.UnlockItem);
				if (item == null)
				{
					return result;
				}
				return item.Pricings;
			}
		}

		// Token: 0x06001BD0 RID: 7120 RVA: 0x0007773C File Offset: 0x0007593C
		public static EventsEvent CreateEvent(Hashtable eventData)
		{
			EventsConfig config = Hub.Instance.EventsManager.GetConfig();
			string text = Dot.String("eventtype", eventData, string.Empty);
			if (!string.IsNullOrEmpty(text))
			{
				Type typeFromHandle = typeof(EventsEvent);
				config.EventTypeMapping.TryGetValue(text, out typeFromHandle);
				if (typeFromHandle != null)
				{
					if (typeFromHandle.IsSubclassOf(typeof(EventsEvent)))
					{
						EventsEvent eventsEvent = (EventsEvent)Activator.CreateInstance(typeFromHandle, new object[]
						{
							eventData
						});
						if (eventsEvent.IsValid)
						{
							return eventsEvent;
						}
						Debug.LogError("CreateEvent: {0} is using {1}, resulting event not valid", new object[]
						{
							eventsEvent,
							typeFromHandle
						});
					}
					else
					{
						Debug.LogError("CreateEvent: {0} is using {1}, but it must be subclassed from EventsEvent", new object[]
						{
							eventData,
							typeFromHandle
						});
					}
				}
				else
				{
					Debug.LogError("CreateEvent: Unknown event type '{0}' for {1}", new object[]
					{
						text,
						eventData
					});
				}
			}
			return null;
		}

		// Token: 0x040012AA RID: 4778
		public static bool DebugLogging;

		// Token: 0x040012AB RID: 4779
		private int _lastCheckedLeaderboard;

		// Token: 0x02000477 RID: 1143
		public enum EventState
		{
			// Token: 0x040012CB RID: 4811
			Running,
			// Token: 0x040012CC RID: 4812
			Finalizing,
			// Token: 0x040012CD RID: 4813
			Pending,
			// Token: 0x040012CE RID: 4814
			Ended,
			// Token: 0x040012CF RID: 4815
			Unknown
		}

		// Token: 0x02000478 RID: 1144
		public enum CompetitionType
		{
			// Token: 0x040012D1 RID: 4817
			users,
			// Token: 0x040012D2 RID: 4818
			alliances
		}

		// Token: 0x02000479 RID: 1145
		public class CompetitorContribution
		{
			// Token: 0x06001BD1 RID: 7121 RVA: 0x00077820 File Offset: 0x00075A20
			public CompetitorContribution(Id _id, int _score)
			{
				this.id = _id;
				this.score = _score;
			}

			// Token: 0x17000329 RID: 809
			// (get) Token: 0x06001BD2 RID: 7122 RVA: 0x00077838 File Offset: 0x00075A38
			// (set) Token: 0x06001BD3 RID: 7123 RVA: 0x00077840 File Offset: 0x00075A40
			public Id id { get; private set; }

			// Token: 0x1700032A RID: 810
			// (get) Token: 0x06001BD4 RID: 7124 RVA: 0x0007784C File Offset: 0x00075A4C
			// (set) Token: 0x06001BD5 RID: 7125 RVA: 0x00077854 File Offset: 0x00075A54
			public int score { get; private set; }
		}

		// Token: 0x0200047A RID: 1146
		public class ScoreReport : EventsEvent.CompetitorRank
		{
			// Token: 0x06001BD6 RID: 7126 RVA: 0x00077860 File Offset: 0x00075A60
			public ScoreReport(Hashtable data = null) : base(data)
			{
				this.AwardedMilestones = new Dictionary<string, EventsEvent.ScoreReport.AwardedBox>();
				this.AwardedRanked = new Dictionary<string, EventsEvent.ScoreReport.AwardedBox>();
				this.Contributions = new List<EventsEvent.CompetitorContribution>();
				this.ExtraData = Dot.EmptyObject;
				this.Parse(data);
			}

			// Token: 0x06001BD7 RID: 7127 RVA: 0x000778A8 File Offset: 0x00075AA8
			protected new void Parse(Hashtable data)
			{
				if (data != null)
				{
					Hashtable hashtable = Dot.Object("am", data, null);
					if (hashtable != null)
					{
						this.AwardedMilestones.Clear();
						foreach (object obj in hashtable.Keys)
						{
							string key = (string)obj;
							EventsEvent.ScoreReport.AwardedBox value = null;
							if ((hashtable[key] as Hashtable).Count > 0)
							{
								value = new EventsEvent.ScoreReport.AwardedBox(hashtable[key] as Hashtable);
							}
							this.AwardedMilestones.Add(key, value);
						}
					}
					Hashtable hashtable2 = Dot.Object("nqm", data, null);
					if (hashtable2 != null)
					{
						foreach (object obj2 in hashtable2.Keys)
						{
							string key2 = (string)obj2;
							EventsEvent.ScoreReport.AwardedBox value2 = new EventsEvent.ScoreReport.AwardedBox(hashtable2[key2] as Hashtable);
							this.AwardedMilestones[key2] = value2;
						}
					}
					Hashtable hashtable3 = Dot.Object("ar", data, null);
					if (hashtable3 != null)
					{
						this.AwardedRanked.Clear();
						foreach (object obj3 in hashtable3.Keys)
						{
							string key3 = (string)obj3;
							EventsEvent.ScoreReport.AwardedBox value3 = null;
							if ((hashtable3[key3] as Hashtable).Count > 0)
							{
								value3 = new EventsEvent.ScoreReport.AwardedBox(hashtable3[key3] as Hashtable);
							}
							this.AwardedRanked.Add(key3, value3);
						}
					}
					Hashtable hashtable4 = Dot.Object("c", data, null);
					if (hashtable4 != null)
					{
						this.Contributions.Clear();
						foreach (object obj4 in hashtable4)
						{
							DictionaryEntry dictionaryEntry = (DictionaryEntry)obj4;
							Id id = new Id(dictionaryEntry.Key);
							int score = (int)((double)dictionaryEntry.Value);
							if (id.Valid)
							{
								this.Contributions.Add(new EventsEvent.CompetitorContribution(id, score));
							}
						}
					}
					this.ExtraData = Dot.Object("ed", data, Dot.EmptyObject);
				}
			}

			// Token: 0x06001BD8 RID: 7128 RVA: 0x00077B98 File Offset: 0x00075D98
			public override void Update(Hashtable data)
			{
				if (data != null)
				{
					base.Parse(data);
					this.Parse(data);
					if (this.OnScoreChanged != null)
					{
						string eventID = Dot.String("eid", data, string.Empty);
						TagMultiplierEvent eventById = Hub.Instance.EventsManager.GetEventById<TagMultiplierEvent>(eventID);
						if (eventById != null)
						{
							int obj = Dot.Integer("ep", data, 0);
							this.OnScoreChanged(eventById, obj);
						}
					}
				}
			}

			// Token: 0x06001BD9 RID: 7129 RVA: 0x00077C08 File Offset: 0x00075E08
			public override string ToString()
			{
				string text = base.ToString();
				string text2 = text;
				text = string.Concat(new object[]
				{
					text2,
					"AwardedMilestones:",
					this.AwardedMilestones.Count,
					"\n"
				});
				if (this.AwardedRanked.Count == 1)
				{
					using (Dictionary<string, EventsEvent.ScoreReport.AwardedBox>.ValueCollection.Enumerator enumerator = this.AwardedRanked.Values.GetEnumerator())
					{
						if (enumerator.MoveNext())
						{
							EventsEvent.ScoreReport.AwardedBox awardedBox = enumerator.Current;
							text2 = text;
							text = string.Concat(new object[]
							{
								text2,
								"AwardedRanked:",
								awardedBox,
								"\n"
							});
						}
					}
				}
				else
				{
					text2 = text;
					text = string.Concat(new object[]
					{
						text2,
						"AwardedRanked:",
						this.AwardedRanked.Count,
						"\n"
					});
				}
				return text;
			}

			// Token: 0x1700032B RID: 811
			// (get) Token: 0x06001BDA RID: 7130 RVA: 0x00077D20 File Offset: 0x00075F20
			public bool Reported
			{
				get
				{
					return base.Joined > 0;
				}
			}

			// Token: 0x1700032C RID: 812
			// (get) Token: 0x06001BDB RID: 7131 RVA: 0x00077D2C File Offset: 0x00075F2C
			// (set) Token: 0x06001BDC RID: 7132 RVA: 0x00077D34 File Offset: 0x00075F34
			public Dictionary<string, EventsEvent.ScoreReport.AwardedBox> AwardedMilestones { get; private set; }

			// Token: 0x1700032D RID: 813
			// (get) Token: 0x06001BDD RID: 7133 RVA: 0x00077D40 File Offset: 0x00075F40
			// (set) Token: 0x06001BDE RID: 7134 RVA: 0x00077D48 File Offset: 0x00075F48
			public Dictionary<string, EventsEvent.ScoreReport.AwardedBox> AwardedRanked { get; private set; }

			// Token: 0x1700032E RID: 814
			// (get) Token: 0x06001BDF RID: 7135 RVA: 0x00077D54 File Offset: 0x00075F54
			// (set) Token: 0x06001BE0 RID: 7136 RVA: 0x00077D5C File Offset: 0x00075F5C
			public List<EventsEvent.CompetitorContribution> Contributions { get; private set; }

			// Token: 0x1700032F RID: 815
			// (get) Token: 0x06001BE1 RID: 7137 RVA: 0x00077D68 File Offset: 0x00075F68
			// (set) Token: 0x06001BE2 RID: 7138 RVA: 0x00077D70 File Offset: 0x00075F70
			public Hashtable ExtraData { get; private set; }

			// Token: 0x0200047B RID: 1147
			public class AwardedBox
			{
				// Token: 0x06001BE3 RID: 7139 RVA: 0x00077D7C File Offset: 0x00075F7C
				public AwardedBox(Hashtable data = null)
				{
					this.Claimed = false;
					this.AlreadyAwarded = false;
					this.NotQualified = false;
					this.BoxID = string.Empty;
					this.Prizes = new List<string>();
					this.ClaimUrl = string.Empty;
					if (data != null)
					{
						this.Claimed = Dot.Bool("c", data, false);
						this.AlreadyAwarded = Dot.Bool("aa", data, false);
						this.NotQualified = Dot.Bool("nq", data, false);
						this.BoxID = Dot.String("b", data, string.Empty);
						ArrayList arrayList = Dot.Array("p", data, null);
						if (arrayList != null)
						{
							foreach (object obj in arrayList)
							{
								string item = (string)obj;
								this.Prizes.Add(item);
							}
						}
						this.ClaimUrl = Dot.String("curl", data, string.Empty);
					}
				}

				// Token: 0x06001BE4 RID: 7140 RVA: 0x00077EA4 File Offset: 0x000760A4
				public override string ToString()
				{
					return string.Format("Box:{0} Prizes:{1} Claimed:{2}", this.BoxID, this.Prizes.Count, this.Claimed);
				}

				// Token: 0x17000330 RID: 816
				// (get) Token: 0x06001BE5 RID: 7141 RVA: 0x00077EDC File Offset: 0x000760DC
				// (set) Token: 0x06001BE6 RID: 7142 RVA: 0x00077EE4 File Offset: 0x000760E4
				public bool Claimed { get; private set; }

				// Token: 0x17000331 RID: 817
				// (get) Token: 0x06001BE7 RID: 7143 RVA: 0x00077EF0 File Offset: 0x000760F0
				// (set) Token: 0x06001BE8 RID: 7144 RVA: 0x00077EF8 File Offset: 0x000760F8
				public bool AlreadyAwarded { get; private set; }

				// Token: 0x17000332 RID: 818
				// (get) Token: 0x06001BE9 RID: 7145 RVA: 0x00077F04 File Offset: 0x00076104
				// (set) Token: 0x06001BEA RID: 7146 RVA: 0x00077F0C File Offset: 0x0007610C
				public bool NotQualified { get; private set; }

				// Token: 0x17000333 RID: 819
				// (get) Token: 0x06001BEB RID: 7147 RVA: 0x00077F18 File Offset: 0x00076118
				// (set) Token: 0x06001BEC RID: 7148 RVA: 0x00077F20 File Offset: 0x00076120
				public string BoxID { get; private set; }

				// Token: 0x17000334 RID: 820
				// (get) Token: 0x06001BED RID: 7149 RVA: 0x00077F2C File Offset: 0x0007612C
				// (set) Token: 0x06001BEE RID: 7150 RVA: 0x00077F34 File Offset: 0x00076134
				public List<string> Prizes { get; private set; }

				// Token: 0x17000335 RID: 821
				// (get) Token: 0x06001BEF RID: 7151 RVA: 0x00077F40 File Offset: 0x00076140
				// (set) Token: 0x06001BF0 RID: 7152 RVA: 0x00077F48 File Offset: 0x00076148
				public string ClaimUrl { get; private set; }
			}
		}

		// Token: 0x0200047C RID: 1148
		public class Messaging
		{
			// Token: 0x06001BF1 RID: 7153 RVA: 0x00077F54 File Offset: 0x00076154
			public Messaging(Hashtable data = null)
			{
				this.CDN = string.Empty;
				this.Name = string.Empty;
				this.ShortDescription = string.Empty;
				this.LongDescription = string.Empty;
				this.Banner = string.Empty;
				this.Data = data;
				if (data != null)
				{
					this.CDN = Dot.String("cdn", data, string.Empty);
					this.Name = Dot.String("name", data, string.Empty);
					this.ShortDescription = Dot.String("short", data, string.Empty);
					this.LongDescription = Dot.String("long", data, string.Empty);
					this.Banner = Dot.String("banner", data, string.Empty);
					if (!string.IsNullOrEmpty(this.Banner))
					{
						this.Banner = Uri.Combine(this.CDN, this.Banner);
					}
				}
			}

			// Token: 0x06001BF2 RID: 7154 RVA: 0x00078040 File Offset: 0x00076240
			public string GetMessageField(string field)
			{
				string result = string.Empty;
				if (this.Data != null)
				{
					result = Dot.String(field, this.Data, string.Empty);
				}
				return result;
			}

			// Token: 0x06001BF3 RID: 7155 RVA: 0x00078074 File Offset: 0x00076274
			public string GetMessageFieldAsImage(string field)
			{
				string result = string.Empty;
				if (!string.IsNullOrEmpty(this.CDN))
				{
					string text = Dot.String(field, this.Data, string.Empty);
					if (!string.IsNullOrEmpty(text))
					{
						result = Uri.Combine(this.CDN, text);
					}
				}
				return result;
			}

			// Token: 0x17000336 RID: 822
			// (get) Token: 0x06001BF4 RID: 7156 RVA: 0x000780C4 File Offset: 0x000762C4
			public bool IsValid
			{
				get
				{
					return !string.IsNullOrEmpty(this.Name) && !string.IsNullOrEmpty(this.LongDescription);
				}
			}

			// Token: 0x06001BF5 RID: 7157 RVA: 0x000780F4 File Offset: 0x000762F4
			public override string ToString()
			{
				return string.Format("Name:{0} Description:{1} Field Count:{2} Banner:{3}", new object[]
				{
					this.Name,
					this.ShortDescription,
					this.Data.Keys.Count,
					this.Banner
				});
			}

			// Token: 0x17000337 RID: 823
			// (get) Token: 0x06001BF6 RID: 7158 RVA: 0x00078144 File Offset: 0x00076344
			// (set) Token: 0x06001BF7 RID: 7159 RVA: 0x0007814C File Offset: 0x0007634C
			public string CDN { get; private set; }

			// Token: 0x17000338 RID: 824
			// (get) Token: 0x06001BF8 RID: 7160 RVA: 0x00078158 File Offset: 0x00076358
			// (set) Token: 0x06001BF9 RID: 7161 RVA: 0x00078160 File Offset: 0x00076360
			public string Name { get; private set; }

			// Token: 0x17000339 RID: 825
			// (get) Token: 0x06001BFA RID: 7162 RVA: 0x0007816C File Offset: 0x0007636C
			// (set) Token: 0x06001BFB RID: 7163 RVA: 0x00078174 File Offset: 0x00076374
			public string ShortDescription { get; private set; }

			// Token: 0x1700033A RID: 826
			// (get) Token: 0x06001BFC RID: 7164 RVA: 0x00078180 File Offset: 0x00076380
			// (set) Token: 0x06001BFD RID: 7165 RVA: 0x00078188 File Offset: 0x00076388
			public string LongDescription { get; private set; }

			// Token: 0x1700033B RID: 827
			// (get) Token: 0x06001BFE RID: 7166 RVA: 0x00078194 File Offset: 0x00076394
			// (set) Token: 0x06001BFF RID: 7167 RVA: 0x0007819C File Offset: 0x0007639C
			public string Banner { get; private set; }

			// Token: 0x1700033C RID: 828
			// (get) Token: 0x06001C00 RID: 7168 RVA: 0x000781A8 File Offset: 0x000763A8
			// (set) Token: 0x06001C01 RID: 7169 RVA: 0x000781B0 File Offset: 0x000763B0
			private Hashtable Data { get; set; }
		}

		// Token: 0x0200047D RID: 1149
		public class MilestoneInfo
		{
			// Token: 0x06001C02 RID: 7170 RVA: 0x000781BC File Offset: 0x000763BC
			public MilestoneInfo(Hashtable data = null)
			{
				this.Group = string.Empty;
				this.Milestones = null;
				if (data != null)
				{
					this.Group = Dot.String("group", data, string.Empty);
					this.Milestones = Dot.List<EventsEvent.MilestoneInfo.Milestone>("items", data, null, false);
				}
				if (this.Milestones == null)
				{
					this.Milestones = new List<EventsEvent.MilestoneInfo.Milestone>();
				}
			}

			// Token: 0x06001C03 RID: 7171 RVA: 0x00078228 File Offset: 0x00076428
			public override string ToString()
			{
				string text = string.Empty;
				string text2 = text;
				text = string.Concat(new object[]
				{
					text2,
					"Group:",
					this.Group,
					" Count:",
					this.Milestones.Count,
					"\n"
				});
				foreach (EventsEvent.MilestoneInfo.Milestone arg in this.Milestones)
				{
					text = text + "\t" + arg;
				}
				return text;
			}

			// Token: 0x06001C04 RID: 7172 RVA: 0x000782E4 File Offset: 0x000764E4
			public void UpdateStatus(Dictionary<string, EventsEvent.ScoreReport.AwardedBox> awards)
			{
				foreach (EventsEvent.MilestoneInfo.Milestone milestone in this.Milestones)
				{
					EventsEvent.ScoreReport.AwardedBox award = null;
					if (awards.TryGetValue(milestone.Id, out award))
					{
						milestone.UpdateStatus(award);
					}
				}
			}

			// Token: 0x1700033D RID: 829
			// (get) Token: 0x06001C05 RID: 7173 RVA: 0x00078360 File Offset: 0x00076560
			// (set) Token: 0x06001C06 RID: 7174 RVA: 0x00078368 File Offset: 0x00076568
			public string Group { get; private set; }

			// Token: 0x1700033E RID: 830
			// (get) Token: 0x06001C07 RID: 7175 RVA: 0x00078374 File Offset: 0x00076574
			// (set) Token: 0x06001C08 RID: 7176 RVA: 0x0007837C File Offset: 0x0007657C
			public List<EventsEvent.MilestoneInfo.Milestone> Milestones { get; private set; }

			// Token: 0x0200047E RID: 1150
			public class Milestone : IComparable, Dot.IDotListItem
			{
				// Token: 0x06001C09 RID: 7177 RVA: 0x00078388 File Offset: 0x00076588
				public Milestone(Hashtable data = null)
				{
					this.Id = string.Empty;
					this.Points = -1;
					this.MinPoints = -1;
					this.Prizes = null;
					this.Status = EventsEvent.MilestoneInfo.Milestone.MilestoneStatus.NotAwarded;
					this.ClaimUrl = string.Empty;
					if (data != null)
					{
						this.Id = Dot.String("pgrid", data, string.Empty);
						this.Points = Dot.Integer("points", data, -1);
						this.MinPoints = Dot.Integer("minContribution", data, 1);
						this.FeaturedPrizes = Dot.List<RedeemerItem>("featured", data, null, false);
						this.Prizes = Dot.List<RedeemerItem>("prizes", data, null, false);
					}
					if (this.FeaturedPrizes == null)
					{
						this.FeaturedPrizes = new List<RedeemerItem>();
					}
					if (this.Prizes == null)
					{
						this.Prizes = new List<RedeemerItem>();
					}
				}

				// Token: 0x1700033F RID: 831
				// (get) Token: 0x06001C0A RID: 7178 RVA: 0x00078460 File Offset: 0x00076660
				public bool IsValid
				{
					get
					{
						return !string.IsNullOrEmpty(this.Id) && this.Points > 0 && this.Prizes.Count > 0;
					}
				}

				// Token: 0x06001C0B RID: 7179 RVA: 0x0007849C File Offset: 0x0007669C
				public override string ToString()
				{
					string text = string.Empty;
					string text2 = text;
					text = string.Concat(new object[]
					{
						text2,
						"Status:",
						this.Status,
						" Points:",
						this.Points,
						"-> Prizes-["
					});
					foreach (RedeemerItem arg in this.Prizes)
					{
						text = text + arg + ",";
					}
					text += "] Featured-[";
					foreach (RedeemerItem arg2 in this.FeaturedPrizes)
					{
						text = text + arg2 + ",";
					}
					text += "]";
					return text;
				}

				// Token: 0x06001C0C RID: 7180 RVA: 0x000785CC File Offset: 0x000767CC
				public void UpdateStatus(EventsEvent.ScoreReport.AwardedBox award)
				{
					if (award == null)
					{
						this.Status = EventsEvent.MilestoneInfo.Milestone.MilestoneStatus.NotAwarded;
					}
					else if (award.NotQualified)
					{
						this.Status = EventsEvent.MilestoneInfo.Milestone.MilestoneStatus.NotQualified;
					}
					else if (award.Claimed)
					{
						this.Status = EventsEvent.MilestoneInfo.Milestone.MilestoneStatus.Claimed;
					}
					else
					{
						this.Status = EventsEvent.MilestoneInfo.Milestone.MilestoneStatus.Awarded;
						this.ClaimUrl = award.ClaimUrl;
					}
				}

				// Token: 0x17000340 RID: 832
				// (get) Token: 0x06001C0D RID: 7181 RVA: 0x0007862C File Offset: 0x0007682C
				// (set) Token: 0x06001C0E RID: 7182 RVA: 0x00078634 File Offset: 0x00076834
				public string Id { get; private set; }

				// Token: 0x17000341 RID: 833
				// (get) Token: 0x06001C0F RID: 7183 RVA: 0x00078640 File Offset: 0x00076840
				// (set) Token: 0x06001C10 RID: 7184 RVA: 0x00078648 File Offset: 0x00076848
				public int Points { get; private set; }

				// Token: 0x17000342 RID: 834
				// (get) Token: 0x06001C11 RID: 7185 RVA: 0x00078654 File Offset: 0x00076854
				// (set) Token: 0x06001C12 RID: 7186 RVA: 0x0007865C File Offset: 0x0007685C
				public int MinPoints { get; private set; }

				// Token: 0x17000343 RID: 835
				// (get) Token: 0x06001C13 RID: 7187 RVA: 0x00078668 File Offset: 0x00076868
				// (set) Token: 0x06001C14 RID: 7188 RVA: 0x00078670 File Offset: 0x00076870
				public List<RedeemerItem> FeaturedPrizes { get; private set; }

				// Token: 0x17000344 RID: 836
				// (get) Token: 0x06001C15 RID: 7189 RVA: 0x0007867C File Offset: 0x0007687C
				// (set) Token: 0x06001C16 RID: 7190 RVA: 0x00078684 File Offset: 0x00076884
				public List<RedeemerItem> Prizes { get; private set; }

				// Token: 0x17000345 RID: 837
				// (get) Token: 0x06001C17 RID: 7191 RVA: 0x00078690 File Offset: 0x00076890
				// (set) Token: 0x06001C18 RID: 7192 RVA: 0x00078698 File Offset: 0x00076898
				public EventsEvent.MilestoneInfo.Milestone.MilestoneStatus Status { get; private set; }

				// Token: 0x17000346 RID: 838
				// (get) Token: 0x06001C19 RID: 7193 RVA: 0x000786A4 File Offset: 0x000768A4
				// (set) Token: 0x06001C1A RID: 7194 RVA: 0x000786AC File Offset: 0x000768AC
				public string ClaimUrl { get; private set; }

				// Token: 0x06001C1B RID: 7195 RVA: 0x000786B8 File Offset: 0x000768B8
				public int CompareTo(object obj)
				{
					EventsEvent.MilestoneInfo.Milestone milestone = obj as EventsEvent.MilestoneInfo.Milestone;
					if (milestone == null)
					{
						return -1;
					}
					return this.Points.CompareTo(milestone.Points);
				}

				// Token: 0x0200047F RID: 1151
				public enum MilestoneStatus
				{
					// Token: 0x040012EF RID: 4847
					NotAwarded,
					// Token: 0x040012F0 RID: 4848
					Awarded,
					// Token: 0x040012F1 RID: 4849
					Claimed,
					// Token: 0x040012F2 RID: 4850
					NotQualified
				}
			}
		}

		// Token: 0x02000480 RID: 1152
		public class RankedRangesInfo
		{
			// Token: 0x06001C1C RID: 7196 RVA: 0x000786EC File Offset: 0x000768EC
			public RankedRangesInfo(Hashtable data = null)
			{
				this.Group = string.Empty;
				this.RankedRanges = null;
				if (data != null)
				{
					this.Group = Dot.String("group", data, string.Empty);
					this.MinScore = Dot.Integer("minScore", data, 0);
					this.RankedRanges = Dot.List<EventsEvent.RankedRangesInfo.RankedRange>("items", data, null, false);
				}
				if (this.RankedRanges == null)
				{
					this.RankedRanges = new List<EventsEvent.RankedRangesInfo.RankedRange>();
				}
			}

			// Token: 0x06001C1D RID: 7197 RVA: 0x00078768 File Offset: 0x00076968
			public override string ToString()
			{
				string text = string.Empty;
				string text2 = text;
				text = string.Concat(new object[]
				{
					text2,
					"Group:",
					this.Group,
					" Count:",
					this.RankedRanges.Count,
					"\n"
				});
				foreach (EventsEvent.RankedRangesInfo.RankedRange arg in this.RankedRanges)
				{
					text = text + "\t" + arg;
				}
				return text;
			}

			// Token: 0x06001C1E RID: 7198 RVA: 0x00078824 File Offset: 0x00076A24
			public void UpdateStatus(Dictionary<string, EventsEvent.ScoreReport.AwardedBox> awards)
			{
				foreach (EventsEvent.RankedRangesInfo.RankedRange rankedRange in this.RankedRanges)
				{
					EventsEvent.ScoreReport.AwardedBox award = null;
					if (awards.TryGetValue(rankedRange.Id, out award))
					{
						rankedRange.UpdateStatus(award);
					}
				}
			}

			// Token: 0x17000347 RID: 839
			// (get) Token: 0x06001C1F RID: 7199 RVA: 0x000788A0 File Offset: 0x00076AA0
			// (set) Token: 0x06001C20 RID: 7200 RVA: 0x000788A8 File Offset: 0x00076AA8
			public string Group { get; private set; }

			// Token: 0x17000348 RID: 840
			// (get) Token: 0x06001C21 RID: 7201 RVA: 0x000788B4 File Offset: 0x00076AB4
			// (set) Token: 0x06001C22 RID: 7202 RVA: 0x000788BC File Offset: 0x00076ABC
			public int MinScore { get; private set; }

			// Token: 0x17000349 RID: 841
			// (get) Token: 0x06001C23 RID: 7203 RVA: 0x000788C8 File Offset: 0x00076AC8
			// (set) Token: 0x06001C24 RID: 7204 RVA: 0x000788D0 File Offset: 0x00076AD0
			public List<EventsEvent.RankedRangesInfo.RankedRange> RankedRanges { get; private set; }

			// Token: 0x02000481 RID: 1153
			public class RankedRange : Dot.IDotListItem
			{
				// Token: 0x06001C25 RID: 7205 RVA: 0x000788DC File Offset: 0x00076ADC
				public RankedRange(Hashtable data = null)
				{
					this.Id = string.Empty;
					this.Type = "f";
					this.Min = -1;
					this.Max = -1;
					this.Prizes = null;
					this.AlliancePrizes = null;
					this.ClaimUrl = string.Empty;
					if (data != null)
					{
						this.Id = Dot.String("pgrid", data, string.Empty);
						this.Type = Dot.String("type", data, this.Type);
						this.Min = Dot.Integer("min", data, -1);
						this.Max = Dot.Integer("max", data, -1);
						this.FeaturedPrizes = Dot.List<RedeemerItem>("featured", data, null, false);
						this.Prizes = Dot.List<RedeemerItem>("prizes", data, null, false);
						this.AlliancePrizes = Dot.List<RedeemerItem>("alliancePrizes", data, null, false);
					}
					if (this.FeaturedPrizes == null)
					{
						this.FeaturedPrizes = new List<RedeemerItem>();
					}
					if (this.Prizes == null)
					{
						this.Prizes = new List<RedeemerItem>();
					}
					if (this.AlliancePrizes == null)
					{
						this.AlliancePrizes = new List<RedeemerItem>();
					}
				}

				// Token: 0x1700034A RID: 842
				// (get) Token: 0x06001C26 RID: 7206 RVA: 0x00078A00 File Offset: 0x00076C00
				public bool IsValid
				{
					get
					{
						return !string.IsNullOrEmpty(this.Id) && this.Min > 0 && this.Max > 0 && this.Max >= this.Min && (this.Prizes.Count > 0 || this.AlliancePrizes.Count > 0);
					}
				}

				// Token: 0x06001C27 RID: 7207 RVA: 0x00078A6C File Offset: 0x00076C6C
				public override string ToString()
				{
					string text = string.Empty;
					string text2 = text;
					text = string.Concat(new object[]
					{
						text2,
						"Status:",
						this.Status,
						" Min:",
						this.Min,
						"Max:",
						this.Max,
						"-> Prizes-["
					});
					foreach (RedeemerItem arg in this.Prizes)
					{
						text = text + arg + ",";
					}
					text += "] Featured-[";
					foreach (RedeemerItem arg2 in this.FeaturedPrizes)
					{
						text = text + arg2 + ",";
					}
					text += "]";
					return text;
				}

				// Token: 0x06001C28 RID: 7208 RVA: 0x00078BB4 File Offset: 0x00076DB4
				public void UpdateStatus(EventsEvent.ScoreReport.AwardedBox award)
				{
					if (award == null)
					{
						this.Status = EventsEvent.RankedRangesInfo.RankedRange.RankedRangeStatus.NotAwarded;
					}
					else if (award.Claimed)
					{
						this.Status = EventsEvent.RankedRangesInfo.RankedRange.RankedRangeStatus.Claimed;
					}
					else
					{
						this.Status = EventsEvent.RankedRangesInfo.RankedRange.RankedRangeStatus.Awarded;
						this.ClaimUrl = award.ClaimUrl;
					}
				}

				// Token: 0x1700034B RID: 843
				// (get) Token: 0x06001C29 RID: 7209 RVA: 0x00078C00 File Offset: 0x00076E00
				// (set) Token: 0x06001C2A RID: 7210 RVA: 0x00078C08 File Offset: 0x00076E08
				public string Id { get; private set; }

				// Token: 0x1700034C RID: 844
				// (get) Token: 0x06001C2B RID: 7211 RVA: 0x00078C14 File Offset: 0x00076E14
				// (set) Token: 0x06001C2C RID: 7212 RVA: 0x00078C1C File Offset: 0x00076E1C
				public string Type { get; private set; }

				// Token: 0x1700034D RID: 845
				// (get) Token: 0x06001C2D RID: 7213 RVA: 0x00078C28 File Offset: 0x00076E28
				// (set) Token: 0x06001C2E RID: 7214 RVA: 0x00078C30 File Offset: 0x00076E30
				public int Min { get; private set; }

				// Token: 0x1700034E RID: 846
				// (get) Token: 0x06001C2F RID: 7215 RVA: 0x00078C3C File Offset: 0x00076E3C
				// (set) Token: 0x06001C30 RID: 7216 RVA: 0x00078C44 File Offset: 0x00076E44
				public int Max { get; private set; }

				// Token: 0x1700034F RID: 847
				// (get) Token: 0x06001C31 RID: 7217 RVA: 0x00078C50 File Offset: 0x00076E50
				// (set) Token: 0x06001C32 RID: 7218 RVA: 0x00078C58 File Offset: 0x00076E58
				public List<RedeemerItem> FeaturedPrizes { get; private set; }

				// Token: 0x17000350 RID: 848
				// (get) Token: 0x06001C33 RID: 7219 RVA: 0x00078C64 File Offset: 0x00076E64
				// (set) Token: 0x06001C34 RID: 7220 RVA: 0x00078C6C File Offset: 0x00076E6C
				public List<RedeemerItem> Prizes { get; private set; }

				// Token: 0x17000351 RID: 849
				// (get) Token: 0x06001C35 RID: 7221 RVA: 0x00078C78 File Offset: 0x00076E78
				// (set) Token: 0x06001C36 RID: 7222 RVA: 0x00078C80 File Offset: 0x00076E80
				public List<RedeemerItem> AlliancePrizes { get; private set; }

				// Token: 0x17000352 RID: 850
				// (get) Token: 0x06001C37 RID: 7223 RVA: 0x00078C8C File Offset: 0x00076E8C
				// (set) Token: 0x06001C38 RID: 7224 RVA: 0x00078C94 File Offset: 0x00076E94
				public EventsEvent.RankedRangesInfo.RankedRange.RankedRangeStatus Status { get; private set; }

				// Token: 0x17000353 RID: 851
				// (get) Token: 0x06001C39 RID: 7225 RVA: 0x00078CA0 File Offset: 0x00076EA0
				// (set) Token: 0x06001C3A RID: 7226 RVA: 0x00078CA8 File Offset: 0x00076EA8
				public string ClaimUrl { get; private set; }

				// Token: 0x02000482 RID: 1154
				public enum RankedRangeStatus
				{
					// Token: 0x04001300 RID: 4864
					NotAwarded,
					// Token: 0x04001301 RID: 4865
					Awarded,
					// Token: 0x04001302 RID: 4866
					Claimed
				}
			}
		}

		// Token: 0x02000483 RID: 1155
		public class CompetitorRank : Dot.IDotListItem
		{
			// Token: 0x06001C3B RID: 7227 RVA: 0x00078CB4 File Offset: 0x00076EB4
			public CompetitorRank(Hashtable data = null)
			{
				this.Source = data;
				this.UserID = EB.Sparx.Id.Null;
				this.Name = string.Empty;
				this.Score = 0;
				this.Rank = -1;
				this.BonusPool = 0;
				this.Joined = -1;
				this.LastUpdated = -1;
				this.Tag = string.Empty;
				this.Parse(data);
			}

			// Token: 0x06001C3C RID: 7228 RVA: 0x00078D1C File Offset: 0x00076F1C
			protected void Parse(Hashtable data)
			{
				if (data != null)
				{
					this.UserID = new Id(Dot.Find("_id", data));
					if (this.UserID == EB.Sparx.Id.Null)
					{
						this.UserID = new Id(Dot.Find("id", data));
					}
					this.Name = Dot.String("n", data, string.Empty);
					this.Rank = Dot.Integer("r", data, this.Rank);
					this.BonusPool = Dot.Integer("xp", data, this.BonusPool);
					this.Joined = Dot.Integer("j", data, this.Joined);
					this.LastUpdated = Dot.Integer("u", data, this.LastUpdated);
					this.FacebookID = Dot.String("fbid", data, this.FacebookID);
					this.Tag = Dot.String("tag", data, this.Tag);
					int val = Dot.Integer("s", data, this.Score);
					this.Score = Math.Max(this.Score, val);
				}
			}

			// Token: 0x06001C3D RID: 7229 RVA: 0x00078E34 File Offset: 0x00077034
			public virtual void Update(Hashtable data)
			{
				if (data != null)
				{
					this.Parse(data);
				}
			}

			// Token: 0x17000354 RID: 852
			// (get) Token: 0x06001C3E RID: 7230 RVA: 0x00078E44 File Offset: 0x00077044
			public bool IsValid
			{
				get
				{
					return this.Source != null && this.UserID != EB.Sparx.Id.Null && !string.IsNullOrEmpty(this.Name) && this.Score >= 0 && this.Rank > 0;
				}
			}

			// Token: 0x17000355 RID: 853
			// (get) Token: 0x06001C3F RID: 7231 RVA: 0x00078E9C File Offset: 0x0007709C
			public bool IsLocalPlayer
			{
				get
				{
					return Hub.Instance.LoginManager.LocalUserId == this.UserID;
				}
			}

			// Token: 0x17000356 RID: 854
			// (get) Token: 0x06001C40 RID: 7232 RVA: 0x00078EC4 File Offset: 0x000770C4
			public bool IsLocalAlliance
			{
				get
				{
					return Hub.Instance.AlliancesManager.DB.currentAlliance != null && Hub.Instance.AlliancesManager.DB.currentAlliance.aid == this.UserID;
				}
			}

			// Token: 0x06001C41 RID: 7233 RVA: 0x00078F10 File Offset: 0x00077110
			public override string ToString()
			{
				string text = string.Empty;
				string text2 = text;
				text = string.Concat(new object[]
				{
					text2,
					"UserID:",
					this.UserID,
					"\n"
				});
				text = text + "Name:" + this.Name + "\n";
				text2 = text;
				text = string.Concat(new object[]
				{
					text2,
					"Score:",
					this.Score,
					"\n"
				});
				text2 = text;
				text = string.Concat(new object[]
				{
					text2,
					"Rank:",
					this.Rank,
					"\n"
				});
				text2 = text;
				text = string.Concat(new object[]
				{
					text2,
					"BonusPool:",
					this.BonusPool,
					"\n"
				});
				text2 = text;
				text = string.Concat(new object[]
				{
					text2,
					"Joined:",
					this.Joined,
					"\n"
				});
				text2 = text;
				text = string.Concat(new object[]
				{
					text2,
					"LastUpdated:",
					this.LastUpdated,
					"\n"
				});
				text = text + "FacebookID:" + this.FacebookID + "\n";
				return text + "Tag:" + this.Tag + "\n";
			}

			// Token: 0x17000357 RID: 855
			// (get) Token: 0x06001C42 RID: 7234 RVA: 0x00079084 File Offset: 0x00077284
			// (set) Token: 0x06001C43 RID: 7235 RVA: 0x0007908C File Offset: 0x0007728C
			public Id UserID { get; private set; }

			// Token: 0x17000358 RID: 856
			// (get) Token: 0x06001C44 RID: 7236 RVA: 0x00079098 File Offset: 0x00077298
			// (set) Token: 0x06001C45 RID: 7237 RVA: 0x000790A0 File Offset: 0x000772A0
			public string Name { get; private set; }

			// Token: 0x17000359 RID: 857
			// (get) Token: 0x06001C46 RID: 7238 RVA: 0x000790AC File Offset: 0x000772AC
			// (set) Token: 0x06001C47 RID: 7239 RVA: 0x000790B4 File Offset: 0x000772B4
			public int Score { get; private set; }

			// Token: 0x1700035A RID: 858
			// (get) Token: 0x06001C48 RID: 7240 RVA: 0x000790C0 File Offset: 0x000772C0
			// (set) Token: 0x06001C49 RID: 7241 RVA: 0x000790C8 File Offset: 0x000772C8
			public int Rank { get; set; }

			// Token: 0x1700035B RID: 859
			// (get) Token: 0x06001C4A RID: 7242 RVA: 0x000790D4 File Offset: 0x000772D4
			// (set) Token: 0x06001C4B RID: 7243 RVA: 0x000790DC File Offset: 0x000772DC
			public int BonusPool { get; private set; }

			// Token: 0x1700035C RID: 860
			// (get) Token: 0x06001C4C RID: 7244 RVA: 0x000790E8 File Offset: 0x000772E8
			// (set) Token: 0x06001C4D RID: 7245 RVA: 0x000790F0 File Offset: 0x000772F0
			public int Joined { get; private set; }

			// Token: 0x1700035D RID: 861
			// (get) Token: 0x06001C4E RID: 7246 RVA: 0x000790FC File Offset: 0x000772FC
			// (set) Token: 0x06001C4F RID: 7247 RVA: 0x00079104 File Offset: 0x00077304
			public int LastUpdated { get; private set; }

			// Token: 0x1700035E RID: 862
			// (get) Token: 0x06001C50 RID: 7248 RVA: 0x00079110 File Offset: 0x00077310
			// (set) Token: 0x06001C51 RID: 7249 RVA: 0x00079118 File Offset: 0x00077318
			public string FacebookID { get; private set; }

			// Token: 0x1700035F RID: 863
			// (get) Token: 0x06001C52 RID: 7250 RVA: 0x00079124 File Offset: 0x00077324
			// (set) Token: 0x06001C53 RID: 7251 RVA: 0x0007912C File Offset: 0x0007732C
			public string Tag { get; private set; }

			// Token: 0x17000360 RID: 864
			// (get) Token: 0x06001C54 RID: 7252 RVA: 0x00079138 File Offset: 0x00077338
			// (set) Token: 0x06001C55 RID: 7253 RVA: 0x00079140 File Offset: 0x00077340
			public Hashtable Source { get; private set; }

			// Token: 0x04001303 RID: 4867
			public Action<EventsEvent, int> OnScoreChanged;
		}
	}
}
