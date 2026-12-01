using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000375 RID: 885
public class CharacterComponentManager
{
	// Token: 0x06001F7A RID: 8058 RVA: 0x000CA8D4 File Offset: 0x000C8AD4
	public static void AddCharacter(CharacterComponent toAdd, CharacterModel model)
	{
		if (null == model)
		{
			return;
		}
		List<CharacterComponent> list = null;
		if (!CharacterComponentManager.sCharacterComponents.TryGetValue(model.GetName(), out list))
		{
			list = new List<CharacterComponent>();
			CharacterComponentManager.sCharacterComponents.Add(model.GetName(), list);
		}
		if (!list.Contains(toAdd))
		{
			list.Add(toAdd);
		}
	}

	// Token: 0x06001F7B RID: 8059 RVA: 0x000CA934 File Offset: 0x000C8B34
	public static void RemoveCharacter(CharacterComponent toRemove, CharacterModel model)
	{
		if (null == model)
		{
			return;
		}
		List<CharacterComponent> list = null;
		if (CharacterComponentManager.sCharacterComponents.TryGetValue(model.GetName(), out list) && list != null)
		{
			list.Remove(toRemove);
			if (list.Count == 0)
			{
				CharacterComponentManager.sCharacterComponents.Remove(model.GetName());
			}
		}
	}

	// Token: 0x06001F7C RID: 8060 RVA: 0x000CA994 File Offset: 0x000C8B94
	public static GameObject FindCharacterOfType(string internalCharacterName, SpawnerLocationComponent.eConversationTag characterConversationTag = SpawnerLocationComponent.eConversationTag.None)
	{
		List<CharacterComponent> list = null;
		if (!CharacterComponentManager.sCharacterComponents.TryGetValue(internalCharacterName, out list) || list == null || list.Count <= 0)
		{
			return null;
		}
		if (characterConversationTag == SpawnerLocationComponent.eConversationTag.None)
		{
			return list[0].gameObject;
		}
		CharacterComponent characterComponent = list.Find((CharacterComponent individualCharacter) => individualCharacter.ConversationTag == characterConversationTag);
		return (!(null != characterComponent)) ? null : characterComponent.gameObject;
	}

	// Token: 0x040017FF RID: 6143
	public static Dictionary<string, List<CharacterComponent>> sCharacterComponents = new Dictionary<string, List<CharacterComponent>>();
}
