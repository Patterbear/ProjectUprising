using System;
using System.Collections;
using EB.Sparx;

// Token: 0x02000934 RID: 2356
public class LoginOptionsModal : UIModalWindow
{
	// Token: 0x06004703 RID: 18179 RVA: 0x0016E840 File Offset: 0x0016CA40
	public void Awake()
	{
		this.kabamIDButton.gameObject.SetActive(false);
		this.googlePlayButton.gameObject.SetActive(false);
		this.table.Reposition();
		base.GetComponent<UIPanel>().alpha = 0f;
	}

	// Token: 0x06004704 RID: 18180 RVA: 0x0016E88C File Offset: 0x0016CA8C
	public IEnumerator Start()
	{
		while (Hub.Instance == null || Hub.Instance.LoginManager == null)
		{
			yield return null;
		}
		if (Hub.Instance.LoginManager.GetAuthenticator(KabamAuthenticator.AuthName) != null)
		{
			this.kabamIDButton.gameObject.SetActive(true);
		}
		if (Hub.Instance.LoginManager.GetAuthenticator(GoogleAuthenticator.AuthName) != null)
		{
			this.googlePlayButton.gameObject.SetActive(true);
		}
		this.table.Reposition();
		yield break;
	}

	// Token: 0x06004705 RID: 18181 RVA: 0x0016E8A8 File Offset: 0x0016CAA8
	public void ChooseKabamID()
	{
		this.SetAuthenticator(KabamAuthenticator.AuthName);
	}

	// Token: 0x06004706 RID: 18182 RVA: 0x0016E8B8 File Offset: 0x0016CAB8
	public void ChooseGooglePlay()
	{
		this.SetAuthenticator(GoogleAuthenticator.AuthName);
	}

	// Token: 0x06004707 RID: 18183 RVA: 0x0016E8C8 File Offset: 0x0016CAC8
	public void ChooseDeviceID()
	{
		this.SetAuthenticator(null);
	}

	// Token: 0x06004708 RID: 18184 RVA: 0x0016E8D4 File Offset: 0x0016CAD4
	private void SetAuthenticator(string auth)
	{
		GameStateLogin gameState = GameStateManager.Instance.GetGameState<GameStateLogin>();
		if (gameState != null)
		{
			gameState.Auth = auth;
		}
		base.Close();
	}

	// Token: 0x06004709 RID: 18185 RVA: 0x0016E900 File Offset: 0x0016CB00
	public override bool TakeBackButtonAction()
	{
		GameState.ShowAndroidQuitDialog(new UnhandledBackButtonEvent());
		return true;
	}

	// Token: 0x04004C85 RID: 19589
	public UITable table;

	// Token: 0x04004C86 RID: 19590
	public UIButton kabamIDButton;

	// Token: 0x04004C87 RID: 19591
	public UIButton googlePlayButton;
}
