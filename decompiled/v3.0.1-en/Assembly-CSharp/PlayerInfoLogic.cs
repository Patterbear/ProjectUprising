using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A48 RID: 2632
public class PlayerInfoLogic : MonoBehaviour
{
	// Token: 0x06005022 RID: 20514 RVA: 0x0019B8E8 File Offset: 0x00199AE8
	private void Start()
	{
		this.infoLabel = base.gameObject.GetComponent<UILabel>();
		CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
		if (currentCharacter != null && currentCharacter.GeneralRecord != null)
		{
			this.UpdateFromRecord(currentCharacter);
		}
		else
		{
			Hashtable characterLoginData = CharacterManager.Instance.CharacterLoginData;
			if (characterLoginData != null)
			{
				this.UpdateFromLoginInfo(characterLoginData);
			}
			else
			{
				DebugSystem.LogError("No valid character record and no login data to retrieve info from.");
			}
		}
	}

	// Token: 0x06005023 RID: 20515 RVA: 0x0019B958 File Offset: 0x00199B58
	private void UpdateFromLoginInfo(Hashtable characterInfo)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (this.infoList != null)
		{
			foreach (PlayerInfoLogic.PlayerInfo playerInfo in this.infoList)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(this.infoSeparator);
				}
				switch (playerInfo)
				{
				case PlayerInfoLogic.PlayerInfo.Name:
					if (characterInfo.ContainsKey("name"))
					{
						stringBuilder.Append(characterInfo["name"]);
					}
					break;
				case PlayerInfoLogic.PlayerInfo.Level:
					if (characterInfo.ContainsKey("level"))
					{
						stringBuilder.Append(characterInfo["level"]);
					}
					break;
				case PlayerInfoLogic.PlayerInfo.Gender:
					if (characterInfo.ContainsKey("gender"))
					{
						eGender playerGender = (eGender)((double)characterInfo["gender"]);
						stringBuilder.Append(GlobalStringData.GetLocalizedGender(playerGender));
					}
					break;
				case PlayerInfoLogic.PlayerInfo.Class:
					if (characterInfo.ContainsKey("class"))
					{
						eClass playerClass = (eClass)((double)characterInfo["class"]);
						stringBuilder.Append(GlobalStringData.GetLocalizedClass(playerClass));
					}
					break;
				case PlayerInfoLogic.PlayerInfo.XP:
					if (characterInfo.ContainsKey("xp"))
					{
						stringBuilder.Append(characterInfo["xp"]);
					}
					break;
				case PlayerInfoLogic.PlayerInfo.Username:
					if (Hub.Instance.LoginManager.LocalUser != null)
					{
						stringBuilder.Append(Hub.Instance.LoginManager.LocalUser.Name);
					}
					break;
				}
			}
		}
		if (null != this.infoLabel)
		{
			this.infoLabel.LiteralText = stringBuilder.ToString();
		}
	}

	// Token: 0x06005024 RID: 20516 RVA: 0x0019BB40 File Offset: 0x00199D40
	private void UpdateFromRecord(CharacterRecord characterRecord)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (PlayerInfoLogic.PlayerInfo playerInfo in this.infoList)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(this.infoSeparator);
			}
			switch (playerInfo)
			{
			case PlayerInfoLogic.PlayerInfo.Name:
				stringBuilder.Append(GlobalStringData.GetLocalizedString("ID_TOKEN_CHAR_NAME", true));
				break;
			case PlayerInfoLogic.PlayerInfo.Level:
				stringBuilder.Append(characterRecord.GeneralRecord.level);
				break;
			case PlayerInfoLogic.PlayerInfo.Gender:
				stringBuilder.Append(GlobalStringData.GetLocalizedString("ID_TOKEN_CHAR_GENDER_LOWER", true));
				break;
			case PlayerInfoLogic.PlayerInfo.Class:
				stringBuilder.Append(GlobalStringData.GetLocalizedString("ID_TOKEN_CHAR_CLASS_LOWER", true));
				break;
			case PlayerInfoLogic.PlayerInfo.XP:
				stringBuilder.Append(characterRecord.GeneralRecord.xp);
				break;
			case PlayerInfoLogic.PlayerInfo.Username:
				stringBuilder.Append(Hub.Instance.LoginManager.LocalUser.Name);
				break;
			}
		}
		this.infoLabel.LiteralText = stringBuilder.ToString();
	}

	// Token: 0x040054B1 RID: 21681
	public string infoSeparator = " - ";

	// Token: 0x040054B2 RID: 21682
	public List<PlayerInfoLogic.PlayerInfo> infoList;

	// Token: 0x040054B3 RID: 21683
	private UILabel infoLabel;

	// Token: 0x02000A49 RID: 2633
	public enum PlayerInfo
	{
		// Token: 0x040054B5 RID: 21685
		Name,
		// Token: 0x040054B6 RID: 21686
		Level,
		// Token: 0x040054B7 RID: 21687
		Gender,
		// Token: 0x040054B8 RID: 21688
		Class,
		// Token: 0x040054B9 RID: 21689
		XP,
		// Token: 0x040054BA RID: 21690
		Username
	}
}
