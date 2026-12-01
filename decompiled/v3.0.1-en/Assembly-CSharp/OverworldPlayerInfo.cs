using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000496 RID: 1174
public class OverworldPlayerInfo
{
	// Token: 0x06002616 RID: 9750 RVA: 0x000E4A50 File Offset: 0x000E2C50
	public OverworldPlayerInfo()
	{
	}

	// Token: 0x06002617 RID: 9751 RVA: 0x000E4A64 File Offset: 0x000E2C64
	public OverworldPlayerInfo(Hashtable data)
	{
		this.CopyData(data);
	}

	// Token: 0x06002618 RID: 9752 RVA: 0x000E4A80 File Offset: 0x000E2C80
	public OverworldPlayerInfo(Id id, Hashtable data) : this(data)
	{
		this._id = id;
	}

	// Token: 0x17000548 RID: 1352
	// (get) Token: 0x06002619 RID: 9753 RVA: 0x000E4A90 File Offset: 0x000E2C90
	public PlayerProxyController ProxyController
	{
		get
		{
			if (this._proxyController)
			{
				return this._proxyController;
			}
			if (this._gameObject)
			{
				this._proxyController = this._gameObject.GetComponent<PlayerProxyController>();
			}
			return this._proxyController;
		}
	}

	// Token: 0x17000549 RID: 1353
	// (get) Token: 0x0600261A RID: 9754 RVA: 0x000E4ADC File Offset: 0x000E2CDC
	public GameObject GameObject
	{
		get
		{
			return this._gameObject;
		}
	}

	// Token: 0x1700054A RID: 1354
	// (get) Token: 0x0600261B RID: 9755 RVA: 0x000E4AE4 File Offset: 0x000E2CE4
	public bool HasGameObject
	{
		get
		{
			return this._gameObject != null;
		}
	}

	// Token: 0x1700054B RID: 1355
	// (get) Token: 0x0600261C RID: 9756 RVA: 0x000E4AF4 File Offset: 0x000E2CF4
	public Id Id
	{
		get
		{
			return this._id;
		}
	}

	// Token: 0x1700054C RID: 1356
	// (get) Token: 0x0600261D RID: 9757 RVA: 0x000E4AFC File Offset: 0x000E2CFC
	public bool HasName
	{
		get
		{
			return this._data.ContainsKey("name");
		}
	}

	// Token: 0x1700054D RID: 1357
	// (get) Token: 0x0600261E RID: 9758 RVA: 0x000E4B10 File Offset: 0x000E2D10
	// (set) Token: 0x0600261F RID: 9759 RVA: 0x000E4B4C File Offset: 0x000E2D4C
	public eClass Class
	{
		get
		{
			eClass result = eClass.Player;
			if (this._data.ContainsKey("class"))
			{
				result = (eClass)Convert.ToInt32(this._data["class"]);
			}
			return result;
		}
		set
		{
			this._data["class"] = value;
		}
	}

	// Token: 0x1700054E RID: 1358
	// (get) Token: 0x06002620 RID: 9760 RVA: 0x000E4B64 File Offset: 0x000E2D64
	// (set) Token: 0x06002621 RID: 9761 RVA: 0x000E4BA0 File Offset: 0x000E2DA0
	public eGender Gender
	{
		get
		{
			eGender result = eGender.Female;
			if (this._data.ContainsKey("gender"))
			{
				result = (eGender)Convert.ToInt32(this._data["gender"]);
			}
			return result;
		}
		set
		{
			this._data["gender"] = value;
		}
	}

	// Token: 0x1700054F RID: 1359
	// (get) Token: 0x06002622 RID: 9762 RVA: 0x000E4BB8 File Offset: 0x000E2DB8
	// (set) Token: 0x06002623 RID: 9763 RVA: 0x000E4BFC File Offset: 0x000E2DFC
	public string Name
	{
		get
		{
			return (!this._data.ContainsKey("name")) ? string.Empty : ((string)this._data["name"]);
		}
		set
		{
			this._data["name"] = value;
		}
	}

	// Token: 0x17000550 RID: 1360
	// (get) Token: 0x06002624 RID: 9764 RVA: 0x000E4C10 File Offset: 0x000E2E10
	// (set) Token: 0x06002625 RID: 9765 RVA: 0x000E4C54 File Offset: 0x000E2E54
	public string PlayerName
	{
		get
		{
			return (!this._data.ContainsKey("playerName")) ? string.Empty : ((string)this._data["playerName"]);
		}
		set
		{
			this._data["playerName"] = value;
		}
	}

