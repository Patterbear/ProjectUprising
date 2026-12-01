using System;
using UnityEngine;

// Token: 0x0200072F RID: 1839
public class GameConstants
{
	// Token: 0x17000744 RID: 1860
	// (get) Token: 0x060035CB RID: 13771 RVA: 0x0012F720 File Offset: 0x0012D920
	public static Color DefaultPlayerTextColor
	{
		get
		{
			return GlobalUIData.Instance.playerTextColor;
		}
	}

	// Token: 0x04003E76 RID: 15990
	public static bool ProductSupportsRealtimeShadows = true;

	// Token: 0x04003E77 RID: 15991
	public static LightShadows ShadowType = LightShadows.Hard;

	// Token: 0x04003E78 RID: 15992
	public static Vector3 MainLightRotation = new Vector3(60f, -80f, 180f);

	// Token: 0x04003E79 RID: 15993
	public static bool UsePixie = false;

	// Token: 0x04003E7A RID: 15994
	public static bool DisplayGestureTutorials = true;

	// Token: 0x04003E7B RID: 15995
	public static bool DisplayMotdOnLogin = false;

	// Token: 0x04003E7C RID: 15996
	public static bool UseHealthAndManaOrbs = false;

	// Token: 0x04003E7D RID: 15997
	public static Color DefaultDialogueColor = Color.white;

	// Token: 0x04003E7E RID: 15998
	public static bool UseCustomDialogueColors = false;

	// Token: 0x04003E7F RID: 15999
	public static int TierMax = 5;

	// Token: 0x04003E80 RID: 16000
	public static float RemoveEnemyDelay = 20f;

	// Token: 0x04003E81 RID: 16001
	public static bool DisablePrefabMaker = false;

	// Token: 0x04003E82 RID: 16002
	public static bool DisableMaterialGeneration = false;

	// Token: 0x04003E83 RID: 16003
	public static bool ProductSupportsSpecularReflection = true;

	// Token: 0x04003E84 RID: 16004
	public static bool GachaInItsOwnScene = true;

	// Token: 0x04003E85 RID: 16005
	public static bool SaveItemsSeen = true;

	// Token: 0x04003E86 RID: 16006
	public static bool UseDungeonEnterUI = false;

	// Token: 0x04003E87 RID: 16007
	public static bool UseOverworldSavedPositions = false;

	// Token: 0x04003E88 RID: 16008
	public static bool AllowReviveOnVeryHardDifficulty = true;

	// Token: 0x04003E89 RID: 16009
	public static string PrivacyPolicyURL = "http://privacy-policy.truste.com/certified-policy/mobile/app/en/StarWarsUprising.com/index.html";

	// Token: 0x04003E8A RID: 16010
	public static string ForumsURL = "http://community.kabam.com/forums/forumdisplay.php?1317-Star-Wars-Uprising";
}
