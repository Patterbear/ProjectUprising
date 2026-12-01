using System;
using UnityEngine;

// Token: 0x02000363 RID: 867
public class StoryDebugLoaderComponent : MonoBehaviour
{
	// Token: 0x17000474 RID: 1140
	// (get) Token: 0x06001F15 RID: 7957 RVA: 0x000C953C File Offset: 0x000C773C
	// (set) Token: 0x06001F16 RID: 7958 RVA: 0x000C9544 File Offset: 0x000C7744
	public static StoryDebugLoaderComponent Instance { get; private set; }

	// Token: 0x06001F17 RID: 7959 RVA: 0x000C954C File Offset: 0x000C774C
	public void Awake()
	{
		UnityEngine.Object.Destroy(this);
	}

	// Token: 0x040017C3 RID: 6083
	public string QuestName;
}
