using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000935 RID: 2357
public class LogoutButton : MonoBehaviour
{
	// Token: 0x0600470B RID: 18187 RVA: 0x0016E918 File Offset: 0x0016CB18
	public void LogoutButtonPressed()
	{
		if (GameStateManager.Instance.State == eGameState.Dungeon)
		{
			SettingsUIController.ShowLeaveDungeonWarning(delegate
			{
				this.DoLogout();
			});
		}
		else
		{
			this.DoLogout();
		}
	}

	// Token: 0x0600470C RID: 18188 RVA: 0x0016E954 File Offset: 0x0016CB54
	private void DoLogout()
	{
		DebugSystem.Log("Logging out of platform service...", "Accounts", LogType.Log);
		CharacterManager.Instance.LatestCharacterId = -1;
		foreach (Authenticator authenticator in Hub.Instance.LoginManager.Authenticators)
		{
			if (authenticator.IsLoggedIn)
			{
				authenticator.Logout();
			}
		}
		Hub.Instance.Logout();
		UserData.IsLoggedOut = true;
		UserData.PreferredAuthenticator = null;
		UserData.SerializePrefs();
	}
}
