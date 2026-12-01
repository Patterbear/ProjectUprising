using System;
using System.Text;
using System.Text.RegularExpressions;
using EB;
using UnityEngine;

// Token: 0x020004C7 RID: 1223
public class StringUtils
{
	// Token: 0x0600283D RID: 10301 RVA: 0x000EE83C File Offset: 0x000ECA3C
	public static string ReplaceTokens(string inStr)
	{
		if (!inStr.Contains("#"))
		{
			return inStr;
		}
		StringBuilder stringBuilder = new StringBuilder(inStr);
		if (inStr.Contains("#GAME_VERSION#"))
		{
			stringBuilder.Replace("#GAME_VERSION#", EB.Version.GetVersion());
		}
		CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
		if (currentCharacter == null)
		{
			UnityEngine.Debug.Log("StringUtils::ReplaceTokens character was null");
			return stringBuilder.ToString();
		}
		SecureCharacterRecordEntryGeneral generalRecord = currentCharacter.GeneralRecord;
		if (generalRecord == null)
		{
			UnityEngine.Debug.LogWarning("StringUtils::ReplaceTokens could not obtain CharacterRecordGeneral from character");
			return stringBuilder.ToString();
		}
		try
		{
			if (inStr.Contains("#CHAR_GENDER_LOWER#") || inStr.Contains("#CHAR_GENDER_UPPER#"))
			{
				string str = string.Format("{0}{1}", "ID_", currentCharacter.GeneralRecord.gender.ToString());
				string localized = StringUtils.GetLocalized(str);
				stringBuilder.Replace("#CHAR_GENDER_LOWER#", localized.ToLower());
				stringBuilder.Replace("#CHAR_GENDER_UPPER#", StringUtils.Capitalize(localized));
			}
			stringBuilder.Replace("#CHAR_FIRST_NAME#", StringUtils.Capitalize(currentCharacter.GeneralRecord.firstname));
			stringBuilder.Replace("#CHAR_LAST_NAME#", StringUtils.Capitalize(currentCharacter.GeneralRecord.lastname));
			stringBuilder.Replace("#CHAR_NAME#", StringUtils.Capitalize(currentCharacter.GeneralRecord.name));
			stringBuilder.Replace("#CHAR_NAME_ALLCAPS#", currentCharacter.GeneralRecord.name.ToUpper());
			if (inStr.Contains("#CHAR_CLASS_LOWER#") || inStr.Contains("#CHAR_CLASS_UPPER#"))
			{
				string str2 = string.Format("{0}{1}", "ID_", generalRecord.characterClass.ToString().ToUpper());
				string localized2 = StringUtils.GetLocalized(str2);
				stringBuilder.Replace("#CHAR_CLASS_LOWER#", localized2.ToLower());
				stringBuilder.Replace("#CHAR_CLASS_UPPER#", StringUtils.Capitalize(localized2));
			}
			if (inStr.Contains("#CHAR_CLASS_HISHER_LOWER#") || inStr.Contains("#CHAR_CLASS_HISHER_UPPER#"))
			{
				string localized3 = StringUtils.GetLocalized("ID_HIS");
				string localized4 = StringUtils.GetLocalized("ID_HER");
				stringBuilder.Replace("#CHAR_CLASS_HISHER_LOWER#", ((generalRecord.gender != eGender.Male) ? localized4 : localized3).ToLower());
				stringBuilder.Replace("#CHAR_CLASS_HISHER_UPPER#", StringUtils.Capitalize((generalRecord.gender != eGender.Male) ? localized4 : localized3));
			}
			if (inStr.Contains("#CHAR_CLASS_HESHE_LOWER#") || inStr.Contains("#CHAR_CLASS_HESHE_UPPER#"))
			{
				string localized5 = StringUtils.GetLocalized("ID_HE");
				string localized6 = StringUtils.GetLocalized("ID_SHE");
				stringBuilder.Replace("#CHAR_CLASS_HESHE_LOWER#", ((generalRecord.gender != eGender.Male) ? localized6 : localized5).ToLower());
				stringBuilder.Replace("#CHAR_CLASS_HESHE_UPPER#", StringUtils.Capitalize((generalRecord.gender != eGender.Male) ? localized6 : localized5));
			}
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning(ex.Message);
			return inStr;
		}
		return stringBuilder.ToString();
	}

