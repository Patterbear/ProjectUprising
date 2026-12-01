using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020004D7 RID: 1239
public static class UserData
{
	// Token: 0x14000067 RID: 103
	// (add) Token: 0x0600287B RID: 10363 RVA: 0x000F002C File Offset: 0x000EE22C
	// (remove) Token: 0x0600287C RID: 10364 RVA: 0x000F0044 File Offset: 0x000EE244
	public static event System.Action onControlSchemeChanged;

	// Token: 0x17000597 RID: 1431
	// (get) Token: 0x0600287D RID: 10365 RVA: 0x000F005C File Offset: 0x000EE25C
	// (set) Token: 0x0600287E RID: 10366 RVA: 0x000F0064 File Offset: 0x000EE264
	public static string VersionString
	{
		get
		{
			return UserData._versionString;
		}
		set
		{
			UserData._versionString = value;
		}
	}

	// Token: 0x17000598 RID: 1432
	// (get) Token: 0x0600287F RID: 10367 RVA: 0x000F006C File Offset: 0x000EE26C
	// (set) Token: 0x06002880 RID: 10368 RVA: 0x000F0074 File Offset: 0x000EE274
	public static bool AudioEnabled
	{
		get
		{
			return UserData._audioEnabled;
		}
		set
		{
			UserData._audioEnabled = value;
		}
	}

	// Token: 0x17000599 RID: 1433
	// (get) Token: 0x06002881 RID: 10369 RVA: 0x000F007C File Offset: 0x000EE27C
	// (set) Token: 0x06002882 RID: 10370 RVA: 0x000F0084 File Offset: 0x000EE284
	public static string RemoteServer
	{
		get
		{
			return UserData._remoteServer;
		}
		set
		{
			UserData._remoteServer = value;
		}
	}

	// Token: 0x1700059A RID: 1434
	// (get) Token: 0x06002883 RID: 10371 RVA: 0x000F008C File Offset: 0x000EE28C
	// (set) Token: 0x06002884 RID: 10372 RVA: 0x000F0094 File Offset: 0x000EE294
	public static string PlayerName
	{
		get
		{
			return UserData._playerName;
		}
		set
		{
			UserData._playerName = value;
		}
	}

	// Token: 0x1700059B RID: 1435
	// (get) Token: 0x06002885 RID: 10373 RVA: 0x000F009C File Offset: 0x000EE29C
	// (set) Token: 0x06002886 RID: 10374 RVA: 0x000F00A4 File Offset: 0x000EE2A4
	public static float MusicVolume
	{
		get
		{
			return UserData._musicVolume;
		}
		set
		{
			UserData._musicVolume = value;
		}
	}

	// Token: 0x1700059C RID: 1436
	// (get) Token: 0x06002887 RID: 10375 RVA: 0x000F00AC File Offset: 0x000EE2AC
	// (set) Token: 0x06002888 RID: 10376 RVA: 0x000F00B4 File Offset: 0x000EE2B4
	public static float SFXVolume
	{
		get
		{
			return UserData._sfxVolume;
		}
		set
		{
			UserData._sfxVolume = value;
		}
	}

	// Token: 0x1700059D RID: 1437
	// (get) Token: 0x06002889 RID: 10377 RVA: 0x000F00BC File Offset: 0x000EE2BC
	// (set) Token: 0x0600288A RID: 10378 RVA: 0x000F00C4 File Offset: 0x000EE2C4
	public static float AmbienceVolume
	{
		get
		{
			return UserData._ambienceVolume;
		}
		set
		{
			UserData._ambienceVolume = value;
		}
	}

	// Token: 0x1700059E RID: 1438
	// (get) Token: 0x0600288B RID: 10379 RVA: 0x000F00CC File Offset: 0x000EE2CC
	// (set) Token: 0x0600288C RID: 10380 RVA: 0x000F00D4 File Offset: 0x000EE2D4
	public static bool IsMusicMute
	{
		get
		{
			return UserData._isMusicMute;
		}
		set
		{
			UserData._isMusicMute = value;
		}
	}

