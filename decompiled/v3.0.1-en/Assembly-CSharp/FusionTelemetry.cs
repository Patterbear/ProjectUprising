using System;
using System.Collections;
using EB;
using EB.Sparx;
using MATSDK;
using UnityEngine;

// Token: 0x020004CD RID: 1229
public class FusionTelemetry
{
	// Token: 0x06002863 RID: 10339 RVA: 0x000EF8A4 File Offset: 0x000EDAA4
	public static void PostEvent(FusionTelemetry.eTelemetryEvents evt, int count = 1, object objectParams = null, bool flushImmediately = false)
	{
		if (objectParams is Hashtable && CharacterManager.HasBeenCreated)
		{
			Hashtable hashtable = objectParams as Hashtable;
			CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
			if (currentCharacter != null)
			{
				hashtable["character_id"] = currentCharacter.Id;
			}
		}
		DebugSystem.Log(string.Concat(new object[]
		{
			"Posting BI Event: ",
			evt,
			" with data: ",
			JSON.Stringify((Hashtable)objectParams)
		}), LogType.Log);
		Telemetry.Event(evt.ToString(), count, objectParams);
		if (flushImmediately)
		{
			Telemetry.Flush();
		}
	}

	// Token: 0x06002864 RID: 10340 RVA: 0x000EF94C File Offset: 0x000EDB4C
	public static void Flush()
	{
		Telemetry.Flush();
	}

	// Token: 0x06002865 RID: 10341 RVA: 0x000EF954 File Offset: 0x000EDB54
	public static void TutorialComplete()
	{
		UserData.TutorialCompleteForStatTracking = true;
		UserData.SerializePrefs();
		Telemetry.TutorialComplete();
	}

	// Token: 0x06002866 RID: 10342 RVA: 0x000EF968 File Offset: 0x000EDB68
	public static void LevelUp(int level)
	{
		try
		{
			MATBinding.SetUserId(Hub.Instance.LoginManager.LocalUserId.ToString());
			MATBinding.SetEventLevel(level);
			MATBinding.MeasureEvent("level_achieved");
		}
		catch
		{
		}
	}

	// Token: 0x06002867 RID: 10343 RVA: 0x000EF9C8 File Offset: 0x000EDBC8
	public static void PostPrologueEvent(FusionTelemetry.eTutorialEvent evt)
	{
		CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
		Hashtable hashtable = FusionTelemetry.CreateEventTable(currentCharacter);
		hashtable["event_type"] = evt;
		FusionTelemetry.PostEvent(FusionTelemetry.eTelemetryEvents.PROLOGUE, 1, hashtable, false);
		if (evt == FusionTelemetry.eTutorialEvent.TutorialComplete)
		{
			FusionTelemetry.TutorialComplete();
		}
	}

	// Token: 0x06002868 RID: 10344 RVA: 0x000EFA10 File Offset: 0x000EDC10
	public static Hashtable CreateEventTable(CharacterRecord character)
	{
		Hashtable hashtable = new Hashtable();
		if (character != null)
		{
			hashtable["character_id"] = character.Id;
			hashtable["character_class"] = character.GeneralRecord.CharacterRace;
			hashtable["character_level"] = character.GeneralRecord.level;
		}
		return hashtable;
	}

	// Token: 0x06002869 RID: 10345 RVA: 0x000EFA78 File Offset: 0x000EDC78
	public static void PostCharacterCreateEvent(FusionTelemetry.eCharacterCreateEvent evt, RaceModel species = null, eGender? gender = null, int customizationOption = 0, eCustomizeType? customizationType = null, string firstName = null, string lastName = null, eResponseCode response = eResponseCode.Success)
	{
		if (evt == FusionTelemetry.eCharacterCreateEvent.StartCharacterCreate)
		{
			FusionTelemetry._characterCreateStartTime = EB.Time.Now;
		}
		Hashtable hashtable = new Hashtable();
		hashtable["event_type"] = evt;
		if (species != null)
		{
			hashtable["species"] = species.internalName;
		}
		if (gender != null)
		{
			hashtable["gender"] = gender.Value;
		}
		if (customizationOption != 0)
		{
			hashtable["customization_option"] = customizationOption;
		}
		if (customizationType != null)
		{
			hashtable["customization_type"] = customizationType.Value;
		}
		if (firstName != null)
		{
			hashtable["first_name"] = firstName;
		}
		if (lastName != null)
		{
			hashtable["last_name"] = lastName;
		}
		if (response != eResponseCode.Success)
		{
			hashtable["sparx_error"] = response;
		}
		if (FusionTelemetry._characterCreateStartTime != 0)
		{
			hashtable["time_since_create_start"] = EB.Time.Now - FusionTelemetry._characterCreateStartTime;
		}
		FusionTelemetry.PostEvent(FusionTelemetry.eTelemetryEvents.CHARACTER_CREATE_FLOW, 1, hashtable, false);
	}

