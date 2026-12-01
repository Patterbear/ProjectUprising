using System;
using UnityEngine;

// Token: 0x02000ADB RID: 2779
public class UIQuestLogSparkleTrailComponent : MonoBehaviour
{
	// Token: 0x060054F9 RID: 21753 RVA: 0x001B665C File Offset: 0x001B485C
	public void OnEnable()
	{
		UIQuestLogSparkleComponent componentInChildren = UIWindowingSystem.Instance.GetComponentInChildren<UIQuestLogSparkleComponent>();
		if (componentInChildren != null)
		{
			componentInChildren.ShowFlyingVFX();
		}
	}
}
