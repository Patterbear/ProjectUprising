using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200032D RID: 813
public class PixieLogicComponent : MonoBehaviour
{
	// Token: 0x06001BA4 RID: 7076 RVA: 0x000BA674 File Offset: 0x000B8874
	public static GameObject CreatePixie(GameObject creator, string newPixieName)
	{
		GameObject gameObject = FusionLoader.Load<GameObject>("Bundles/Pixie/Pixie", eFileExtension.PREFAB);
		if (null != gameObject)
		{
			GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject);
			gameObject2.name = newPixieName;
			GameUtils.AssignPlayMakerGlobal(gameObject2, gameObject2.name);
			LocomotionComponentPixie component = gameObject2.GetComponent<LocomotionComponentPixie>();
			if (null != component)
			{
				component.SetObjectTofollow(creator);
			}
			CharacterModel model = CharacterCatalog.Instance.GetModel("NPC/Pix");
			PixieLogicComponent._characterComponent = gameObject2.GetComponent<CharacterComponent>();
			PixieLogicComponent._characterComponent.OnSpawn(model, gameObject2, -1, false, null, false);
			gameObject2.SetActive(true);
			return gameObject2;
		}
		return null;
	}

	// Token: 0x06001BA5 RID: 7077 RVA: 0x000BA704 File Offset: 0x000B8904
	public static void DestroyPixie(ref GameObject pixie)
	{
		if (null != pixie)
		{
			UnityEngine.Object.Destroy(pixie);
			pixie = null;
			Assets.Unload("Bundles/Pixie/Pixie");
		}
	}

	// Token: 0x06001BA6 RID: 7078 RVA: 0x000BA734 File Offset: 0x000B8934
	public void ForceExternalControl(LocomotionComponentPixie.ExternalOverride overrideParams)
	{
		if (overrideParams != null)
		{
			if (this._waitingToTriggerPlayer)
			{
				this._waitingToTriggerPlayer = false;
				this.RemoveCallbacks();
			}
			this._pixieLocomotion.SetExternalControlLocomotion(overrideParams);
		}
		else if (this._pixieLocomotion.IsLocomotionStyle(LocomotionComponentPixie.PixieLocomotionStyle.externalControl))
		{
			this.DetermineNonLeadingLocomotion(false);
		}
	}

	// Token: 0x06001BA7 RID: 7079 RVA: 0x000BA788 File Offset: 0x000B8988
	public void DoLeadingMode(GameObject destination)
	{
		this._destination = destination;
		if (null == destination || this._pixieLocomotion.IsLocomotionStyle(LocomotionComponentPixie.PixieLocomotionStyle.leading) || this._pixieLocomotion.IsLocomotionStyle(LocomotionComponentPixie.PixieLocomotionStyle.externalControl))
		{
			return;
		}
		LocomotionComponentAPP locomotionComponentAPP = (!(null != this._pixieLocomotion) || !(null != this._pixieLocomotion.Follow)) ? null : this._pixieLocomotion.Follow.GetComponent<LocomotionComponentAPP>();
		if (null == locomotionComponentAPP)
		{
			return;
		}
		locomotionComponentAPP.TouchTap();
		InteractableComponent component = destination.GetComponent<InteractableComponent>();
		if (null != component)
		{
			locomotionComponentAPP.SetDestinationImediately(component.GetClosestInteractionPoint(locomotionComponentAPP.gameObject.transform.position));
		}
		else
		{
			locomotionComponentAPP.SetDestinationImediately(destination.transform.position);
		}
		List<Vector3> list = null;
		locomotionComponentAPP.GetPathRef(ref list);
		bool flag = this._pixieLocomotion.SetFollowPathLocomotion(ref list);
		if (flag)
		{
			this._pixieLocomotion.LerpSpeed = locomotionComponentAPP.MaxSpeed;
			this._waitingToTriggerPlayer = true;
		}
		locomotionComponentAPP.Stop();
		if (flag)
		{
			this.AddCallbacks();
		}
		this._animController.SetDesiredState(eCharacterStateCommand.Locomotion);
	}

	// Token: 0x06001BA8 RID: 7080 RVA: 0x000BA8B8 File Offset: 0x000B8AB8
	public void SayObjective()
	{
		if (this.hasLevelBeenCompleted)
		{
			return;
		}
		string currentObjectiveText = QuestManager.Instance().GetCurrentObjectiveText();
		if (!string.IsNullOrEmpty(currentObjectiveText))
		{
			if (null == this._bubble)
			{
				this._bubble = base.gameObject.GetComponent<ShowChatBubble>();
			}
			if (null != this._bubble)
			{
				this._bubble.Show(currentObjectiveText, 4f);
			}
		}
	}

	// Token: 0x06001BA9 RID: 7081 RVA: 0x000BA92C File Offset: 0x000B8B2C
	private void OnEnable()
	{
		EventManager.instance.AddListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart), 0);
		QuestManager.Instance().AddQuestObjectiveChangeCallback(new QuestManager.ObjectiveChangeDelegate(this.SayObjective));
		this.SayObjective();
		this._animator = base.gameObject.GetComponentInChildren<Animator>();
		if (!(null != this._animator))
		{
			UnityEngine.Debug.LogWarning("PixieLogicComponent.OnEnable() : Animator component not found");
		}
		this._animController = base.gameObject.GetComponent<AnimationController>();
		if (!(null != this._animController))
		{
			UnityEngine.Debug.LogWarning("PixieLogicComponent.OnEnable(): AnimationController not found");
		}
		GameUtils.AssignPlayMakerGlobal(base.gameObject, base.gameObject.name);
		this._pixieLocomotion = base.gameObject.GetComponent<LocomotionComponentPixie>();
		this._bubble = base.gameObject.GetComponent<ShowChatBubble>();
		if (null != OpeningAndClosingSequence.instance)
		{
			OpeningAndClosingSequence.instance.AddClosingSequenceBeginCallback(new OpeningAndClosingSequence.ClosingSequenceBeginDelegate(this.OnClosingSequenceBegin));
		}
	}

	// Token: 0x06001BAA RID: 7082 RVA: 0x000BAA2C File Offset: 0x000B8C2C
	private void OnDisable()
	{
		QuestManager.Instance().RemoveQuestObjectiveChangeCallback(new QuestManager.ObjectiveChangeDelegate(this.SayObjective));
		EventManager.instance.RemoveListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart));
		GameUtils.AssignPlayMakerGlobal(null, base.gameObject.name);
		this.RemoveCallbacks();
		if (null != OpeningAndClosingSequence.instance)
		{
			OpeningAndClosingSequence.instance.RemoveClosingSequenceBeginCallback(new OpeningAndClosingSequence.ClosingSequenceBeginDelegate(this.OnClosingSequenceBegin));
		}
	}

	// Token: 0x06001BAB RID: 7083 RVA: 0x000BAAA4 File Offset: 0x000B8CA4
	private void Update()
	{
		if (this._waitingToTriggerPlayer)
		{
			if (null == this._pixieLocomotion || null == this._pixieLocomotion.Follow)
			{
				this._animController.SetDesiredState(this.RestingAnimationState());
				this.RemoveCallbacks();
				this._waitingToTriggerPlayer = false;
			}
			else
			{
				this._animController.SetDesiredState(this.RestingAnimationState());
				this.RemoveCallbacks();
				if (null != this._destination)
				{
					PlayerController.LocalPlayerWalkTo(this._destination);
					this.AddCallbacks();
				}
				else
				{
					this.DetermineNonLeadingLocomotion(true);
				}
				this._waitingToTriggerPlayer = false;
			}
		}
		this.UpdateLocomotion();
	}

	// Token: 0x06001BAC RID: 7084 RVA: 0x000BAB58 File Offset: 0x000B8D58
	private void UpdateLocomotion()
	{
		if (null != this._pixieLocomotion && !this._pixieLocomotion.IsLocomotionStyle(LocomotionComponentPixie.PixieLocomotionStyle.leading))
		{
			this.DetermineNonLeadingLocomotion(true);
		}
	}

	// Token: 0x06001BAD RID: 7085 RVA: 0x000BAB84 File Offset: 0x000B8D84
	private void DetermineNonLeadingLocomotion(bool respectExternalControl)
	{
		if (respectExternalControl && this._pixieLocomotion.IsLocomotionStyle(LocomotionComponentPixie.PixieLocomotionStyle.externalControl))
		{
			return;
		}
		if (null != this._pixieLocomotion)
		{
			bool flag = false;
			if (GameStateManager.Instance && !GameStateManager.Instance.IsInHostileDungeon)
			{
				GameObject pointAtLocomotion = null;
				if (QuestManager.Instance().GetCurrentObjectiveLocation(ref pointAtLocomotion))
				{
					this._pixieLocomotion.SetPointAtLocomotion(pointAtLocomotion);
					flag = true;
				}
			}
			if (!flag)
			{
				this._pixieLocomotion.SetCameraRelativeLocomotion();
			}
		}
	}

	// Token: 0x06001BAE RID: 7086 RVA: 0x000BAC0C File Offset: 0x000B8E0C
	private void AddCallbacks()
	{
		LocomotionComponentAPP locomotionComponentAPP = (!(null != this._pixieLocomotion) || !(null != this._pixieLocomotion.Follow)) ? null : this._pixieLocomotion.Follow.GetComponent<LocomotionComponentAPP>();
		if (null != locomotionComponentAPP)
		{
			LocomotionComponentAPP locomotionComponentAPP2 = locomotionComponentAPP;
			locomotionComponentAPP2.onStop = (LocomotionComponentAPP.OnStopDelegate)Delegate.Remove(locomotionComponentAPP2.onStop, new LocomotionComponentAPP.OnStopDelegate(this.StopCalled));
			LocomotionComponentAPP locomotionComponentAPP3 = locomotionComponentAPP;
			locomotionComponentAPP3.onStop = (LocomotionComponentAPP.OnStopDelegate)Delegate.Combine(locomotionComponentAPP3.onStop, new LocomotionComponentAPP.OnStopDelegate(this.StopCalled));
		}
	}

	// Token: 0x06001BAF RID: 7087 RVA: 0x000BACA8 File Offset: 0x000B8EA8
	private void RemoveCallbacks()
	{
		LocomotionComponentAPP locomotionComponentAPP = (!(null != this._pixieLocomotion) || !(null != this._pixieLocomotion.Follow)) ? null : this._pixieLocomotion.Follow.GetComponent<LocomotionComponentAPP>();
		if (null != locomotionComponentAPP)
		{
			LocomotionComponentAPP locomotionComponentAPP2 = locomotionComponentAPP;
			locomotionComponentAPP2.onStop = (LocomotionComponentAPP.OnStopDelegate)Delegate.Remove(locomotionComponentAPP2.onStop, new LocomotionComponentAPP.OnStopDelegate(this.StopCalled));
		}
	}

	// Token: 0x06001BB0 RID: 7088 RVA: 0x000BAD24 File Offset: 0x000B8F24
	private void StopCalled()
	{
		if (this._waitingToTriggerPlayer)
		{
			return;
		}
		this._waitingToTriggerPlayer = false;
		this.DetermineNonLeadingLocomotion(true);
		this.RemoveCallbacks();
	}

	// Token: 0x06001BB1 RID: 7089 RVA: 0x000BAD54 File Offset: 0x000B8F54
	private void NewDestinationSet()
	{
		this._waitingToTriggerPlayer = false;
		this.DetermineNonLeadingLocomotion(true);
		this.RemoveCallbacks();
	}

	// Token: 0x06001BB2 RID: 7090 RVA: 0x000BAD6C File Offset: 0x000B8F6C
	private void OnLevelStart(LevelStartEvent e)
	{
		this.SayObjective();
		if (null != this._pixieLocomotion)
		{
			this._pixieLocomotion.ResetLocomotion();
		}
	}

	// Token: 0x06001BB3 RID: 7091 RVA: 0x000BAD9C File Offset: 0x000B8F9C
	private void OnClosingSequenceBegin()
	{
		this.hasLevelBeenCompleted = true;
		if (null != this._bubble)
		{
			this._bubble.Hide();
		}
	}

	// Token: 0x06001BB4 RID: 7092 RVA: 0x000BADC4 File Offset: 0x000B8FC4
	public eCharacterStateCommand RestingAnimationState()
	{
		if (PixieLogicComponent._characterComponent != null && PixieLogicComponent._characterComponent.State == eCharacterState.Dialogue)
		{
			return eCharacterStateCommand.Dialogue;
		}
		return eCharacterStateCommand.Idle;
	}

	// Token: 0x040015D7 RID: 5591
	private const string PixiePrefab = "Bundles/Pixie/Pixie";

	// Token: 0x040015D8 RID: 5592
	private Animator _animator;

	// Token: 0x040015D9 RID: 5593
	private LocomotionComponentPixie _pixieLocomotion;

	// Token: 0x040015DA RID: 5594
	private bool _waitingToTriggerPlayer;

	// Token: 0x040015DB RID: 5595
	private bool hasLevelBeenCompleted;

	// Token: 0x040015DC RID: 5596
	private ShowChatBubble _bubble;

	// Token: 0x040015DD RID: 5597
	private GameObject _destination;

	// Token: 0x040015DE RID: 5598
	private AnimationController _animController;

	// Token: 0x040015DF RID: 5599
	private static CharacterComponent _characterComponent;
}
