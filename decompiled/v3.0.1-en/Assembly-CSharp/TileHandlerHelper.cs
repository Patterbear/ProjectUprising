using System;
using System.Collections.Generic;
using Pathfinding.Util;
using UnityEngine;

// Token: 0x020000B3 RID: 179
public class TileHandlerHelper : MonoBehaviour
{
	// Token: 0x060006A3 RID: 1699 RVA: 0x0003F24C File Offset: 0x0003D44C
	public void UseSpecifiedHandler(TileHandler handler)
	{
		this.handler = handler;
	}

	// Token: 0x060006A4 RID: 1700 RVA: 0x0003F258 File Offset: 0x0003D458
	private void OnEnable()
	{
		NavmeshCut.OnDestroyCallback += this.HandleOnDestroyCallback;
	}

	// Token: 0x060006A5 RID: 1701 RVA: 0x0003F26C File Offset: 0x0003D46C
	private void OnDisable()
	{
		NavmeshCut.OnDestroyCallback -= this.HandleOnDestroyCallback;
	}

	// Token: 0x060006A6 RID: 1702 RVA: 0x0003F280 File Offset: 0x0003D480
	public void DiscardPending()
	{
		List<NavmeshCut> all = NavmeshCut.GetAll();
		for (int i = 0; i < all.Count; i++)
		{
			if (all[i].RequiresUpdate())
			{
				all[i].NotifyUpdated();
			}
		}
	}

	// Token: 0x060006A7 RID: 1703 RVA: 0x0003F2C8 File Offset: 0x0003D4C8
	private void Start()
	{
		if (UnityEngine.Object.FindObjectsOfType(typeof(TileHandlerHelper)).Length > 1)
		{
			Debug.LogError("There should only be one TileHandlerHelper per scene. Destroying.");
			UnityEngine.Object.Destroy(this);
			return;
		}
		TileHandlerHelper.instance = this;
		this._disabledCuts = new List<Bounds>();
		if (AstarPath.active == null || AstarPath.active.astarData == null)
		{
			EventManager.instance.AddListener<NavMeshScanEvent>(new EventManager.EventDelegate<NavMeshScanEvent>(this.CreateTileHandlerAndRemoveListener), 0);
			return;
		}
		if (AstarPath.active.astarData.recastGraph == null)
		{
			AstarPath.active.astarData.UpdateShortcuts();
		}
		if (AstarPath.active.astarData.recastGraph == null)
		{
			EventManager.instance.AddListener<NavMeshScanEvent>(new EventManager.EventDelegate<NavMeshScanEvent>(this.CreateTileHandlerAndRemoveListener), 0);
			return;
		}
		if (AstarPath.active.astarData.recastGraph.GetTiles() == null)
		{
			EventManager.instance.AddListener<NavMeshScanEvent>(new EventManager.EventDelegate<NavMeshScanEvent>(this.CreateTileHandlerAndRemoveListener), 0);
			return;
		}
		this.CreateTileHandler();
	}

	// Token: 0x060006A8 RID: 1704 RVA: 0x0003F3CC File Offset: 0x0003D5CC
	private void HandleOnDestroyCallback(NavmeshCut obj)
	{
		this.forcedReloadBounds.Add(obj.LastBounds);
		this.lastUpdateTime = -999f;
	}

	// Token: 0x060006A9 RID: 1705 RVA: 0x0003F3EC File Offset: 0x0003D5EC
	public void CreateTileHandlerAndRemoveListener(NavMeshScanEvent evt)
	{
		this.CreateTileHandler();
		EventManager.instance.RemoveListener<NavMeshScanEvent>(new EventManager.EventDelegate<NavMeshScanEvent>(this.CreateTileHandlerAndRemoveListener));
	}

	// Token: 0x060006AA RID: 1706 RVA: 0x0003F40C File Offset: 0x0003D60C
	public void OnNavMeshCutDisabled(Bounds disabledBounds)
	{
		this._disabledCuts.Add(disabledBounds);
	}

	// Token: 0x060006AB RID: 1707 RVA: 0x0003F41C File Offset: 0x0003D61C
	private void Update()
	{
		TileHandlerHelper.instance = this;
		if (this.updateInterval == -1f || Time.realtimeSinceStartup - this.lastUpdateTime < this.updateInterval || this.handler == null)
		{
			return;
		}
		this.ForceUpdate();
	}

	// Token: 0x060006AC RID: 1708 RVA: 0x0003F468 File Offset: 0x0003D668
	private void OnDestroy()
	{
		TileHandlerHelper.instance = null;
	}

	// Token: 0x060006AD RID: 1709 RVA: 0x0003F470 File Offset: 0x0003D670
	public void ForceUpdate()
	{
		if (this.handler == null)
		{
			throw new Exception("Cannot update graphs. No TileHandler. Do not call this method in Awake.");
		}
		this.lastUpdateTime = Time.realtimeSinceStartup;
		List<NavmeshCut> all = NavmeshCut.GetAll();
		int num = 0;
		for (int i = 0; i < all.Count; i++)
		{
			all[i].PreUpdate();
			if (all[i].RequiresUpdate())
			{
				num++;
			}
		}
		if (num == 0 && this._disabledCuts.Count == 0 && this.forcedReloadBounds.Count == 0)
		{
			return;
		}
		bool flag = this.handler.StartBatchLoad();
		for (int j = 0; j < this.forcedReloadBounds.Count; j++)
		{
			this.handler.ReloadInBounds(this.forcedReloadBounds[j]);
		}
		this.forcedReloadBounds.Clear();
		for (int k = 0; k < all.Count; k++)
		{
			if (all[k].enabled)
			{
				if (all[k].RequiresUpdate())
				{
					this.handler.ReloadInBounds(all[k].LastBounds);
					this.handler.ReloadInBounds(all[k].GetBounds());
				}
			}
			else if (all[k].RequiresUpdate())
			{
				this.handler.ReloadInBounds(all[k].LastBounds);
			}
		}
		for (int l = 0; l < this._disabledCuts.Count; l++)
		{
			this.handler.ReloadInBounds(this._disabledCuts[l]);
		}
		this._disabledCuts.Clear();
		for (int m = 0; m < all.Count; m++)
		{
			if (all[m].RequiresUpdate())
			{
				all[m].NotifyUpdated();
			}
		}
		if (flag)
		{
			this.handler.EndBatchLoad();
		}
	}

	// Token: 0x060006AE RID: 1710 RVA: 0x0003F680 File Offset: 0x0003D880
	private void CreateTileHandler()
	{
		if (this.handler == null)
		{
			if (AstarPath.active.astarData.recastGraph.GetTiles() == null)
			{
				Debug.LogWarning("CreateTileHandler() No RecastGraph in the scene");
				return;
			}
			this.handler = new TileHandler(AstarPath.active.astarData.recastGraph);
			if (this.handler == null)
			{
				Debug.LogWarning("CreateTileHandler() No TileHandler object");
				return;
			}
			this.handler.CreateTileTypesFromGraph();
		}
	}

	// Token: 0x0400052E RID: 1326
	private TileHandler handler;

	// Token: 0x0400052F RID: 1327
	public float updateInterval;

	// Token: 0x04000530 RID: 1328
	public static TileHandlerHelper instance;

	// Token: 0x04000531 RID: 1329
	private float lastUpdateTime = -999f;

	// Token: 0x04000532 RID: 1330
	private List<Bounds> _disabledCuts;

	// Token: 0x04000533 RID: 1331
	private List<Bounds> forcedReloadBounds = new List<Bounds>();
}