	// Token: 0x17000551 RID: 1361
	// (get) Token: 0x06002626 RID: 9766 RVA: 0x000E4C68 File Offset: 0x000E2E68
	// (set) Token: 0x06002627 RID: 9767 RVA: 0x000E4CAC File Offset: 0x000E2EAC
	public string CurrentTitleID
	{
		get
		{
			return (!this._data.ContainsKey("currentTitleId")) ? string.Empty : ((string)this._data["currentTitleId"]);
		}
		set
		{
			this._data["currentTitleId"] = value;
		}
	}

	// Token: 0x17000552 RID: 1362
	// (get) Token: 0x06002628 RID: 9768 RVA: 0x000E4CC0 File Offset: 0x000E2EC0
	// (set) Token: 0x06002629 RID: 9769 RVA: 0x000E4D00 File Offset: 0x000E2F00
	public int Level
	{
		get
		{
			return (!this._data.ContainsKey("level")) ? 0 : Convert.ToInt32(this._data["level"]);
		}
		set
		{
			this._data["level"] = value;
		}
	}

	// Token: 0x0600262A RID: 9770 RVA: 0x000E4D18 File Offset: 0x000E2F18
	public void CopyData(Hashtable data)
	{
		foreach (object key in data.Keys)
		{
			this._data[key] = data[key];
		}
	}

	// Token: 0x0600262B RID: 9771 RVA: 0x000E4D90 File Offset: 0x000E2F90
	public void CreateGameObject(Vector3 newPosition, Quaternion newRotation)
	{
		this._gameObject = (UnityEngine.Object.Instantiate(FusionLoader.Load("PlayerOverworldProxy", eFileExtension.PREFAB), newPosition, Quaternion.identity) as GameObject);
		if (this._gameObject == null)
		{
			DebugSystem.Log("Couldn't instantiate a new proxy player", "Overworld", LogType.Error);
			return;
		}
		this._gameObject.transform.position = newPosition;
		this._gameObject.transform.rotation = newRotation;
		this.ApplyData(this._data);
	}

	// Token: 0x0600262C RID: 9772 RVA: 0x000E4E10 File Offset: 0x000E3010
	public void DestroyGameObject()
	{
		if (this._gameObject != null)
		{
			UnityEngine.Object.Destroy(this._gameObject);
			this._gameObject = null;
			if (this.ProxyController)
			{
				this.ProxyController.OnDestroyGameObject();
			}
			this._proxyController = null;
			Assets.Unload("PlayerOverworldProxy");
		}
	}

	// Token: 0x0600262D RID: 9773 RVA: 0x000E4E70 File Offset: 0x000E3070
	public void InitRender(bool doRender)
	{
		this.ProxyController.InitRender(doRender);
	}

	// Token: 0x0600262E RID: 9774 RVA: 0x000E4E80 File Offset: 0x000E3080
	public void Render(bool doRender)
	{
		this.ProxyController.Render(doRender);
	}

	// Token: 0x0600262F RID: 9775 RVA: 0x000E4E90 File Offset: 0x000E3090
	private void ApplyData(Hashtable newData)
	{
		if (this._gameObject != null)
		{
			if (this.ProxyController.SkinnedRigPrefab == null && newData.ContainsKey("class") && newData.ContainsKey("gender") && this.HasName)
			{
				this.ProxyController.Init(this);
			}
			bool flag = CharacterUtils.SetupEquipment(this.ProxyController.EquipmentSwap, this.ProxyController.FacialExpressionChanger, newData, CharacterUtils.eHashtableUseCase.Overworld);
			PlayerCombiner.Combine(this.ProxyController.EquipmentSwap.gameObject, this.Gender);
			if (flag)
			{
				this.ProxyController.RefreshRenderers();
			}
		}
	}

	// Token: 0x040030ED RID: 12525
	private GameObject _gameObject;

	// Token: 0x040030EE RID: 12526
	private PlayerProxyController _proxyController;

	// Token: 0x040030EF RID: 12527
	private Hashtable _data = new Hashtable();

	// Token: 0x040030F0 RID: 12528
	private Id _id;
}
