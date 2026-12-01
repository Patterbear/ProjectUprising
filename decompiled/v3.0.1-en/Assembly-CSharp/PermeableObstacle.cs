using System;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

// Token: 0x020005D1 RID: 1489
public class PermeableObstacle : MonoBehaviour
{
	// Token: 0x06002F3B RID: 12091 RVA: 0x00110C10 File Offset: 0x0010EE10
	public static void SetAllPermeable(bool isPermeable)
	{
		foreach (PermeableObstacle permeableObstacle in PermeableObstacle.sAllObstacles)
		{
			permeableObstacle.SetPermeable(isPermeable);
		}
	}

	// Token: 0x06002F3C RID: 12092 RVA: 0x00110C78 File Offset: 0x0010EE78
	public void OnLevelStart(LevelStartEvent evt)
	{
		if (null != this.renderOnlyDuringNavGeneration)
		{
			this.renderOnlyDuringNavGeneration.SetActive(false);
		}
		this.SetPermeable(false);
	}

	// Token: 0x06002F3D RID: 12093 RVA: 0x00110CAC File Offset: 0x0010EEAC
	public void OnEnable()
	{
		this._graphUpdate = (base.gameObject.GetComponent<GraphUpdateScene>() ?? base.gameObject.AddComponent<GraphUpdateScene>());
		this._graphUpdate.modifyWalkability = true;
		PermeableObstacle.sAllObstacles.Add(this);
		EventManager.instance.AddListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart), 0);
	}

	// Token: 0x06002F3E RID: 12094 RVA: 0x00110D0C File Offset: 0x0010EF0C
	public void OnDisable()
	{
		EventManager.instance.RemoveListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart));
		PermeableObstacle.sAllObstacles.Remove(this);
		this._graphUpdate = null;
	}

	// Token: 0x06002F3F RID: 12095 RVA: 0x00110D38 File Offset: 0x0010EF38
	public void SetPermeable(bool isPermeable)
	{
		if (null != this._graphUpdate)
		{
			this._graphUpdate.setWalkability = isPermeable;
			this._graphUpdate.Apply();
		}
	}

	// Token: 0x04003849 RID: 14409
	private GraphUpdateScene _graphUpdate;

	// Token: 0x0400384A RID: 14410
	public GameObject renderOnlyDuringNavGeneration;

	// Token: 0x0400384B RID: 14411
	public static List<PermeableObstacle> sAllObstacles = new List<PermeableObstacle>();
}
