using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A79 RID: 2681
public class SpiritRealmTrackMapUIController : SpiritRealmUIController
{
	// Token: 0x17000D28 RID: 3368
	// (get) Token: 0x06005264 RID: 21092 RVA: 0x001A8768 File Offset: 0x001A6968
	public List<SpiritRealmNodeUIComponent> Nodes
	{
		get
		{
			return this._nodes;
		}
	}

	// Token: 0x06005265 RID: 21093 RVA: 0x001A8770 File Offset: 0x001A6970
	protected override void Awake()
	{
		base.Awake();
		this._beamPrefab = Assets.Load<GameObject>("Bundles/VFX/FX_SWAT_SpiritRealm/FX_spiritRealm_Beam_active");
		this._ghostedBeamPrefab = Assets.Load<GameObject>("Bundles/VFX/FX_SWAT_SpiritRealm/FX_spiritRealm_Beam_inactive");
	}

	// Token: 0x06005266 RID: 21094 RVA: 0x001A87A4 File Offset: 0x001A69A4
	protected override IEnumerator Refresh()
	{
		if (!CharacterManager.Instance.CurrentCharacter.SparxCharacterData.SpiritRealmData.IsEligibleForTrack(this._trackData))
		{
			base.Close();
			yield break;
		}
		yield return base.StartCoroutine(base.Refresh());
		if (this._nodes == null)
		{
			yield return null;
			this._gridSize = new Vector2((float)(this.background.width / 10), (float)(this.background.height / 10));
			if (this._trackData != null)
			{
				this.MakeNodes();
			}
		}
		yield break;
	}

	// Token: 0x06005267 RID: 21095 RVA: 0x001A87C0 File Offset: 0x001A69C0
	public void SetTrack(SpiritRealmTrack track)
	{
		this._trackData = track;
		base.GetComponent<SpiritRealmTrackUIComponent>().SetTrack(this._trackData);
		ShardInstance shardInstance = CharacterManager.Instance.CurrentCharacter.CurrencyRecord.GetShardInstance(track.ShardType);
		if (shardInstance != null)
		{
			this.shardsUI.SetRedeemer(shardInstance.GetRedeemer(), false);
		}
	}

	// Token: 0x06005268 RID: 21096 RVA: 0x001A8818 File Offset: 0x001A6A18
	protected override string GetInfoModalTitle()
	{
		return "ID_UI_SPIRITREALM_MAPDESCRIPTION_TITLE";
	}

	// Token: 0x06005269 RID: 21097 RVA: 0x001A8820 File Offset: 0x001A6A20
	protected override string GetInfoModalBody()
	{
		return "ID_UI_SPIRITREALM_MAPDESCRIPTION_BODY";
	}

	// Token: 0x0600526A RID: 21098 RVA: 0x001A8828 File Offset: 0x001A6A28
	protected override void OnShardsUpdated()
	{
		this.shardsUI.UpdateOwnedAmount();
	}

	// Token: 0x0600526B RID: 21099 RVA: 0x001A8838 File Offset: 0x001A6A38
	protected virtual void OnEnable()
	{
	}

	// Token: 0x0600526C RID: 21100 RVA: 0x001A883C File Offset: 0x001A6A3C
	protected virtual void OnDisable()
	{
	}

	// Token: 0x0600526D RID: 21101 RVA: 0x001A8840 File Offset: 0x001A6A40
	protected override void OnDestroy()
	{
		base.OnDestroy();
		GeneralBarkLogic.EndCurrentBarkAndClearPending();
		if (this._uiBlocker != null)
		{
			UnityEngine.Object.Destroy(this._uiBlocker);
			this._uiBlocker = null;
		}
		if (this._beamPrefab != null)
		{
			Assets.Unload(this._beamPrefab);
		}
	}

