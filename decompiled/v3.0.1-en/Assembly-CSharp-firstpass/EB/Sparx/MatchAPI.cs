using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020004AC RID: 1196
	public class MatchAPI
	{
		// Token: 0x06001DE5 RID: 7653 RVA: 0x0007E350 File Offset: 0x0007C550
		public MatchAPI(EndPoint endpoint)
		{
			this._endPoint = endpoint;
		}

		// Token: 0x06001DE6 RID: 7654 RVA: 0x0007E368 File Offset: 0x0007C568
		private void AddData(Request request)
		{
			request.AddData("api", this.APIVersion);
		}

		// Token: 0x06001DE7 RID: 7655 RVA: 0x0007E380 File Offset: 0x0007C580
		private Request Get(string path)
		{
			Request request = this._endPoint.Get(path);
			this.AddData(request);
			return request;
		}

		// Token: 0x06001DE8 RID: 7656 RVA: 0x0007E3A4 File Offset: 0x0007C5A4
		private Request Post(string path)
		{
			Request request = this._endPoint.Post(path);
			this.AddData(request);
			return request;
		}

		// Token: 0x06001DE9 RID: 7657 RVA: 0x0007E3C8 File Offset: 0x0007C5C8
		public void ActivateMatch<T>(string matchType, T matchData, Action<Request, T> convertMatchData, Action<string, Hashtable> callback)
		{
			Request request = this.Post("/matches/activate-match/" + matchType);
			convertMatchData(request, matchData);
			this._endPoint.Service(request, delegate(Response res)
			{
				if (res.sucessful)
				{
					callback(null, res.hashtable);
				}
				else if (res.error != null && res.error.ToString() == "nsf")
				{
					RedeemerItem item = new RedeemerItem(res.hashtable);
					string nsferrorMessage = Hub.Instance.RedeemerManager.GetNSFErrorMessage(item);
					callback(nsferrorMessage, null);
				}
				else
				{
					callback(res.localizedError, null);
				}
			});
		}

		// Token: 0x06001DEA RID: 7658 RVA: 0x0007E418 File Offset: 0x0007C618
		public void ResolveMatch<T1, T2>(string matchType, string matchID, T1 matchResults, Action<Request, T1> convertMatchResults, T2 matchStats, Action<Request, T2> convertMatchStats, Action<string, Hashtable> callback)
		{
			Request request = this.Post("/matches/resolve-match/" + matchType);
			request.AddData("id", matchID);
			convertMatchResults(request, matchResults);
			convertMatchStats(request, matchStats);
			this._endPoint.Service(request, delegate(Response res)
			{
				if (res.sucessful)
				{
					callback(null, res.hashtable);
				}
				else if (res.error != null && res.error.ToString() == "nsf")
				{
					RedeemerItem item = new RedeemerItem(res.hashtable);
					string nsferrorMessage = Hub.Instance.RedeemerManager.GetNSFErrorMessage(item);
					callback(nsferrorMessage, null);
				}
				else
				{
					callback(res.localizedError, null);
				}
			});
		}

		// Token: 0x06001DEB RID: 7659 RVA: 0x0007E480 File Offset: 0x0007C680
		public void SimulateMatch<T>(string matchType, T matchData, Action<Request, T> convertMatchData, Action<string, Hashtable> callback)
		{
			Request request = this.Post("/matches/simulate-match/" + matchType);
			convertMatchData(request, matchData);
			this._endPoint.Service(request, delegate(Response res)
			{
				if (res.sucessful)
				{
					callback(null, res.hashtable);
				}
				else if (res.error != null && res.error.ToString() == "nsf")
				{
					RedeemerItem item = new RedeemerItem(res.hashtable);
					string nsferrorMessage = Hub.Instance.RedeemerManager.GetNSFErrorMessage(item);
					callback(nsferrorMessage, null);
				}
				else
				{
					callback(res.localizedError, null);
				}
			});
		}

		// Token: 0x040013C1 RID: 5057
		private readonly int APIVersion = 1;

		// Token: 0x040013C2 RID: 5058
		private EndPoint _endPoint;
	}
}
