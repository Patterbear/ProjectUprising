using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200061A RID: 1562
public class NewUserName : FusionScreenUI
{
	// Token: 0x140000A6 RID: 166
	// (add) Token: 0x060032AF RID: 12975 RVA: 0x0012105C File Offset: 0x0011F25C
	// (remove) Token: 0x060032B0 RID: 12976 RVA: 0x00121074 File Offset: 0x0011F274
	public static event NewUserName.NameSelectedHandler NameSelectedEvent;

	// Token: 0x060032B1 RID: 12977 RVA: 0x0012108C File Offset: 0x0011F28C
	public static string GenerateDefaultName()
	{
		return "Player" + Hub.Instance.LoginManager.LocalUser.Id.ToString();
	}

	// Token: 0x060032B2 RID: 12978 RVA: 0x001210BC File Offset: 0x0011F2BC
	public static string GenerateNameSuggestion(string current)
	{
		string text = UnityEngine.Random.Range(10, 1000).ToString();
		string str = current.Substring(0, Mathf.Min(20 - text.Length, current.Length));
		return str + text;
	}

	// Token: 0x17000732 RID: 1842
	// (get) Token: 0x060032B3 RID: 12979 RVA: 0x00121104 File Offset: 0x0011F304
	public override bool IsFullscreen
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000733 RID: 1843
	// (get) Token: 0x060032B4 RID: 12980 RVA: 0x00121108 File Offset: 0x0011F308
	// (set) Token: 0x060032B5 RID: 12981 RVA: 0x00121110 File Offset: 0x0011F310
	public static string DefaultUserName { get; set; }

	// Token: 0x060032B6 RID: 12982 RVA: 0x00121118 File Offset: 0x0011F318
	private void Start()
	{
		UIUtils.HideLoadingScreen(null);
		this._errorLabel.text = string.Empty;
		if (string.IsNullOrEmpty(NewUserName.DefaultUserName))
		{
			if (!string.IsNullOrEmpty(Hub.Instance.LoginManager.LocalUser.Name))
			{
				NewUserName.DefaultUserName = Hub.Instance.LoginManager.LocalUser.Name;
			}
			else
			{
				NewUserName.DefaultUserName = NewUserName.GenerateDefaultName();
			}
		}
		if (!string.IsNullOrEmpty(NewUserName.DefaultUserName))
		{
			DebugSystem.Log("DefaultUserName is " + NewUserName.DefaultUserName, LogType.Log);
			UIInput playerNameInput = this._playerNameInput;
			string defaultUserName = NewUserName.DefaultUserName;
			this._playerNameInput.value = defaultUserName;
			playerNameInput.defaultText = defaultUserName;
		}
	}

	// Token: 0x060032B7 RID: 12983 RVA: 0x001211D4 File Offset: 0x0011F3D4
	public void OnUsernameTextChange()
	{
		if (null != this._errorLabel && !string.IsNullOrEmpty(this._errorLabel.text))
		{
			this._errorLabel.text = string.Empty;
		}
		this._playerNameInput.defaultText = string.Empty;
	}

	// Token: 0x060032B8 RID: 12984 RVA: 0x00121228 File Offset: 0x0011F428
	public void OnContinueClick()
	{
		Hub.Instance.LoginManager.SetName(this._playerNameInput.value, true, delegate(string localizedError, string error)
		{
			if (this == null)
			{
				return;
			}
			if (error == null)
			{
				UserData.PlayerName = Hub.Instance.LoginManager.LocalUser.Name;
				UserData.SerializePrefs();
				if (NewUserName.NameSelectedEvent != null)
				{
					NewUserName.NameSelectedEvent(UserData.PlayerName);
				}
				else
				{
					Debug.LogWarning("Name selection completed, but nobody is listening for the completion event.");
				}
				return;
			}
			if (error == "ID_SPARX_ERROR_NAME_TAKEN")
			{
				localizedError = string.Format(GlobalStringData.GetLocalizedString(error, true), this._playerNameInput.value);
				this._playerNameInput.value = NewUserName.GenerateNameSuggestion(this._playerNameInput.value);
			}
			if (this._errorLabel != null)
			{
				this._errorLabel.gameObject.SetActive(true);
				this._errorLabel.LiteralText = localizedError;
			}
		});
	}

	// Token: 0x04003A42 RID: 14914
	public UILabel _errorLabel;

	// Token: 0x04003A43 RID: 14915
	public UIInput _playerNameInput;

	// Token: 0x02000B9E RID: 2974
	// (Invoke) Token: 0x060059B4 RID: 22964
	public delegate void NameSelectedHandler(string name);
}
