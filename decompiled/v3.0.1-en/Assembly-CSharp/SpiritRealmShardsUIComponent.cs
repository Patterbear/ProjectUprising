using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000A77 RID: 2679
public class SpiritRealmShardsUIComponent : MonoBehaviour
{
	// Token: 0x17000D26 RID: 3366
	// (get) Token: 0x06005255 RID: 21077 RVA: 0x001A84E8 File Offset: 0x001A66E8
	public List<UICurrency> shardCounters
	{
		get
		{
			return this._shardCounters;
		}
	}

	// Token: 0x06005256 RID: 21078 RVA: 0x001A84F0 File Offset: 0x001A66F0
	public void Awake()
	{
		UIGrid uigrid = this.shardGrid;
		uigrid.onReposition = (UIGrid.OnReposition)Delegate.Combine(uigrid.onReposition, new UIGrid.OnReposition(this.OnReposition));
	}

	// Token: 0x06005257 RID: 21079 RVA: 0x001A851C File Offset: 0x001A671C
	public void OnDestroy()
	{
		UIGrid uigrid = this.shardGrid;
		uigrid.onReposition = (UIGrid.OnReposition)Delegate.Remove(uigrid.onReposition, new UIGrid.OnReposition(this.OnReposition));
	}

	// Token: 0x06005258 RID: 21080 RVA: 0x001A8548 File Offset: 0x001A6748
	public void SetFromShard(ShardModel shard)
	{
		this.SetAvailableShards(new ShardModel[]
		{
			shard
		});
	}

	// Token: 0x06005259 RID: 21081 RVA: 0x001A855C File Offset: 0x001A675C
	public void SetAvailableShards(IEnumerable<ShardModel> availableShards)
	{
		if (this._shardCounters != null)
		{
			foreach (UICurrency uicurrency in this._shardCounters)
			{
				UnityEngine.Object.Destroy(uicurrency.gameObject);
			}
		}
		this._shardCounters = new List<UICurrency>();
		GameObject gameObject = Assets.Load<GameObject>("UIPrefabs/SpiritRealm/UI_SpiritRealmShardCounter");
		foreach (ShardModel model in availableShards)
		{
			ShardInstance shardInstance = CharacterManager.Instance.CurrentCharacter.CurrencyRecord.GetShardInstance(model);
			if (shardInstance != null)
			{
				UICurrency component = NGUITools.AddChild(this.shardGrid.gameObject, gameObject).GetComponent<UICurrency>();
				component.SetRedeemer(shardInstance.GetRedeemer(), false);
				this._shardCounters.Add(component);
			}
		}
		this.shardGrid.Reposition();
		Assets.Unload(gameObject);
	}

	// Token: 0x0600525A RID: 21082 RVA: 0x001A8698 File Offset: 0x001A6898
	private void OnReposition()
	{
		base.StartCoroutine(this.AdjustGridBounds());
	}

	// Token: 0x0600525B RID: 21083 RVA: 0x001A86A8 File Offset: 0x001A68A8
	private IEnumerator AdjustGridBounds()
	{
		yield return null;
		Bounds gridBounds = NGUIMath.CalculateRelativeWidgetBounds(this.shardGrid.transform);
		this.shardContainer.width = (int)gridBounds.size.x;
		this.shardContainer.height = (int)gridBounds.size.y;
		yield break;
	}

	// Token: 0x040056CC RID: 22220
	public UIGrid shardGrid;

	// Token: 0x040056CD RID: 22221
	public UIWidget shardContainer;

	// Token: 0x040056CE RID: 22222
	private List<UICurrency> _shardCounters;
}
