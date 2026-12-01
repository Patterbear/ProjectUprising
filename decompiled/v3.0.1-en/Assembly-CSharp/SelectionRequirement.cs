using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200030B RID: 779
[Serializable]
public class SelectionRequirement : ScriptableObject
{
	// Token: 0x060019DB RID: 6619 RVA: 0x000B18F8 File Offset: 0x000AFAF8
	public virtual bool IsMet(CharacterRecord record)
	{
		return true;
	}

	// Token: 0x060019DC RID: 6620 RVA: 0x000B18FC File Offset: 0x000AFAFC
	public static SelectionRequirement CreateRequirement(SelectionRequirement.eSelectionRequirementType requirementType)
	{
		if (SelectionRequirement._selectionTypes == null)
		{
			SelectionRequirement.FillTypesDictionary();
		}
		if (SelectionRequirement._selectionTypes.ContainsKey(requirementType))
		{
			return (SelectionRequirement)ScriptableObject.CreateInstance(SelectionRequirement._selectionTypes[requirementType]);
		}
		return null;
	}

	// Token: 0x060019DD RID: 6621 RVA: 0x000B1940 File Offset: 0x000AFB40
	public static SelectionRequirement.eSelectionRequirementType GetTypeFromRequirement(SelectionRequirement req)
	{
		if (SelectionRequirement._selectionTypes == null)
		{
			SelectionRequirement.FillTypesDictionary();
		}
		foreach (KeyValuePair<SelectionRequirement.eSelectionRequirementType, Type> keyValuePair in SelectionRequirement._selectionTypes)
		{
			if (keyValuePair.Value == req.GetType())
			{
				return keyValuePair.Key;
			}
		}
		return SelectionRequirement.eSelectionRequirementType.None;
	}

	// Token: 0x060019DE RID: 6622 RVA: 0x000B19D0 File Offset: 0x000AFBD0
	private static void FillTypesDictionary()
	{
		SelectionRequirement._selectionTypes = new Dictionary<SelectionRequirement.eSelectionRequirementType, Type>();
		foreach (Type type in typeof(SelectionRequirement).Assembly.GetTypes())
		{
			if (type.IsSubclassOf(typeof(SelectionRequirement)))
			{
				SelectionRequirementTypeAttribute selectionRequirementTypeAttribute = (SelectionRequirementTypeAttribute)type.GetCustomAttributes(typeof(SelectionRequirementTypeAttribute), false)[0];
				SelectionRequirement._selectionTypes[selectionRequirementTypeAttribute.Type] = type;
			}
		}
	}

	// Token: 0x040014A8 RID: 5288
	private static Dictionary<SelectionRequirement.eSelectionRequirementType, Type> _selectionTypes;

	// Token: 0x0200030C RID: 780
	public enum eSelectionRequirementType
	{
		// Token: 0x040014AA RID: 5290
		None,
		// Token: 0x040014AB RID: 5291
		Quest,
		// Token: 0x040014AC RID: 5292
		Item,
		// Token: 0x040014AD RID: 5293
		Ability,
		// Token: 0x040014AE RID: 5294
		Level,
		// Token: 0x040014AF RID: 5295
		Character
	}
}
