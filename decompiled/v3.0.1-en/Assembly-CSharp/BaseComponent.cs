using System;
using UnityEngine;

// Token: 0x02000296 RID: 662
public abstract class BaseComponent : MonoBehaviour
{
	// Token: 0x0600158F RID: 5519 RVA: 0x0009DC80 File Offset: 0x0009BE80
	protected ReplicationView FindReplicationViewForComponent<ComponentType>()
	{
		ReplicationView result = null;
		ReplicationView[] components = base.GetComponents<ReplicationView>();
		foreach (ReplicationView replicationView in components)
		{
			if (replicationView.observed is ComponentType)
			{
				result = replicationView;
				break;
			}
		}
		return result;
	}

	// Token: 0x06001590 RID: 5520 RVA: 0x0009DCD0 File Offset: 0x0009BED0
	protected ReplicationView FindReplicationViewForComponent<ComponentType>(GameObject obj)
	{
		ReplicationView result = null;
		ReplicationView[] components = obj.GetComponents<ReplicationView>();
		foreach (ReplicationView replicationView in components)
		{
			if (replicationView.observed is ComponentType)
			{
				result = replicationView;
				break;
			}
		}
		return result;
	}
}
