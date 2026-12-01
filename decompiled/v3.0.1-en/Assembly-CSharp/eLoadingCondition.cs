using System;

// Token: 0x0200037E RID: 894
public enum eLoadingCondition
{
	// Token: 0x0400180E RID: 6158
	[ConditionUsage("HierarchyHelper")]
	GameState,
	// Token: 0x0400180F RID: 6159
	[ConditionUsage("HierarchyHelper")]
	ZoneSet,
	// Token: 0x04001810 RID: 6160
	[ConditionUsage("Tutorial")]
	[ConditionUsage("HierarchyHelper")]
	QuestComplete,
	// Token: 0x04001811 RID: 6161
	[ConditionUsage("HierarchyHelper")]
	QuestCurrent,
	// Token: 0x04001812 RID: 6162
	[ConditionUsage("HierarchyHelper")]
	Dungeon,
	// Token: 0x04001813 RID: 6163
	[ConditionUsage("HierarchyHelper")]
	ScreenRatio,
	// Token: 0x04001814 RID: 6164
	[ConditionUsage("HierarchyHelper")]
	CharacterClass,
	// Token: 0x04001815 RID: 6165
	[ConditionUsage("HierarchyHelper")]
	SpiritRealmDungeon,
	// Token: 0x04001816 RID: 6166
	[ConditionUsage("HierarchyHelper")]
	DungeonElement,
	// Token: 0x04001817 RID: 6167
	[ConditionUsage("LoadingScreenTips")]
	[ConditionUsage("LootLists")]
	CharacterLevel,
	// Token: 0x04001818 RID: 6168
	[ConditionUsage("LoadingScreenTips")]
	StatValue,
	// Token: 0x04001819 RID: 6169
	[ConditionUsage("LoadingScreenTips")]
	DungeonCompleted,
	// Token: 0x0400181A RID: 6170
	[ConditionUsage("LoadingScreenTips")]
	HasSpirit,
	// Token: 0x0400181B RID: 6171
	[ConditionUsage("LoadingScreenTips")]
	Tickets,
	// Token: 0x0400181C RID: 6172
	[ConditionUsage("LoadingScreenTips")]
	Friends,
	// Token: 0x0400181D RID: 6173
	Conversation,
	// Token: 0x0400181E RID: 6174
	EventOccurence,
	// Token: 0x0400181F RID: 6175
	FactionLevel,
	// Token: 0x04001820 RID: 6176
	[ConditionUsage("StoryQuestLineComplete")]
	[ConditionUsage("HierarchyHelper")]
	StoryQuestLineComplete,
	// Token: 0x04001821 RID: 6177
	[ConditionUsage("HierarchyHelper")]
	StoryTaskComplete,
	// Token: 0x04001822 RID: 6178
	[ConditionUsage("Playmaker")]
	HasGear,
	// Token: 0x04001823 RID: 6179
	[ConditionUsage("Playmaker")]
	CanEvo,
	// Token: 0x04001824 RID: 6180
	[ConditionUsage("Playmaker")]
	CanPowerUp,
	// Token: 0x04001825 RID: 6181
	[ConditionUsage("HierarchyHelper")]
	AudioSocialRegion,
	// Token: 0x04001826 RID: 6182
	[ConditionUsage("Playmaker")]
	IsItemEquipped,
	// Token: 0x04001827 RID: 6183
	[ConditionUsage("HierarchyHelper")]
	PartySize,
	// Token: 0x04001828 RID: 6184
	[ConditionUsage("HierarchyHelper")]
	IsFlagCompleted,
	// Token: 0x04001829 RID: 6185
	[ConditionUsage("HierarchyHelper")]
	CharactersInDungeonCount,
	// Token: 0x0400182A RID: 6186
	[ConditionUsage("LootLists")]
	StoryActNumber,
	// Token: 0x0400182B RID: 6187
	[ConditionUsage("LootLists")]
	PrimaryFaction,
	// Token: 0x0400182C RID: 6188
	[ConditionUsage("LootLists")]
	DungeonLevel,
	// Token: 0x0400182D RID: 6189
	StoryTaskActive,
	// Token: 0x0400182E RID: 6190
	StoryQuestLineActive,
	// Token: 0x0400182F RID: 6191
	HasAbility
}