	// Token: 0x1700059F RID: 1439
	// (get) Token: 0x0600288D RID: 10381 RVA: 0x000F00DC File Offset: 0x000EE2DC
	// (set) Token: 0x0600288E RID: 10382 RVA: 0x000F00E4 File Offset: 0x000EE2E4
	public static bool IsSfxMute
	{
		get
		{
			return UserData._isSfxMute;
		}
		set
		{
			UserData._isSfxMute = value;
		}
	}

	// Token: 0x170005A0 RID: 1440
	// (get) Token: 0x0600288F RID: 10383 RVA: 0x000F00EC File Offset: 0x000EE2EC
	// (set) Token: 0x06002890 RID: 10384 RVA: 0x000F00F4 File Offset: 0x000EE2F4
	public static bool IsAmbienceMute
	{
		get
		{
			return UserData._isAmbienceMute;
		}
		set
		{
			UserData._isAmbienceMute = value;
		}
	}

	// Token: 0x170005A1 RID: 1441
	// (get) Token: 0x06002891 RID: 10385 RVA: 0x000F00FC File Offset: 0x000EE2FC
	// (set) Token: 0x06002892 RID: 10386 RVA: 0x000F0104 File Offset: 0x000EE304
	public static string CustomDataVersion
	{
		get
		{
			return UserData._customDataVersion;
		}
		set
		{
			UserData._customDataVersion = value;
			PlayerPrefs.SetString("CustomDataVersion", UserData._customDataVersion);
			PlayerPrefs.Save();
		}
	}

	// Token: 0x170005A2 RID: 1442
	// (get) Token: 0x06002893 RID: 10387 RVA: 0x000F0120 File Offset: 0x000EE320
	// (set) Token: 0x06002894 RID: 10388 RVA: 0x000F0128 File Offset: 0x000EE328
	public static bool TutorialCompleteForStatTracking
	{
		get
		{
			return UserData._tutorialCompleteForStatTracking;
		}
		set
		{
			UserData._tutorialCompleteForStatTracking = value;
		}
	}

	// Token: 0x170005A3 RID: 1443
	// (get) Token: 0x06002895 RID: 10389 RVA: 0x000F0130 File Offset: 0x000EE330
	// (set) Token: 0x06002896 RID: 10390 RVA: 0x000F0138 File Offset: 0x000EE338
	public static bool MotionEnabled
	{
		get
		{
			return UserData._motionEnabled;
		}
		set
		{
			UserData._motionEnabled = value;
		}
	}

	// Token: 0x170005A4 RID: 1444
	// (get) Token: 0x06002897 RID: 10391 RVA: 0x000F0140 File Offset: 0x000EE340
	// (set) Token: 0x06002898 RID: 10392 RVA: 0x000F0148 File Offset: 0x000EE348
	public static bool DamageTextEnabled
	{
		get
		{
			return UserData._damageTextEnabled;
		}
		set
		{
			UserData._damageTextEnabled = value;
		}
	}

	// Token: 0x170005A5 RID: 1445
	// (get) Token: 0x06002899 RID: 10393 RVA: 0x000F0150 File Offset: 0x000EE350
	// (set) Token: 0x0600289A RID: 10394 RVA: 0x000F0158 File Offset: 0x000EE358
	public static string PreferredAuthenticator
	{
		get
		{
			return UserData._preferredAuthenticator;
		}
		set
		{
			UserData._preferredAuthenticator = value;
		}
	}

	// Token: 0x170005A6 RID: 1446
	// (get) Token: 0x0600289B RID: 10395 RVA: 0x000F0160 File Offset: 0x000EE360
	// (set) Token: 0x0600289C RID: 10396 RVA: 0x000F0168 File Offset: 0x000EE368
	public static bool IsLoggedOut
	{
		get
		{
			return UserData._isLoggedOut;
		}
		set
		{
			UserData._isLoggedOut = value;
		}
	}

	// Token: 0x170005A7 RID: 1447
	// (get) Token: 0x0600289D RID: 10397 RVA: 0x000F0170 File Offset: 0x000EE370
	// (set) Token: 0x0600289E RID: 10398 RVA: 0x000F0178 File Offset: 0x000EE378
	public static bool IsSetDressingMode
	{
		get
		{
			return UserData._isSetDressingMode;
		}
		set
		{
			UserData._isSetDressingMode = value;
		}
	}