	// Token: 0x04003205 RID: 12805
	private static int _characterCreateStartTime;

	// Token: 0x020004CE RID: 1230
	public enum eTelemetryEvents
	{
		// Token: 0x04003207 RID: 12807
		DUNGEON_DETAILS,
		// Token: 0x04003208 RID: 12808
		DUNGEON_LOG,
		// Token: 0x04003209 RID: 12809
		DUNGEON_GATES,
		// Token: 0x0400320A RID: 12810
		GEAR_ACQUIRED,
		// Token: 0x0400320B RID: 12811
		GEAR_PURCHASED,
		// Token: 0x0400320C RID: 12812
		GEAR_SALE,
		// Token: 0x0400320D RID: 12813
		INVENTORY,
		// Token: 0x0400320E RID: 12814
		PAYMENTS,
		// Token: 0x0400320F RID: 12815
		PAYMENTS_PAGE_LANDING,
		// Token: 0x04003210 RID: 12816
		SPIRIT_ACQUISITION,
		// Token: 0x04003211 RID: 12817
		SPIRIT_FUSE,
		// Token: 0x04003212 RID: 12818
		SPIRIT_PURCHASE,
		// Token: 0x04003213 RID: 12819
		SPIRIT_SALE,
		// Token: 0x04003214 RID: 12820
		USERS,
		// Token: 0x04003215 RID: 12821
		CHAT,
		// Token: 0x04003216 RID: 12822
		PURCHASES,
		// Token: 0x04003217 RID: 12823
		QUEST_COMPLETE,
		// Token: 0x04003218 RID: 12824
		QUEST_OBJECTIVE_COMPLETE,
		// Token: 0x04003219 RID: 12825
		CHARACTER_SELECT,
		// Token: 0x0400321A RID: 12826
		SESSION,
		// Token: 0x0400321B RID: 12827
		LEVEL_LOAD,
		// Token: 0x0400321C RID: 12828
		START_FLOW,
		// Token: 0x0400321D RID: 12829
		PROLOGUE,
		// Token: 0x0400321E RID: 12830
		DIALOGUE,
		// Token: 0x0400321F RID: 12831
		OVERWORLD,
		// Token: 0x04003220 RID: 12832
		OFFER_PRESENTED,
		// Token: 0x04003221 RID: 12833
		OFFER_ACCEPTED,
		// Token: 0x04003222 RID: 12834
		OFFER_REJECTED,
		// Token: 0x04003223 RID: 12835
		ABILITY_USED,
		// Token: 0x04003224 RID: 12836
		ARMORY_SELECT_APPEARANCE,
		// Token: 0x04003225 RID: 12837
		ARMORY_USE_APPEARANCE,
		// Token: 0x04003226 RID: 12838
		CHARACTER_CREATE_FLOW
	}

	// Token: 0x020004CF RID: 1231
	public enum ePurchaseType
	{
		// Token: 0x04003228 RID: 12840
		Revive,
		// Token: 0x04003229 RID: 12841
		SpiritGacha,
		// Token: 0x0400322A RID: 12842
		StaminaRefill,
		// Token: 0x0400322B RID: 12843
		SpiritSlots,
		// Token: 0x0400322C RID: 12844
		InventorySlots
	}

	// Token: 0x020004D0 RID: 1232
	public enum eStartEvent
	{
		// Token: 0x0400322E RID: 12846
		Started,
		// Token: 0x0400322F RID: 12847
		StartLoaded,
		// Token: 0x04003230 RID: 12848
		LoginStarted,
		// Token: 0x04003231 RID: 12849
		LoginLoaded,
		// Token: 0x04003232 RID: 12850
		NameSelectStarted,
		// Token: 0x04003233 RID: 12851
		NameSelectLoaded,
		// Token: 0x04003234 RID: 12852
		CharacterSelectStarted,
		// Token: 0x04003235 RID: 12853
		CharacterSelectLoaded,
		// Token: 0x04003236 RID: 12854
		CharacterCreateStarted,
		// Token: 0x04003237 RID: 12855
		CharacterCreateLoaded,
		// Token: 0x04003238 RID: 12856
		CharacterBasicsSelected,
		// Token: 0x04003239 RID: 12857
		FirstLoadStarted,
		// Token: 0x0400323A RID: 12858
		PrologueStarted
	}