	// Token: 0x0600526E RID: 21102 RVA: 0x001A8898 File Offset: 0x001A6A98
	public void MakeNodes()
	{
		this._nodes = new List<SpiritRealmNodeUIComponent>();
		foreach (SpiritRealmNode node in this._trackData.Nodes.Values)
		{
			SpiritRealmNodeUIComponent component = NGUITools.AddChild(this.nodeFolder.gameObject, this.nodePrefab.Value as GameObject).GetComponent<SpiritRealmNodeUIComponent>();
			component.SetNode(this, node, this._trackData, !SpiritRealmHelper.IsNodeAvailable(node));
			component.SetGridSize(this._gridSize);
			SpiritRealmNodeUIComponent spiritRealmNodeUIComponent = component;
			spiritRealmNodeUIComponent.onAnimationStart = (System.Action)Delegate.Combine(spiritRealmNodeUIComponent.onAnimationStart, new System.Action(this.OnNodeAnimationStart));
			SpiritRealmNodeUIComponent spiritRealmNodeUIComponent2 = component;
			spiritRealmNodeUIComponent2.onAnimationEnd = (System.Action)Delegate.Combine(spiritRealmNodeUIComponent2.onAnimationEnd, new System.Action(this.OnNodeAnimationEnd));
			this._nodes.Add(component);
		}
		foreach (SpiritRealmNodeUIComponent spiritRealmNodeUIComponent3 in this._nodes)
		{
			SpiritRealmNode nodeData = spiritRealmNodeUIComponent3.NodeData;
			foreach (string b in nodeData.Links)
			{
				SpiritRealmNodeUIComponent spiritRealmNodeUIComponent4 = null;
				foreach (SpiritRealmNodeUIComponent spiritRealmNodeUIComponent5 in this._nodes)
				{
					if (spiritRealmNodeUIComponent5.NodeData.Id == b)
					{
						spiritRealmNodeUIComponent4 = spiritRealmNodeUIComponent5;
						break;
					}
				}
				if (spiritRealmNodeUIComponent4 != null)
				{
					spiritRealmNodeUIComponent3.AddBeam(this.DrawBeamFromTo(spiritRealmNodeUIComponent3, spiritRealmNodeUIComponent4, !SpiritRealmHelper.IsNodeCompleted(spiritRealmNodeUIComponent3.NodeData) && !SpiritRealmHelper.IsNodeAvailable(spiritRealmNodeUIComponent4.NodeData)));
				}
			}
			spiritRealmNodeUIComponent3.UpdateProgress();
		}
		this.beamFolder.GetComponent<UIInsert>().RefreshDepth();
		this.beamFolder.localScale = Vector3.one;
	}

	// Token: 0x0600526F RID: 21103 RVA: 0x001A8B28 File Offset: 0x001A6D28
	public SpiritRealmBeamComponent DrawBeamFromTo(SpiritRealmNodeUIComponent node1, SpiritRealmNodeUIComponent node2, bool isGhosted)
	{
		SpiritRealmBeamComponent component = NGUITools.AddChild(this.beamFolder.gameObject, (!isGhosted) ? this._beamPrefab : this._ghostedBeamPrefab).GetComponent<SpiritRealmBeamComponent>();
		component.SetNodes(node1, node2);
		return component;
	}

	// Token: 0x06005270 RID: 21104 RVA: 0x001A8B6C File Offset: 0x001A6D6C
	public void ShowStore()
	{
		StoreUIController.ShowStoreOnItem(eShopScreen.Shards, this._trackData.ShardType);
	}

	// Token: 0x06005271 RID: 21105 RVA: 0x001A8B80 File Offset: 0x001A6D80
	private void OnNodeAnimationStart()
	{
		this._inputBlockerCounter++;
		if (this._uiBlocker == null)
		{
			this._uiBlocker = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/GlobalUI_Elements/UI_InputBlocker", UIHierarchyHelper.eUIType.None, new UIAnchor.Side?(UIAnchor.Side.Center), false);
			this._uiBlocker.GetComponentInChildren<UISprite>().alpha = 0f;
			this._uiBlocker.GetComponent<UIPanel>().depth = 9999;
		}
	}

	// Token: 0x06005272 RID: 21106 RVA: 0x001A8BF4 File Offset: 0x001A6DF4
	private void OnNodeAnimationEnd()
	{
		this._inputBlockerCounter--;
		if (this._inputBlockerCounter == 0)
		{
			UnityEngine.Object.Destroy(this._uiBlocker);
			this._uiBlocker = null;
		}
	}

	// Token: 0x040056D4 RID: 22228
	public const int kNumGridDivisions = 10;

	// Token: 0x040056D5 RID: 22229
	public BoxCollider scrollCollider;

	// Token: 0x040056D6 RID: 22230
	public Transform nodeFolder;

	// Token: 0x040056D7 RID: 22231
	public Transform beamFolder;

	// Token: 0x040056D8 RID: 22232
	public UICurrency shardsUI;

	// Token: 0x040056D9 RID: 22233
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference nodePrefab;

	// Token: 0x040056DA RID: 22234
	public GameObject debugGridMarker;

	// Token: 0x040056DB RID: 22235
	private SpiritRealmTrack _trackData;

	// Token: 0x040056DC RID: 22236
	private List<SpiritRealmNodeUIComponent> _nodes;

	// Token: 0x040056DD RID: 22237
	private GameObject _beamPrefab;

	// Token: 0x040056DE RID: 22238
	private GameObject _ghostedBeamPrefab;

	// Token: 0x040056DF RID: 22239
	private int _inputBlockerCounter;

	// Token: 0x040056E0 RID: 22240
	private GameObject _uiBlocker;

	// Token: 0x040056E1 RID: 22241
	protected Vector2 _gridSize = Vector2.zero;
}