	// Token: 0x170005A8 RID: 1448
	// (get) Token: 0x0600289F RID: 10399 RVA: 0x000F0180 File Offset: 0x000EE380
	// (set) Token: 0x060028A0 RID: 10400 RVA: 0x000F0188 File Offset: 0x000EE388
	public static string CustomSkirtZone
	{
		get
		{
			return UserData._customSkirtZone;
		}
		set
		{
			UserData._customSkirtZone = value;
		}
	}

	// Token: 0x170005A9 RID: 1449
	// (get) Token: 0x060028A1 RID: 10401 RVA: 0x000F0190 File Offset: 0x000EE390
	// (set) Token: 0x060028A2 RID: 10402 RVA: 0x000F0198 File Offset: 0x000EE398
	public static string ZoneTesterQuestLine
	{
		get
		{
			return UserData._zoneTesterQuestLine;
		}
		set
		{
			UserData._zoneTesterQuestLine = value;
		}
	}

	// Token: 0x170005AA RID: 1450
	// (get) Token: 0x060028A3 RID: 10403 RVA: 0x000F01A0 File Offset: 0x000EE3A0
	// (set) Token: 0x060028A4 RID: 10404 RVA: 0x000F01A8 File Offset: 0x000EE3A8
	public static bool SkipCharacterSelect
	{
		get
		{
			return UserData._skipCharacterSelect;
		}
		set
		{
			UserData._skipCharacterSelect = value;
		}
	}

	// Token: 0x170005AB RID: 1451
	// (get) Token: 0x060028A5 RID: 10405 RVA: 0x000F01B0 File Offset: 0x000EE3B0
	// (set) Token: 0x060028A6 RID: 10406 RVA: 0x000F01B8 File Offset: 0x000EE3B8
	public static bool SkipToZoneTester
	{
		get
		{
			return UserData._skipToZoneTester;
		}
		set
		{
			UserData._skipToZoneTester = value;
		}
	}

	// Token: 0x170005AC RID: 1452
	// (get) Token: 0x060028A7 RID: 10407 RVA: 0x000F01C0 File Offset: 0x000EE3C0
	// (set) Token: 0x060028A8 RID: 10408 RVA: 0x000F01C8 File Offset: 0x000EE3C8
	public static string SceneToReturnTo
	{
		get
		{
			return UserData._sceneToReturnTo;
		}
		set
		{
			UserData._sceneToReturnTo = value;
		}
	}

	// Token: 0x170005AD RID: 1453
	// (get) Token: 0x060028A9 RID: 10409 RVA: 0x000F01D0 File Offset: 0x000EE3D0
	// (set) Token: 0x060028AA RID: 10410 RVA: 0x000F01D8 File Offset: 0x000EE3D8
	public static string TestZoneSet
	{
		get
		{
			return UserData._testZoneSet;
		}
		set
		{
			UserData._testZoneSet = value;
		}
	}

	// Token: 0x170005AE RID: 1454
	// (get) Token: 0x060028AB RID: 10411 RVA: 0x000F01E0 File Offset: 0x000EE3E0
	// (set) Token: 0x060028AC RID: 10412 RVA: 0x000F01E8 File Offset: 0x000EE3E8
	public static float EntranceXCoord
	{
		get
		{
			return UserData._entranceXCoord;
		}
		set
		{
			UserData._entranceXCoord = value;
		}
	}

	// Token: 0x170005AF RID: 1455
	// (get) Token: 0x060028AD RID: 10413 RVA: 0x000F01F0 File Offset: 0x000EE3F0
	// (set) Token: 0x060028AE RID: 10414 RVA: 0x000F01F8 File Offset: 0x000EE3F8
	public static float EntranceZCoord
	{
		get
		{
			return UserData._entranceZCoord;
		}
		set
		{
			UserData._entranceZCoord = value;
		}
	}

