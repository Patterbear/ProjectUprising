using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000564 RID: 1380
	public class MatchManager : SubSystem
	{
		// Token: 0x0600250C RID: 9484 RVA: 0x00098158 File Offset: 0x00096358
		public override void Initialize(Config config)
		{
			this._api = new MatchAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x0600250D RID: 9485 RVA: 0x00098170 File Offset: 0x00096370
		public override void Connect()
		{
			base.State = SubSystemState.Connected;
			Debug.LogWarning("Match Manager Connected", new object[0]);
		}

		// Token: 0x0600250E RID: 9486 RVA: 0x0009818C File Offset: 0x0009638C
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x0600250F RID: 9487 RVA: 0x00098190 File Offset: 0x00096390
		public void ActivateMatch<T>(string matchType, T matchData, Action<Request, T> convertMatchData, Action<string, Hashtable> onComplete)
		{
			this._api.ActivateMatch<T>(matchType, matchData, convertMatchData, delegate(string err, Hashtable result)
			{
				onComplete(err, result);
			});
		}

		// Token: 0x06002510 RID: 9488 RVA: 0x000981C8 File Offset: 0x000963C8
		public void ResolveMatch<T1, T2>(string matchType, string matchID, T1 matchResults, Action<Request, T1> convertMatchResults, T2 matchStats, Action<Request, T2> converMatchStats, Action<string, Hashtable> onComplete)
		{
			this._api.ResolveMatch<T1, T2>(matchType, matchID, matchResults, convertMatchResults, matchStats, converMatchStats, delegate(string err, Hashtable result)
			{
				onComplete(err, result);
			});
		}

		// Token: 0x06002511 RID: 9489 RVA: 0x00098204 File Offset: 0x00096404
		public void SimulateMatch<T>(string matchType, T matchData, Action<Request, T> convertMatchData, Action<string, Hashtable> onComplete)
		{
			this._api.SimulateMatch<T>(matchType, matchData, convertMatchData, delegate(string err, Hashtable result)
			{
				onComplete(err, result);
			});
		}

		// Token: 0x0400170A RID: 5898
		private MatchAPI _api;
	}
}
