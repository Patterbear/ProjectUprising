using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200096E RID: 2414
public class DirectionPromptHUDLogic : MonoBehaviour
{
	// Token: 0x060048D9 RID: 18649 RVA: 0x00177868 File Offset: 0x00175A68
	public void Update()
	{
		GameObject nextQuestGiverIndicator = StoryQuestGiverManager.Instance.Indicator.GetNextQuestGiverIndicator();
		if (null != nextQuestGiverIndicator)
		{
			QuestGiver nextQuestGiver = StoryQuestGiverManager.Instance.Indicator.GetNextQuestGiver();
			if (this._currentIndicator != nextQuestGiverIndicator && nextQuestGiver != null)
			{
				string text = null;
				QuestLine line;
				StoryQuestGiverIndicator.GetIndicatorType(nextQuestGiver, out text, out line);
				SectorMapContentDescriptor sectorMapContentDescriptor = new SectorMapContentDescriptor();
				sectorMapContentDescriptor.FillFromQuestLine(line);
				SectorMapIcon mostImportantIcon = sectorMapContentDescriptor.GetMostImportantIcon();
				this.iconSprite.spriteName = mostImportantIcon.icon;
				this.iconSprite.color = new Color(mostImportantIcon.color.r, mostImportantIcon.color.g, mostImportantIcon.color.b, this.iconSprite.color.a);
			}
			this.SetIndicatorArrow(nextQuestGiverIndicator);
			this._currentIndicator = nextQuestGiverIndicator;
		}
		else if (null != this.container && this.container.activeSelf)
		{
			this.container.SetActive(false);
		}
	}

	// Token: 0x060048DA RID: 18650 RVA: 0x00177980 File Offset: 0x00175B80
	private void SetIndicatorArrow(GameObject objectToPointTo)
	{
		GameObject gameObject = global::PlayerManager.LocalPlayerGameObject();
		if (objectToPointTo != null && GameVars.MainCamera != null && gameObject != null)
		{
			Vector3 a = GameVars.MainCamera.WorldToViewportPoint(objectToPointTo.transform.position);
			if (a.z < 0f)
			{
				a.x *= -1f;
				a.y *= -1f;
			}
			a.z = 0f;
			bool flag = a.x >= 0f && a.y >= 0f && a.x <= 1f && a.y <= 1f;
			if (flag)
			{
				if (this.container.activeSelf)
				{
					this.container.SetActive(false);
				}
			}
			else
			{
				if (!this.container.activeSelf)
				{
					this.container.SetActive(true);
				}
				Vector3 b = GameVars.MainCamera.WorldToViewportPoint(gameObject.transform.position);
				b.z = 0f;
				Vector3 a2 = a - b;
				a2.Normalize();
				Matrix4x4 transformMat = Matrix4x4.TRS(Vector3.zero, this.arrowObject.transform.rotation, Vector3.one);
				Vector3 forwardVector = GameUtils.GetForwardVector(transformMat);
				this.arrowObject.transform.rotation = Quaternion.LookRotation(forwardVector, -a2);
			}
		}
	}

	// Token: 0x04004DFC RID: 19964
	public GameObject container;

	// Token: 0x04004DFD RID: 19965
	public GameObject arrowObject;

	// Token: 0x04004DFE RID: 19966
	public UISprite iconSprite;

	// Token: 0x04004DFF RID: 19967
	private GameObject _currentIndicator;
}
