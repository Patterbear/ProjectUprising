using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

// Token: 0x02000917 RID: 2327
[Serializable]
public class FTETutorialElement
{
	// Token: 0x0600462D RID: 17965 RVA: 0x001691B8 File Offset: 0x001673B8
	public GameObject FindTarget(out int recursionDepth, out GameObject highlightPositionMarker, out string[] extraData)
	{
		GameObject gameObject = null;
		recursionDepth = -1;
		TutorialAttribute tutorialAttribute = null;
		highlightPositionMarker = null;
		extraData = null;
		FTETutorialElement.eHighlightType eHighlightType = this.type;
		if (eHighlightType != FTETutorialElement.eHighlightType.HUD)
		{
			if (eHighlightType == FTETutorialElement.eHighlightType.ScreenReference)
			{
				if (!string.IsNullOrEmpty(this.fieldPath))
				{
					string[] array = this.fieldPath.Split(new char[]
					{
						'/'
					});
					if (array.Length != 0)
					{
						IWindowable windowable = UIWindowingSystem.Instance.FindTopmostWindowableExcludingTypes(new Type[]
						{
							typeof(TutorialControlSet),
							typeof(UILoadingSpinner),
							typeof(TransitionUIController),
							typeof(ToastDialogueController)
						});
						if (windowable != null && windowable is FusionScreenUI)
						{
							(windowable as FusionScreenUI).SetAllowBackAndClose(false);
							int num = 0;
							object obj = null;
							for (int i = 0; i < array.Length; i++)
							{
								string[] fieldSplit = array[i].Split(new char[]
								{
									'|'
								});
								MemberInfo memberInfo;
								if (obj == null)
								{
									Type type = Type.GetType(fieldSplit[0]);
									if (type == null)
									{
										Debug.LogError("Type " + fieldSplit[0] + " is null");
										break;
									}
									obj = (windowable as FusionScreenUI).GetComponentsInChildren(type);
									memberInfo = type;
								}
								else
								{
									FieldInfo field = obj.GetType().GetField(fieldSplit[0], BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
									if (field == null)
									{
										DebugSystem.LogError("Couldn't find field: " + fieldSplit[0]);
										break;
									}
									memberInfo = field;
									obj = field.GetValue(obj);
								}
								tutorialAttribute = null;
								if (fieldSplit.Length > 1)
								{
									TutorialAttribute[] array2 = (TutorialAttribute[])memberInfo.GetCustomAttributes(typeof(TutorialAttribute), false);
									tutorialAttribute = Array.Find<TutorialAttribute>(array2, (TutorialAttribute test) => test.DisplayName == fieldSplit[1]);
								}
								if (obj is IList)
								{
									int num2 = 0;
									if (i > 0 || !string.IsNullOrEmpty(tutorialAttribute.EditorMethod))
									{
										num2 = this.listSelectors[num];
										num++;
									}
									if (tutorialAttribute != null)
									{
										MethodInfo methodInfo = (!string.IsNullOrEmpty(tutorialAttribute.SelectionPredicate)) ? typeof(TutorialUtils).GetMethod(tutorialAttribute.SelectionPredicate, BindingFlags.Static | BindingFlags.Public) : null;
										int num3 = 0;
										foreach (object obj2 in ((IEnumerable)obj))
										{
											if (methodInfo == null)
											{
												if (num3 == num2)
												{
													obj = obj2;
												}
											}
											else
											{
												object obj3 = obj2;
												if (obj2 != null && methodInfo != null)
												{
													TutorialUtils.SelectionResult selectionResult = (TutorialUtils.SelectionResult)methodInfo.Invoke(null, new object[]
													{
														obj2,
														num2
													});
													obj3 = selectionResult.selected;
													if (selectionResult.extraData != null)
													{
														extraData = selectionResult.extraData;
													}
												}
												if (obj3 != null)
												{
													obj = obj3;
												}
											}
											num3++;
										}
									}
									else if ((obj as IList).Count > num2 && num2 >= 0)
									{
										obj = (obj as IList)[num2];
									}
									else
									{
										obj = null;
									}
								}
								if (tutorialAttribute != null)
								{
									recursionDepth = tutorialAttribute.HighlightPositionRecursionDepth;
								}
								if (obj == null)
								{
									break;
								}
							}
							if (obj != null)
							{
								if (obj is GameObject)
								{
									gameObject = (obj as GameObject);
								}
								else if (obj is MonoBehaviour)
								{
									gameObject = (obj as MonoBehaviour).gameObject;
								}
								if (tutorialAttribute != null && !string.IsNullOrEmpty(tutorialAttribute.HighlightPositionMarkerName))
								{
									highlightPositionMarker = gameObject.transform.FindChild(tutorialAttribute.HighlightPositionMarkerName).gameObject;
								}
							}
						}
					}
				}
			}
		}
		else if (UIWindowingSystem.Instance.HudOnTop())
		{
			gameObject = UIHierarchyHelper.Instance.GetFirstHUDElement(this.hudElement);
			if (gameObject != null)
			{
				if (this.hudElement == eHUDElement.HeroPortrait)
				{
					Transform transform = gameObject.transform.Find("PortraitContainer");
					if (transform != null)
					{
						gameObject = transform.gameObject;
					}
				}
				else if (this.hudElement == eHUDElement.ButtonSpirits)
				{
					UIButton componentInChildren = gameObject.GetComponentInChildren<UIButton>();
					if (componentInChildren != null)
					{
						gameObject = componentInChildren.gameObject;
					}
				}
				else if (this.hudElement == eHUDElement.QuestNotification)
				{
					StoryQuestTrackerHUDLogic component = gameObject.GetComponent<StoryQuestTrackerHUDLogic>();
					if (component != null)
					{
						gameObject = component.questAlertButton;
					}
				}
			}
		}
		return gameObject;
	}

	// Token: 0x04004B9D RID: 19357
	[Parameter("Use Highlight VFX", "")]
	public bool highlight = true;

	// Token: 0x04004B9E RID: 19358
	[Parameter("Type", "")]
	public FTETutorialElement.eHighlightType type;

	// Token: 0x04004B9F RID: 19359
	[Parameter("Visuals", "")]
	public FTETutorialElement.eHighlightVisuals visuals;

	// Token: 0x04004BA0 RID: 19360
	public eHUDElement hudElement;

	// Token: 0x04004BA1 RID: 19361
	public string fieldPath;

	// Token: 0x04004BA2 RID: 19362
	public List<int> listSelectors = new List<int>();

	// Token: 0x02000918 RID: 2328
	public enum eHighlightType
	{
		// Token: 0x04004BA4 RID: 19364
		HUD,
		// Token: 0x04004BA5 RID: 19365
		ScreenReference
	}

	// Token: 0x02000919 RID: 2329
	public enum eHighlightVisuals
	{
		// Token: 0x04004BA7 RID: 19367
		VFX,
		// Token: 0x04004BA8 RID: 19368
		Rectangle
	}
}
