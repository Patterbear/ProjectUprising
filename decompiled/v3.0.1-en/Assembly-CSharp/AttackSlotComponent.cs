using System;
using System.Collections;
using System.Collections.Generic;
using EB.Replication;
using Pathfinding.RVO;
using UnityEngine;

// Token: 0x02000295 RID: 661
public class AttackSlotComponent : BaseComponent
{
	// Token: 0x17000303 RID: 771
	// (get) Token: 0x06001574 RID: 5492 RVA: 0x0009CE4C File Offset: 0x0009B04C
	public int BiggestOpeningSize
	{
		get
		{
			int num = 0;
			for (int i = 0; i < 5; i++)
			{
				int num2 = 0;
				while (this._meleeOccupants[(i + num2) % 5] == null && num2 <= 5)
				{
					num2++;
				}
				if (num2 > num)
				{
					num = num2;
				}
			}
			return num;
		}
	}

	// Token: 0x17000304 RID: 772
	// (get) Token: 0x06001575 RID: 5493 RVA: 0x0009CEA0 File Offset: 0x0009B0A0
	public int TotalNumberOfSlots
	{
		get
		{
			return 5;
		}
	}

	// Token: 0x06001576 RID: 5494 RVA: 0x0009CEA4 File Offset: 0x0009B0A4
	public SlotData GetSlotForController(Controller controller)
	{
		return this._synchronizedData.Find((SlotData data) => data.Attacker == controller);
	}