	// Token: 0x0600283E RID: 10302 RVA: 0x000EEB64 File Offset: 0x000ECD64
	public static string PrereqTag(bool meetsRequirements)
	{
		return "[" + ((!meetsRequirements) ? GameUtils.ColorToHex(GlobalUIData.Instance.genericRed) : GameUtils.ColorToHex(GlobalUIData.Instance.genericGreen)) + "]";
	}

	// Token: 0x0600283F RID: 10303 RVA: 0x000EEBB4 File Offset: 0x000ECDB4
	public static string Capitalize(string inStr)
	{
		if (string.IsNullOrEmpty(inStr))
		{
			UnityEngine.Debug.LogWarning("StringUtils::Capitalize received null string");
			return inStr;
		}
		if (char.IsUpper(inStr[0]))
		{
			return inStr;
		}
		if (inStr.Length > 1)
		{
			return char.ToUpper(inStr[0]) + inStr.Substring(1);
		}
		return inStr.ToUpper();
	}

	// Token: 0x06002840 RID: 10304 RVA: 0x000EEC1C File Offset: 0x000ECE1C
	public static string RemoveEmoji(string str)
	{
		if (!StringUtils.HasEmoji(str))
		{
			return str;
		}
		return StringUtils.EMOJI_REGEX.Replace(str, string.Empty);
	}

	// Token: 0x06002841 RID: 10305 RVA: 0x000EEC3C File Offset: 0x000ECE3C
	public static bool HasEmoji(string str)
	{
		return StringUtils.EMOJI_REGEX.IsMatch(str);
	}

	// Token: 0x06002842 RID: 10306 RVA: 0x000EEC4C File Offset: 0x000ECE4C
	public static string GetLocalized(string str)
	{
		return GlobalStringData.GetLocalizedString(str, true);
	}

	// Token: 0x040031C9 RID: 12745
	public const string TOKEN_GAME_VERSION = "#GAME_VERSION#";

	// Token: 0x040031CA RID: 12746
	public const string TOKEN_CHAR_GENDER_LOWER = "#CHAR_GENDER_LOWER#";

	// Token: 0x040031CB RID: 12747
	public const string TOKEN_CHAR_GENDER_UPPER = "#CHAR_GENDER_UPPER#";

	// Token: 0x040031CC RID: 12748
	public const string TOKEN_CHAR_NAME = "#CHAR_NAME#";

	// Token: 0x040031CD RID: 12749
	public const string TOKEN_CHAR_FIRST_NAME = "#CHAR_FIRST_NAME#";

	// Token: 0x040031CE RID: 12750
	public const string TOKEN_CHAR_LAST_NAME = "#CHAR_LAST_NAME#";

	// Token: 0x040031CF RID: 12751
	public const string TOKEN_CHAR_NAME_ALLCAPS = "#CHAR_NAME_ALLCAPS#";

	// Token: 0x040031D0 RID: 12752
	public const string TOKEN_CHAR_CLASS_LOWER = "#CHAR_CLASS_LOWER#";

	// Token: 0x040031D1 RID: 12753
	public const string TOKEN_CHAR_CLASS_UPPER = "#CHAR_CLASS_UPPER#";

	// Token: 0x040031D2 RID: 12754
	public const string TOKEN_CHAR_CLASS_HISHER_LOWER = "#CHAR_CLASS_HISHER_LOWER#";

	// Token: 0x040031D3 RID: 12755
	public const string TOKEN_CHAR_CLASS_HISHER_UPPER = "#CHAR_CLASS_HISHER_UPPER#";

	// Token: 0x040031D4 RID: 12756
	public const string TOKEN_CHAR_CLASS_HESHE_LOWER = "#CHAR_CLASS_HESHE_LOWER#";

	// Token: 0x040031D5 RID: 12757
	public const string TOKEN_CHAR_CLASS_HESHE_UPPER = "#CHAR_CLASS_HESHE_UPPER#";

	// Token: 0x040031D6 RID: 12758
	private const string TOKEN = "#";

	// Token: 0x040031D7 RID: 12759
	private const string HIS = "ID_HIS";

	// Token: 0x040031D8 RID: 12760
	private const string HER = "ID_HER";

	// Token: 0x040031D9 RID: 12761
	private const string HE = "ID_HE";

	// Token: 0x040031DA RID: 12762
	private const string SHE = "ID_SHE";

	// Token: 0x040031DB RID: 12763
	private static Regex EMOJI_REGEX = new Regex("[\\u2100-\\u2BFF\\uD800-\\uF8FF\\uFE00-\\uFE0F\\uFFF0-\\uFFFF]");
}
