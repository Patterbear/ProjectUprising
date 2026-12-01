using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x02000529 RID: 1321
public class SparxGameCenterManager : MonoBehaviour
{
	// Token: 0x060022DD RID: 8925 RVA: 0x0008EF94 File Offset: 0x0008D194
	private void OnAchievementChallengePlayerList(string playerString)
	{
		EB.Debug.Log("OnAchievementChallengePlayerList: " + playerString, new object[0]);
		object arg = new Hashtable
		{
			{
				"players",
				playerString
			}
		};
		this.emitter.Emit<object>("achievementChallengePlayers", arg);
	}

	// Token: 0x060022DE RID: 8926 RVA: 0x0008EFDC File Offset: 0x0008D1DC
	private void OnScoreChallengePlayerList(string playerString)
	{
		EB.Debug.Log("OnScoreChallengePlayerList: " + playerString, new object[0]);
		object arg = new Hashtable
		{
			{
				"players",
				playerString
			}
		};
		this.emitter.Emit<object>("scoreChallengePlayers", arg);
	}

	// Token: 0x060022DF RID: 8927 RVA: 0x0008F024 File Offset: 0x0008D224
	private void OnActiveChallengeList(string challengeString)
	{
		EB.Debug.Log("OnActiveChallengeList: " + challengeString, new object[0]);
		object arg = new Hashtable
		{
			{
				"challenges",
				challengeString
			}
		};
		this.emitter.Emit<object>("activeChallenges", arg);
	}

	// Token: 0x060022E0 RID: 8928 RVA: 0x0008F06C File Offset: 0x0008D26C
	private void OnLeaderboardTitle(string dataString)
	{
		EB.Debug.Log("OnLeaderboardTitle: " + dataString, new object[0]);
		object arg = new Hashtable
		{
			{
				"data",
				dataString
			}
		};
		this.emitter.Emit<object>("leaderboardTitle", arg);
	}

	// Token: 0x060022E1 RID: 8929 RVA: 0x0008F0B4 File Offset: 0x0008D2B4
	private void OnReportScore(string error)
	{
		EB.Debug.Log("OnReportScore {0}", new object[]
		{
			error
		});
		this.emitter.Emit<string>("score", error);
	}

	// Token: 0x060022E2 RID: 8930 RVA: 0x0008F0DC File Offset: 0x0008D2DC
	private void OnReportProgress(string error)
	{
		EB.Debug.Log("OnReportProgress {0}", new object[]
		{
			error
		});
		this.emitter.Emit<string>("progress", error);
	}

	// Token: 0x040015EF RID: 5615
	public EventEmitter emitter = new EventEmitter();
}
