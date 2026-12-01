using System;

namespace EB.Sparx
{
	// Token: 0x020007F6 RID: 2038
	public enum eResponseCode
	{
		// Token: 0x040043EA RID: 17386
		Unknown = -1,
		// Token: 0x040043EB RID: 17387
		Success,
		// Token: 0x040043EC RID: 17388
		InsufficientStamina,
		// Token: 0x040043ED RID: 17389
		InsufficientHardCurrency,
		// Token: 0x040043EE RID: 17390
		PlayerNotFound,
		// Token: 0x040043EF RID: 17391
		InvalidGoldAmount,
		// Token: 0x040043F0 RID: 17392
		InsufficientSoftCurrency,
		// Token: 0x040043F1 RID: 17393
		InvalidArgument,
		// Token: 0x040043F2 RID: 17394
		CharacterNotFound,
		// Token: 0x040043F3 RID: 17395
		FailedUpdateCharacter,
		// Token: 0x040043F4 RID: 17396
		FailedLoadData,
		// Token: 0x040043F5 RID: 17397
		FailedSendPartyStartNotification,
		// Token: 0x040043F6 RID: 17398
		FailedComputingPowerUp,
		// Token: 0x040043F7 RID: 17399
		DbError,
		// Token: 0x040043F8 RID: 17400
		PortraitOperationLocked,
		// Token: 0x040043F9 RID: 17401
		PortraitNotReady,
		// Token: 0x040043FA RID: 17402
		InsufficientSocialCurrency,
		// Token: 0x040043FB RID: 17403
		TooManyPlayersForDungeon,
		// Token: 0x040043FC RID: 17404
		InvalidRelicMachine,
		// Token: 0x040043FD RID: 17405
		InvalidDungeon,
		// Token: 0x040043FE RID: 17406
		InvalidLayout,
		// Token: 0x040043FF RID: 17407
		CharacterWasNotInDungeon,
		// Token: 0x04004400 RID: 17408
		GoldCheatDetected,
		// Token: 0x04004401 RID: 17409
		LootCheatDetected,
		// Token: 0x04004402 RID: 17410
		ItemDoesNotExist,
		// Token: 0x04004403 RID: 17411
		SpiritsCheatDetected,
		// Token: 0x04004404 RID: 17412
		SpiritsNotFound,
		// Token: 0x04004405 RID: 17413
		DebugEndpointNotAvailable,
		// Token: 0x04004406 RID: 17414
		InvalidNewCharacter,
		// Token: 0x04004407 RID: 17415
		XPCheatDetected,
		// Token: 0x04004408 RID: 17416
		CharacterMustBeInOwnDungeon,
		// Token: 0x04004409 RID: 17417
		DungeonPartyInvalid,
		// Token: 0x0400440A RID: 17418
		NameNotSet,
		// Token: 0x0400440B RID: 17419
		FriendNotFound,
		// Token: 0x0400440C RID: 17420
		FriendExist,
		// Token: 0x0400440D RID: 17421
		FriendRequestCantInviteYourself,
		// Token: 0x0400440E RID: 17422
		FriendRequestAlreadyMutual,
		// Token: 0x0400440F RID: 17423
		FriendRequestAlreadyRequested,
		// Token: 0x04004410 RID: 17424
		FriendRequestNotFound,
		// Token: 0x04004411 RID: 17425
		FriendNotMutual,
		// Token: 0x04004412 RID: 17426
		UserMessageNotFound,
		// Token: 0x04004413 RID: 17427
		MessageNotFound,
		// Token: 0x04004414 RID: 17428
		MessagePrizesNotFound,
		// Token: 0x04004415 RID: 17429
		MessageParamsNotFound,
		// Token: 0x04004416 RID: 17430
		PrizeNotFound,
		// Token: 0x04004417 RID: 17431
		InvalidPrize,
		// Token: 0x04004418 RID: 17432
		MessageListingFailed,
		// Token: 0x04004419 RID: 17433
		MailNotFound,
		// Token: 0x0400441A RID: 17434
		MailPrizesNotFound,
		// Token: 0x0400441B RID: 17435
		MailParamsNotFound,
		// Token: 0x0400441C RID: 17436
		InvalidTransactionId,
		// Token: 0x0400441D RID: 17437
		FailedGetAdminMailId,
		// Token: 0x0400441E RID: 17438
		PortraitStorageError,
		// Token: 0x0400441F RID: 17439
		InvalidLootListName,
		// Token: 0x04004420 RID: 17440
		ErrorParsingLootList,
		// Token: 0x04004421 RID: 17441
		TooManyCharacters,
		// Token: 0x04004422 RID: 17442
		InvalidServerDataVersion,
		// Token: 0x04004423 RID: 17443
		DuplicatedServerDataVersion,
		// Token: 0x04004424 RID: 17444
		ServerDataVersionActive,
		// Token: 0x04004425 RID: 17445
		ServerDataVersionInactive,
		// Token: 0x04004426 RID: 17446
		ServerDataSingleActiveForClientVersion,
		// Token: 0x04004427 RID: 17447
		ServerDataNoCurrentVersion,
		// Token: 0x04004428 RID: 17448
		ServerDataNotReady,
		// Token: 0x04004429 RID: 17449
		ServerDataInvalidVersionId,
		// Token: 0x0400442A RID: 17450
		ServerDataVersionNotReady,
		// Token: 0x0400442B RID: 17451
		NotEnoughInventorySlots,
		// Token: 0x0400442C RID: 17452
		InventorySlotLimitReached,
		// Token: 0x0400442D RID: 17453
		ApiVersionNotFound,
		// Token: 0x0400442E RID: 17454
		ApiVersionContainsClientVersion,
		// Token: 0x0400442F RID: 17455
		PrizeAlreadyClaimed,
		// Token: 0x04004430 RID: 17456
		SpiritSlotsFull,
		// Token: 0x04004431 RID: 17457
		ErrorParsingSpirit,
		// Token: 0x04004432 RID: 17458
		InvalidSpiritName,
		// Token: 0x04004433 RID: 17459
		FTESpiritAlreadyRedeemed,
		// Token: 0x04004434 RID: 17460
		InvalidClientVersion,
		// Token: 0x04004435 RID: 17461
		InvalidServerData,
		// Token: 0x04004436 RID: 17462
		FreeSpiritNotAvailable,
		// Token: 0x04004437 RID: 17463
		InvalidTreasureSpotType,
		// Token: 0x04004438 RID: 17464
		InsufficientTreasureSpotToken,
		// Token: 0x04004439 RID: 17465
		CharacterIsRunningNewVersion,
		// Token: 0x0400443A RID: 17466
		RecordNotFound,
		// Token: 0x0400443B RID: 17467
		NotImplemented,
		// Token: 0x0400443C RID: 17468
		DbDuplicatedKey,
		// Token: 0x0400443D RID: 17469
		InsufficientPermissions,
		// Token: 0x0400443E RID: 17470
		TooManyGuildMember,
		// Token: 0x0400443F RID: 17471
		AlreadyInAGuild,
		// Token: 0x04004440 RID: 17472
		NotGuildMember,
		// Token: 0x04004441 RID: 17473
		OperationOnGuildMaster,
		// Token: 0x04004442 RID: 17474
		OnlyAllowedForGuildOfficer,
		// Token: 0x04004443 RID: 17475
		InvalidGuildRole,
		// Token: 0x04004444 RID: 17476
		NotInvitedToGuild,
		// Token: 0x04004445 RID: 17477
		GuildNameUsed,
		// Token: 0x04004446 RID: 17478
		InvalidGuildSearchToken,
		// Token: 0x04004447 RID: 17479
		InvalidGuildDescription,
		// Token: 0x04004448 RID: 17480
		InvalidGuildRecruitmentMode,
		// Token: 0x04004449 RID: 17481
		GuildIsClosed,
		// Token: 0x0400444A RID: 17482
		InvalidGuildApplication,
		// Token: 0x0400444B RID: 17483
		TooManyGuildApplications,
		// Token: 0x0400444C RID: 17484
		GuildJoinPending,
		// Token: 0x0400444D RID: 17485
		GuildApplicationAlreadySent,
		// Token: 0x0400444E RID: 17486
		ExternalCommandFailed,
		// Token: 0x0400444F RID: 17487
		InvalidGuildCost,
		// Token: 0x04004450 RID: 17488
		InvalidGachaSet,
		// Token: 0x04004451 RID: 17489
		StaleData,
		// Token: 0x04004452 RID: 17490
		InvalidGuildName,
		// Token: 0x04004453 RID: 17491
		GuildNameAlreadyTaken,
		// Token: 0x04004454 RID: 17492
		QuestCatalogNotFound,
		// Token: 0x04004455 RID: 17493
		QuestPathNotFound,
		// Token: 0x04004456 RID: 17494
		QuestNotFound,
		// Token: 0x04004457 RID: 17495
		QuestDifficultyNotFound,
		// Token: 0x04004458 RID: 17496
		QuestPathCanNotBeCancelled,
		// Token: 0x04004459 RID: 17497
		QuestPathCanNotBeForced,
		// Token: 0x0400445A RID: 17498
		QuestPrereqNotMet,
		// Token: 0x0400445B RID: 17499
		QuestBeatQuestNotCompleted,
		// Token: 0x0400445C RID: 17500
		QuestXpNaN,
		// Token: 0x0400445D RID: 17501
		QuestAlreadyCompleted,
		// Token: 0x0400445E RID: 17502
		MissionCatalogNotFound,
		// Token: 0x0400445F RID: 17503
		MissionNotFound,
		// Token: 0x04004460 RID: 17504
		ErrorPickingMission,
		// Token: 0x04004461 RID: 17505
		MissionCanNotBeStarted,
		// Token: 0x04004462 RID: 17506
		MissionDataMissing,
		// Token: 0x04004463 RID: 17507
		MissionExpired,
		// Token: 0x04004464 RID: 17508
		MissionSpiritRequirementError,
		// Token: 0x04004465 RID: 17509
		MissionNotStarted,
		// Token: 0x04004466 RID: 17510
		MissionNotCompletedYet,
		// Token: 0x04004467 RID: 17511
		SpiritAlreadyInMission,
		// Token: 0x04004468 RID: 17512
		InsufficientShards,
		// Token: 0x04004469 RID: 17513
		SpiritInSet,
		// Token: 0x0400446A RID: 17514
		DungeonNotCompleted,
		// Token: 0x0400446B RID: 17515
		QuestNotAccepted,
		// Token: 0x0400446C RID: 17516
		InvalidCharacterName,
		// Token: 0x0400446D RID: 17517
		SpiritInMission,
		// Token: 0x0400446E RID: 17518
		FailedGrantTutorialGachaToken,
		// Token: 0x0400446F RID: 17519
		InvalidCharacterData,
		// Token: 0x04004470 RID: 17520
		NoLeaderboardDataProvider,
		// Token: 0x04004471 RID: 17521
		FactionReputationCapNotSet,
		// Token: 0x04004472 RID: 17522
		MissionQueueFull,
		// Token: 0x04004473 RID: 17523
		MissionFactionNotMatch,
		// Token: 0x04004474 RID: 17524
		InvalidQueueToRefresh,
		// Token: 0x04004475 RID: 17525
		NoLiveSectorBattle,
		// Token: 0x04004476 RID: 17526
		InvalidStarSystemData,
		// Token: 0x04004477 RID: 17527
		InsufficientBattlePlans,
		// Token: 0x04004478 RID: 17528
		CharacterNameAlreadyTaken,
		// Token: 0x04004479 RID: 17529
		NoPreparingSectorBattle,
		// Token: 0x0400447A RID: 17530
		BattleInstanceNotFound,
		// Token: 0x0400447B RID: 17531
		BattleConfigNotFound,
		// Token: 0x0400447C RID: 17532
		SalvageResultNotFound,
		// Token: 0x0400447D RID: 17533
		UnknownArmoryType,
		// Token: 0x0400447E RID: 17534
		BluePrintNotCompleted,
		// Token: 0x0400447F RID: 17535
		ArmoryAlreadyRewarded,
		// Token: 0x04004480 RID: 17536
		ArmoryThingNotFound,
		// Token: 0x04004481 RID: 17537
		ArmoryConfigNotFound,
		// Token: 0x04004482 RID: 17538
		InstantCompleteCheatDetected,
		// Token: 0x04004483 RID: 17539
		ArmoryThingUndiscoveredAndUncompleted,
		// Token: 0x04004484 RID: 17540
		Profanity,
		// Token: 0x04004485 RID: 17541
		CharacterNameBlackList,
		// Token: 0x04004486 RID: 17542
		ReviveCostNotFound,
		// Token: 0x04004487 RID: 17543
		StartingHcNotFound,
		// Token: 0x04004488 RID: 17544
		CharacterSlotCostNotFound,
		// Token: 0x04004489 RID: 17545
		TitleNotAvailable,
		// Token: 0x0400448A RID: 17546
		GuildRankOutOfRange,
		// Token: 0x0400448B RID: 17547
		TitleNotFound,
		// Token: 0x0400448C RID: 17548
		AlreadyHasTitle,
		// Token: 0x0400448D RID: 17549
		NotEnoughCost,
		// Token: 0x0400448E RID: 17550
		FactionRepNotExist,
		// Token: 0x0400448F RID: 17551
		MissionInProgressQueueFull,
		// Token: 0x04004490 RID: 17552
		InvalidReadinessToBattlePlanRate,
		// Token: 0x04004491 RID: 17553
		QuestCheaterLineHasNoTasks,
		// Token: 0x04004492 RID: 17554
		UidAlreadyInChatBlockList,
		// Token: 0x04004493 RID: 17555
		UidNotFoundInChatBlockList,
		// Token: 0x04004494 RID: 17556
		NameChangeCostNotFound,
		// Token: 0x04004495 RID: 17557
		UpdateNameFailed,
		// Token: 0x04004496 RID: 17558
		SameAsOldName,
		// Token: 0x04004497 RID: 17559
		InvalidOpportunity = 173,
		// Token: 0x04004498 RID: 17560
		ServerDataVersionAlreadyExists,
		// Token: 0x04004499 RID: 17561
		InvalidItemIngredients,
		// Token: 0x0400449A RID: 17562
		ItemNotAtMaxLevel,
		// Token: 0x0400449B RID: 17563
		ItemDoesNotEvolve,
		// Token: 0x0400449C RID: 17564
		ItemMissingIngredients,
		// Token: 0x0400449D RID: 17565
		MetaPowerNotMet
	}
}
