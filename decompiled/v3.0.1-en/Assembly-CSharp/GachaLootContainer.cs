using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000734 RID: 1844
public class GachaLootContainer : MonoBehaviour
{
	// Token: 0x060035DE RID: 13790 RVA: 0x0012FA8C File Offset: 0x0012DC8C
	public static GachaLootContainer GetLootContainer(int box)
	{
		GachaLootContainer result;
		if (GachaLootContainer.gachaBoxes.TryGetValue(box, out result))
		{
			return result;
		}
		return null;
	}

	// Token: 0x060035DF RID: 13791 RVA: 0x0012FAB0 File Offset: 0x0012DCB0
	public void ZoomIn()
	{
		if (this._doorAnimator != null)
		{
			int stateNameHash = Animator.StringToHash("Base Layer.Open");
			this._doorAnimator.Play(stateNameHash);
			this._doorAnimator.speed = 1f;
		}
	}

	// Token: 0x060035E0 RID: 13792 RVA: 0x0012FAF8 File Offset: 0x0012DCF8
	public void ZoomOut()
	{
		if (this._doorAnimator != null)
		{
			int stateNameHash = Animator.StringToHash("Base Layer.SW_Gacha_LootDoor_Close");
			this._doorAnimator.Play(stateNameHash);
			this._doorAnimator.speed = 1f;
		}
		if (this.magnet != null)
		{
			this.magnet.SetActive(false);
		}
	}

	// Token: 0x060035E1 RID: 13793 RVA: 0x0012FB5C File Offset: 0x0012DD5C
	public IEnumerator PullGacha()
	{
		if (this._cameraComponent != null)
		{
			CameraLerp lerp = GlobalCameraData.Instance.FindLerpByInternalName("Fast");
			WorldCameraParams camModel = WorldCameraCatalog.Instance.GetModel(string.Format("Gacha/Crane{0}-Pos2", this.boxIndex));
			if (this._cameraComponent != null && camModel != null)
			{
				this._cameraComponent.EnterWorldCamera(camModel, lerp);
				yield return new WaitForSeconds(lerp.LerpTime);
				if (this == null)
				{
					yield break;
				}
			}
		}
		if (this._ugController != null && this._ugAnimator != null)
		{
			this._ugAnimator.Play(Animator.StringToHash("Base Layer.GACHA_Pull"));
		}
		AnimatorStateInfo info = default(AnimatorStateInfo);
		Animator leverAnim = null;
		int state = Animator.StringToHash("Base Layer.Open");
		if (this.lever != null)
		{
			leverAnim = this.lever.GetComponent<Animator>();
			leverAnim.SetTrigger("Pull");
			for (;;)
			{
				yield return 0;
				if (leverAnim == null)
				{
					break;
				}
				info = leverAnim.GetCurrentAnimatorStateInfo(0);
				if (info.fullPathHash == state)
				{
					goto Block_9;
				}
			}
			yield break;
			Block_9:
			if (this == null)
			{
				yield break;
			}
		}
		if (this.magnet != null)
		{
			this.magnet.SetActive(false);
		}
		this._waitLever = true;
		while (this._waitLever && info.fullPathHash == state)
		{
			yield return 0;
			if (leverAnim == null)
			{
				yield break;
			}
			info = leverAnim.GetCurrentAnimatorStateInfo(0);
		}
		if (this == null)
		{
			yield break;
		}
		if (this.magnet != null)
		{
			this.magnet.SetActive(true);
			Animator magAnim = this.magnet.GetComponent<Animator>();
			if (magAnim != null)
			{
				magAnim.enabled = true;
				state = Animator.StringToHash("Base Layer.SW_GachaMagnet");
				magAnim.Play(state);
				magAnim.speed = 1f;
				yield return 0;
				for (;;)
				{
					yield return 0;
					if (magAnim == null)
					{
						break;
					}
					info = magAnim.GetCurrentAnimatorStateInfo(0);
					if (info.fullPathHash != state)
					{
						goto IL_3C2;
					}
				}
				yield break;
			}
		}
		IL_3C2:
		yield break;
	}

	// Token: 0x060035E2 RID: 13794 RVA: 0x0012FB78 File Offset: 0x0012DD78
	private void StartMagnet()
	{
		this._waitLever = false;
	}

