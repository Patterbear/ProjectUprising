using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000497 RID: 1175
public class PlayerProxyController : Controller
{
	// Token: 0x17000553 RID: 1363
	// (get) Token: 0x06002631 RID: 9777 RVA: 0x000E4F50 File Offset: 0x000E3150
	public EquipmentSwapSystem EquipmentSwap
	{
		get
		{
			return this._equipmentSwapSystem;
		}
	}

	// Token: 0x17000554 RID: 1364
	// (get) Token: 0x06002632 RID: 9778 RVA: 0x000E4F58 File Offset: 0x000E3158
	public FacialExpressionChanger FacialExpressionChanger
	{
		get
		{
			return this._facialExpressionChanger;
		}
	}

	// Token: 0x17000555 RID: 1365
	// (get) Token: 0x06002633 RID: 9779 RVA: 0x000E4F60 File Offset: 0x000E3160
	// (set) Token: 0x06002634 RID: 9780 RVA: 0x000E4F68 File Offset: 0x000E3168
	public OverworldPlayerInfo PlayerInfo { get; private set; }

	// Token: 0x06002635 RID: 9781 RVA: 0x000E4F74 File Offset: 0x000E3174
	public void Init(OverworldPlayerInfo playerInfo)
	{
		this.PlayerInfo = playerInfo;
		eClass @class = playerInfo.Class;
		eGender gender = playerInfo.Gender;
		string name = playerInfo.Name;
		string currentTitleID = playerInfo.CurrentTitleID;
		if (base.SkinnedRigPrefab != null)
		{
			ObjectManager.instance.DestroyManagedObject(base.SkinnedRigPrefab, 0f, false);
		}
		DebugSystem.Log(string.Format("Setting model to {0}_{1}", @class, gender), "PlayerProxyController", LogType.Log);
		this._characterModel = CharacterCatalog.Instance.GetPlayerModel(@class.ToString(), gender);
		if (this._characterModel == null)
		{
			DebugSystem.Log(string.Format("Couldn't find model {0}", @class.ToString()), LogType.Log);
			return;
		}
		bool flag = GameStateManager.Instance.State == eGameState.Overworld;
		this._characterModel.PreloadWithGender(gender, flag);
		string text = this._characterModel.PrefabNameFromGender(gender);
		if (flag)
		{
			text += "_OW";
		}
		base.SkinnedRigPrefab = (ObjectManager.instance.GetNext(text, base.transform.position, Quaternion.identity, string.Empty) as GameObject);
		if (base.SkinnedRigPrefab == null)
		{
			DebugSystem.Log(string.Format("Couldn't find prefab {0} for model {1}", text, @class.ToString()), LogType.Log);
			return;
		}
		base.SkinnedRigPrefab.name = text;
		base.SkinnedRigPrefab.transform.parent = base.transform;
		base.SkinnedRigPrefab.transform.localRotation = Quaternion.identity;
		this._characterComponent = base.GetComponent<CharacterComponent>();
		this._characterComponent.OnSpawn(this._characterModel, base.SkinnedRigPrefab, -1, false, null, true);
		this._characterModel.TryTurnOffShadowPlane(base.gameObject);
		this._equipmentSwapSystem = base.SkinnedRigPrefab.GetComponentInChildren<EquipmentSwapSystem>();
		if (this._equipmentSwapSystem != null)
		{
			this._equipmentSwapSystem.InitBaseEquipment(gender, @class);
		}
		Holstering component = base.GetComponent<Holstering>();
		if (null != component)
		{
			component.OnSpawn();
		}
		this._facialExpressionChanger = base.SkinnedRigPrefab.GetComponentInChildren<FacialExpressionChanger>();
		if (base.nameUI == null)
		{
			base.nameUI = (GameObject)ObjectManager.instance.GetNext("UIPrefabs/GlobalUI_Elements/UI_ObjectText", Vector3.zero, Quaternion.identity, string.Empty);
			base.nameUI.transform.parent = base.transform;
		}
		TitleManager manager = Hub.Instance.GetManager<TitleManager>();
		TitleData titleData = manager.FindTitle(currentTitleID);
		string formattedTitle = UIUtils.GetFormattedTitle(titleData, name, Color.white, Color.white, true);
		base.nameUI.GetComponent<UIObjectText>().Init(formattedTitle, Color.white, 0f, false);
	}

	// Token: 0x06002636 RID: 9782 RVA: 0x000E5234 File Offset: 0x000E3434
	public void SetName(string name)
	{
		if (base.nameUI != null)
		{
			TitleManager manager = Hub.Instance.GetManager<TitleManager>();
			TitleData titleData = manager.FindTitle(this.PlayerInfo.CurrentTitleID);
			string formattedTitle = UIUtils.GetFormattedTitle(titleData, name, Color.white, Color.white, true);
			base.nameUI.GetComponent<UIObjectText>().SetLiteralText(formattedTitle);
		}
	}

	// Token: 0x06002637 RID: 9783 RVA: 0x000E5294 File Offset: 0x000E3494
	public void OnDestroyGameObject()
	{
		this._renderers = null;
	}

	// Token: 0x06002638 RID: 9784 RVA: 0x000E52A0 File Offset: 0x000E34A0
	public void InitRender(bool isRendered)
	{
		this.Render(isRendered);
	}

	// Token: 0x06002639 RID: 9785 RVA: 0x000E52AC File Offset: 0x000E34AC
	public void Render(bool isRendered)
	{
		if (!this.HaveRenderersBeenInitialized())
		{
			this._renderers = base.gameObject.GetComponentsInChildren<Renderer>(false);
		}
		if (this.HaveRenderersBeenInitialized())
		{
			for (int i = 0; i < this._renderers.Length; i++)
			{
				if (!(this._renderers[i] == null))
				{
					this._renderers[i].enabled = isRendered;
				}
			}
		}
		if (isRendered)
		{
			this.ResetHelmHidden();
		}
	}

	// Token: 0x0600263A RID: 9786 RVA: 0x000E532C File Offset: 0x000E352C
	public void RefreshRenderers()
	{
		if (this.HaveRenderersBeenInitialized())
		{
			this._renderers = null;
			OverworldInfoHandler.Instance.RenderProxyPlayerGameObject(this.PlayerInfo);
		}
	}

	// Token: 0x0600263B RID: 9787 RVA: 0x000E535C File Offset: 0x000E355C
	private bool HaveRenderersBeenInitialized()
	{
		return null != this._renderers;
	}

	// Token: 0x0600263C RID: 9788 RVA: 0x000E536C File Offset: 0x000E356C
	private void ResetHelmHidden()
	{
		if (this._equipmentSwapSystem == null)
		{
			this._equipmentSwapSystem = base.GetComponentInChildren<EquipmentSwapSystem>();
		}
		this._equipmentSwapSystem.SetHideHelm(this._equipmentSwapSystem.hideHelm);
		this._equipmentSwapSystem.SetHideBackpack(this._equipmentSwapSystem.hideBackpack);
	}

	// Token: 0x040030F1 RID: 12529
	private EquipmentSwapSystem _equipmentSwapSystem;

	// Token: 0x040030F2 RID: 12530
	private FacialExpressionChanger _facialExpressionChanger;

	// Token: 0x040030F3 RID: 12531
	private Renderer[] _renderers;
}
