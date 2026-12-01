using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000922 RID: 2338
public class AchievementsButtonController : MonoBehaviour
{
	// Token: 0x06004688 RID: 18056 RVA: 0x0016B570 File Offset: 0x00169770
	public void OnButtonClick()
	{
		if (Hub.Instance != null && Hub.Instance.GooglePlayGamesManager != null)
		{
			if (Hub.Instance.GooglePlayGamesManager.IsLoggedIn)
			{
				Hub.Instance.GooglePlayGamesManager.ShowAchievementsUI();
			}
			else
			{
				Hub.Instance.LoginManager.Link(GoogleAuthenticator.AuthName);
			}
		}
	}
}