	// Token: 0x060035E3 RID: 13795 RVA: 0x0012FB84 File Offset: 0x0012DD84
	private void Start()
	{
		if (this.ugnaught == null)
		{
			Transform transform = base.transform.FindChild("ugnaught");
			if (transform != null)
			{
				this.ugnaught = transform.gameObject;
			}
		}
		this._cameraComponent = ((!(Camera.main != null)) ? null : Camera.main.gameObject.GetComponent<PlayerCameraComponent>());
		if (this.ugnaught != null)
		{
			this._ugController = this.ugnaught.GetComponent<AnimationController>();
			if (this._ugController == null)
			{
				this._ugController = this.ugnaught.AddComponent<AnimationController>();
			}
			this._ugAnimator = this.ugnaught.GetComponent<Animator>();
			this._ugController.OnSpecialEvent += this.StartMagnet;
			if (this._ugAnimator != null)
			{
				this._ugController.Initialize(this._ugAnimator);
			}
		}
		if (this.lootContainerDoor != null)
		{
			this._doorAnimator = this.lootContainerDoor.GetComponent<Animator>();
		}
		if (this.ugnaught == null || this._ugController == null || this._ugAnimator == null || this.lootContainerDoor == null || this._doorAnimator == null || this.magnet == null || this.lever == null)
		{
			DebugSystem.LogError("LootContainer {0} setup improperly:\n    ugnaught = {1}\n    _ugController = {2}\n    _ugAnimator = {3}\n    lootContainerDoor = {4}\n    _doorAnimator = {5}\n    magnet = {6}\n    lever = {7}", new object[]
			{
				this.boxIndex.ToString(),
				this.ugnaught,
				this._ugController,
				this._ugAnimator,
				this.lootContainerDoor,
				this._doorAnimator,
				this.magnet,
				this.lever
			});
		}
		GachaLootContainer.gachaBoxes[this.boxIndex] = this;
		this.ZoomOut();
	}

	// Token: 0x060035E4 RID: 13796 RVA: 0x0012FD94 File Offset: 0x0012DF94
	private void OnDestroy()
	{
		if (GachaLootContainer.GetLootContainer(this.boxIndex) == this)
		{
			GachaLootContainer.gachaBoxes.Remove(this.boxIndex);
		}
		if (this._ugController != null)
		{
			this._ugController.OnSpecialEvent -= this.StartMagnet;
		}
	}

	// Token: 0x060035E5 RID: 13797 RVA: 0x0012FDF0 File Offset: 0x0012DFF0
	public void ResetAnimation()
	{
		if (this.magnet != null)
		{
			this.magnet.SetActive(false);
		}
		if (this.lever != null)
		{
			this.lever.GetComponent<Animator>().SetTrigger("Reset");
		}
		if (this._cameraComponent != null)
		{
			WorldCameraParams model = WorldCameraCatalog.Instance.GetModel(string.Format("Gacha/Crane{0}", this.boxIndex));
			if (model != null)
			{
				CameraLerp lerp = GlobalCameraData.Instance.FindLerpByInternalName("cut");
				this._cameraComponent.EnterWorldCamera(model, lerp);
			}
		}
	}

	// Token: 0x04003EA3 RID: 16035
	private const string lootContainerError = "LootContainer {0} setup improperly:\n    ugnaught = {1}\n    _ugController = {2}\n    _ugAnimator = {3}\n    lootContainerDoor = {4}\n    _doorAnimator = {5}\n    magnet = {6}\n    lever = {7}";

	// Token: 0x04003EA4 RID: 16036
	private static Dictionary<int, GachaLootContainer> gachaBoxes = new Dictionary<int, GachaLootContainer>();

	// Token: 0x04003EA5 RID: 16037
	public int boxIndex;

	// Token: 0x04003EA6 RID: 16038
	public GameObject lootContainerDoor;

	// Token: 0x04003EA7 RID: 16039
	private Animator _doorAnimator;

	// Token: 0x04003EA8 RID: 16040
	public GameObject magnet;

	// Token: 0x04003EA9 RID: 16041
	public GameObject lever;

	// Token: 0x04003EAA RID: 16042
	public GameObject ugnaught;

	// Token: 0x04003EAB RID: 16043
	private bool _waitLever;

	// Token: 0x04003EAC RID: 16044
	private AnimationController _ugController;

	// Token: 0x04003EAD RID: 16045
	private Animator _ugAnimator;

	// Token: 0x04003EAE RID: 16046
	private PlayerCameraComponent _cameraComponent;
}