	// Token: 0x06001577 RID: 5495 RVA: 0x0009CED8 File Offset: 0x0009B0D8
	public void RequestSlot(Controller controller)
	{
		if (controller == null || !NetworkOwnershipComponent.IsGameObjectLocallyOwned(controller.gameObject, null))
		{
			return;
		}
		if (NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.gameObject, null))
		{
			this.RequestSlotFromRPC(controller);
		}
		else
		{
			this._replicationView.RPC("RequestSlotRPC", RPCMode.Others, new object[]
			{
				controller.GetComponent<ReplicationView>().viewId
			});
		}
	}

	// Token: 0x06001578 RID: 5496 RVA: 0x0009CF4C File Offset: 0x0009B14C
	[FusionRPC]
	private void RequestSlotRPC(ViewId viewId)
	{
		if (!NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.gameObject, null))
		{
			return;
		}
		GameObject @object = Manager.GetObject(viewId);
		if (@object != null)
		{
			this.RequestSlotFromRPC(@object.GetComponent<Controller>());
		}
	}

	// Token: 0x06001579 RID: 5497 RVA: 0x0009CF8C File Offset: 0x0009B18C
	private void RequestSlotFromRPC(Controller controller)
	{
		if (controller == null || controller.CharacterModel == null)
		{
			return;
		}
		if (Array.Exists<Controller>(this._meleeOccupants, (Controller test) => test == controller))
		{
			return;
		}
		int slotSize = controller.SlotSize;
		int num = this.FindClosestValidSlot(controller, slotSize, true);
		if (num >= 0)
		{
			SlotAttributionList.SlotInfo slotInfo = new SlotAttributionList.SlotInfo();
			slotInfo.size = slotSize;
			slotInfo.slotStartIndex = num;
			List<Controller> list = new List<Controller>();
			this._updateList[controller] = slotInfo;
			this.ForceSetSlot(controller, slotInfo.slotStartIndex, slotInfo.size, list);
			this._waitingForSlot.AddRange(list);
		}
		else if (!this._waitingForSlot.Contains(controller))
		{
			this._waitingForSlot.Add(controller);
		}
	}

	// Token: 0x0600157A RID: 5498 RVA: 0x0009D098 File Offset: 0x0009B298
	public void ReleaseSlot(Controller controller)
	{
		if (controller == null || !NetworkOwnershipComponent.IsGameObjectLocallyOwned(controller.gameObject, null))
		{
			return;
		}
		if (NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.gameObject, null))
		{
			this.ReleaseSlotFromRPC(controller);
		}
		else
		{
			this._replicationView.RPC("ReleaseSlotRPC", RPCMode.Others, new object[]
			{
				controller.GetComponent<ReplicationView>().viewId
			});
		}
	}

	// Token: 0x0600157B RID: 5499 RVA: 0x0009D10C File Offset: 0x0009B30C
	[FusionRPC]
	private void ReleaseSlotRPC(ViewId viewId)
	{
		if (!NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.gameObject, null))
		{
			return;
		}
		GameObject objectFromViewId = Manager.GetObjectFromViewId(viewId);
		if (objectFromViewId != null)
		{
			Controller component = objectFromViewId.GetComponent<Controller>();
			if (component != null)
			{
				this.ReleaseSlotFromRPC(component);
			}
		}
	}

	// Token: 0x0600157C RID: 5500 RVA: 0x0009D158 File Offset: 0x0009B358
	private void ReleaseSlotFromRPC(Controller controller)
	{
		if (controller != null)
		{
			if (Array.Exists<Controller>(this._meleeOccupants, (Controller test) => test == controller))
			{
				SlotAttributionList.SlotInfo slotInfo = new SlotAttributionList.SlotInfo();
				slotInfo.size = 1;
				slotInfo.slotStartIndex = -1;
				this._updateList[controller] = slotInfo;
				this.ForceSetSlot(controller, slotInfo.slotStartIndex, slotInfo.size, null);
			}
			else if (this._waitingForSlot.Contains(controller))
			{
				this._waitingForSlot.Remove(controller);
			}
		}
	}

	// Token: 0x0600157D RID: 5501 RVA: 0x0009D20C File Offset: 0x0009B40C
	private void OnEnable()
	{
		base.StartCoroutine(this.UpdateSlotsCoroutine());
	}

	// Token: 0x0600157E RID: 5502 RVA: 0x0009D21C File Offset: 0x0009B41C
	private void OnDisable()
	{
	}

	// Token: 0x0600157F RID: 5503 RVA: 0x0009D220 File Offset: 0x0009B420
	private void Awake()
	{
		EventManager.instance.AddListener<OnDeathEvent>(new EventManager.EventDelegate<OnDeathEvent>(this.OnDeath), 0);
		this._slotInfoPool.Register(5);
		this._replicationView = base.FindReplicationViewForComponent<AttackSlotComponent>();
		this._rvoSimulator = AStarPathfindingUtils.GetSimulator();
		base.GetComponent<StatsComponent>().onDeath += this.OnDeath;
		this._characterComponent = base.GetComponent<CharacterComponent>();
		if (AttackSlotComponent._maxSlotPriority == 0)
		{
			AttackSlotComponent._maxSlotPriority = 1;
		}
	}

	// Token: 0x06001580 RID: 5504 RVA: 0x0009D29C File Offset: 0x0009B49C
	private void OnDestroy()
	{
		EventManager.instance.RemoveListener<OnDeathEvent>(new EventManager.EventDelegate<OnDeathEvent>(this.OnDeath));
	}

	// Token: 0x06001581 RID: 5505 RVA: 0x0009D2B4 File Offset: 0x0009B4B4
	private void LateUpdate()
	{
		if (this._updateList.Count == 0)
		{
			return;
		}
		List<Controller> list = null;
		foreach (Controller controller in this._updateList.Keys)
		{
			if (controller == null)
			{
				if (list == null)
				{
					list = new List<Controller>();
				}
				list.Add(controller);
			}
		}
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				this._updateList.Remove(list[i]);
			}
		}
		SlotAttributionList slotAttributionList = new SlotAttributionList();
		slotAttributionList.SetAttributions(this._updateList);
		this.AttributeSlot(slotAttributionList);
		foreach (SlotAttributionList.SlotInfo instance in this._updateList.Values)
		{
			this._slotInfoPool.PutBack(instance);
		}
		this._updateList.Clear();
	}

	// Token: 0x06001582 RID: 5506 RVA: 0x0009D404 File Offset: 0x0009B604
	private IEnumerator UpdateSlotsCoroutine()
	{
		WaitForSeconds wait = new WaitForSeconds(0.1f);
		for (;;)
		{
			yield return wait;
			this.UpdateSlots();
		}
		yield break;
	}

	// Token: 0x06001583 RID: 5507 RVA: 0x0009D420 File Offset: 0x0009B620
	private void UpdateSlots()
	{
		this._previousList.Clear();
		this._previousList.AddRange(this._meleeOccupants);
		for (int i = 0; i < this._meleeOccupants.Length; i++)
		{
			if (!(this._meleeOccupants[i] == null))
			{
				if (!this._waitingForSlot.Contains(this._meleeOccupants[i]))
				{
					this._waitingForSlot.Add(this._meleeOccupants[i]);
				}
				SlotAttributionList.SlotInfo next = this._slotInfoPool.GetNext();
				next.slotStartIndex = -1;
				next.size = 1;
				this._updateList[this._meleeOccupants[i]] = next;
				this._meleeOccupants[i] = null;
			}
		}
		this._waitingForSlot.Sort(delegate(Controller controller1, Controller controller2)
		{
			if (controller1 == controller2)
			{
				return 0;
			}
			if (controller1 == null)
			{
				return 1;
			}
			if (controller2 == null)
			{
				return -1;
			}
			float num = this.EvaluatePriority(controller1, base.transform.position) - this.EvaluatePriority(controller2, base.transform.position);
			return (num >= 0f) ? ((num <= 0f) ? 0 : -1) : 1;
		});
		int j = 0;
		while (j < this._waitingForSlot.Count)
		{
			Controller controller = this._waitingForSlot[j];
			SlotAttributionList.SlotInfo slotInfo = (!this._updateList.ContainsKey(controller)) ? null : this._updateList[controller];
			SlotAttributionList.SlotInfo next2 = this._slotInfoPool.GetNext();
			next2.size = controller.SlotSize;
			next2.slotStartIndex = this.FindClosestValidSlot(controller, next2.size, true);
			if (slotInfo != null && next2.slotStartIndex == slotInfo.slotStartIndex)
			{
				this._updateList.Remove(controller);
			}
			else
			{
				this._updateList[controller] = next2;
			}
			List<Controller> list = new List<Controller>();
			this.ForceSetSlot(controller, next2.slotStartIndex, next2.size, list);
			this._waitingForSlot.AddRange(list);
			if (next2.slotStartIndex < 0)
			{
				j++;
			}
			else
			{
				this._waitingForSlot.RemoveAt(j);
			}
		}
	}

	// Token: 0x06001584 RID: 5508 RVA: 0x0009D5F4 File Offset: 0x0009B7F4
	private void ReleaseAllSlots()
	{
		for (int i = 0; i < this._meleeOccupants.Length; i++)
		{
			this.ReleaseSlotFromRPC(this._meleeOccupants[i]);
		}
	}

	// Token: 0x06001585 RID: 5509 RVA: 0x0009D628 File Offset: 0x0009B828
	private void OnDeath(GameObject gameObject, GameObject killer, bool isForcedKill)
	{
		if (NetworkOwnershipComponent.IsGameObjectLocallyOwned(gameObject, null))
		{
			this.ReleaseAllSlots();
			this._waitingForSlot.Clear();
		}
	}

	// Token: 0x06001586 RID: 5510 RVA: 0x0009D648 File Offset: 0x0009B848
	private Vector3 GetSlotPosition(int slotStartIndex, int slotSize, float attackRange)
	{
		float num = (float)slotStartIndex + ((slotSize % 2 != 1) ? ((float)(slotSize / 2) - 0.5f) : ((float)(slotSize / 2)));
		float d = attackRange + this._characterComponent.RvoRadius;
		return d * new Vector3(Mathf.Cos(-0.21f + 6.2831855f * num / (float)this._meleeOccupants.Length), 0f, Mathf.Sin(-0.21f + 6.2831855f * num / (float)this._meleeOccupants.Length));
	}

	// Token: 0x06001587 RID: 5511 RVA: 0x0009D6CC File Offset: 0x0009B8CC
	private int FindClosestValidSlot(Controller controller, int size, bool canKickoutOccupiedSlots)
	{
		if (controller == null || this == null)
		{
			return 0;
		}
		Vector3 position = controller.transform.position;
		LocomotionComponentAPP component = controller.GetComponent<LocomotionComponentAPP>();
		int result = -1;
		float num = float.PositiveInfinity;
		for (int i = 0; i < 5; i++)
		{
			Vector3 vector = base.transform.position + this.GetSlotPosition(i, size, controller.CombatController.AttackRange);
			float num2 = this.EvaluatePriority(controller, vector);
			Vector3 vector2 = AStarPathfindingUtils.CalculatePointOnNavMesh(vector, this._rvoSimulator, 0f, null, null);
			float sqrMagnitude = (position - vector2).sqrMagnitude;
			if (sqrMagnitude < num)
			{
				bool flag = true;
				for (int j = 0; j < size; j++)
				{
					Controller controller2 = this._meleeOccupants[(i + j) % this._meleeOccupants.Length];
					if (controller2 != null)
					{
						Vector3 slotPos = base.transform.position + this.GetSlotPosition(i, controller2.SlotSize, controller2.CombatController.AttackRange);
						float num3 = this.EvaluatePriority(controller2, slotPos);
						if (!canKickoutOccupiedSlots || num3 >= num2 || controller2.SlotSize > 1)
						{
							flag = false;
							break;
						}
					}
				}
				if (flag)
				{
					if (CombatController.HasLineOfSight(vector2, base.gameObject.transform.position, base.gameObject))
					{
						if (GameUtils.GetDistSqXZ(vector, vector2) <= 0.5f && component.CanPathTo(vector2))
						{
							num = sqrMagnitude;
							result = i;
						}
					}
				}
			}
		}
		return result;
	}

	// Token: 0x06001588 RID: 5512 RVA: 0x0009D894 File Offset: 0x0009BA94
	private void AttributeSlot(SlotAttributionList updateList)
	{
		this.AttributeSlotRPC(updateList);
		this._replicationView.RPC("AttributeSlotRPC", RPCMode.Others, new object[]
		{
			updateList
		});
	}

	// Token: 0x06001589 RID: 5513 RVA: 0x0009D8C4 File Offset: 0x0009BAC4
	[FusionRPC]
	private void AttributeSlotRPC(SlotAttributionList updateList)
	{
		Controller controller;
		foreach (Controller controller2 in updateList.SlotAttributions.Keys)
		{
			controller = controller2;
			if (!(controller == null) && !(controller.CharacterModel == null))
			{
				SlotAttributionList.SlotInfo slotInfo = updateList.SlotAttributions[controller];
				SlotData slotData = this._synchronizedData.Find((SlotData test) => test.Attacker == controller);
				if (slotInfo.slotStartIndex >= 0)
				{
					if (slotData == null)
					{
						slotData = new SlotData(controller, Vector3.zero);
						this._synchronizedData.Add(slotData);
					}
					slotData.PositionFromPlayer = this.GetSlotPosition(slotInfo.slotStartIndex, slotInfo.size, controller.CombatController.AttackRange);
				}
				else if (slotData != null)
				{
					this._synchronizedData.Remove(slotData);
				}
			}
		}
	}

	// Token: 0x0600158A RID: 5514 RVA: 0x0009D9F8 File Offset: 0x0009BBF8
	private void ForceSetSlot(Controller controller, int slotStartIndex, int size, List<Controller> kickedOut = null)
	{
		if (slotStartIndex >= 0)
		{
			for (int i = 0; i < size; i++)
			{
				int num = (slotStartIndex + i) % this._meleeOccupants.Length;
				if (this._meleeOccupants[num] != null && kickedOut != null && !kickedOut.Contains(this._meleeOccupants[num]))
				{
					kickedOut.Add(this._meleeOccupants[num]);
				}
				this._meleeOccupants[num] = controller;
			}
		}
		else
		{
			for (int j = 0; j < this._meleeOccupants.Length; j++)
			{
				if (this._meleeOccupants[j] == controller)
				{
					this._meleeOccupants[j] = null;
				}
			}
		}
	}

	// Token: 0x0600158B RID: 5515 RVA: 0x0009DAAC File Offset: 0x0009BCAC
	private float EvaluatePriority(Controller controller, Vector3 slotPos)
	{
		float num = Mathf.Clamp01(1f - (controller.transform.position - slotPos).sqrMagnitude / 2048f);
		if (controller.CharacterModel.slotPriority < 1)
		{
			DebugSystem.Log("Error for enemy " + controller.CharacterModel.name + ": Slot Priority must be at least 1.", LogType.Log);
		}
		return num * ((float)Mathf.Clamp(controller.CharacterModel.slotPriority, 1, AttackSlotComponent._maxSlotPriority) / (float)AttackSlotComponent._maxSlotPriority);
	}

	// Token: 0x0600158C RID: 5516 RVA: 0x0009DB38 File Offset: 0x0009BD38
	private void OnDeath(OnDeathEvent evt)
	{
		Predicate<Controller> match = (Controller test) => !(test == null) && test.gameObject == evt.target;
		Controller controller = Array.Find<Controller>(this._meleeOccupants, match);
		if (controller != null)
		{
			this.ForceSetSlot(controller, -1, 0, null);
			if (!this._updateList.ContainsKey(controller))
			{
				this._updateList[controller] = new SlotAttributionList.SlotInfo();
			}
			this._updateList[controller].slotStartIndex = -1;
			this._updateList[controller].size = 0;
			this.LateUpdate();
			return;
		}
		controller = this._waitingForSlot.Find(match);
		if (controller != null)
		{
			this._waitingForSlot.Remove(controller);
		}
	}

	// Token: 0x040011F1 RID: 4593
	private const float ANGLE_OFFSET = -0.21f;

	// Token: 0x040011F2 RID: 4594
	private const int TOTAL_NUMBER_OF_SLOTS = 5;

	// Token: 0x040011F3 RID: 4595
	private const float SINGLE_SLOT_SIZE = 0.7f;

	// Token: 0x040011F4 RID: 4596
	public bool drawDebug;

	// Token: 0x040011F5 RID: 4597
	private List<SlotData> _synchronizedData = new List<SlotData>();

	// Token: 0x040011F6 RID: 4598
	private Controller[] _meleeOccupants = new Controller[5];

	// Token: 0x040011F7 RID: 4599
	private List<Controller> _waitingForSlot = new List<Controller>();

	// Token: 0x040011F8 RID: 4600
	private List<Controller> _previousList = new List<Controller>(5);

	// Token: 0x040011F9 RID: 4601
	private GenericObjectPool<SlotAttributionList.SlotInfo> _slotInfoPool = new GenericObjectPool<SlotAttributionList.SlotInfo>();

	// Token: 0x040011FA RID: 4602
	private Dictionary<Controller, SlotAttributionList.SlotInfo> _updateList = new Dictionary<Controller, SlotAttributionList.SlotInfo>();

	// Token: 0x040011FB RID: 4603
	private Simulator _rvoSimulator;

	// Token: 0x040011FC RID: 4604
	private ReplicationView _replicationView;

	// Token: 0x040011FD RID: 4605
	private static int _maxSlotPriority;

	// Token: 0x040011FE RID: 4606
	private CharacterComponent _characterComponent;
}
