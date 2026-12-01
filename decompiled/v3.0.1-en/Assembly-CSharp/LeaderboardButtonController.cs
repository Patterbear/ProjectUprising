using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x020009F5 RID: 2549
public class LeaderboardButtonController : MonoBehaviour
{
	// Token: 0x06004DBE RID: 19902 RVA: 0x0018FB84 File Offset: 0x0018DD84
	public void OnButtonClick()
	{
		if (Hub.Instance != null && Hub.Instance.GooglePlayGamesManager != null)
		{
			if (Hub.Instance.GooglePlayGamesManager.IsLoggedIn)
			{
				Hub.Instance.GooglePlayGamesManager.ShowLeaderboardUI();
			}
			else
			{
				Hub.Instance.LoginManager.Link(GoogleAuthenticator.AuthName);
			}
		}
	}
}
