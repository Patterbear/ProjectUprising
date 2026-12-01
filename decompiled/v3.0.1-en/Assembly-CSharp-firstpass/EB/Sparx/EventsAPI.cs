using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000484 RID: 1156
	public class EventsAPI
	{
		// Token: 0x06001C56 RID: 7254 RVA: 0x0007914C File Offset: 0x0007734C
		public EventsAPI(EventsConfig config, EndPoint endpoint)
		{
			this.EndPoint = endpoint;
		}

		// Token: 0x06001C57 RID: 7255 RVA: 0x0007915C File Offset: 0x0007735C
		public void GetLeaderboardData(string eid, int rank, EventsManager.Direction direction, Action<string, Hashtable> cb)
		{
			Request request = this.EndPoint.Get("/events/get-leaderboard-page");
			request.AddData("api", 3);
			request.AddData("eid", eid);
			request.AddData("rank", rank);
			request.AddData("dir", direction.ToString());
			this.EndPoint.Service(request, delegate(Response response)
			{
				if (response.sucessful)
				{
					cb(null, response.hashtable);
				}
				else
				{
					cb(response.localizedError, null);
				}
			});
		}

		// Token: 0x06001C58 RID: 7256 RVA: 0x000791E8 File Offset: 0x000773E8
		public void Refresh(string checkHash, Action<string, List<EventsEvent>, string> cb)
		{
			Request request = this.EndPoint.Get("/events/refresh");
			request.AddData("api", 3);
			request.AddData("hash", checkHash);
			this.EndPoint.Service(request, delegate(Response response)
			{
				if (response.sucessful)
				{
					this.OnEventsData(response.hashtable, delegate(string err, List<EventsEvent> events, string updatedCheck)
					{
						cb(err, events, updatedCheck);
					});
				}
				else
				{
					List<EventsEvent> obj = new List<EventsEvent>();
					cb(response.localizedError, obj, checkHash);
				}
			});
		}

		// Token: 0x06001C59 RID: 7257 RVA: 0x0007925C File Offset: 0x0007745C
		public void ClaimAward(string awardUrl, Action<string, bool> cb)
		{
			Request request = this.EndPoint.Post(awardUrl);
			request.AddData("api", 3);
			this.EndPoint.Service(request, delegate(Response response)
			{
				if (response.sucessful)
				{
					cb(null, true);
				}
				else
				{
					cb(response.localizedError, false);
				}
			});
		}

		// Token: 0x06001C5A RID: 7258 RVA: 0x000792B0 File Offset: 0x000774B0
		public void OnEventsData(Hashtable data, Action<string, List<EventsEvent>, string> cb)
		{
			string obj = null;
			List<EventsEvent> list = new List<EventsEvent>();
			string empty = string.Empty;
			string text = Dot.String("check", data, null);
			if (text != null && text != empty)
			{
				ArrayList arrayList = Dot.Array("events.events", data, null);
				if (arrayList == null)
				{
					arrayList = Dot.Array("events", data, new ArrayList());
				}
				foreach (object obj2 in arrayList)
				{
					Hashtable eventData = (Hashtable)obj2;
					EventsEvent eventsEvent = EventsEvent.CreateEvent(eventData);
					if (eventsEvent != null)
					{
						list.Add(eventsEvent);
						if (!string.IsNullOrEmpty(eventsEvent.Description.CDN) && !string.IsNullOrEmpty(eventsEvent.Description.Banner))
						{
							Cache.Precache(eventsEvent.Description.Banner);
						}
					}
				}
			}
			if (cb != null)
			{
				cb(obj, list, text);
			}
		}

		// Token: 0x0400130E RID: 4878
		public const int EventsAPIVersion = 3;

		// Token: 0x0400130F RID: 4879
		private EndPoint EndPoint;
	}
}
