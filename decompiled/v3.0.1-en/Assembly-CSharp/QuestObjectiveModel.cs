using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

// Token: 0x020006FE RID: 1790
[Serializable]
public class QuestObjectiveModel : ScriptableObject
{
	// Token: 0x0600351E RID: 13598 RVA: 0x0012A5F8 File Offset: 0x001287F8
	public QuestObjectiveModel()
	{
		QuestObjectiveModel.eCompletionType[] array = (QuestObjectiveModel.eCompletionType[])Enum.GetValues(typeof(QuestObjectiveModel.eCompletionType));
		this.completionType = array[0].ToString();
	}

	// Token: 0x1700073D RID: 1853
	// (get) Token: 0x06003520 RID: 13600 RVA: 0x0012A6F8 File Offset: 0x001288F8
	public ConversationModel Conversation
	{
		get
		{
			return (this.conversationID == 0) ? null : ConversationCatalog.Instance.GetModel(this.conversationID);
		}
	}

	// Token: 0x06003521 RID: 13601 RVA: 0x0012A71C File Offset: 0x0012891C
	public static bool IsString(FieldInfo publicInstanceField)
	{
		return publicInstanceField.FieldType == QuestObjectiveModel.StringType;
	}

	// Token: 0x06003522 RID: 13602 RVA: 0x0012A72C File Offset: 0x0012892C
	public static bool IsInt(FieldInfo publicInstanceField)
	{
		return publicInstanceField.FieldType == QuestObjectiveModel.IntType;
	}

	// Token: 0x06003523 RID: 13603 RVA: 0x0012A73C File Offset: 0x0012893C
	public static bool IsFloat(FieldInfo publicInstanceField)
	{
		return publicInstanceField.FieldType == QuestObjectiveModel.FloatType;
	}

	// Token: 0x06003524 RID: 13604 RVA: 0x0012A74C File Offset: 0x0012894C
	public static bool IsBool(FieldInfo publicInstanceField)
	{
		return publicInstanceField.FieldType == QuestObjectiveModel.BoolType;
	}

	// Token: 0x06003525 RID: 13605 RVA: 0x0012A75C File Offset: 0x0012895C
	public static bool IsEnum(FieldInfo publicInstanceField)
	{
		return publicInstanceField.FieldType.BaseType == QuestObjectiveModel.EnumType;
	}

	// Token: 0x06003526 RID: 13606 RVA: 0x0012A770 File Offset: 0x00128970
	public int GetUniqueIdentifier()
	{
		if (this.id == -1)
		{
			throw new Exception("Invalid ID for QuestObjectiveModel. Please open this quest and save it");
		}
		return this.id;
	}

