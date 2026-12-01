using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200051D RID: 1309
	public class EventsManager : AutoRefreshingManager
	{
		// Token: 0x06002234 RID: 8756 RVA: 0x0008BBFC File Offset: 0x00089DFC
		public EventsManager() : base("events", 3)
		{
		}

		// Token: 0x06002235 RID: 8757 RVA: 0x0008BC2C File Offset: 0x00089E2C
		public override void Connect()
		{
			Hashtable hashtable = Dot.Object(this.Name + "." + this.Name, base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				base.Connect();
			}
			else
			{
				Hashtable hashtable2 = Dot.Object(this.Name, base.Hub.LoginManager.LoginData, null);
				if (hashtable2 != null)
				{
					this.OnData(hashtable2, delegate(bool success)
					{
						base.TriggerDataChanged();
					});
				}
				else
				{
					this.Refresh(delegate(bool updated)
					{
					});
				}
			}
		}

		// Token: 0x06002236 RID: 8758 RVA: 0x0008BCD8 File Offset: 0x00089ED8
		public override void Update()
		{
			for (int i = 0; i < this.Events.Count; i++)
			{
				bool flag = this.Events[i].Update();
				if (flag && this.OnEventUpdated != null)
				{
					this.OnEventUpdated(this.Events[i]);
				}
			}
		}

		// Token: 0x06002237 RID: 8759 RVA: 0x0008BD3C File Offset: 0x00089F3C
		public List<T> GetEvents<T>(EventsEvent.EventState type) where T : EventsEvent
		{
			List<T> list = new List<T>();
			foreach (EventsEvent eventsEvent in this.Events)
			{
				T t = eventsEvent as T;
				if (t != null && eventsEvent.State == type)
				{
					list.Add(t);
				}
			}
			return list;
		}

		// Token: 0x06002238 RID: 8760 RVA: 0x0008BDCC File Offset: 0x00089FCC
		public T GetEventById<T>(string eventID) where T : EventsEvent
		{
			foreach (EventsEvent eventsEvent in this.Events)
			{
				T t = eventsEvent as T;
				if (t != null && eventsEvent.Id == eventID)
				{
					return t;
				}
			}
			return (T)((object)null);
		}

		// Token: 0x06002239 RID: 8761 RVA: 0x0008BE64 File Offset: 0x0008A064
		public List<T> GetAllEvents<T>() where T : EventsEvent
		{
			List<T> list = new List<T>();
			foreach (EventsEvent eventsEvent in this.Events)
			{
				T t = eventsEvent as T;
				if (t != null)
				{
					list.Add(t);
				}
			}
			return list;
		}

		// Token: 0x0600223A RID: 8762 RVA: 0x0008BEE8 File Offset: 0x0008A0E8
		public void ClaimMilestone(EventsEvent.MilestoneInfo.Milestone milestone, Action<bool> cb)
		{
			if (milestone != null && !string.IsNullOrEmpty(milestone.ClaimUrl))
			{
				this.Api.ClaimAward(milestone.ClaimUrl, delegate(string err, bool success)
				{
					if (!string.IsNullOrEmpty(err))
					{
						Debug.LogError("Problem claiming {0}->{1}", new object[]
						{
							milestone,
							err
						});
					}
					cb(success);
				});
			}
		}

		// Token: 0x0600223B RID: 8763 RVA: 0x0008BF4C File Offset: 0x0008A14C
		public void ClaimRanked(EventsEvent.RankedRangesInfo.RankedRange ranked, Action<bool> cb)
		{
			if (ranked != null && !string.IsNullOrEmpty(ranked.ClaimUrl))
			{
				this.Api.ClaimAward(ranked.ClaimUrl, delegate(string err, bool success)
				{
					if (!string.IsNullOrEmpty(err))
					{
						Debug.LogError("Problem claiming {0}->{1}", new object[]
						{
							ranked,
							err
						});
					}
					cb(success);
				});
			}
		}

		// Token: 0x0600223C RID: 8764 RVA: 0x0008BFB0 File Offset: 0x0008A1B0
		public void Refresh(Action<bool> cb)
		{
			this.Api.Refresh(base.CheckHash, delegate(string err, List<EventsEvent> events, string updatedCheckHash)
			{
				if (!string.IsNullOrEmpty(err))
				{
					Debug.LogError("EventsManager.Refresh failed: " + err, new object[0]);
					cb(false);
				}
				else
				{
					if (this.CheckHash == updatedCheckHash)
					{
						cb(false);
					}
					else
					{
						Debug.Log(string.Concat(new string[]
						{
							"EventsManager.Refresh: CheckHash: ",
							this.CheckHash,
							" updatedCheckHash: ",
							updatedCheckHash,
							" Events: ",
							(this.Events == null) ? "null" : this.Events.Count.ToString(),
							" events: ",
							(events == null) ? "null" : events.Count.ToString()
						}), new object[0]);
						this.Events = events;
						this.CheckHash = updatedCheckHash;
						cb(true);
					}
					this.State = SubSystemState.Connected;
				}
			});
		}

		// Token: 0x0600223D RID: 8765 RVA: 0x0008BFF0 File Offset: 0x0008A1F0
		public void OnReport(Hashtable data, Action<EventsEvent> cb)
		{
			EventsEvent eventsEvent = null;
			string eid = Dot.String("eid", data, string.Empty);
			if (!string.IsNullOrEmpty(eid))
			{
				eventsEvent = this.Events.Find((EventsEvent candidate) => candidate.Id == eid);
				if (eventsEvent != null)
				{
					string name = Dot.String("e", data, string.Empty);
					EventsEvent subEventByName = eventsEvent.GetSubEventByName<EventsEvent>(name);
					if (subEventByName != null)
					{
						subEventByName.UpdateReport(data);
					}
					else
					{
						eventsEvent.UpdateReport(data);
					}
				}
			}
			if (this.OnEventReport != null)
			{
				this.OnEventReport();
			}
			cb(eventsEvent);
		}

		// Token: 0x0600223E RID: 8766 RVA: 0x0008C098 File Offset: 0x0008A298
		public void GetLeaderboardData(string eid, int rank, EventsManager.Direction direction, Action<string, EventsEvent> cb)
		{
			this.Api.GetLeaderboardData(eid, rank, direction, delegate(string err, Hashtable leaderboardData)
			{
				if (!string.IsNullOrEmpty(err))
				{
					cb(err, null);
				}
				else
				{
					EventsEvent eventsEvent = this.Events.Find((EventsEvent candidate) => candidate.Id == eid);
					if (eventsEvent != null)
					{
						eventsEvent.UpdateLeaderboardPage(leaderboardData);
					}
					cb(null, eventsEvent);
				}
			});
		}

		// Token: 0x0600223F RID: 8767 RVA: 0x0008C0E0 File Offset: 0x0008A2E0
		public override void Initialize(Config config)
		{
			this.Config = config.EventsConfig;
			this.Api = new EventsAPI(this.Config, base.Hub.ApiEndPoint);
		}

		// Token: 0x06002240 RID: 8768 RVA: 0x0008C118 File Offset: 0x0008A318
		public EventsConfig GetConfig()
		{
			return this.Config;
		}

		// Token: 0x06002241 RID: 8769 RVA: 0x0008C120 File Offset: 0x0008A320
		private bool RefreshLeaderboardOfAllEvents()
		{
			bool result = true;
			foreach (EventsEvent eventsEvent in this.Events)
			{
				if (eventsEvent != null)
				{
					if (string.IsNullOrEmpty(eventsEvent.LeaderboardURL))
					{
						result = false;
					}
					else
					{
						Debug.Log("eventObj.LeaderboardURL: " + eventsEvent.LeaderboardURL, new object[0]);
						eventsEvent.RefreshLeaderboardData();
					}
				}
			}
			return result;
		}

		// Token: 0x06002242 RID: 8770 RVA: 0x0008C1C8 File Offset: 0x0008A3C8
		public override void OnData(Hashtable data, Action<bool> cb)
		{
			this.Api.OnEventsData(data, delegate(string err, List<EventsEvent> events, string updatedCheckHash)
			{
				if (!string.IsNullOrEmpty(err))
				{
					Debug.LogError("AutoRefresh of EventsManager failed!  Error: " + err, new object[0]);
					cb(false);
				}
				else
				{
					if (this.CheckHash == updatedCheckHash)
					{
						cb(false);
					}
					else
					{
						Debug.Log(string.Concat(new string[]
						{
							"EventsManager.OnData: CheckHash: ",
							this.CheckHash,
							" updatedCheckHash: ",
							updatedCheckHash,
							" Events: ",
							(this.Events == null) ? "null" : this.Events.Count.ToString(),
							" events: ",
							(events == null) ? "null" : events.Count.ToString()
						}), new object[0]);
						this.Events = events;
						this.CheckHash = updatedCheckHash;
						this.RefreshLeaderboardOfAllEvents();
						cb(true);
					}
					this.State = SubSystemState.Connected;
				}
			});
		}

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x06002243 RID: 8771 RVA: 0x0008C204 File Offset: 0x0008A404
		public override bool IsRefreshAllowed
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06002244 RID: 8772 RVA: 0x0008C208 File Offset: 0x0008A408
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			if (text != null)
			{
				if (EventsManager.<>f__switch$mapD == null)
				{
					EventsManager.<>f__switch$mapD = new Dictionary<string, int>(2)
					{
						{
							"report",
							0
						},
						{
							"refresh",
							1
						}
					};
				}
				int num;
				if (EventsManager.<>f__switch$mapD.TryGetValue(text, out num))
				{
					if (num != 0)
					{
						if (num == 1)
						{
							this.Refresh(delegate(bool updated)
							{
							});
						}
					}
					else
					{
						Hashtable data = payload as Hashtable;
						this.OnReport(data, delegate(EventsEvent evt)
						{
							if (evt != null)
							{
								Debug.Log("Updating {0}", new object[]
								{
									evt.ServerName
								});
							}
							base.CheckHash += "R";
						});
					}
				}
			}
		}

		// Token: 0x040015A7 RID: 5543
		public Action OnEventReport;

		// Token: 0x040015A8 RID: 5544
		private EventsConfig Config = new EventsConfig();

		// Token: 0x040015A9 RID: 5545
		private EventsAPI Api;

		// Token: 0x040015AA RID: 5546
		private List<EventsEvent> Events = new List<EventsEvent>();

		// Token: 0x040015AB RID: 5547
		public EventsManager.EventUpdatedEventDel OnEventUpdated;

		// Token: 0x0200051E RID: 1310
		public enum Direction
		{
			// Token: 0x040015B0 RID: 5552
			prev,
			// Token: 0x040015B1 RID: 5553
			middle,
			// Token: 0x040015B2 RID: 5554
			next
		}

		// Token: 0x02000927 RID: 2343
		// (Invoke) Token: 0x06003C6D RID: 15469
		public delegate void EventUpdatedEventDel(EventsEvent evt);
	}
}
