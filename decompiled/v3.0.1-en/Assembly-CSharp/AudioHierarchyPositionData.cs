using System;
using UnityEngine;

// Token: 0x02000448 RID: 1096
public class AudioHierarchyPositionData : HierarchyPositionData
{
	// Token: 0x06002356 RID: 9046 RVA: 0x000D78BC File Offset: 0x000D5ABC
	public static AudioHierarchyPositionData MakeAudioPositionData(Transform parentPosition)
	{
		AudioHierarchyPositionData audioHierarchyPositionData = ScriptableObject.CreateInstance<AudioHierarchyPositionData>();
		audioHierarchyPositionData.parentPosition = parentPosition;
		return audioHierarchyPositionData;
	}

	// Token: 0x06002357 RID: 9047 RVA: 0x000D78D8 File Offset: 0x000D5AD8
	public static AudioHierarchyPositionData MakeAudioPositionData(GameObject parentPosition)
	{
		return AudioHierarchyPositionData.MakeAudioPositionData(parentPosition.transform);
	}

	// Token: 0x04002F89 RID: 12169
	public Transform parentPosition;
}