	// Token: 0x06003527 RID: 13607 RVA: 0x0012A790 File Offset: 0x00128990
	public bool DoesContainCompletionString(string completionString)
	{
		for (int i = 0; i < this.completionEventStrings.Count; i++)
		{
			if (this.completionEventStrings[i] == completionString)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06003528 RID: 13608 RVA: 0x0012A7D4 File Offset: 0x001289D4
	public void ClearCompletionParams()
	{
		this.allParamValues.Clear();
	}

	// Token: 0x06003529 RID: 13609 RVA: 0x0012A7E4 File Offset: 0x001289E4
	public bool GetCompletionParam(string name, out QuestObjectiveModel.CompletionParam outVal)
	{
		for (int i = 0; i < this.allParamValues.Count; i++)
		{
			if (name == this.allParamValues[i].name)
			{
				outVal = this.allParamValues[i];
				return true;
			}
		}
		outVal = new QuestObjectiveModel.CompletionParam();
		return false;
	}

	// Token: 0x0600352A RID: 13610 RVA: 0x0012A844 File Offset: 0x00128A44
	public void GetCompletionParamEditorOnly(string name, out QuestObjectiveModel.CompletionParam outVal)
	{
		for (int i = 0; i < this.allParamValues.Count; i++)
		{
			if (name == this.allParamValues[i].name)
			{
				outVal = this.allParamValues[i];
				return;
			}
		}
		outVal = new QuestObjectiveModel.CompletionParam();
		outVal.name = name;
		this.allParamValues.Add(outVal);
	}

	// Token: 0x0600352B RID: 13611 RVA: 0x0012A8B4 File Offset: 0x00128AB4
	public void GenerateId()
	{
		this.id = Guid.NewGuid().GetHashCode();
	}

	// Token: 0x04003D0D RID: 15629
	public bool isExpanded;

	// Token: 0x04003D0E RID: 15630
	public string objectiveName = string.Empty;

	// Token: 0x04003D0F RID: 15631
	public string completionType = string.Empty;

	// Token: 0x04003D10 RID: 15632
	public int numHitsRequiredforCompletion = 1;

	// Token: 0x04003D11 RID: 15633
	[ServerData]
	public int id = -1;

	// Token: 0x04003D12 RID: 15634
	public List<QuestObjectiveModel.CompletionParam> allParamValues = new List<QuestObjectiveModel.CompletionParam>();

	// Token: 0x04003D13 RID: 15635
	public int conversationID;

	// Token: 0x04003D14 RID: 15636
	public QuestObjectiveModel.eLocationHint locationHintType = QuestObjectiveModel.eLocationHint.gameObject;

	// Token: 0x04003D15 RID: 15637
	public string locationHintGameObject = string.Empty;

	// Token: 0x04003D16 RID: 15638
	public string locationHintNPC = string.Empty;

	// Token: 0x04003D17 RID: 15639
	public bool useLocationHint;

	// Token: 0x04003D18 RID: 15640
	public DungeonModel dungeon;

	// Token: 0x04003D19 RID: 15641
	public bool autoLoadDungeon;

	// Token: 0x04003D1A RID: 15642
	public bool onlyCompleteObjectiveInDungeon;

	// Token: 0x04003D1B RID: 15643
	public string dungeonLayout = string.Empty;

	// Token: 0x04003D1C RID: 15644
	[Localized(false)]
	public string displayText = "Objective To Complete";

	// Token: 0x04003D1D RID: 15645
	public QuestObjectiveSetModel subObjectives;

	// Token: 0x04003D1E RID: 15646
	public List<string> completionEventStrings = new List<string>();

	// Token: 0x04003D1F RID: 15647
	public CharacterModel NPCToKillModel;

	// Token: 0x04003D20 RID: 15648
	public CharacterModel locationHintNPCModel;

	// Token: 0x04003D21 RID: 15649
	public bool saveOnCompletion;

	// Token: 0x04003D22 RID: 15650
	private static Type StringType = typeof(string);

	// Token: 0x04003D23 RID: 15651
	private static Type IntType = typeof(int);

	// Token: 0x04003D24 RID: 15652
	private static Type FloatType = typeof(float);

	// Token: 0x04003D25 RID: 15653
	private static Type BoolType = typeof(bool);

	// Token: 0x04003D26 RID: 15654
	private static Type EnumType = typeof(Enum);

	// Token: 0x020006FF RID: 1791
	public enum eCompletionType
	{
		// Token: 0x04003D28 RID: 15656
		killAll,
		// Token: 0x04003D29 RID: 15657
		killType,
		// Token: 0x04003D2A RID: 15658
		interactWith,
		// Token: 0x04003D2B RID: 15659
		subObjectives,
		// Token: 0x04003D2C RID: 15660
		equip,
		// Token: 0x04003D2D RID: 15661
		spiritEquip,
		// Token: 0x04003D2E RID: 15662
		ultimateSpiritEquip,
		// Token: 0x04003D2F RID: 15663
		spiritFuse,
		// Token: 0x04003D30 RID: 15664
		lootItem,
		// Token: 0x04003D31 RID: 15665
		lootSpirit,
		// Token: 0x04003D32 RID: 15666
		spiritChange
	}

	// Token: 0x02000700 RID: 1792
	public enum eLocationHint
	{
		// Token: 0x04003D34 RID: 15668
		npcType,
		// Token: 0x04003D35 RID: 15669
		gameObject
	}

	// Token: 0x02000701 RID: 1793
	[Serializable]
	public class CompletionParam
	{
		// Token: 0x04003D36 RID: 15670
		public string name = string.Empty;

		// Token: 0x04003D37 RID: 15671
		public string stringParamValue = string.Empty;

		// Token: 0x04003D38 RID: 15672
		public int intParamValue;

		// Token: 0x04003D39 RID: 15673
		public float floatParamValue;

		// Token: 0x04003D3A RID: 15674
		public bool boolParamValue;

		// Token: 0x04003D3B RID: 15675
		public int enumParamValue;

		// Token: 0x04003D3C RID: 15676
		public bool careAbout;
	}
}
