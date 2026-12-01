using System;
using System.Collections;

// Token: 0x0200072D RID: 1837
public static class EnvironmentExtensions
{
	// Token: 0x060035C3 RID: 13763 RVA: 0x0012F40C File Offset: 0x0012D60C
	public static string ZoneSetAssetBundle(this eZoneSet set)
	{
		string result = string.Empty;
		switch (set)
		{
		case eZoneSet.Cor_Spaceport:
			result = "cor_sp";
			break;
		case eZoneSet.Cor_Uscru:
			result = "cor_uscru";
			break;
		case eZoneSet.Empire:
			result = "empire";
			break;
		case eZoneSet.Tatooine:
			result = "tatooine";
			break;
		case eZoneSet.Cantina:
			result = "cantina";
			break;
		case eZoneSet.Hoth:
			result = "hoth";
			break;
		case eZoneSet.Imperial:
			result = "imperial";
			break;
		case eZoneSet.Mataou:
			result = "mataou";
			break;
		case eZoneSet.BurninKonn:
			result = "burninkonn";
			break;
		case eZoneSet.Ozu:
			result = "ozu";
			break;
		case eZoneSet.Delphon:
			result = "delphon";
			break;
		default:
			if (set != eZoneSet.Anoat)
			{
				if (set != eZoneSet.StarDestroyer)
				{
					if (set != eZoneSet.JhasKrill_Social_01)
					{
						if (set != eZoneSet.Council)
						{
							if (set != eZoneSet.Council_Social_01)
							{
								if (set != eZoneSet.ForgottenRuins_Social_01)
								{
									DebugSystem.LogError("ZoneSet is not set to a valid value");
								}
								else
								{
									result = "forgottenruins_social_01";
								}
							}
							else
							{
								result = "council_social_01";
							}
						}
						else
						{
							result = "council";
						}
					}
					else
					{
						result = "jhaskrill_social_01";
					}
				}
				else
				{
					result = "stardestroyer";
				}
			}
			else
			{
				result = "anoat";
			}
			break;
		case eZoneSet.Bespin:
			result = "bespin";
			break;
		}
		return result;
	}

	// Token: 0x04003E6B RID: 15979
	public const string DefaultStartingRegion = "BurninKonn_Social_01_Region";

	// Token: 0x04003E6C RID: 15980
	public const string DefaultZoneTesterSkirt = "Anoat_Skirt_Clear";

	// Token: 0x04003E6D RID: 15981
	public const string DefaultZoneTesterSkirtSpawn = "Anoat_Skirt_SpawnPts";

	// Token: 0x04003E6E RID: 15982
	public const eAudioEnvironment OverworldAudioEnvironment = eAudioEnvironment.Empire;

	// Token: 0x04003E6F RID: 15983
	public static Hashtable EnvironmentLocations = new Hashtable
	{
		{
			eZoneSet.Cor_Spaceport,
			"Cor_Spaceport"
		},
		{
			eZoneSet.Cor_Uscru,
			"Cor_Uscru"
		},
		{
			eZoneSet.Empire,
			"Emp"
		},
		{
			eZoneSet.Tatooine,
			"Tat"
		},
		{
			eZoneSet.Cantina,
			"Cantina"
		},
		{
			eZoneSet.Hoth,
			"Hoth"
		},
		{
			eZoneSet.Imperial,
			"Imperial"
		},
		{
			eZoneSet.Mataou,
			"Mataou"
		},
		{
			eZoneSet.BurninKonn,
			"BurninKonn"
		},
		{
			eZoneSet.BurninKonn_Social_01,
			"BurninKonn_Social_01"
		},
		{
			eZoneSet.BurninKonn_Social_02,
			"BurninKonn_Social_02"
		},
		{
			eZoneSet.BurninKonn_Social_03,
			"BurninKonn_Social_03"
		},
		{
			eZoneSet.Ozu,
			"Ozu"
		},
		{
			eZoneSet.Delphon,
			"Delphon"
		},
		{
			eZoneSet.Anoat,
			"Anoat"
		},
		{
			eZoneSet.Bespin,
			"Bespin"
		},
		{
			eZoneSet.Bespin_Social_01,
			"Bespin_Social_01"
		},
		{
			eZoneSet.Bespin_Social_02,
			"Bespin_Social_02"
		},
		{
			eZoneSet.Bespin_Social_03,
			"Bespin_Social_03"
		},
		{
			eZoneSet.Gacha_01,
			"Gacha_01"
		},
		{
			eZoneSet.StarDestroyer,
			"StarDestroyer"
		},
		{
			eZoneSet.JhasKrill_Social_01,
			"JhasKrill_Social_01"
		},
		{
			eZoneSet.ForgottenRuins_Social_01,
			"ForgottenRuins_Social_01"
		},
		{
			eZoneSet.Council,
			"Council"
		},
		{
			eZoneSet.Council_Social_01,
			"Council_Social_01"
		},
		{
			eZoneSet.Overworld,
			"Overworld"
		},
		{
			eZoneSet.Overworld02,
			"Overworld02"
		}
	};
}