	// Token: 0x170005B0 RID: 1456
	// (get) Token: 0x060028AF RID: 10415 RVA: 0x000F0200 File Offset: 0x000EE400
	// (set) Token: 0x060028B0 RID: 10416 RVA: 0x000F0208 File Offset: 0x000EE408
	public static VpadInput.eControlScheme ControlScheme
	{
		get
		{
			return UserData._controlScheme;
		}
		set
		{
			if (UserData._controlScheme != value)
			{
				UserData._controlScheme = value;
				if (UserData.onControlSchemeChanged != null)
				{
					UserData.onControlSchemeChanged();
				}
			}
		}
	}

	// Token: 0x170005B1 RID: 1457
	// (get) Token: 0x060028B1 RID: 10417 RVA: 0x000F0230 File Offset: 0x000EE430
	// (set) Token: 0x060028B2 RID: 10418 RVA: 0x000F0238 File Offset: 0x000EE438
	public static bool PhotosensitiveFXEnabled
	{
		get
		{
			return UserData._photoSensitiveFXEnabled;
		}
		set
		{
			UserData._photoSensitiveFXEnabled = value;
		}
	}

	// Token: 0x170005B2 RID: 1458
	// (get) Token: 0x060028B3 RID: 10419 RVA: 0x000F0240 File Offset: 0x000EE440
	// (set) Token: 0x060028B4 RID: 10420 RVA: 0x000F0248 File Offset: 0x000EE448
	public static int LastSessionStart { get; set; }

	// Token: 0x170005B3 RID: 1459
	// (get) Token: 0x060028B5 RID: 10421 RVA: 0x000F0250 File Offset: 0x000EE450
	// (set) Token: 0x060028B6 RID: 10422 RVA: 0x000F0258 File Offset: 0x000EE458
	public static int LastSessionEnd { get; set; }

	// Token: 0x170005B4 RID: 1460
	// (get) Token: 0x060028B7 RID: 10423 RVA: 0x000F0260 File Offset: 0x000EE460
	// (set) Token: 0x060028B8 RID: 10424 RVA: 0x000F0268 File Offset: 0x000EE468
	public static bool ShouldSaveSessionEvent { get; set; }

	// Token: 0x060028B9 RID: 10425 RVA: 0x000F0270 File Offset: 0x000EE470
	private static void SerializePosDic(Dictionary<string, Vector3> posDic, string name)
	{
		Hashtable json = UserData.ConvertDicToHashtable(posDic);
		PlayerPrefs.SetString(name, JSON.Stringify(json));
	}

	// Token: 0x060028BA RID: 10426 RVA: 0x000F0290 File Offset: 0x000EE490
	private static Hashtable ConvertDicToHashtable(Dictionary<string, Vector3> posDic)
	{
		Hashtable hashtable = new Hashtable();
		foreach (KeyValuePair<string, Vector3> keyValuePair in posDic)
		{
			hashtable.Add(keyValuePair.Key, keyValuePair.Value.ToString());
		}
		return hashtable;
	}

