using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000B2A RID: 2858
public static class eResponseCodeUIExtensions
{
	// Token: 0x06005779 RID: 22393 RVA: 0x001C2CDC File Offset: 0x001C0EDC
	public static string TranslateToUIText(this eResponseCode response)
	{
		bool flag = Application.internetReachability != NetworkReachability.NotReachable;
		bool flag2 = true;
		string text;
		switch (response)
		{
		case eResponseCode.CharacterIsRunningNewVersion:
			text = "ID_SPARX_ERROR_CHARACTER_VERSION";
			goto IL_1D2;
		default:
			switch (response)
			{
			case eResponseCode.Success:
				text = "ID_SPARX_SUCCESS";
				goto IL_1D2;
			case eResponseCode.InsufficientStamina:
				text = "ID_SPARX_INSUFFICIENT_STAMINA";
				goto IL_1D2;
			case eResponseCode.InsufficientHardCurrency:
				text = "ID_SPARX_INSUFFICIENT_HARD_CURRENCY";
				goto IL_1D2;
			default:
				switch (response)
				{
				case eResponseCode.MissionQueueFull:
					text = "ID_SPARX_ERROR_MISSIONS_QUEUEFULL";
					goto IL_1D2;
				default:
					if (response == eResponseCode.InvalidGuildName)
					{
						text = "ID_UI_Guild_NameInvalid";
						goto IL_1D2;
					}
					if (response != eResponseCode.GuildNameAlreadyTaken)
					{
						if (response == eResponseCode.InvalidCharacterName)
						{
							text = "ID_SPARX_ERROR_NAME_INVALID";
							goto IL_1D2;
						}
						if (response == eResponseCode.SpiritInMission)
						{
							text = "ID_SPARX_ERROR_SPIRITINMISSION";
							goto IL_1D2;
						}
						if (response == eResponseCode.Profanity)
						{
							text = "ID_SPARX_ERROR_NAME_FILTER";
							goto IL_1D2;
						}
						if (response == eResponseCode.CharacterNameBlackList)
						{
							text = "ID_SPARX_ERROR_NAME_BLACKLIST";
							goto IL_1D2;
						}
						if (response == eResponseCode.InsufficientSocialCurrency)
						{
							text = "ID_SPARX_INSUFFICIENT_SOCIAL_CURRENCY";
							goto IL_1D2;
						}
						if (response != eResponseCode.CharacterNameAlreadyTaken)
						{
							if (!flag)
							{
								text = "ID_SPARX_NETWORK_UNREACHABLE";
							}
							else
							{
								text = "ID_SPARX_ERROR_OCCURRED";
							}
							goto IL_1D2;
						}
						text = "ID_SPARX_ERROR_CHARACTER_NAME_TAKEN";
						goto IL_1D2;
					}
					break;
				case eResponseCode.NoLiveSectorBattle:
					text = "ID_SPARX_ERROR_NOSECTORBATTLE";
					goto IL_1D2;
				}
				break;
			case eResponseCode.InsufficientSoftCurrency:
				text = "ID_SPARX_INSUFFICIENT_SOFT_CURRENCY";
				goto IL_1D2;
			}
			break;
		case eResponseCode.InsufficientPermissions:
		case eResponseCode.OperationOnGuildMaster:
		case eResponseCode.OnlyAllowedForGuildOfficer:
		case eResponseCode.InvalidGuildRole:
			text = "ID_SPARX_ERROR_GUILD_PERMISSIONS";
			goto IL_1D2;
		case eResponseCode.TooManyGuildMember:
			text = "ID_SPARX_ERROR_GUILD_TOOMANYGUILDMEMBER";
			goto IL_1D2;
		case eResponseCode.AlreadyInAGuild:
			text = "ID_SPARX_ERROR_GUILD_ALREADYINAGUILD";
			goto IL_1D2;
		case eResponseCode.GuildNameUsed:
			break;
		case eResponseCode.InvalidGuildDescription:
			text = "ID_UI_Guild_DescriptionInvalid";
			goto IL_1D2;
		}
		text = "ID_SPARX_ERROR_GUILD_NAMEUSED";
		IL_1D2:
		return (!flag2) ? text : GlobalStringData.GetLocalizedString(text, true);
	}

	// Token: 0x0600577A RID: 22394 RVA: 0x001C2ED0 File Offset: 0x001C10D0
	public static void ShowErrorModal(this eResponseCode response, Action onAccept = null, string textBodyOverride = null)
	{
		new UIModalModel
		{
			visualStyle = eModalVisualStyle.GeneralConfirmation,
			PreLocalizedTextBody = ((textBodyOverride == null) ? response.TranslateToUIText() : textBodyOverride),
			forceOverLoadingScreen = true,
			action = delegate(eModalButtons result)
			{
				if (result == eModalButtons.Accept)
				{
					if (response == eResponseCode.InsufficientHardCurrency)
					{
						StoreUIController.ShowStore(eShopScreen.Moonstones);
					}
					else if (onAccept != null)
					{
						onAccept();
					}
				}
			}
		}.CreateAndShow();
	}

	// Token: 0x0600577B RID: 22395 RVA: 0x001C2F3C File Offset: 0x001C113C
	public static void ShowCustomErrorModal(string customError)
	{
		new UIModalModel
		{
			visualStyle = eModalVisualStyle.GeneralConfirmation,
			textBody = customError
		}.CreateAndShow();
	}

	// Token: 0x0600577C RID: 22396 RVA: 0x001C2F64 File Offset: 0x001C1164
	public static bool CheckAndShowModal(this eResponseCode response, Action onAccept = null)
	{
		if (response == eResponseCode.Success)
		{
			return true;
		}
		response.ShowErrorModal(onAccept, null);
		return false;
	}
}