	// Token: 0x020004D1 RID: 1233
	public enum eTutorialEvent
	{
		// Token: 0x0400323C RID: 12860
		SelectGender,
		// Token: 0x0400323D RID: 12861
		CreateCharacter,
		// Token: 0x0400323E RID: 12862
		StartCrawl,
		// Token: 0x0400323F RID: 12863
		EndCrawl,
		// Token: 0x04003240 RID: 12864
		TapFirstDialogue,
		// Token: 0x04003241 RID: 12865
		TapToMove,
		// Token: 0x04003242 RID: 12866
		TapToAttack,
		// Token: 0x04003243 RID: 12867
		TapOnObject,
		// Token: 0x04003244 RID: 12868
		TapToPlaceCrystals,
		// Token: 0x04003245 RID: 12869
		DoubleTapToRoll,
		// Token: 0x04003246 RID: 12870
		TapOnBactaStation,
		// Token: 0x04003247 RID: 12871
		TapToAutoAttack,
		// Token: 0x04003248 RID: 12872
		OpenFirstGate,
		// Token: 0x04003249 RID: 12873
		TapOn2ndBactaStation,
		// Token: 0x0400324A RID: 12874
		TapOn2ndGate,
		// Token: 0x0400324B RID: 12875
		TapOnStorageCrate,
		// Token: 0x0400324C RID: 12876
		UseDirectional,
		// Token: 0x0400324D RID: 12877
		DefeatTryken,
		// Token: 0x0400324E RID: 12878
		TapOnPortraitEquipTutorial,
		// Token: 0x0400324F RID: 12879
		TapOnInventory,
		// Token: 0x04003250 RID: 12880
		TapOnPistol,
		// Token: 0x04003251 RID: 12881
		EquipGun,
		// Token: 0x04003252 RID: 12882
		TeachQuestionButtonOnDungeonScreen,
		// Token: 0x04003253 RID: 12883
		TapOnPortraitLevelUpTutorial,
		// Token: 0x04003254 RID: 12884
		LevelUpPistol,
		// Token: 0x04003255 RID: 12885
		DefeatKhalu,
		// Token: 0x04003256 RID: 12886
		TapOnPortraitUpgradeTutorial,
		// Token: 0x04003257 RID: 12887
		UpgradePistol,
		// Token: 0x04003258 RID: 12888
		TapMapIcon,
		// Token: 0x04003259 RID: 12889
		TapWorld,
		// Token: 0x0400325A RID: 12890
		TapSocialSpace,
		// Token: 0x0400325B RID: 12891
		TutorialComplete
	}

	// Token: 0x020004D2 RID: 1234
	public enum eCharacterCreateEvent
	{
		// Token: 0x0400325D RID: 12893
		StartCharacterCreate,
		// Token: 0x0400325E RID: 12894
		Heartbeat,
		// Token: 0x0400325F RID: 12895
		SelectSpecies,
		// Token: 0x04003260 RID: 12896
		SwitchGenderOnSpecies,
		// Token: 0x04003261 RID: 12897
		SelectSettingsButton,
		// Token: 0x04003262 RID: 12898
		FinishSpeciesGenderSelection,
		// Token: 0x04003263 RID: 12899
		ChangeCustomizationOption,
		// Token: 0x04003264 RID: 12900
		ChangeCustomizationType,
		// Token: 0x04003265 RID: 12901
		SelectRandomizedCustomizations,
		// Token: 0x04003266 RID: 12902
		SelectRandomOnFirstName,
		// Token: 0x04003267 RID: 12903
		SelectRandomOnLastName,
		// Token: 0x04003268 RID: 12904
		InputClicked,
		// Token: 0x04003269 RID: 12905
		InputSubmitted,
		// Token: 0x0400326A RID: 12906
		SwitchGenderOnCustomizationScreen,
		// Token: 0x0400326B RID: 12907
		FinishCharacterOptions,
		// Token: 0x0400326C RID: 12908
		NameRejected
	}
}
