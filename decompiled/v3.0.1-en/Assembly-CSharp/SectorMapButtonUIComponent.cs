using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x020007B3 RID: 1971
public class SectorMapButtonUIComponent : MonoBehaviour
{
	// Token: 0x06003946 RID: 14662 RVA: 0x00143630 File Offset: 0x00141830
	public void Awake()
	{
		EventManager.instance.AddListener<StoryQuestEvent>(new EventManager.EventDelegate<StoryQuestEvent>(this.OnStoryQuestEvent), 0);
		EventManager.instance.AddListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart), 0);
		EventManager.instance.AddListener<CharacterRecordReloadEvent>(new EventManager.EventDelegate<CharacterRecordReloadEvent>(this.OnCharacterRecordReload), 0);
	}

	// Token: 0x06003947 RID: 14663 RVA: 0x00143684 File Offset: 0x00141884
	public void OnDestroy()
	{
		EventManager.instance.RemoveListener<StoryQuestEvent>(new EventManager.EventDelegate<StoryQuestEvent>(this.OnStoryQuestEvent));
		EventManager.instance.RemoveListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart));
		EventManager.instance.RemoveListener<CharacterRecordReloadEvent>(new EventManager.EventDelegate<CharacterRecordReloadEvent>(this.OnCharacterRecordReload));
	}

	// Token: 0x06003948 RID: 14664 RVA: 0x001436D4 File Offset: 0x001418D4
	public void RefreshContent()
	{
		if (DungeonSetupManager.Instance.IsStartingDungeon)
		{
			return;
		}
		if (this.contentDescriptor != null)
		{
			FusionSocialSpace currentSocialSpace = SectorMapHelper.GetCurrentSocialSpace();
			if (currentSocialSpace != null)
			{
				this.contentDescriptor.SetContentDescriptor(SectorMapHelper.GetContentOutsideSocialSpace(currentSocialSpace));
			}
		}
	}

	// Token: 0x06003949 RID: 14665 RVA: 0x00143720 File Offset: 0x00141920
	public void OnButtonClick()
	{
		SectorMapBaseUIController<FusionStarSystem>.OpenSectorMap();
	}

	// Token: 0x0600394A RID: 14666 RVA: 0x00143728 File Offset: 0x00141928
	private void OnStoryQuestEvent(StoryQuestEvent evt)
	{
		this.RefreshContent();
	}

	// Token: 0x0600394B RID: 14667 RVA: 0x00143730 File Offset: 0x00141930
	private void OnLevelStart(LevelStartEvent evt)
	{
		this.RefreshContent();
	}

	// Token: 0x0600394C RID: 14668 RVA: 0x00143738 File Offset: 0x00141938
	private void OnCharacterRecordReload(CharacterRecordReloadEvent evt)
	{
		this.RefreshContent();
	}

	// Token: 0x0600394D RID: 14669 RVA: 0x00143740 File Offset: 0x00141940
	private void FlyVFX(Vector3 startingPosition, bool isRed)
	{
		ResourcesReference prefabRef = (!isRed) ? GlobalPrefabData.Instance.sectorMapButtonFlyingVFXYellow : GlobalPrefabData.Instance.sectorMapButtonFlyingVFXRed;
		this.contentDescriptor.transform.localScale = Vector3.zero;
		UIUtils.FlyVFXToUIElement(this.contentDescriptor.gameObject, startingPosition, prefabRef, delegate
		{
			UITweenActivator uitweenActivator = new UITweenActivator(this.contentDescriptor.gameObject, 0, true);
			uitweenActivator.PlayForward();
		});
	}

	// Token: 0x0600394E RID: 14670 RVA: 0x001437A0 File Offset: 0x001419A0
	public static void FlyVFXToMap(Vector3 startingPosition, bool isRed = false)
	{
		SectorMapButtonUIComponent componentInChildren = UIWindowingSystem.Instance.GetComponentInChildren<SectorMapButtonUIComponent>();
		if (componentInChildren != null)
		{
			componentInChildren.FlyVFX(startingPosition, isRed);
		}
	}

	// Token: 0x0600394F RID: 14671 RVA: 0x001437CC File Offset: 0x001419CC
	public static void FlyVFXToMap(GameObject npc, bool isRed = false)
	{
		Controller component = npc.GetComponent<Controller>();
		if (component != null)
		{
			Transform hudanchor = component.GetHUDAnchor();
			if (hudanchor != null)
			{
				SectorMapButtonUIComponent.FlyVFXToMap(hudanchor.position + new Vector3(0f, 1f, 0f), isRed);
			}
		}
	}

	// Token: 0x04004275 RID: 17013
	public ContentDescriptorUIComponent contentDescriptor;
}