	// Token: 0x060028BB RID: 10427 RVA: 0x000F0310 File Offset: 0x000EE510
	private static void DeserializePosDic(string name, Dictionary<string, Vector3> posDic)
	{
		Hashtable hashtable = (Hashtable)JSON.Parse(PlayerPrefs.GetString(name, string.Empty));
		if (hashtable == null)
		{
			hashtable = new Hashtable();
		}
		foreach (object obj in hashtable)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
			posDic[dictionaryEntry.Key.ToString()] = UserData.GetVector3(dictionaryEntry.Value.ToString());
		}
	}

	// Token: 0x060028BC RID: 10428 RVA: 0x000F03B8 File Offset: 0x000EE5B8
	private static Vector3 GetVector3(string rString)
	{
		string[] array = rString.Substring(1, rString.Length - 2).Split(new char[]
		{
			','
		});
		float x = float.Parse(array[0]);
		float y = float.Parse(array[1]);
		float z = float.Parse(array[2]);
		Vector3 result = new Vector3(x, y, z);
		return result;
	}

	// Token: 0x060028BD RID: 10429 RVA: 0x000F040C File Offset: 0x000EE60C
	public static string GenerateDefaultUsername(string prefix)
	{
		uint num = (uint)UserData.kDefaultNameChars.Length;
		uint num2 = (uint)Hash.StringHash(EB.Version.GetUDID());
		string text = string.Empty;
		do
		{
			text = UserData.kDefaultNameChars[(int)((UIntPtr)(num2 % num))] + text;
			num2 /= num;
		}
		while (num2 > 0U);
		return prefix + text;
	}

	// Token: 0x060028BE RID: 10430 RVA: 0x000F045C File Offset: 0x000EE65C
	public static void SerializePrefs()
	{
		PlayerPrefs.SetString("VersionString", UserData.VersionString);
		PlayerPrefs.SetInt("AudioEnabled", (!UserData.AudioEnabled) ? 0 : 1);
		PlayerPrefs.SetString("PlayerName", UserData.PlayerName);
		PlayerPrefs.SetString("RemoteServer", UserData.RemoteServer);
		PlayerPrefs.SetFloat("MusicVolume", UserData.MusicVolume);
		PlayerPrefs.SetFloat("SFXVolume", UserData.SFXVolume);
		PlayerPrefs.SetFloat("AmbienceVolume", UserData.AmbienceVolume);
		PlayerPrefs.SetInt("IsMusicMute", (!UserData.IsMusicMute) ? 0 : 1);
		PlayerPrefs.SetInt("IsSfxMute", (!UserData.IsSfxMute) ? 0 : 1);
		PlayerPrefs.SetInt("IsAmbienceMute", (!UserData.IsAmbienceMute) ? 0 : 1);
		PlayerPrefs.SetString("CustomDataVersion", UserData.CustomDataVersion);
		PlayerPrefs.SetInt("TutorialCompleteForStatTracking", (!UserData.TutorialCompleteForStatTracking) ? 0 : 1);
		PlayerPrefs.SetInt("MotionEnabled", (!UserData.MotionEnabled) ? 0 : 1);
		PlayerPrefs.SetInt("DamageTextEnabled", (!UserData.DamageTextEnabled) ? 0 : 1);
		PlayerPrefs.SetString("PreferredAuthenticator", UserData.PreferredAuthenticator);
		PlayerPrefs.SetInt("IsSetDressingMode", (!UserData.IsSetDressingMode) ? 0 : 1);
		PlayerPrefs.SetInt("SkipCharacterSelect", (!UserData.SkipCharacterSelect) ? 0 : 1);
		PlayerPrefs.SetInt("SkipToZoneTester", (!UserData.SkipToZoneTester) ? 0 : 1);
		PlayerPrefs.SetString("ZoneTesterQuestLine", UserData.ZoneTesterQuestLine);
		PlayerPrefs.SetString("CustomSkirtZone", UserData.CustomSkirtZone);
		PlayerPrefs.SetString("SceneToReturnTo", UserData.SceneToReturnTo);
		PlayerPrefs.SetFloat("EntranceXCoord", UserData.EntranceXCoord);
		PlayerPrefs.SetFloat("EntranceZCoord", UserData.EntranceZCoord);
		PlayerPrefs.SetString("TestZoneSet", UserData.TestZoneSet);
		PlayerPrefs.SetInt("PhotosensitiveFXEnabled", (!UserData.PhotosensitiveFXEnabled) ? 0 : 1);
		PlayerPrefs.SetInt("LastSessionStart", UserData.LastSessionStart);
		PlayerPrefs.SetInt("LastSessionEnd", UserData.LastSessionEnd);
		PlayerPrefs.SetInt("ShouldSaveSessionEvent", (!UserData.ShouldSaveSessionEvent) ? 0 : 1);
		UserData.SerializePosDic(UserData.DefaultUIPosDic, "DefaultUIPosDic");
		UserData.SerializePosDic(UserData.PersonalUIPosDic, "PersonalUIPosDic");
		PlayerPrefs.SetInt("ControlScheme", (int)UserData._controlScheme);
		PlayerPrefs.Save();
	}

	// Token: 0x060028BF RID: 10431 RVA: 0x000F06D0 File Offset: 0x000EE8D0
	public static void DeserializePrefs()
	{
		UserData.PlayerName = PlayerPrefs.GetString("PlayerName", UserData.GenerateDefaultUsername("Guest"));
		UserData.VersionString = PlayerPrefs.GetString("VersionString", "0.0.0.0");
		UserData.AudioEnabled = (PlayerPrefs.GetInt("AudioEnabled", 1) == 1);
		UserData.RemoteServer = PlayerPrefs.GetString("RemoteServer", "Default (Shared)");
		UserData.MusicVolume = PlayerPrefs.GetFloat("MusicVolume", 1f);
		UserData.SFXVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);
		UserData.AmbienceVolume = PlayerPrefs.GetFloat("AmbienceVolume", 1f);
		UserData.IsMusicMute = (PlayerPrefs.GetInt("IsMusicMute", 0) == 1);
		UserData.IsSfxMute = (PlayerPrefs.GetInt("IsSfxMute", 0) == 1);
		UserData.IsAmbienceMute = (PlayerPrefs.GetInt("IsAmbienceMute", 0) == 1);
		UserData.CustomDataVersion = PlayerPrefs.GetString("CustomDataVersion", string.Empty);
		UserData.TutorialCompleteForStatTracking = (PlayerPrefs.GetInt("TutorialCompleteForStatTracking", 0) == 1);
		UserData.MotionEnabled = (PlayerPrefs.GetInt("MotionEnabled", 1) == 1);
		UserData.DamageTextEnabled = (PlayerPrefs.GetInt("DamageTextEnabled", 1) == 1);
		UserData.PreferredAuthenticator = PlayerPrefs.GetString("PreferredAuthenticator", null);
		UserData.IsSetDressingMode = (PlayerPrefs.GetInt("IsSetDressingMode", 0) == 1);
		UserData.SkipCharacterSelect = (PlayerPrefs.GetInt("SkipCharacterSelect", 0) == 1);
		UserData.SkipToZoneTester = (PlayerPrefs.GetInt("SkipToZoneTester", 0) == 1);
		UserData.ZoneTesterQuestLine = PlayerPrefs.GetString("ZoneTesterQuestLine");
		UserData.CustomSkirtZone = PlayerPrefs.GetString("CustomSkirtZone");
		UserData.SceneToReturnTo = PlayerPrefs.GetString("SceneToReturnTo");
		UserData.EntranceXCoord = PlayerPrefs.GetFloat("EntranceXCoord");
		UserData.EntranceZCoord = PlayerPrefs.GetFloat("EntranceZCoord");
		UserData.TestZoneSet = PlayerPrefs.GetString("TestZoneSet");
		if (!PlayerPrefs.HasKey("PhotosensitiveFXEnabled"))
		{
			UserData.PhotosensitiveFXEnabled = true;
		}
		else
		{
			UserData.PhotosensitiveFXEnabled = (PlayerPrefs.GetInt("PhotosensitiveFXEnabled") == 1);
		}
		UserData.LastSessionStart = PlayerPrefs.GetInt("LastSessionStart", 0);
		UserData.LastSessionEnd = PlayerPrefs.GetInt("LastSessionEnd", 0);
		UserData.ShouldSaveSessionEvent = (PlayerPrefs.GetInt("ShouldSaveSessionEvent", 0) == 1);
		UserData.DeserializePosDic("DefaultUIPosDic", UserData.DefaultUIPosDic);
		UserData.DeserializePosDic("PersonalUIPosDic", UserData.PersonalUIPosDic);
		UserData.ControlScheme = (VpadInput.eControlScheme)PlayerPrefs.GetInt("ControlScheme");
	}

	// Token: 0x060028C0 RID: 10432 RVA: 0x000F099C File Offset: 0x000EEB9C
	public static void ClearPreferences()
	{
		PlayerPrefs.DeleteAll();
		Device.NewUniqueIdentifier();
		GameEngine.Instance.StartReturnToLoginCoroutine(null);
	}

	// Token: 0x0400327A RID: 12922
	public const string defaultStartingLevel = "DressingLevel";

	// Token: 0x0400327B RID: 12923
	public const string defaultRemoteServer = "Default (Shared)";

	// Token: 0x0400327C RID: 12924
	public const string defaultPlayerName = "GuestPlayer";

	// Token: 0x0400327D RID: 12925
	public const float defaultVolume = 1f;

	// Token: 0x0400327E RID: 12926
	public const bool defaultAudioMuteSet = false;

	// Token: 0x0400327F RID: 12927
	public const bool defaultFirstEverLogin = false;

	// Token: 0x04003280 RID: 12928
	public const string defaultCustomDataVersion = "";

	// Token: 0x04003281 RID: 12929
	public const int defaultCharacterSlotNum = 10;

	// Token: 0x04003282 RID: 12930
	public static readonly char[] kDefaultNameChars = new char[]
	{
		'0',
		'1',
		'2',
		'3',
		'4',
		'5',
		'6',
		'7',
		'8',
		'9',
		'A',
		'B',
		'C',
		'D',
		'E',
		'F',
		'G',
		'H',
		'J',
		'K',
		'L',
		'M',
		'N',
		'P',
		'Q',
		'R',
		'S',
		'T',
		'U',
		'V',
		'W',
		'X',
		'Y',
		'Z',
		'a',
		'b',
		'd',
		'e',
		'f',
		'g',
		'h',
		'i',
		'j',
		'm',
		'n',
		'q',
		'r',
		't',
		'u',
		'y'
	};

	// Token: 0x04003283 RID: 12931
	private static string _versionString = "0.0.0.0";

	// Token: 0x04003284 RID: 12932
	private static bool _audioEnabled = true;

	// Token: 0x04003285 RID: 12933
	private static string _remoteServer = "Default (Shared)";

	// Token: 0x04003286 RID: 12934
	private static string _playerName = "GuestPlayer";

	// Token: 0x04003287 RID: 12935
	private static float _musicVolume = 1f;

	// Token: 0x04003288 RID: 12936
	private static float _sfxVolume = 1f;

	// Token: 0x04003289 RID: 12937
	private static float _ambienceVolume = 1f;

	// Token: 0x0400328A RID: 12938
	private static bool _isMusicMute = false;

	// Token: 0x0400328B RID: 12939
	private static bool _isSfxMute = false;

	// Token: 0x0400328C RID: 12940
	private static bool _isAmbienceMute = false;

	// Token: 0x0400328D RID: 12941
	private static string _customDataVersion = string.Empty;

	// Token: 0x0400328E RID: 12942
	private static bool _tutorialCompleteForStatTracking = false;

	// Token: 0x0400328F RID: 12943
	private static bool _motionEnabled = true;

	// Token: 0x04003290 RID: 12944
	private static bool _damageTextEnabled = true;

	// Token: 0x04003291 RID: 12945
	private static string _preferredAuthenticator;

	// Token: 0x04003292 RID: 12946
	private static bool _isLoggedOut = false;

	// Token: 0x04003293 RID: 12947
	private static bool _isSetDressingMode = true;

	// Token: 0x04003294 RID: 12948
	private static string _customSkirtZone = string.Empty;

	// Token: 0x04003295 RID: 12949
	private static string _zoneTesterQuestLine = string.Empty;

	// Token: 0x04003296 RID: 12950
	private static bool _skipCharacterSelect = false;

	// Token: 0x04003297 RID: 12951
	private static bool _skipToZoneTester = false;

	// Token: 0x04003298 RID: 12952
	private static string _sceneToReturnTo = string.Empty;

	// Token: 0x04003299 RID: 12953
	private static string _testZoneSet = string.Empty;

	// Token: 0x0400329A RID: 12954
	private static float _entranceXCoord = 0f;

	// Token: 0x0400329B RID: 12955
	private static float _entranceZCoord = 0f;

	// Token: 0x0400329C RID: 12956
	private static VpadInput.eControlScheme _controlScheme = VpadInput.eControlScheme.TouchOnly;

	// Token: 0x0400329D RID: 12957
	private static bool _photoSensitiveFXEnabled = true;

	// Token: 0x0400329E RID: 12958
	public static Dictionary<string, Vector3> DefaultUIPosDic = new Dictionary<string, Vector3>();

	// Token: 0x0400329F RID: 12959
	public static Dictionary<string, Vector3> PersonalUIPosDic = new Dictionary<string, Vector3>();
}
