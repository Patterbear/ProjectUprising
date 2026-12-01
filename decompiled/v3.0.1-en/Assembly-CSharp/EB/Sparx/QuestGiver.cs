using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000873 RID: 2163
	public class QuestGiver
	{
		// Token: 0x170009B0 RID: 2480
		// (get) Token: 0x06003F5E RID: 16222 RVA: 0x00153CEC File Offset: 0x00151EEC
		// (set) Token: 0x06003F5F RID: 16223 RVA: 0x00153CF4 File Offset: 0x00151EF4
		public string Id { get; private set; }

		// Token: 0x170009B1 RID: 2481
		// (get) Token: 0x06003F60 RID: 16224 RVA: 0x00153D00 File Offset: 0x00151F00
		// (set) Token: 0x06003F61 RID: 16225 RVA: 0x00153D08 File Offset: 0x00151F08
		public QuestGiver.eType Type { get; private set; }

		// Token: 0x170009B2 RID: 2482
		// (get) Token: 0x06003F62 RID: 16226 RVA: 0x00153D14 File Offset: 0x00151F14
		// (set) Token: 0x06003F63 RID: 16227 RVA: 0x00153D1C File Offset: 0x00151F1C
		public string CharacterName { get; private set; }

		// Token: 0x170009B3 RID: 2483
		// (get) Token: 0x06003F64 RID: 16228 RVA: 0x00153D28 File Offset: 0x00151F28
		// (set) Token: 0x06003F65 RID: 16229 RVA: 0x00153D30 File Offset: 0x00151F30
		public OverworldPOI POI { get; private set; }

		// Token: 0x170009B4 RID: 2484
		// (get) Token: 0x06003F66 RID: 16230 RVA: 0x00153D3C File Offset: 0x00151F3C
		public int POIID
		{
			get
			{
				return (this.POI == null) ? -1 : this.POI.ID;
			}
		}

		// Token: 0x170009B5 RID: 2485
		// (get) Token: 0x06003F67 RID: 16231 RVA: 0x00153D5C File Offset: 0x00151F5C
		public string POIOverworldRegion
		{
			get
			{
				return (this.POI == null) ? string.Empty : this.POI.OverworldRegion;
			}
		}

		// Token: 0x170009B6 RID: 2486
		// (get) Token: 0x06003F68 RID: 16232 RVA: 0x00153D8C File Offset: 0x00151F8C
		// (set) Token: 0x06003F69 RID: 16233 RVA: 0x00153D94 File Offset: 0x00151F94
		public string WorldID { get; private set; }

		// Token: 0x170009B7 RID: 2487
		// (get) Token: 0x06003F6A RID: 16234 RVA: 0x00153DA0 File Offset: 0x00151FA0
		public string Description
		{
			get
			{
				return this._description;
			}
		}

		// Token: 0x06003F6B RID: 16235 RVA: 0x00153DB0 File Offset: 0x00151FB0
		public override bool Equals(object obj)
		{
			return obj is QuestGiver && (QuestGiver)obj == this;
		}

		// Token: 0x06003F6C RID: 16236 RVA: 0x00153DD4 File Offset: 0x00151FD4
		public override int GetHashCode()
		{
			return string.IsNullOrEmpty(this.Id) ? 0 : this.Id.GetHashCode();
		}

		// Token: 0x06003F6D RID: 16237 RVA: 0x00153E04 File Offset: 0x00152004
		public static QuestGiver.eType ParseQuestGiverType(string typeString)
		{
			QuestGiver.eType result = QuestGiver.eType.Unkown;
			switch (typeString)
			{
			case "poi":
				result = QuestGiver.eType.POI;
				break;
			case "npc":
				result = QuestGiver.eType.Character;
				break;
			case "world":
				result = QuestGiver.eType.World;
				break;
			}
			return result;
		}

		// Token: 0x06003F6E RID: 16238 RVA: 0x00153E98 File Offset: 0x00152098
		private void ParseTypeSpecificData(QuestGiver.eType type, Hashtable data)
		{
			switch (type)
			{
			case QuestGiver.eType.Character:
				this.CharacterName = Dot.String("npc", data, string.Empty);
				break;
			case QuestGiver.eType.POI:
				break;
			case QuestGiver.eType.World:
				this.WorldID = Dot.String("world", data, string.Empty);
				return;
			default:
				return;
			}
			Hashtable hashtable = Dot.Object("poi", data, null);
			this.POI = ((hashtable == null) ? null : OverworldPOI.CreateOrFindPOI(hashtable));
		}

		// Token: 0x06003F6F RID: 16239 RVA: 0x00153F20 File Offset: 0x00152120
		public static string GetRewardString(string npc)
		{
			QuestGiver questGiver = StoryDataInterface.FindQuestGiver(npc);
			if (questGiver == null)
			{
				Debug.LogError("Null quest giver - can't set description!", new object[0]);
				return string.Empty;
			}
			CharacterModel questGiverCharacterModel = StoryQuestGiverManager.GetQuestGiverCharacterModel(questGiver);
			string text = (!(questGiverCharacterModel != null)) ? "INVALID_CHARACTER" : GlobalStringData.GetLocalizedString(questGiverCharacterModel.displayNamesLevelSpecific.GetCurrent().displayName, true);
			return Localizer.Format("ID_UIPREFAB_REWARD", new object[]
			{
				text
			});
		}

		// Token: 0x06003F70 RID: 16240 RVA: 0x00153FA4 File Offset: 0x001521A4
		public static QuestGiver CreateOrFindQuestGiver(Hashtable data)
		{
			QuestGiver questGiver = null;
			string key = Dot.String("id", data, string.Empty);
			if (QuestCatalogData._DataWhileConstructing != null && QuestCatalogData._DataWhileConstructing.QuestGiverData.TryGetValue(key, out questGiver))
			{
				return questGiver;
			}
			questGiver = new QuestGiver
			{
				Id = Dot.String("id", data, string.Empty),
				Type = QuestGiver.ParseQuestGiverType(Dot.String("type", data, string.Empty)),
				_description = QuestCatalogData.TryGetLocalizedValue("description", data, string.Empty)
			};
			questGiver.ParseTypeSpecificData(questGiver.Type, data);
			if (QuestCatalogData._DataWhileConstructing != null)
			{
				QuestCatalogData._DataWhileConstructing.QuestGiverData.Add(key, questGiver);
			}
			return questGiver;
		}

		// Token: 0x06003F71 RID: 16241 RVA: 0x00154060 File Offset: 0x00152260
		public static bool operator ==(QuestGiver lhs, QuestGiver rhs)
		{
			return object.ReferenceEquals(lhs, rhs) || (lhs != null && rhs != null && lhs.Id == rhs.Id);
		}

		// Token: 0x06003F72 RID: 16242 RVA: 0x0015409C File Offset: 0x0015229C
		public static bool operator !=(QuestGiver lhs, QuestGiver rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x04004764 RID: 18276
		private SM_LocalizedString _description;

		// Token: 0x02000874 RID: 2164
		public enum eType
		{
			// Token: 0x0400476C RID: 18284
			Unkown,
			// Token: 0x0400476D RID: 18285
			Character,
			// Token: 0x0400476E RID: 18286
			POI,
			// Token: 0x0400476F RID: 18287
			World
		}
	}
}
