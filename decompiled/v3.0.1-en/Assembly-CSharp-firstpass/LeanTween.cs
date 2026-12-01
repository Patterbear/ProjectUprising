using System;
using System.Collections;
using UnityEngine;

// Token: 0x020006D9 RID: 1753
public class LeanTween : MonoBehaviour
{
	// Token: 0x060030CF RID: 12495 RVA: 0x000CE54C File Offset: 0x000CC74C
	public static void init()
	{
		LeanTween.init(LeanTween.maxTweens);
	}

	// Token: 0x060030D0 RID: 12496 RVA: 0x000CE558 File Offset: 0x000CC758
	public static void init(int maxSimultaneousTweens)
	{
		if (LeanTween.tweenEmpty == null)
		{
			LeanTween.maxTweens = maxSimultaneousTweens;
			LeanTween.tweens = new LeanTweenDescr[LeanTween.maxTweens];
			LeanTween.tweenEmpty = new GameObject();
			LeanTween.tweenEmpty.name = "~LeanTween";
			LeanTween.tweenEmpty.AddComponent(typeof(LeanTween));
			LeanTween.tweenEmpty.isStatic = true;
			UnityEngine.Object.DontDestroyOnLoad(LeanTween.tweenEmpty);
			for (int i = 0; i < LeanTween.maxTweens; i++)
			{
				LeanTween.tweens[i] = new LeanTweenDescr();
			}
		}
	}

	// Token: 0x060030D1 RID: 12497 RVA: 0x000CE5F0 File Offset: 0x000CC7F0
	public void Update()
	{
		LeanTween.update();
	}

	// Token: 0x060030D2 RID: 12498 RVA: 0x000CE5F8 File Offset: 0x000CC7F8
	public void OnDestroy()
	{
		if (base.gameObject != LeanTween.tweenEmpty)
		{
			Debug.LogError("There should only be one game object named ~LeanTween");
		}
		else
		{
			LeanTween.tweenEmpty = null;
			LeanTween.tweens = null;
		}
	}

	// Token: 0x060030D3 RID: 12499 RVA: 0x000CE638 File Offset: 0x000CC838
	public static void update()
	{
		if (LeanTween.frameRendered != Time.frameCount)
		{
			LeanTween.init();
			LeanTween.dtEstimated = ((Application.targetFrameRate <= 0) ? 0.016666668f : (1f / (float)Application.targetFrameRate));
			LeanTween.dtActual = Time.deltaTime * Time.timeScale;
			int num = 0;
			while (num < LeanTween.tweenMaxSearch && num < LeanTween.maxTweens)
			{
				if (LeanTween.tweens[num].toggle)
				{
					LeanTween.tween = LeanTween.tweens[num];
					LeanTween.trans = LeanTween.tween.trans;
					LeanTween.timeTotal = LeanTween.tween.time;
					LeanTween.tweenAction = (int)LeanTween.tween.type;
					LeanTween.animationCurve = LeanTween.tween.animationCurve;
					LeanTween.optionalItems = LeanTween.tween.optional;
					LeanTween.dt = LeanTween.dtActual;
					if (LeanTween.tween.useEstimatedTime)
					{
						LeanTween.dt = LeanTween.dtEstimated;
					}
					else if (LeanTween.tween.useFrames)
					{
						LeanTween.dt = 1f;
					}
					if (LeanTween.trans == null)
					{
						LeanTween.removeTween(num);
					}
					else
					{
						bool flag = false;
						LeanTween.isTweenFinished = false;
						if (LeanTween.tween.passed + LeanTween.dt > LeanTween.timeTotal && LeanTween.tween.direction > 0f)
						{
							LeanTween.isTweenFinished = true;
							if ((double)LeanTween.tween.passed == 0.0 && (double)LeanTween.tweens[num].delay == 0.0)
							{
								flag = true;
							}
							LeanTween.tween.passed = LeanTween.timeTotal;
						}
						else if (LeanTween.tween.direction < 0f && LeanTween.tween.passed - LeanTween.dt < 0f)
						{
							LeanTween.isTweenFinished = true;
							LeanTween.tween.passed = Mathf.Epsilon;
						}
						if (flag || ((double)LeanTween.tween.passed == 0.0 && (double)LeanTween.tweens[num].delay == 0.0))
						{
							switch (LeanTween.tweenAction)
							{
							case 0:
								LeanTween.tween.from.x = LeanTween.trans.position.x;
								break;
							case 1:
								LeanTween.tween.from.x = LeanTween.trans.position.y;
								break;
							case 2:
								LeanTween.tween.from.x = LeanTween.trans.position.z;
								break;
							case 3:
								LeanTween.tweens[num].from.x = LeanTween.trans.localPosition.x;
								break;
							case 4:
								LeanTween.tweens[num].from.x = LeanTween.trans.localPosition.y;
								break;
							case 5:
								LeanTween.tweens[num].from.x = LeanTween.trans.localPosition.z;
								break;
							case 6:
								LeanTween.tween.from.x = 0f;
								break;
							case 7:
								LeanTween.tween.from.x = 0f;
								break;
							case 8:
								LeanTween.tween.from.x = LeanTween.trans.localScale.x;
								break;
							case 9:
								LeanTween.tween.from.x = LeanTween.trans.localScale.y;
								break;
							case 10:
								LeanTween.tween.from.x = LeanTween.trans.localScale.z;
								break;
							case 11:
								LeanTween.tween.from.x = LeanTween.trans.eulerAngles.x;
								LeanTween.tween.to.x = LeanTween.closestRot(LeanTween.tween.from.x, LeanTween.tween.to.x);
								break;
							case 12:
								LeanTween.tween.from.x = LeanTween.trans.eulerAngles.y;
								LeanTween.tween.to.x = LeanTween.closestRot(LeanTween.tween.from.x, LeanTween.tween.to.x);
								break;
							case 13:
								LeanTween.tween.from.x = LeanTween.trans.eulerAngles.z;
								LeanTween.tween.to.x = LeanTween.closestRot(LeanTween.tween.from.x, LeanTween.tween.to.x);
								break;
							case 14:
								LeanTween.tween.from.x = LeanTween.trans.gameObject.GetComponent<Renderer>().material.color.a;
								break;
							case 17:
								LeanTween.tween.from = LeanTween.trans.position;
								break;
							case 18:
								LeanTween.tween.from = LeanTween.trans.localPosition;
								break;
							case 19:
								LeanTween.tween.from = LeanTween.trans.eulerAngles;
								LeanTween.tween.to.x = LeanTween.closestRot(LeanTween.tween.from.x, LeanTween.tween.to.x);
								LeanTween.tween.to.y = LeanTween.closestRot(LeanTween.tween.from.y, LeanTween.tween.to.y);
								LeanTween.tween.to.z = LeanTween.closestRot(LeanTween.tween.from.z, LeanTween.tween.to.z);
								break;
							case 20:
								LeanTween.tween.from = LeanTween.trans.localEulerAngles;
								LeanTween.tween.to.x = LeanTween.closestRot(LeanTween.tween.from.x, LeanTween.tween.to.x);
								LeanTween.tween.to.y = LeanTween.closestRot(LeanTween.tween.from.y, LeanTween.tween.to.y);
								LeanTween.tween.to.z = LeanTween.closestRot(LeanTween.tween.from.z, LeanTween.tween.to.z);
								break;
							case 21:
								LeanTween.tween.from = LeanTween.trans.localScale;
								break;
							case 23:
								LeanTween.tween.from = new Vector3(LeanTween.tween.ltRect.rect.x, LeanTween.tween.ltRect.rect.y, 0f);
								break;
							case 24:
								LeanTween.tween.from = new Vector3(LeanTween.tween.ltRect.rect.width, LeanTween.tween.ltRect.rect.height, 0f);
								break;
							case 25:
								LeanTween.tween.from.x = LeanTween.tween.ltRect.alpha;
								break;
							case 26:
								if (!LeanTween.tween.ltRect.rotateEnabled)
								{
									LeanTween.tween.ltRect.rotateEnabled = true;
									LeanTween.tween.ltRect.resetForRotation();
								}
								LeanTween.tween.from.x = LeanTween.tween.ltRect.rotation;
								break;
							}
							LeanTween.tween.diff.x = LeanTween.tween.to.x - LeanTween.tween.from.x;
							LeanTween.tween.diff.y = LeanTween.tween.to.y - LeanTween.tween.from.y;
							LeanTween.tween.diff.z = LeanTween.tween.to.z - LeanTween.tween.from.z;
						}
						if (LeanTween.tween.delay <= 0f)
						{
							LeanTween.ratioPassed = LeanTween.tween.passed / LeanTween.timeTotal;
							if ((double)LeanTween.ratioPassed > 1.0)
							{
								LeanTween.ratioPassed = 1f;
							}
							if (LeanTween.tweenAction >= 0 && LeanTween.tweenAction <= 16)
							{
								if (LeanTween.animationCurve != null)
								{
									LeanTween.val = LeanTween.tweenOnCurve(LeanTween.tween, LeanTween.ratioPassed);
								}
								else
								{
									switch (LeanTween.tween.tweenType)
									{
									case LeanTweenType.linear:
										LeanTween.val = LeanTween.tween.from.x + LeanTween.tween.diff.x * LeanTween.ratioPassed;
										break;
									case LeanTweenType.easeOutQuad:
										LeanTween.val = LeanTween.easeOutQuadOpt(LeanTween.tween.from.x, LeanTween.tween.diff.x, LeanTween.ratioPassed);
										break;
									case LeanTweenType.easeInQuad:
										LeanTween.val = LeanTween.easeInQuadOpt(LeanTween.tween.from.x, LeanTween.tween.diff.x, LeanTween.ratioPassed);
										break;
									case LeanTweenType.easeInOutQuad:
										LeanTween.val = LeanTween.easeInOutQuadOpt(LeanTween.tween.from.x, LeanTween.tween.diff.x, LeanTween.ratioPassed);
										break;
									case LeanTweenType.easeInCubic:
										LeanTween.val = LeanTween.easeInCubic(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed);
										break;
									case LeanTweenType.easeOutCubic:
										LeanTween.val = LeanTween.easeOutCubic(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed);
										break;
									case LeanTweenType.easeInOutCubic:
										LeanTween.val = LeanTween.easeInOutCubic(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed);
										break;
									case LeanTweenType.easeInQuart:
										LeanTween.val = LeanTween.easeInQuart(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed);
										break;
									case LeanTweenType.easeOutQuart:
										LeanTween.val = LeanTween.easeOutQuart(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed);
										break;
									case LeanTweenType.easeInOutQuart:
										LeanTween.val = LeanTween.easeInOutQuart(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed);
										break;
									case LeanTweenType.easeInQuint:
										LeanTween.val = LeanTween.easeInQuint(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed);
										break;
									case LeanTweenType.easeOutQuint:
										LeanTween.val = LeanTween.easeOutQuint(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed);
										break;
									case LeanTweenType.easeInOutQuint:
										LeanTween.val = LeanTween.easeInOutQuint(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed);
										break;
									case LeanTweenType.easeInSine:
										LeanTween.val = LeanTween.easeInSine(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed);
										break;
									case LeanTweenType.easeOutSine:
										LeanTween.val = LeanTween.easeOutSine(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed);
										break;
									case LeanTweenType.easeInOutSine:
										LeanTween.val = LeanTween.easeInOutSine(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed);
										break;
									case LeanTweenType.easeInExpo:
										LeanTween.val = LeanTween.easeInExpo(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed);
										break;
									case LeanTweenType.easeOutExpo:
										LeanTween.val = LeanTween.easeOutExpo(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed);
										break;
									case LeanTweenType.easeInOutExpo:
										LeanTween.val = LeanTween.easeInOutExpo(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed);
										break;
									case LeanTweenType.easeInCirc:
										LeanTween.val = LeanTween.easeInCirc(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed);
										break;
									case LeanTweenType.easeOutCirc:
										LeanTween.val = LeanTween.easeOutCirc(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed);
										break;
									case LeanTweenType.easeInOutCirc:
										LeanTween.val = LeanTween.easeInOutCirc(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed);
										break;
									case LeanTweenType.easeInBounce:
										LeanTween.val = LeanTween.easeInBounce(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed);
										break;
									case LeanTweenType.easeOutBounce:
										LeanTween.val = LeanTween.easeOutBounce(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed * 0.5f);
										break;
									case LeanTweenType.easeInOutBounce:
										LeanTween.val = LeanTween.easeInOutBounce(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed);
										break;
									case LeanTweenType.easeInBack:
										LeanTween.val = LeanTween.easeInBack(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed);
										break;
									case LeanTweenType.easeOutBack:
										LeanTween.val = LeanTween.easeOutBack(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed);
										break;
									case LeanTweenType.easeInOutBack:
										LeanTween.val = LeanTween.easeInOutElastic(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed);
										break;
									case LeanTweenType.easeInElastic:
										LeanTween.val = LeanTween.easeInElastic(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed);
										break;
									case LeanTweenType.easeOutElastic:
										LeanTween.val = LeanTween.easeOutElastic(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed);
										break;
									case LeanTweenType.easeInOutElastic:
										LeanTween.val = LeanTween.easeInOutElastic(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed);
										break;
									case LeanTweenType.punch:
										LeanTween.tween.animationCurve = LeanTween.punch;
										LeanTween.tween.to.x = LeanTween.tween.from.x + LeanTween.tween.to.x;
										LeanTween.val = LeanTween.tweenOnCurve(LeanTween.tween, LeanTween.ratioPassed);
										break;
									default:
										LeanTween.val = LeanTween.tween.from.x + LeanTween.tween.diff.x * LeanTween.ratioPassed;
										break;
									}
								}
								if (LeanTween.tweenAction == 0)
								{
									LeanTween.trans.position = new Vector3(LeanTween.val, LeanTween.trans.position.y, LeanTween.trans.position.z);
								}
								else if (LeanTween.tweenAction == 1)
								{
									LeanTween.trans.position = new Vector3(LeanTween.trans.position.x, LeanTween.val, LeanTween.trans.position.z);
								}
								else if (LeanTween.tweenAction == 2)
								{
									LeanTween.trans.position = new Vector3(LeanTween.trans.position.x, LeanTween.trans.position.y, LeanTween.val);
								}
								if (LeanTween.tweenAction == 3)
								{
									LeanTween.trans.localPosition = new Vector3(LeanTween.val, LeanTween.trans.localPosition.y, LeanTween.trans.localPosition.z);
								}
								else if (LeanTween.tweenAction == 4)
								{
									LeanTween.trans.localPosition = new Vector3(LeanTween.trans.localPosition.x, LeanTween.val, LeanTween.trans.localPosition.z);
								}
								else if (LeanTween.tweenAction == 5)
								{
									LeanTween.trans.localPosition = new Vector3(LeanTween.trans.localPosition.x, LeanTween.trans.localPosition.y, LeanTween.val);
								}
								else if (LeanTween.tweenAction == 6)
								{
									if (LeanTween.tween.path.orientToPath)
									{
										LeanTween.tween.path.place(LeanTween.trans, LeanTween.val);
									}
									else
									{
										LeanTween.trans.position = LeanTween.tween.path.point(LeanTween.val);
									}
								}
								else if (LeanTween.tweenAction == 7)
								{
									if (LeanTween.tween.path.orientToPath)
									{
										LeanTween.tween.path.placeLocal(LeanTween.trans, LeanTween.val);
									}
									else
									{
										LeanTween.trans.localPosition = LeanTween.tween.path.point(LeanTween.val);
									}
								}
								else if (LeanTween.tweenAction == 8)
								{
									LeanTween.trans.localScale = new Vector3(LeanTween.val, LeanTween.trans.localScale.y, LeanTween.trans.localScale.z);
								}
								else if (LeanTween.tweenAction == 9)
								{
									LeanTween.trans.localScale = new Vector3(LeanTween.trans.localScale.x, LeanTween.val, LeanTween.trans.localScale.z);
								}
								else if (LeanTween.tweenAction == 10)
								{
									LeanTween.trans.localScale = new Vector3(LeanTween.trans.localScale.x, LeanTween.trans.localScale.y, LeanTween.val);
								}
								else if (LeanTween.tweenAction == 11)
								{
									LeanTween.trans.eulerAngles = new Vector3(LeanTween.val, LeanTween.trans.eulerAngles.y, LeanTween.trans.eulerAngles.z);
								}
								else if (LeanTween.tweenAction == 12)
								{
									LeanTween.trans.eulerAngles = new Vector3(LeanTween.trans.eulerAngles.x, LeanTween.val, LeanTween.trans.eulerAngles.z);
								}
								else if (LeanTween.tweenAction == 13)
								{
									LeanTween.trans.eulerAngles = new Vector3(LeanTween.trans.eulerAngles.x, LeanTween.trans.eulerAngles.y, LeanTween.val);
								}
								else if (LeanTween.tweenAction == 14)
								{
									LeanTween.trans.gameObject.GetComponent<Renderer>().material.color = new Color(LeanTween.trans.gameObject.GetComponent<Renderer>().material.color.r, LeanTween.trans.gameObject.GetComponent<Renderer>().material.color.g, LeanTween.trans.gameObject.GetComponent<Renderer>().material.color.b, LeanTween.val);
								}
							}
							else if (LeanTween.tweenAction >= 17)
							{
								if (LeanTween.animationCurve != null)
								{
									LeanTween.newVect = LeanTween.tweenOnCurveVector(LeanTween.tween, LeanTween.ratioPassed);
								}
								else if (LeanTween.tween.tweenType == LeanTweenType.linear)
								{
									LeanTween.newVect.x = LeanTween.tween.from.x + LeanTween.tween.diff.x * LeanTween.ratioPassed;
									LeanTween.newVect.y = LeanTween.tween.from.y + LeanTween.tween.diff.y * LeanTween.ratioPassed;
									LeanTween.newVect.z = LeanTween.tween.from.z + LeanTween.tween.diff.z * LeanTween.ratioPassed;
								}
								else if (LeanTween.tween.tweenType >= LeanTweenType.linear)
								{
									switch (LeanTween.tween.tweenType)
									{
									case LeanTweenType.easeOutQuad:
										LeanTween.newVect = new Vector3(LeanTween.easeOutQuadOpt(LeanTween.tween.from.x, LeanTween.tween.diff.x, LeanTween.ratioPassed), LeanTween.easeOutQuadOpt(LeanTween.tween.from.y, LeanTween.tween.diff.y, LeanTween.ratioPassed), LeanTween.easeOutQuadOpt(LeanTween.tween.from.z, LeanTween.tween.diff.z, LeanTween.ratioPassed));
										break;
									case LeanTweenType.easeInQuad:
										LeanTween.newVect = new Vector3(LeanTween.easeInQuadOpt(LeanTween.tween.from.x, LeanTween.tween.diff.x, LeanTween.ratioPassed), LeanTween.easeInQuadOpt(LeanTween.tween.from.y, LeanTween.tween.diff.y, LeanTween.ratioPassed), LeanTween.easeInQuadOpt(LeanTween.tween.from.z, LeanTween.tween.diff.z, LeanTween.ratioPassed));
										break;
									case LeanTweenType.easeInOutQuad:
										LeanTween.newVect = new Vector3(LeanTween.easeInOutQuadOpt(LeanTween.tween.from.x, LeanTween.tween.diff.x, LeanTween.ratioPassed), LeanTween.easeInOutQuadOpt(LeanTween.tween.from.y, LeanTween.tween.diff.y, LeanTween.ratioPassed), LeanTween.easeInOutQuadOpt(LeanTween.tween.from.z, LeanTween.tween.diff.z, LeanTween.ratioPassed));
										break;
									case LeanTweenType.easeInCubic:
										LeanTween.newVect = new Vector3(LeanTween.easeInCubic(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed), LeanTween.easeInCubic(LeanTween.tween.from.y, LeanTween.tween.to.y, LeanTween.ratioPassed), LeanTween.easeInCubic(LeanTween.tween.from.z, LeanTween.tween.to.z, LeanTween.ratioPassed));
										break;
									case LeanTweenType.easeOutCubic:
										LeanTween.newVect = new Vector3(LeanTween.easeOutCubic(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed), LeanTween.easeOutCubic(LeanTween.tween.from.y, LeanTween.tween.to.y, LeanTween.ratioPassed), LeanTween.easeOutCubic(LeanTween.tween.from.z, LeanTween.tween.to.z, LeanTween.ratioPassed));
										break;
									case LeanTweenType.easeInOutCubic:
										LeanTween.newVect = new Vector3(LeanTween.easeInOutCubic(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed), LeanTween.easeInOutCubic(LeanTween.tween.from.y, LeanTween.tween.to.y, LeanTween.ratioPassed), LeanTween.easeInOutCubic(LeanTween.tween.from.z, LeanTween.tween.to.z, LeanTween.ratioPassed));
										break;
									case LeanTweenType.easeInQuart:
										LeanTween.newVect = new Vector3(LeanTween.easeInQuart(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed), LeanTween.easeInQuart(LeanTween.tween.from.y, LeanTween.tween.to.y, LeanTween.ratioPassed), LeanTween.easeInQuart(LeanTween.tween.from.z, LeanTween.tween.to.z, LeanTween.ratioPassed));
										break;
									case LeanTweenType.easeOutQuart:
										LeanTween.newVect = new Vector3(LeanTween.easeOutQuart(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed), LeanTween.easeOutQuart(LeanTween.tween.from.y, LeanTween.tween.to.y, LeanTween.ratioPassed), LeanTween.easeOutQuart(LeanTween.tween.from.z, LeanTween.tween.to.z, LeanTween.ratioPassed));
										break;
									case LeanTweenType.easeInOutQuart:
										LeanTween.newVect = new Vector3(LeanTween.easeInOutQuart(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed), LeanTween.easeInOutQuart(LeanTween.tween.from.y, LeanTween.tween.to.y, LeanTween.ratioPassed), LeanTween.easeInOutQuart(LeanTween.tween.from.z, LeanTween.tween.to.z, LeanTween.ratioPassed));
										break;
									case LeanTweenType.easeInQuint:
										LeanTween.newVect = new Vector3(LeanTween.easeInQuint(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed), LeanTween.easeInQuint(LeanTween.tween.from.y, LeanTween.tween.to.y, LeanTween.ratioPassed), LeanTween.easeInQuint(LeanTween.tween.from.z, LeanTween.tween.to.z, LeanTween.ratioPassed));
										break;
									case LeanTweenType.easeOutQuint:
										LeanTween.newVect = new Vector3(LeanTween.easeOutQuint(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed), LeanTween.easeOutQuint(LeanTween.tween.from.y, LeanTween.tween.to.y, LeanTween.ratioPassed), LeanTween.easeOutQuint(LeanTween.tween.from.z, LeanTween.tween.to.z, LeanTween.ratioPassed));
										break;
									case LeanTweenType.easeInOutQuint:
										LeanTween.newVect = new Vector3(LeanTween.easeInOutQuint(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed), LeanTween.easeInOutQuint(LeanTween.tween.from.y, LeanTween.tween.to.y, LeanTween.ratioPassed), LeanTween.easeInOutQuint(LeanTween.tween.from.z, LeanTween.tween.to.z, LeanTween.ratioPassed));
										break;
									case LeanTweenType.easeInSine:
										LeanTween.newVect = new Vector3(LeanTween.easeInSine(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed), LeanTween.easeInSine(LeanTween.tween.from.y, LeanTween.tween.to.y, LeanTween.ratioPassed), LeanTween.easeInSine(LeanTween.tween.from.z, LeanTween.tween.to.z, LeanTween.ratioPassed));
										break;
									case LeanTweenType.easeOutSine:
										LeanTween.newVect = new Vector3(LeanTween.easeOutSine(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed), LeanTween.easeOutSine(LeanTween.tween.from.y, LeanTween.tween.to.y, LeanTween.ratioPassed), LeanTween.easeOutSine(LeanTween.tween.from.z, LeanTween.tween.to.z, LeanTween.ratioPassed));
										break;
									case LeanTweenType.easeInOutSine:
										LeanTween.newVect = new Vector3(LeanTween.easeInOutSine(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed), LeanTween.easeInOutSine(LeanTween.tween.from.y, LeanTween.tween.to.y, LeanTween.ratioPassed), LeanTween.easeInOutSine(LeanTween.tween.from.z, LeanTween.tween.to.z, LeanTween.ratioPassed));
										break;
									case LeanTweenType.easeInExpo:
										LeanTween.newVect = new Vector3(LeanTween.easeInExpo(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed), LeanTween.easeInExpo(LeanTween.tween.from.y, LeanTween.tween.to.y, LeanTween.ratioPassed), LeanTween.easeInExpo(LeanTween.tween.from.z, LeanTween.tween.to.z, LeanTween.ratioPassed));
										break;
									case LeanTweenType.easeOutExpo:
										LeanTween.newVect = new Vector3(LeanTween.easeOutExpo(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed), LeanTween.easeOutExpo(LeanTween.tween.from.y, LeanTween.tween.to.y, LeanTween.ratioPassed), LeanTween.easeOutExpo(LeanTween.tween.from.z, LeanTween.tween.to.z, LeanTween.ratioPassed));
										break;
									case LeanTweenType.easeInOutExpo:
										LeanTween.newVect = new Vector3(LeanTween.easeInOutExpo(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed), LeanTween.easeInOutExpo(LeanTween.tween.from.y, LeanTween.tween.to.y, LeanTween.ratioPassed), LeanTween.easeInOutExpo(LeanTween.tween.from.z, LeanTween.tween.to.z, LeanTween.ratioPassed));
										break;
									case LeanTweenType.easeInCirc:
										LeanTween.newVect = new Vector3(LeanTween.easeInCirc(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed), LeanTween.easeInCirc(LeanTween.tween.from.y, LeanTween.tween.to.y, LeanTween.ratioPassed), LeanTween.easeInCirc(LeanTween.tween.from.z, LeanTween.tween.to.z, LeanTween.ratioPassed));
										break;
									case LeanTweenType.easeOutCirc:
										LeanTween.newVect = new Vector3(LeanTween.easeOutCirc(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed), LeanTween.easeOutCirc(LeanTween.tween.from.y, LeanTween.tween.to.y, LeanTween.ratioPassed), LeanTween.easeOutCirc(LeanTween.tween.from.z, LeanTween.tween.to.z, LeanTween.ratioPassed));
										break;
									case LeanTweenType.easeInOutCirc:
										LeanTween.newVect = new Vector3(LeanTween.easeInOutCirc(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed), LeanTween.easeInOutCirc(LeanTween.tween.from.y, LeanTween.tween.to.y, LeanTween.ratioPassed), LeanTween.easeInOutCirc(LeanTween.tween.from.z, LeanTween.tween.to.z, LeanTween.ratioPassed));
										break;
									case LeanTweenType.easeInBounce:
										LeanTween.newVect = new Vector3(LeanTween.easeInBounce(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed), LeanTween.easeInBounce(LeanTween.tween.from.y, LeanTween.tween.to.y, LeanTween.ratioPassed), LeanTween.easeInBounce(LeanTween.tween.from.z, LeanTween.tween.to.z, LeanTween.ratioPassed));
										break;
									case LeanTweenType.easeOutBounce:
										LeanTween.newVect = new Vector3(LeanTween.easeOutBounce(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed), LeanTween.easeOutBounce(LeanTween.tween.from.y, LeanTween.tween.to.y, LeanTween.ratioPassed), LeanTween.easeOutBounce(LeanTween.tween.from.z, LeanTween.tween.to.z, LeanTween.ratioPassed));
										break;
									case LeanTweenType.easeInOutBounce:
										LeanTween.newVect = new Vector3(LeanTween.easeInOutBounce(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed), LeanTween.easeInOutBounce(LeanTween.tween.from.y, LeanTween.tween.to.y, LeanTween.ratioPassed), LeanTween.easeInOutBounce(LeanTween.tween.from.z, LeanTween.tween.to.z, LeanTween.ratioPassed));
										break;
									case LeanTweenType.easeInBack:
										LeanTween.newVect = new Vector3(LeanTween.easeInBack(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed), LeanTween.easeInBack(LeanTween.tween.from.y, LeanTween.tween.to.y, LeanTween.ratioPassed), LeanTween.easeInBack(LeanTween.tween.from.z, LeanTween.tween.to.z, LeanTween.ratioPassed));
										break;
									case LeanTweenType.easeOutBack:
										LeanTween.newVect = new Vector3(LeanTween.easeOutBack(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed), LeanTween.easeOutBack(LeanTween.tween.from.y, LeanTween.tween.to.y, LeanTween.ratioPassed), LeanTween.easeOutBack(LeanTween.tween.from.z, LeanTween.tween.to.z, LeanTween.ratioPassed));
										break;
									case LeanTweenType.easeInOutBack:
										LeanTween.newVect = new Vector3(LeanTween.easeInOutBack(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed), LeanTween.easeInOutBack(LeanTween.tween.from.y, LeanTween.tween.to.y, LeanTween.ratioPassed), LeanTween.easeInOutBack(LeanTween.tween.from.z, LeanTween.tween.to.z, LeanTween.ratioPassed));
										break;
									case LeanTweenType.easeInElastic:
										LeanTween.newVect = new Vector3(LeanTween.easeInElastic(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed), LeanTween.easeInElastic(LeanTween.tween.from.y, LeanTween.tween.to.y, LeanTween.ratioPassed), LeanTween.easeInElastic(LeanTween.tween.from.z, LeanTween.tween.to.z, LeanTween.ratioPassed));
										break;
									case LeanTweenType.easeOutElastic:
										LeanTween.newVect = new Vector3(LeanTween.easeOutElastic(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed), LeanTween.easeOutElastic(LeanTween.tween.from.y, LeanTween.tween.to.y, LeanTween.ratioPassed), LeanTween.easeOutElastic(LeanTween.tween.from.z, LeanTween.tween.to.z, LeanTween.ratioPassed));
										break;
									case LeanTweenType.easeInOutElastic:
										LeanTween.newVect = new Vector3(LeanTween.easeInOutElastic(LeanTween.tween.from.x, LeanTween.tween.to.x, LeanTween.ratioPassed), LeanTween.easeInOutElastic(LeanTween.tween.from.y, LeanTween.tween.to.y, LeanTween.ratioPassed), LeanTween.easeInOutElastic(LeanTween.tween.from.z, LeanTween.tween.to.z, LeanTween.ratioPassed));
										break;
									case LeanTweenType.punch:
										LeanTween.tween.animationCurve = LeanTween.punch;
										LeanTween.tween.to.x = LeanTween.tween.from.x + LeanTween.tween.to.x;
										LeanTween.tween.to.y = LeanTween.tween.from.y + LeanTween.tween.to.y;
										LeanTween.tween.to.z = LeanTween.tween.from.z + LeanTween.tween.to.z;
										if (LeanTween.tweenAction == 19 || LeanTween.tweenAction == 20)
										{
											LeanTween.tween.to.x = LeanTween.closestRot(LeanTween.tween.from.x, LeanTween.tween.to.x);
											LeanTween.tween.to.y = LeanTween.closestRot(LeanTween.tween.from.y, LeanTween.tween.to.y);
											LeanTween.tween.to.z = LeanTween.closestRot(LeanTween.tween.from.z, LeanTween.tween.to.z);
										}
										LeanTween.newVect = LeanTween.tweenOnCurveVector(LeanTween.tween, LeanTween.ratioPassed);
										break;
									}
								}
								else
								{
									LeanTween.newVect.x = LeanTween.tween.from.x + LeanTween.tween.diff.x * LeanTween.ratioPassed;
									LeanTween.newVect.y = LeanTween.tween.from.y + LeanTween.tween.diff.y * LeanTween.ratioPassed;
									LeanTween.newVect.z = LeanTween.tween.from.z + LeanTween.tween.diff.z * LeanTween.ratioPassed;
								}
								if (LeanTween.tweenAction == 17)
								{
									LeanTween.trans.position = LeanTween.newVect;
								}
								else if (LeanTween.tweenAction == 18)
								{
									LeanTween.trans.localPosition = LeanTween.newVect;
								}
								else if (LeanTween.tweenAction == 19)
								{
									LeanTween.trans.eulerAngles = LeanTween.newVect;
								}
								else if (LeanTween.tweenAction == 20)
								{
									LeanTween.trans.localEulerAngles = LeanTween.newVect;
								}
								else if (LeanTween.tweenAction == 21)
								{
									LeanTween.trans.localScale = LeanTween.newVect;
								}
								else if (LeanTween.tweenAction == 23)
								{
									LeanTween.tween.ltRect.rect = new Rect(LeanTween.newVect.x, LeanTween.newVect.y, LeanTween.tween.ltRect.rect.width, LeanTween.tween.ltRect.rect.height);
								}
								else if (LeanTween.tweenAction == 24)
								{
									LeanTween.tween.ltRect.rect = new Rect(LeanTween.tween.ltRect.rect.x, LeanTween.tween.ltRect.rect.y, LeanTween.newVect.x, LeanTween.newVect.y);
								}
								else if (LeanTween.tweenAction == 25)
								{
									LeanTween.tween.ltRect.alpha = LeanTween.newVect.x;
								}
								else if (LeanTween.tweenAction == 26)
								{
									LeanTween.tween.ltRect.rotation = LeanTween.newVect.x;
								}
							}
							if (LeanTween.tween.optional != null)
							{
								object obj = LeanTween.optionalItems["onUpdate"];
								if (obj != null)
								{
									if (LeanTween.tweenAction == 22)
									{
										if (obj.GetType() == typeof(string))
										{
											string methodName = obj as string;
											if (LeanTween.optionalItems["onUpdateTarget"] != null)
											{
												LeanTween.customTarget = (LeanTween.optionalItems["onUpdateTarget"] as GameObject);
												LeanTween.customTarget.BroadcastMessage(methodName, LeanTween.newVect);
											}
											else
											{
												LeanTween.trans.gameObject.BroadcastMessage(methodName, LeanTween.newVect);
											}
										}
										else
										{
											Action<Vector3> action = (Action<Vector3>)obj;
											action(LeanTween.newVect);
										}
									}
									else if (obj.GetType() == typeof(string))
									{
										string methodName2 = obj as string;
										if (LeanTween.optionalItems["onUpdateTarget"] != null)
										{
											LeanTween.customTarget = (LeanTween.optionalItems["onUpdateTarget"] as GameObject);
											LeanTween.customTarget.BroadcastMessage(methodName2, LeanTween.val);
										}
										else
										{
											LeanTween.trans.gameObject.BroadcastMessage(methodName2, LeanTween.val);
										}
									}
									else
									{
										Action<float> action2 = (Action<float>)obj;
										action2(LeanTween.val);
									}
								}
							}
						}
						if (LeanTween.isTweenFinished)
						{
							Action action3 = null;
							if (LeanTween.tweenAction == 26)
							{
								LeanTween.tween.ltRect.rotateFinished = true;
							}
							if (LeanTween.tween.loopType == LeanTweenType.once || LeanTween.tween.loopCount == 1)
							{
								string text = string.Empty;
								object obj2 = null;
								if (LeanTween.tween.optional != null && LeanTween.tween.trans)
								{
									if (LeanTween.optionalItems["onComplete"] != null)
									{
										if (LeanTween.optionalItems["onComplete"].GetType() == typeof(string))
										{
											text = (LeanTween.optionalItems["onComplete"] as string);
										}
										else
										{
											action3 = (Action)LeanTween.optionalItems["onComplete"];
										}
									}
									obj2 = LeanTween.optionalItems["onCompleteParam"];
								}
								LeanTween.removeTween(num);
								if (action3 != null)
								{
									action3();
								}
								else if (text != string.Empty)
								{
									if (LeanTween.optionalItems["onCompleteTarget"] != null)
									{
										LeanTween.customTarget = (LeanTween.optionalItems["onCompleteTarget"] as GameObject);
										if (obj2 != null)
										{
											LeanTween.customTarget.BroadcastMessage(text, obj2);
										}
										else
										{
											LeanTween.customTarget.BroadcastMessage(text);
										}
									}
									else if (obj2 != null)
									{
										LeanTween.trans.gameObject.BroadcastMessage(text, obj2);
									}
									else
									{
										LeanTween.trans.gameObject.BroadcastMessage(text);
									}
								}
							}
							else
							{
								if (LeanTween.tween.loopCount >= 1)
								{
									LeanTween.tween.loopCount--;
								}
								if (LeanTween.tween.loopType == LeanTweenType.clamp)
								{
									LeanTween.tween.passed = Mathf.Epsilon;
								}
								else if (LeanTween.tween.loopType == LeanTweenType.pingPong)
								{
									LeanTween.tween.direction = 0f - LeanTween.tween.direction;
								}
							}
						}
						else if (LeanTween.tween.delay <= 0f)
						{
							LeanTween.tween.passed += LeanTween.dt * LeanTween.tween.direction;
						}
						else
						{
							LeanTween.tween.delay -= LeanTween.dt;
							if (LeanTween.tween.delay < 0f)
							{
								LeanTween.tween.passed = 0f;
								LeanTween.tween.delay = 0f;
							}
						}
					}
				}
				num++;
			}
			LeanTween.frameRendered = Time.frameCount;
		}
	}

	// Token: 0x060030D4 RID: 12500 RVA: 0x000D149C File Offset: 0x000CF69C
	private static void removeTween(int i)
	{
		LeanTween.tweens[i].toggle = false;
		LeanTween.tweens[i].optional = null;
		LeanTween.startSearch = i;
		if (i + 1 >= LeanTween.tweenMaxSearch)
		{
			LeanTween.startSearch = 0;
			LeanTween.tweenMaxSearch--;
		}
	}

	// Token: 0x060030D5 RID: 12501 RVA: 0x000D14E8 File Offset: 0x000CF6E8
	private static int pushNewTween(GameObject gameObject, Vector3 to, float time, TweenAction tweenAction, Hashtable optional)
	{
		LeanTween.init(LeanTween.maxTweens);
		if (gameObject == null)
		{
			return -1;
		}
		LeanTween.j = 0;
		LeanTween.i = LeanTween.startSearch;
		while (LeanTween.j < LeanTween.maxTweens)
		{
			if (LeanTween.i >= LeanTween.maxTweens - 1)
			{
				LeanTween.i = 0;
			}
			if (!LeanTween.tweens[LeanTween.i].toggle)
			{
				if (LeanTween.i + 1 > LeanTween.tweenMaxSearch)
				{
					LeanTween.tweenMaxSearch = LeanTween.i + 1;
				}
				LeanTween.startSearch = LeanTween.i + 1;
				break;
			}
			LeanTween.j++;
			if (LeanTween.j >= LeanTween.maxTweens)
			{
				string message = "LeanTween - You have run out of available spaces for tweening. To avoid this error increase the number of spaces to available for tweening when you initialize the LeanTween class ex: LeanTween.init( " + LeanTween.maxTweens * 2 + " );";
				if (LeanTween.throwErrors)
				{
					Debug.LogError(message);
				}
				else
				{
					Debug.Log(message);
				}
				return -1;
			}
			LeanTween.i++;
		}
		LeanTween.tween = LeanTween.tweens[LeanTween.i];
		LeanTween.tween.toggle = true;
		LeanTween.tween.trans = gameObject.transform;
		LeanTween.tween.to = to;
		LeanTween.tween.time = time;
		LeanTween.tween.passed = 0f;
		LeanTween.tween.type = tweenAction;
		LeanTween.tween.optional = optional;
		LeanTween.tween.delay = 0f;
		LeanTween.tween.id = LeanTween.i;
		LeanTween.tween.useEstimatedTime = false;
		LeanTween.tween.useFrames = false;
		LeanTween.tween.animationCurve = null;
		LeanTween.tween.tweenType = LeanTweenType.linear;
		LeanTween.tween.loopType = LeanTweenType.once;
		LeanTween.tween.direction = 1f;
		if (optional != null)
		{
			object obj = optional["ease"];
			int num = 0;
			if (obj != null)
			{
				LeanTween.tween.tweenType = LeanTweenType.notUsed;
				if (obj.GetType() == typeof(LeanTweenType))
				{
					LeanTween.tween.tweenType = (LeanTweenType)((int)obj);
				}
				else if (obj.GetType() == typeof(AnimationCurve))
				{
					LeanTween.tween.animationCurve = (optional["ease"] as AnimationCurve);
				}
				else
				{
					LeanTween.tween.tweenFunc = optional["ease"].ToString();
					if (LeanTween.tween.tweenFunc.Equals("easeOutQuad"))
					{
						LeanTween.tween.tweenType = LeanTweenType.easeOutQuad;
					}
					else if (LeanTween.tween.tweenFunc.Equals("easeInQuad"))
					{
						LeanTween.tween.tweenType = LeanTweenType.easeInQuad;
					}
					else if (LeanTween.tween.tweenFunc.Equals("easeInOutQuad"))
					{
						LeanTween.tween.tweenType = LeanTweenType.easeInOutQuad;
					}
				}
				num++;
			}
			if (optional["rect"] != null)
			{
				LeanTween.tween.ltRect = (LTRect)optional["rect"];
				num++;
			}
			if (optional["path"] != null)
			{
				LeanTween.tween.path = (LTBezierPath)optional["path"];
				num++;
			}
			if (optional["delay"] != null)
			{
				LeanTween.tween.delay = (float)optional["delay"];
				num++;
			}
			if (optional["useEstimatedTime"] != null)
			{
				LeanTween.tween.useEstimatedTime = (bool)optional["useEstimatedTime"];
				num++;
			}
			if (optional["useFrames"] != null)
			{
				LeanTween.tween.useFrames = (bool)optional["useFrames"];
				num++;
			}
			if (optional["loopType"] != null)
			{
				LeanTween.tween.loopType = (LeanTweenType)((int)optional["loopType"]);
				num++;
			}
			if (optional["repeat"] != null)
			{
				LeanTween.tween.loopCount = (int)optional["repeat"];
				if (LeanTween.tween.loopType == LeanTweenType.once)
				{
					LeanTween.tween.loopType = LeanTweenType.clamp;
				}
				num++;
			}
			if (optional.Count <= num)
			{
				LeanTween.tween.optional = null;
			}
		}
		else
		{
			LeanTween.tween.optional = null;
		}
		return LeanTween.tweens[LeanTween.i].id;
	}

	// Token: 0x060030D6 RID: 12502 RVA: 0x000D1978 File Offset: 0x000CFB78
	public static Hashtable h(object[] arr)
	{
		if (arr.Length % 2 == 1)
		{
			string message = "LeanTween - You have attempted to create a Hashtable with an odd number of values.";
			if (LeanTween.throwErrors)
			{
				Debug.LogError(message);
			}
			else
			{
				Debug.Log(message);
			}
			return null;
		}
		Hashtable hashtable = new Hashtable();
		LeanTween.i = 0;
		while (LeanTween.i < arr.Length)
		{
			hashtable.Add(arr[LeanTween.i] as string, arr[LeanTween.i + 1]);
			LeanTween.i += 2;
		}
		return hashtable;
	}

	// Token: 0x060030D7 RID: 12503 RVA: 0x000D19FC File Offset: 0x000CFBFC
	public static float closestRot(float from, float to)
	{
		float num = 0f - (360f - to);
		float num2 = 360f + to;
		float num3 = Mathf.Abs(to - from);
		float num4 = Mathf.Abs(num - from);
		float num5 = Mathf.Abs(num2 - from);
		if (num3 < num4 && num3 < num5)
		{
			return to;
		}
		if (num4 < num5)
		{
			return num;
		}
		return num2;
	}

	// Token: 0x060030D8 RID: 12504 RVA: 0x000D1A58 File Offset: 0x000CFC58
	public static void cancel(GameObject gameObject)
	{
		Transform transform = gameObject.transform;
		for (int i = 0; i < LeanTween.tweenMaxSearch; i++)
		{
			if (LeanTween.tweens[i].trans == transform)
			{
				LeanTween.removeTween(i);
			}
		}
	}

	// Token: 0x060030D9 RID: 12505 RVA: 0x000D1AA0 File Offset: 0x000CFCA0
	public static void cancel(GameObject gameObject, int id)
	{
		Transform transform = gameObject.transform;
		for (int i = 0; i < LeanTween.tweenMaxSearch; i++)
		{
			if (LeanTween.tweens[i].trans == transform && LeanTween.tweens[i].id == id)
			{
				LeanTween.removeTween(i);
			}
		}
	}

	// Token: 0x060030DA RID: 12506 RVA: 0x000D1AFC File Offset: 0x000CFCFC
	public static LeanTweenDescr description(int id)
	{
		if (LeanTween.tweens[id] != null && LeanTween.tweens[id].id == id)
		{
			return LeanTween.tweens[id];
		}
		for (int i = 0; i < LeanTween.tweenMaxSearch; i++)
		{
			if (LeanTween.tweens[i].id == id)
			{
				return LeanTween.tweens[i];
			}
		}
		return null;
	}

	// Token: 0x060030DB RID: 12507 RVA: 0x000D1B60 File Offset: 0x000CFD60
	public static void pause(GameObject gameObject, int id)
	{
		Transform transform = gameObject.transform;
		for (int i = 0; i < LeanTween.tweenMaxSearch; i++)
		{
			if (LeanTween.tweens[i].trans == transform && LeanTween.tweens[i].id == id)
			{
				if (LeanTween.tweens[i].optional == null || LeanTween.tweens[i].optional.Count == 0)
				{
					LeanTween.tweens[i].optional = new Hashtable();
				}
				LeanTween.tweens[i].optional["directionSaved"] = LeanTween.tweens[i].direction;
				LeanTween.tweens[i].direction = 0f;
			}
		}
	}

	// Token: 0x060030DC RID: 12508 RVA: 0x000D1C24 File Offset: 0x000CFE24
	public static void pause(GameObject gameObject)
	{
		Transform transform = gameObject.transform;
		for (int i = 0; i < LeanTween.tweenMaxSearch; i++)
		{
			if (LeanTween.tweens[i].trans == transform)
			{
				if (LeanTween.tweens[i].optional == null || LeanTween.tweens[i].optional.Count == 0)
				{
					LeanTween.tweens[i].optional = new Hashtable();
				}
				LeanTween.tweens[i].optional["directionSaved"] = LeanTween.tweens[i].direction;
				LeanTween.tweens[i].direction = 0f;
			}
		}
	}

	// Token: 0x060030DD RID: 12509 RVA: 0x000D1CD8 File Offset: 0x000CFED8
	public static void resume(GameObject gameObject, int id)
	{
		Transform transform = gameObject.transform;
		for (int i = 0; i < LeanTween.tweenMaxSearch; i++)
		{
			if (LeanTween.tweens[i].trans == transform && LeanTween.tweens[i].id == id)
			{
				LeanTween.tweens[i].direction = (float)LeanTween.tweens[i].optional["directionSaved"];
			}
		}
	}

	// Token: 0x060030DE RID: 12510 RVA: 0x000D1D54 File Offset: 0x000CFF54
	public static void resume(GameObject gameObject)
	{
		Transform transform = gameObject.transform;
		for (int i = 0; i < LeanTween.tweenMaxSearch; i++)
		{
			if (LeanTween.tweens[i].trans == transform)
			{
				LeanTween.tweens[i].direction = (float)LeanTween.tweens[i].optional["directionSaved"];
			}
		}
	}

	// Token: 0x060030DF RID: 12511 RVA: 0x000D1DBC File Offset: 0x000CFFBC
	public static bool isTweening(GameObject gameObject)
	{
		Transform transform = gameObject.transform;
		for (int i = 0; i < LeanTween.tweenMaxSearch; i++)
		{
			if (LeanTween.tweens[i].toggle && LeanTween.tweens[i].trans == transform)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060030E0 RID: 12512 RVA: 0x000D1E14 File Offset: 0x000D0014
	public static bool isTweening(LTRect ltRect)
	{
		for (int i = 0; i < LeanTween.tweenMaxSearch; i++)
		{
			if (LeanTween.tweens[i].toggle && LeanTween.tweens[i].ltRect == ltRect)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060030E1 RID: 12513 RVA: 0x000D1E60 File Offset: 0x000D0060
	public static void drawBezierPath(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
	{
		Vector3 vector = a;
		Vector3 a2 = -a + 3f * (b - c) + d;
		Vector3 b2 = 3f * (a + c) - 6f * b;
		Vector3 b3 = 3f * (b - a);
		for (float num = 1f; num <= 30f; num += 1f)
		{
			float d2 = num / 30f;
			Vector3 vector2 = ((a2 * d2 + b2) * d2 + b3) * d2 + a;
			Gizmos.DrawLine(vector, vector2);
			vector = vector2;
		}
	}

	// Token: 0x060030E2 RID: 12514 RVA: 0x000D1F28 File Offset: 0x000D0128
	public static int value(string callOnUpdate, float from, float to, float time, Hashtable optional)
	{
		return LeanTween.value(LeanTween.tweenEmpty, callOnUpdate, from, to, time, optional);
	}

	// Token: 0x060030E3 RID: 12515 RVA: 0x000D1F3C File Offset: 0x000D013C
	public static int value(GameObject gameObject, string callOnUpdate, float from, float to, float time)
	{
		return LeanTween.value(gameObject, callOnUpdate, from, to, time, new Hashtable());
	}

	// Token: 0x060030E4 RID: 12516 RVA: 0x000D1F50 File Offset: 0x000D0150
	public static int value(GameObject gameObject, string callOnUpdate, float from, float to, float time, object[] optional)
	{
		return LeanTween.value(gameObject, callOnUpdate, from, to, time, LeanTween.h(optional));
	}

	// Token: 0x060030E5 RID: 12517 RVA: 0x000D1F64 File Offset: 0x000D0164
	public static int value(GameObject gameObject, Action<float> callOnUpdate, float from, float to, float time)
	{
		return LeanTween.value(gameObject, callOnUpdate, from, to, time, new Hashtable());
	}

	// Token: 0x060030E6 RID: 12518 RVA: 0x000D1F78 File Offset: 0x000D0178
	public static int value(GameObject gameObject, Action<float> callOnUpdate, float from, float to, float time, object[] optional)
	{
		return LeanTween.value(gameObject, callOnUpdate, from, to, time, LeanTween.h(optional));
	}

	// Token: 0x060030E7 RID: 12519 RVA: 0x000D1F8C File Offset: 0x000D018C
	public static int value(GameObject gameObject, string callOnUpdate, float from, float to, float time, Hashtable optional)
	{
		if (optional == null)
		{
			optional = new Hashtable();
		}
		optional["onUpdate"] = callOnUpdate;
		int num = LeanTween.pushNewTween(gameObject, new Vector3(to, 0f, 0f), time, TweenAction.CALLBACK, optional);
		LeanTween.tweens[num].from = new Vector3(from, 0f, 0f);
		return num;
	}

	// Token: 0x060030E8 RID: 12520 RVA: 0x000D1FF0 File Offset: 0x000D01F0
	public static int value(GameObject gameObject, Action<float> callOnUpdate, float from, float to, float time, Hashtable optional)
	{
		if (optional == null)
		{
			optional = new Hashtable();
		}
		optional["onUpdate"] = callOnUpdate;
		int num = LeanTween.pushNewTween(gameObject, new Vector3(to, 0f, 0f), time, TweenAction.CALLBACK, optional);
		LeanTween.tweens[num].from = new Vector3(from, 0f, 0f);
		return num;
	}

	// Token: 0x060030E9 RID: 12521 RVA: 0x000D2054 File Offset: 0x000D0254
	public static int value(GameObject gameObject, string callOnUpdate, Vector3 from, Vector3 to, float time, Hashtable optional)
	{
		if (optional == null || optional.Count == 0)
		{
			optional = new Hashtable();
		}
		optional["onUpdate"] = callOnUpdate;
		int num = LeanTween.pushNewTween(gameObject, to, time, TweenAction.VALUE3, optional);
		LeanTween.tweens[num].from = from;
		return num;
	}

	// Token: 0x060030EA RID: 12522 RVA: 0x000D20A4 File Offset: 0x000D02A4
	public static int value(GameObject gameObject, string callOnUpdate, Vector3 from, Vector3 to, float time, object[] optional)
	{
		return LeanTween.value(gameObject, callOnUpdate, from, to, time, LeanTween.h(optional));
	}

	// Token: 0x060030EB RID: 12523 RVA: 0x000D20B8 File Offset: 0x000D02B8
	public static int value(GameObject gameObject, Action<Vector3> callOnUpdate, Vector3 from, Vector3 to, float time, Hashtable optional)
	{
		if (optional == null || optional.Count == 0)
		{
			optional = new Hashtable();
		}
		optional["onUpdate"] = callOnUpdate;
		int num = LeanTween.pushNewTween(gameObject, to, time, TweenAction.VALUE3, optional);
		LeanTween.tweens[num].from = from;
		return num;
	}

	// Token: 0x060030EC RID: 12524 RVA: 0x000D2108 File Offset: 0x000D0308
	public static int value(GameObject gameObject, Action<Vector3> callOnUpdate, Vector3 from, Vector3 to, float time, object[] optional)
	{
		return LeanTween.value(gameObject, callOnUpdate, from, to, time, LeanTween.h(optional));
	}

	// Token: 0x060030ED RID: 12525 RVA: 0x000D211C File Offset: 0x000D031C
	public static int rotate(GameObject gameObject, Vector3 to, float time)
	{
		return LeanTween.rotate(gameObject, to, time, LeanTween.emptyHash);
	}

	// Token: 0x060030EE RID: 12526 RVA: 0x000D212C File Offset: 0x000D032C
	public static int rotate(GameObject gameObject, Vector3 to, float time, Hashtable optional)
	{
		return LeanTween.pushNewTween(gameObject, to, time, TweenAction.ROTATE, optional);
	}

	// Token: 0x060030EF RID: 12527 RVA: 0x000D213C File Offset: 0x000D033C
	public static int rotate(GameObject gameObject, Vector3 to, float time, object[] optional)
	{
		return LeanTween.rotate(gameObject, to, time, LeanTween.h(optional));
	}

	// Token: 0x060030F0 RID: 12528 RVA: 0x000D214C File Offset: 0x000D034C
	public static int rotate(LTRect ltRect, float to, float time, Hashtable optional)
	{
		LeanTween.init();
		if (optional == null)
		{
			optional = new Hashtable();
		}
		optional["rect"] = ltRect;
		return LeanTween.pushNewTween(LeanTween.tweenEmpty, new Vector3(to, 0f, 0f), time, TweenAction.GUI_ROTATE, optional);
	}

	// Token: 0x060030F1 RID: 12529 RVA: 0x000D2198 File Offset: 0x000D0398
	public static int rotate(LTRect ltRect, float to, float time, object[] optional)
	{
		return LeanTween.rotate(ltRect, to, time, LeanTween.h(optional));
	}

	// Token: 0x060030F2 RID: 12530 RVA: 0x000D21A8 File Offset: 0x000D03A8
	public static int rotateX(GameObject gameObject, float to, float time)
	{
		return LeanTween.rotateX(gameObject, to, time, LeanTween.emptyHash);
	}

	// Token: 0x060030F3 RID: 12531 RVA: 0x000D21B8 File Offset: 0x000D03B8
	public static int rotateX(GameObject gameObject, float to, float time, Hashtable optional)
	{
		return LeanTween.pushNewTween(gameObject, new Vector3(to, 0f, 0f), time, TweenAction.ROTATE_X, optional);
	}

	// Token: 0x060030F4 RID: 12532 RVA: 0x000D21D4 File Offset: 0x000D03D4
	public static int rotateX(GameObject gameObject, float to, float time, object[] optional)
	{
		return LeanTween.rotateX(gameObject, to, time, LeanTween.h(optional));
	}

	// Token: 0x060030F5 RID: 12533 RVA: 0x000D21E4 File Offset: 0x000D03E4
	public static int rotateY(GameObject gameObject, float to, float time)
	{
		return LeanTween.rotateY(gameObject, to, time, LeanTween.emptyHash);
	}

	// Token: 0x060030F6 RID: 12534 RVA: 0x000D21F4 File Offset: 0x000D03F4
	public static int rotateY(GameObject gameObject, float to, float time, Hashtable optional)
	{
		return LeanTween.pushNewTween(gameObject, new Vector3(to, 0f, 0f), time, TweenAction.ROTATE_Y, optional);
	}

	// Token: 0x060030F7 RID: 12535 RVA: 0x000D2210 File Offset: 0x000D0410
	public static int rotateY(GameObject gameObject, float to, float time, object[] optional)
	{
		return LeanTween.rotateY(gameObject, to, time, LeanTween.h(optional));
	}

	// Token: 0x060030F8 RID: 12536 RVA: 0x000D2220 File Offset: 0x000D0420
	public static int rotateZ(GameObject gameObject, float to, float time)
	{
		return LeanTween.rotateZ(gameObject, to, time, LeanTween.emptyHash);
	}

	// Token: 0x060030F9 RID: 12537 RVA: 0x000D2230 File Offset: 0x000D0430
	public static int rotateZ(GameObject gameObject, float to, float time, Hashtable optional)
	{
		return LeanTween.pushNewTween(gameObject, new Vector3(to, 0f, 0f), time, TweenAction.ROTATE_Z, optional);
	}

	// Token: 0x060030FA RID: 12538 RVA: 0x000D224C File Offset: 0x000D044C
	public static int rotateZ(GameObject gameObject, float to, float time, object[] optional)
	{
		return LeanTween.rotateZ(gameObject, to, time, LeanTween.h(optional));
	}

	// Token: 0x060030FB RID: 12539 RVA: 0x000D225C File Offset: 0x000D045C
	public static int rotateLocal(GameObject gameObject, Vector3 to, float time, Hashtable optional)
	{
		return LeanTween.pushNewTween(gameObject, to, time, TweenAction.ROTATE_LOCAL, optional);
	}

	// Token: 0x060030FC RID: 12540 RVA: 0x000D226C File Offset: 0x000D046C
	public static int rotateLocal(GameObject gameObject, Vector3 to, float time, object[] optional)
	{
		return LeanTween.rotateLocal(gameObject, to, time, LeanTween.h(optional));
	}

	// Token: 0x060030FD RID: 12541 RVA: 0x000D227C File Offset: 0x000D047C
	public static int moveX(GameObject gameObject, float to, float time, Hashtable optional)
	{
		return LeanTween.pushNewTween(gameObject, new Vector3(to, 0f, 0f), time, TweenAction.MOVE_X, optional);
	}

	// Token: 0x060030FE RID: 12542 RVA: 0x000D2298 File Offset: 0x000D0498
	public static int moveX(GameObject gameObject, float to, float time, object[] optional)
	{
		return LeanTween.moveX(gameObject, to, time, LeanTween.h(optional));
	}

	// Token: 0x060030FF RID: 12543 RVA: 0x000D22A8 File Offset: 0x000D04A8
	public static int moveX(GameObject gameObject, float to, float time)
	{
		return LeanTween.moveX(gameObject, to, time, LeanTween.emptyHash);
	}

	// Token: 0x06003100 RID: 12544 RVA: 0x000D22B8 File Offset: 0x000D04B8
	public static int moveY(GameObject gameObject, float to, float time, Hashtable optional)
	{
		return LeanTween.pushNewTween(gameObject, new Vector3(to, 0f, 0f), time, TweenAction.MOVE_Y, optional);
	}

	// Token: 0x06003101 RID: 12545 RVA: 0x000D22D4 File Offset: 0x000D04D4
	public static int moveY(GameObject gameObject, float to, float time, object[] optional)
	{
		return LeanTween.moveY(gameObject, to, time, LeanTween.h(optional));
	}

	// Token: 0x06003102 RID: 12546 RVA: 0x000D22E4 File Offset: 0x000D04E4
	public static int moveY(GameObject gameObject, float to, float time)
	{
		return LeanTween.moveY(gameObject, to, time, LeanTween.emptyHash);
	}

	// Token: 0x06003103 RID: 12547 RVA: 0x000D22F4 File Offset: 0x000D04F4
	public static int moveZ(GameObject gameObject, float to, float time)
	{
		return LeanTween.moveZ(gameObject, to, time, LeanTween.emptyHash);
	}

	// Token: 0x06003104 RID: 12548 RVA: 0x000D2304 File Offset: 0x000D0504
	public static int moveZ(GameObject gameObject, float to, float time, Hashtable optional)
	{
		return LeanTween.pushNewTween(gameObject, new Vector3(to, 0f, 0f), time, TweenAction.MOVE_Z, optional);
	}

	// Token: 0x06003105 RID: 12549 RVA: 0x000D2320 File Offset: 0x000D0520
	public static int moveZ(GameObject gameObject, float to, float time, object[] optional)
	{
		return LeanTween.moveZ(gameObject, to, time, LeanTween.h(optional));
	}

	// Token: 0x06003106 RID: 12550 RVA: 0x000D2330 File Offset: 0x000D0530
	public static int move(GameObject gameObject, Vector3 to, float time)
	{
		return LeanTween.move(gameObject, to, time, LeanTween.emptyHash);
	}

	// Token: 0x06003107 RID: 12551 RVA: 0x000D2340 File Offset: 0x000D0540
	public static int move(GameObject gameObject, Vector3 to, float time, Hashtable optional)
	{
		return LeanTween.pushNewTween(gameObject, to, time, TweenAction.MOVE, optional);
	}

	// Token: 0x06003108 RID: 12552 RVA: 0x000D2350 File Offset: 0x000D0550
	public static int move(GameObject gameObject, Vector3 to, float time, object[] optional)
	{
		return LeanTween.move(gameObject, to, time, LeanTween.h(optional));
	}

	// Token: 0x06003109 RID: 12553 RVA: 0x000D2360 File Offset: 0x000D0560
	public static int move(GameObject gameObject, Vector3[] to, float time, Hashtable optional)
	{
		if (to.Length < 4)
		{
			string message = "LeanTween - When passing values for a vector path, you must pass four or more values!";
			if (LeanTween.throwErrors)
			{
				Debug.LogError(message);
			}
			else
			{
				Debug.Log(message);
			}
			return -1;
		}
		if (to.Length % 4 != 0)
		{
			string message2 = "LeanTween - When passing values for a vector path, they must be in sets of four: controlPoint1, controlPoint2, endPoint2, controlPoint2, controlPoint2...";
			if (LeanTween.throwErrors)
			{
				Debug.LogError(message2);
			}
			else
			{
				Debug.Log(message2);
			}
			return -1;
		}
		LeanTween.init();
		if (optional == null)
		{
			optional = new Hashtable();
		}
		LTBezierPath ltbezierPath = new LTBezierPath(to);
		if (optional["orientToPath"] != null)
		{
			ltbezierPath.orientToPath = true;
		}
		optional["path"] = ltbezierPath;
		return LeanTween.pushNewTween(gameObject, new Vector3(1f, 0f, 0f), time, TweenAction.MOVE_CURVED, optional);
	}

	// Token: 0x0600310A RID: 12554 RVA: 0x000D2420 File Offset: 0x000D0620
	public static int move(GameObject gameObject, Vector3[] to, float time, object[] optional)
	{
		return LeanTween.move(gameObject, to, time, LeanTween.h(optional));
	}

	// Token: 0x0600310B RID: 12555 RVA: 0x000D2430 File Offset: 0x000D0630
	public static int move(LTRect ltRect, Vector2 to, float time, Hashtable optional)
	{
		LeanTween.init();
		if (optional == null)
		{
			optional = new Hashtable();
		}
		optional["rect"] = ltRect;
		return LeanTween.pushNewTween(LeanTween.tweenEmpty, to, time, TweenAction.GUI_MOVE, optional);
	}

	// Token: 0x0600310C RID: 12556 RVA: 0x000D2470 File Offset: 0x000D0670
	public static int move(LTRect ltRect, Vector3 to, float time, object[] optional)
	{
		return LeanTween.move(ltRect, to, time, LeanTween.h(optional));
	}

	// Token: 0x0600310D RID: 12557 RVA: 0x000D2488 File Offset: 0x000D0688
	public static int move(LTRect ltRect, Vector2 to, float time)
	{
		return LeanTween.move(ltRect, to, time, null);
	}

	// Token: 0x0600310E RID: 12558 RVA: 0x000D2494 File Offset: 0x000D0694
	public static int moveLocal(GameObject gameObject, Vector3 to, float time)
	{
		return LeanTween.moveLocal(gameObject, to, time, LeanTween.emptyHash);
	}

	// Token: 0x0600310F RID: 12559 RVA: 0x000D24A4 File Offset: 0x000D06A4
	public static int moveLocal(GameObject gameObject, Vector3 to, float time, Hashtable optional)
	{
		return LeanTween.pushNewTween(gameObject, to, time, TweenAction.MOVE_LOCAL, optional);
	}

	// Token: 0x06003110 RID: 12560 RVA: 0x000D24B4 File Offset: 0x000D06B4
	public static int moveLocal(GameObject gameObject, Vector3 to, float time, object[] optional)
	{
		return LeanTween.moveLocal(gameObject, to, time, LeanTween.h(optional));
	}

	// Token: 0x06003111 RID: 12561 RVA: 0x000D24C4 File Offset: 0x000D06C4
	public static int moveLocal(GameObject gameObject, Vector3[] to, float time, Hashtable optional)
	{
		if (to.Length < 4)
		{
			string message = "LeanTween - When passing values for a vector path, you must pass four or more values!";
			if (LeanTween.throwErrors)
			{
				Debug.LogError(message);
			}
			else
			{
				Debug.Log(message);
			}
			return -1;
		}
		if (to.Length % 4 != 0)
		{
			string message2 = "LeanTween - When passing values for a vector path, they must be in sets of four: controlPoint1, controlPoint2, endPoint2, controlPoint2, controlPoint2...";
			if (LeanTween.throwErrors)
			{
				Debug.LogError(message2);
			}
			else
			{
				Debug.Log(message2);
			}
			return -1;
		}
		LeanTween.init();
		if (optional == null)
		{
			optional = new Hashtable();
		}
		LTBezierPath ltbezierPath = new LTBezierPath(to);
		if (optional["orientToPath"] != null)
		{
			ltbezierPath.orientToPath = true;
		}
		optional["path"] = ltbezierPath;
		return LeanTween.pushNewTween(gameObject, new Vector3(1f, 0f, 0f), time, TweenAction.MOVE_CURVED_LOCAL, optional);
	}

	// Token: 0x06003112 RID: 12562 RVA: 0x000D2584 File Offset: 0x000D0784
	public static int moveLocal(GameObject gameObject, Vector3[] to, float time, object[] optional)
	{
		return LeanTween.moveLocal(gameObject, to, time, LeanTween.h(optional));
	}

	// Token: 0x06003113 RID: 12563 RVA: 0x000D2594 File Offset: 0x000D0794
	public static int moveLocalX(GameObject gameObject, float to, float time, Hashtable optional)
	{
		return LeanTween.pushNewTween(gameObject, new Vector3(to, 0f, 0f), time, TweenAction.MOVE_LOCAL_X, optional);
	}

	// Token: 0x06003114 RID: 12564 RVA: 0x000D25B0 File Offset: 0x000D07B0
	public static int moveLocalX(GameObject gameObject, float to, float time, object[] optional)
	{
		return LeanTween.moveLocalX(gameObject, to, time, LeanTween.h(optional));
	}

	// Token: 0x06003115 RID: 12565 RVA: 0x000D25C0 File Offset: 0x000D07C0
	public static int moveLocalY(GameObject gameObject, float to, float time, Hashtable optional)
	{
		return LeanTween.pushNewTween(gameObject, new Vector3(to, 0f, 0f), time, TweenAction.MOVE_LOCAL_Y, optional);
	}

	// Token: 0x06003116 RID: 12566 RVA: 0x000D25DC File Offset: 0x000D07DC
	public static int moveLocalY(GameObject gameObject, float to, float time, object[] optional)
	{
		return LeanTween.moveLocalY(gameObject, to, time, LeanTween.h(optional));
	}

	// Token: 0x06003117 RID: 12567 RVA: 0x000D25EC File Offset: 0x000D07EC
	public static int moveLocalZ(GameObject gameObject, float to, float time, Hashtable optional)
	{
		return LeanTween.pushNewTween(gameObject, new Vector3(to, 0f, 0f), time, TweenAction.MOVE_LOCAL_Z, optional);
	}

	// Token: 0x06003118 RID: 12568 RVA: 0x000D2608 File Offset: 0x000D0808
	public static int moveLocalZ(GameObject gameObject, float to, float time, object[] optional)
	{
		return LeanTween.moveLocalZ(gameObject, to, time, LeanTween.h(optional));
	}

	// Token: 0x06003119 RID: 12569 RVA: 0x000D2618 File Offset: 0x000D0818
	public static int scale(GameObject gameObject, Vector3 to, float time)
	{
		return LeanTween.scale(gameObject, to, time, LeanTween.emptyHash);
	}

	// Token: 0x0600311A RID: 12570 RVA: 0x000D2628 File Offset: 0x000D0828
	public static int scale(GameObject gameObject, Vector3 to, float time, Hashtable optional)
	{
		return LeanTween.pushNewTween(gameObject, to, time, TweenAction.SCALE, optional);
	}

	// Token: 0x0600311B RID: 12571 RVA: 0x000D2638 File Offset: 0x000D0838
	public static int scale(GameObject gameObject, Vector3 to, float time, object[] optional)
	{
		return LeanTween.scale(gameObject, to, time, LeanTween.h(optional));
	}

	// Token: 0x0600311C RID: 12572 RVA: 0x000D2648 File Offset: 0x000D0848
	public static int scale(LTRect ltRect, Vector2 to, float time, Hashtable optional)
	{
		LeanTween.init();
		if (optional == null)
		{
			optional = new Hashtable();
		}
		optional["rect"] = ltRect;
		return LeanTween.pushNewTween(LeanTween.tweenEmpty, to, time, TweenAction.GUI_SCALE, optional);
	}

	// Token: 0x0600311D RID: 12573 RVA: 0x000D2688 File Offset: 0x000D0888
	public static int scale(LTRect ltRect, Vector2 to, float time, object[] optional)
	{
		return LeanTween.scale(ltRect, to, time, LeanTween.h(optional));
	}

	// Token: 0x0600311E RID: 12574 RVA: 0x000D2698 File Offset: 0x000D0898
	public static int scale(LTRect ltRect, Vector2 to, float time)
	{
		return LeanTween.scale(ltRect, to, time, LeanTween.emptyHash);
	}

	// Token: 0x0600311F RID: 12575 RVA: 0x000D26A8 File Offset: 0x000D08A8
	public static int alpha(LTRect ltRect, float to, float time, Hashtable optional)
	{
		LeanTween.init();
		if (optional == null)
		{
			optional = new Hashtable();
		}
		ltRect.alphaEnabled = true;
		optional["rect"] = ltRect;
		return LeanTween.pushNewTween(LeanTween.tweenEmpty, new Vector3(to, 0f, 0f), time, TweenAction.GUI_ALPHA, optional);
	}

	// Token: 0x06003120 RID: 12576 RVA: 0x000D26F8 File Offset: 0x000D08F8
	public static int alpha(LTRect ltRect, float to, float time, object[] optional)
	{
		return LeanTween.alpha(ltRect, to, time, LeanTween.h(optional));
	}

	// Token: 0x06003121 RID: 12577 RVA: 0x000D2708 File Offset: 0x000D0908
	public static int scaleX(GameObject gameObject, float to, float time)
	{
		return LeanTween.scaleX(gameObject, to, time, LeanTween.emptyHash);
	}

	// Token: 0x06003122 RID: 12578 RVA: 0x000D2718 File Offset: 0x000D0918
	public static int scaleX(GameObject gameObject, float to, float time, Hashtable optional)
	{
		return LeanTween.pushNewTween(gameObject, new Vector3(to, 0f, 0f), time, TweenAction.SCALE_X, optional);
	}

	// Token: 0x06003123 RID: 12579 RVA: 0x000D2734 File Offset: 0x000D0934
	public static int scaleX(GameObject gameObject, float to, float time, object[] optional)
	{
		return LeanTween.scaleX(gameObject, to, time, LeanTween.h(optional));
	}

	// Token: 0x06003124 RID: 12580 RVA: 0x000D2744 File Offset: 0x000D0944
	public static int scaleY(GameObject gameObject, float to, float time)
	{
		return LeanTween.scaleY(gameObject, to, time, LeanTween.emptyHash);
	}

	// Token: 0x06003125 RID: 12581 RVA: 0x000D2754 File Offset: 0x000D0954
	public static int scaleY(GameObject gameObject, float to, float time, Hashtable optional)
	{
		return LeanTween.pushNewTween(gameObject, new Vector3(to, 0f, 0f), time, TweenAction.SCALE_Y, optional);
	}

	// Token: 0x06003126 RID: 12582 RVA: 0x000D2770 File Offset: 0x000D0970
	public static int scaleY(GameObject gameObject, float to, float time, object[] optional)
	{
		return LeanTween.scaleY(gameObject, to, time, LeanTween.h(optional));
	}

	// Token: 0x06003127 RID: 12583 RVA: 0x000D2780 File Offset: 0x000D0980
	public static int scaleZ(GameObject gameObject, float to, float time)
	{
		return LeanTween.scaleZ(gameObject, to, time, LeanTween.emptyHash);
	}

	// Token: 0x06003128 RID: 12584 RVA: 0x000D2790 File Offset: 0x000D0990
	public static int scaleZ(GameObject gameObject, float to, float time, Hashtable optional)
	{
		return LeanTween.pushNewTween(gameObject, new Vector3(to, 0f, 0f), time, TweenAction.SCALE_Z, optional);
	}

	// Token: 0x06003129 RID: 12585 RVA: 0x000D27AC File Offset: 0x000D09AC
	public static int scaleZ(GameObject gameObject, float to, float time, object[] optional)
	{
		return LeanTween.scaleZ(gameObject, to, time, LeanTween.h(optional));
	}

	// Token: 0x0600312A RID: 12586 RVA: 0x000D27BC File Offset: 0x000D09BC
	public static int delayedCall(float delayTime, string callback)
	{
		return LeanTween.delayedCall(LeanTween.tweenEmpty, delayTime, callback, new Hashtable());
	}

	// Token: 0x0600312B RID: 12587 RVA: 0x000D27D0 File Offset: 0x000D09D0
	public static int delayedCall(float delayTime, Action callback)
	{
		return LeanTween.delayedCall(LeanTween.tweenEmpty, delayTime, callback);
	}

	// Token: 0x0600312C RID: 12588 RVA: 0x000D27E0 File Offset: 0x000D09E0
	public static int delayedCall(float delayTime, string callback, Hashtable optional)
	{
		return LeanTween.delayedCall(LeanTween.tweenEmpty, delayTime, callback, optional);
	}

	// Token: 0x0600312D RID: 12589 RVA: 0x000D27F0 File Offset: 0x000D09F0
	public static int delayedCall(float delayTime, Action callback, object[] optional)
	{
		return LeanTween.delayedCall(LeanTween.tweenEmpty, delayTime, callback, LeanTween.h(optional));
	}

	// Token: 0x0600312E RID: 12590 RVA: 0x000D2804 File Offset: 0x000D0A04
	public static int delayedCall(GameObject gameObject, float delayTime, string callback, object[] optional)
	{
		return LeanTween.delayedCall(gameObject, delayTime, callback, LeanTween.h(optional));
	}

	// Token: 0x0600312F RID: 12591 RVA: 0x000D2814 File Offset: 0x000D0A14
	public static int delayedCall(GameObject gameObject, float delayTime, Action callback, object[] optional)
	{
		return LeanTween.delayedCall(gameObject, delayTime, callback, LeanTween.h(optional));
	}

	// Token: 0x06003130 RID: 12592 RVA: 0x000D2824 File Offset: 0x000D0A24
	public static int delayedCall(GameObject gameObject, float delayTime, string callback)
	{
		return LeanTween.delayedCall(gameObject, delayTime, callback, new Hashtable());
	}

	// Token: 0x06003131 RID: 12593 RVA: 0x000D2834 File Offset: 0x000D0A34
	public static int delayedCall(GameObject gameObject, float delayTime, string callback, Hashtable optional)
	{
		if (optional == null || optional.Count == 0)
		{
			optional = new Hashtable();
		}
		optional["onComplete"] = callback;
		return LeanTween.pushNewTween(gameObject, Vector3.zero, delayTime, TweenAction.CALLBACK, optional);
	}

	// Token: 0x06003132 RID: 12594 RVA: 0x000D2874 File Offset: 0x000D0A74
	public static int delayedCall(GameObject gameObject, float delayTime, Action callback, Hashtable optional)
	{
		if (optional == null)
		{
			optional = new Hashtable();
		}
		optional["onComplete"] = callback;
		return LeanTween.pushNewTween(gameObject, Vector3.zero, delayTime, TweenAction.CALLBACK, optional);
	}

	// Token: 0x06003133 RID: 12595 RVA: 0x000D28AC File Offset: 0x000D0AAC
	public static int delayedCall(GameObject gameObject, float delayTime, Action callback)
	{
		Hashtable hashtable = new Hashtable();
		hashtable["onComplete"] = callback;
		Debug.Log("callback:" + callback);
		return LeanTween.pushNewTween(gameObject, Vector3.zero, delayTime, TweenAction.CALLBACK, hashtable);
	}

	// Token: 0x06003134 RID: 12596 RVA: 0x000D28EC File Offset: 0x000D0AEC
	public static int alpha(GameObject gameObject, float to, float time, Hashtable optional)
	{
		return LeanTween.pushNewTween(gameObject, new Vector3(to, 0f, 0f), time, TweenAction.ALPHA, optional);
	}

	// Token: 0x06003135 RID: 12597 RVA: 0x000D2908 File Offset: 0x000D0B08
	public static int alpha(GameObject gameObject, float to, float time, object[] optional)
	{
		return LeanTween.alpha(gameObject, to, time, LeanTween.h(optional));
	}

	// Token: 0x06003136 RID: 12598 RVA: 0x000D2918 File Offset: 0x000D0B18
	public static int alpha(GameObject gameObject, float to, float time)
	{
		return LeanTween.alpha(gameObject, to, time, LeanTween.emptyHash);
	}

	// Token: 0x06003137 RID: 12599 RVA: 0x000D2928 File Offset: 0x000D0B28
	private static float tweenOnCurve(LeanTweenDescr tweenDescr, float ratioPassed)
	{
		return tweenDescr.from.x + (tweenDescr.to.x - tweenDescr.from.x) * tweenDescr.animationCurve.Evaluate(ratioPassed);
	}

	// Token: 0x06003138 RID: 12600 RVA: 0x000D2968 File Offset: 0x000D0B68
	private static Vector3 tweenOnCurveVector(LeanTweenDescr tweenDescr, float ratioPassed)
	{
		return new Vector3(tweenDescr.from.x + (tweenDescr.to.x - tweenDescr.from.x) * tweenDescr.animationCurve.Evaluate(ratioPassed), tweenDescr.from.y + (tweenDescr.to.y - tweenDescr.from.y) * tweenDescr.animationCurve.Evaluate(ratioPassed), tweenDescr.from.z + (tweenDescr.to.z - tweenDescr.from.z) * tweenDescr.animationCurve.Evaluate(ratioPassed));
	}

	// Token: 0x06003139 RID: 12601 RVA: 0x000D2A0C File Offset: 0x000D0C0C
	public static float easeOutQuadOpt(float start, float diff, float ratioPassed)
	{
		return -diff * ratioPassed * (ratioPassed - 2f) + start;
	}

	// Token: 0x0600313A RID: 12602 RVA: 0x000D2A1C File Offset: 0x000D0C1C
	public static float easeInQuadOpt(float start, float diff, float ratioPassed)
	{
		return diff * ratioPassed * ratioPassed + start;
	}

	// Token: 0x0600313B RID: 12603 RVA: 0x000D2A28 File Offset: 0x000D0C28
	public static float easeInOutQuadOpt(float start, float diff, float ratioPassed)
	{
		ratioPassed /= 0.5f;
		if (ratioPassed < 1f)
		{
			return diff / 2f * ratioPassed * ratioPassed + start;
		}
		ratioPassed -= 1f;
		return -diff / 2f * (ratioPassed * (ratioPassed - 2f) - 1f) + start;
	}

	// Token: 0x0600313C RID: 12604 RVA: 0x000D2A7C File Offset: 0x000D0C7C
	public static float linear(float start, float end, float val)
	{
		return Mathf.Lerp(start, end, val);
	}

	// Token: 0x0600313D RID: 12605 RVA: 0x000D2A88 File Offset: 0x000D0C88
	public static float clerp(float start, float end, float val)
	{
		float num = 0f;
		float num2 = 360f;
		float num3 = Mathf.Abs((num2 - num) / 2f);
		float result;
		if (end - start < -num3)
		{
			float num4 = (num2 - start + end) * val;
			result = start + num4;
		}
		else if (end - start > num3)
		{
			float num4 = -(num2 - end + start) * val;
			result = start + num4;
		}
		else
		{
			result = start + (end - start) * val;
		}
		return result;
	}

	// Token: 0x0600313E RID: 12606 RVA: 0x000D2B00 File Offset: 0x000D0D00
	public static float spring(float start, float end, float val)
	{
		val = Mathf.Clamp01(val);
		val = (Mathf.Sin(val * 3.1415927f * (0.2f + 2.5f * val * val * val)) * Mathf.Pow(1f - val, 2.2f) + val) * (1f + 1.2f * (1f - val));
		return start + (end - start) * val;
	}

	// Token: 0x0600313F RID: 12607 RVA: 0x000D2B64 File Offset: 0x000D0D64
	public static float easeInQuad(float start, float end, float val)
	{
		end -= start;
		return end * val * val + start;
	}

	// Token: 0x06003140 RID: 12608 RVA: 0x000D2B74 File Offset: 0x000D0D74
	public static float easeOutQuad(float start, float end, float val)
	{
		end -= start;
		return -end * val * (val - 2f) + start;
	}

	// Token: 0x06003141 RID: 12609 RVA: 0x000D2B8C File Offset: 0x000D0D8C
	public static float easeInOutQuad(float start, float end, float val)
	{
		val /= 0.5f;
		end -= start;
		if (val < 1f)
		{
			return end / 2f * val * val + start;
		}
		val -= 1f;
		return -end / 2f * (val * (val - 2f) - 1f) + start;
	}

	// Token: 0x06003142 RID: 12610 RVA: 0x000D2BE4 File Offset: 0x000D0DE4
	public static float easeInCubic(float start, float end, float val)
	{
		end -= start;
		return end * val * val * val + start;
	}

	// Token: 0x06003143 RID: 12611 RVA: 0x000D2BF4 File Offset: 0x000D0DF4
	public static float easeOutCubic(float start, float end, float val)
	{
		val -= 1f;
		end -= start;
		return end * (val * val * val + 1f) + start;
	}

	// Token: 0x06003144 RID: 12612 RVA: 0x000D2C14 File Offset: 0x000D0E14
	public static float easeInOutCubic(float start, float end, float val)
	{
		val /= 0.5f;
		end -= start;
		if (val < 1f)
		{
			return end / 2f * val * val * val + start;
		}
		val -= 2f;
		return end / 2f * (val * val * val + 2f) + start;
	}

	// Token: 0x06003145 RID: 12613 RVA: 0x000D2C68 File Offset: 0x000D0E68
	public static float easeInQuart(float start, float end, float val)
	{
		end -= start;
		return end * val * val * val * val + start;
	}

	// Token: 0x06003146 RID: 12614 RVA: 0x000D2C7C File Offset: 0x000D0E7C
	public static float easeOutQuart(float start, float end, float val)
	{
		val -= 1f;
		end -= start;
		return -end * (val * val * val * val - 1f) + start;
	}

	// Token: 0x06003147 RID: 12615 RVA: 0x000D2CAC File Offset: 0x000D0EAC
	public static float easeInOutQuart(float start, float end, float val)
	{
		val /= 0.5f;
		end -= start;
		if (val < 1f)
		{
			return end / 2f * val * val * val * val + start;
		}
		val -= 2f;
		return -end / 2f * (val * val * val * val - 2f) + start;
	}

	// Token: 0x06003148 RID: 12616 RVA: 0x000D2D08 File Offset: 0x000D0F08
	public static float easeInQuint(float start, float end, float val)
	{
		end -= start;
		return end * val * val * val * val * val + start;
	}

	// Token: 0x06003149 RID: 12617 RVA: 0x000D2D1C File Offset: 0x000D0F1C
	public static float easeOutQuint(float start, float end, float val)
	{
		val -= 1f;
		end -= start;
		return end * (val * val * val * val * val + 1f) + start;
	}

	// Token: 0x0600314A RID: 12618 RVA: 0x000D2D40 File Offset: 0x000D0F40
	public static float easeInOutQuint(float start, float end, float val)
	{
		val /= 0.5f;
		end -= start;
		if (val < 1f)
		{
			return end / 2f * val * val * val * val * val + start;
		}
		val -= 2f;
		return end / 2f * (val * val * val * val * val + 2f) + start;
	}

	// Token: 0x0600314B RID: 12619 RVA: 0x000D2D9C File Offset: 0x000D0F9C
	public static float easeInSine(float start, float end, float val)
	{
		end -= start;
		return -end * Mathf.Cos(val / 1f * 1.5707964f) + end + start;
	}

	// Token: 0x0600314C RID: 12620 RVA: 0x000D2DBC File Offset: 0x000D0FBC
	public static float easeOutSine(float start, float end, float val)
	{
		end -= start;
		return end * Mathf.Sin(val / 1f * 1.5707964f) + start;
	}

	// Token: 0x0600314D RID: 12621 RVA: 0x000D2DDC File Offset: 0x000D0FDC
	public static float easeInOutSine(float start, float end, float val)
	{
		end -= start;
		return -end / 2f * (Mathf.Cos(3.1415927f * val / 1f) - 1f) + start;
	}

	// Token: 0x0600314E RID: 12622 RVA: 0x000D2E14 File Offset: 0x000D1014
	public static float easeInExpo(float start, float end, float val)
	{
		end -= start;
		return end * Mathf.Pow(2f, 10f * (val / 1f - 1f)) + start;
	}

	// Token: 0x0600314F RID: 12623 RVA: 0x000D2E48 File Offset: 0x000D1048
	public static float easeOutExpo(float start, float end, float val)
	{
		end -= start;
		return end * (-Mathf.Pow(2f, -10f * val / 1f) + 1f) + start;
	}

	// Token: 0x06003150 RID: 12624 RVA: 0x000D2E74 File Offset: 0x000D1074
	public static float easeInOutExpo(float start, float end, float val)
	{
		val /= 0.5f;
		end -= start;
		if (val < 1f)
		{
			return end / 2f * Mathf.Pow(2f, 10f * (val - 1f)) + start;
		}
		val -= 1f;
		return end / 2f * (-Mathf.Pow(2f, -10f * val) + 2f) + start;
	}

	// Token: 0x06003151 RID: 12625 RVA: 0x000D2EE8 File Offset: 0x000D10E8
	public static float easeInCirc(float start, float end, float val)
	{
		end -= start;
		return -end * (Mathf.Sqrt(1f - val * val) - 1f) + start;
	}

	// Token: 0x06003152 RID: 12626 RVA: 0x000D2F08 File Offset: 0x000D1108
	public static float easeOutCirc(float start, float end, float val)
	{
		val -= 1f;
		end -= start;
		return end * Mathf.Sqrt(1f - val * val) + start;
	}

	// Token: 0x06003153 RID: 12627 RVA: 0x000D2F38 File Offset: 0x000D1138
	public static float easeInOutCirc(float start, float end, float val)
	{
		val /= 0.5f;
		end -= start;
		if (val < 1f)
		{
			return -end / 2f * (Mathf.Sqrt(1f - val * val) - 1f) + start;
		}
		val -= 2f;
		return end / 2f * (Mathf.Sqrt(1f - val * val) + 1f) + start;
	}

	// Token: 0x06003154 RID: 12628 RVA: 0x000D2FA8 File Offset: 0x000D11A8
	public static float easeInBounce(float start, float end, float val)
	{
		end -= start;
		float num = 1f;
		return end - LeanTween.easeOutBounce(0f, end, num - val) + start;
	}

	// Token: 0x06003155 RID: 12629 RVA: 0x000D2FD4 File Offset: 0x000D11D4
	public static float easeOutBounce(float start, float end, float val)
	{
		val /= 1f;
		end -= start;
		if (val < 0.36363637f)
		{
			return end * (7.5625f * val * val) + start;
		}
		if (val < 0.72727275f)
		{
			val -= 0.54545456f;
			return end * (7.5625f * val * val + 0.75f) + start;
		}
		if ((double)val < 0.9090909090909091)
		{
			val -= 0.8181818f;
			return end * (7.5625f * val * val + 0.9375f) + start;
		}
		val -= 0.95454544f;
		return end * (7.5625f * val * val + 0.984375f) + start;
	}

	// Token: 0x06003156 RID: 12630 RVA: 0x000D307C File Offset: 0x000D127C
	public static float easeInOutBounce(float start, float end, float val)
	{
		end -= start;
		float num = 1f;
		if (val < num / 2f)
		{
			return LeanTween.easeInBounce(0f, end, val * 2f) * 0.5f + start;
		}
		return LeanTween.easeOutBounce(0f, end, val * 2f - num) * 0.5f + end * 0.5f + start;
	}

	// Token: 0x06003157 RID: 12631 RVA: 0x000D30E0 File Offset: 0x000D12E0
	public static float easeInBack(float start, float end, float val)
	{
		end -= start;
		val /= 1f;
		float num = 1.70158f;
		return end * val * val * ((num + 1f) * val - num) + start;
	}

	// Token: 0x06003158 RID: 12632 RVA: 0x000D3114 File Offset: 0x000D1314
	public static float easeOutBack(float start, float end, float val)
	{
		float num = 1.70158f;
		end -= start;
		val = val / 1f - 1f;
		return end * (val * val * ((num + 1f) * val + num) + 1f) + start;
	}

	// Token: 0x06003159 RID: 12633 RVA: 0x000D3154 File Offset: 0x000D1354
	public static float easeInOutBack(float start, float end, float val)
	{
		float num = 1.70158f;
		end -= start;
		val /= 0.5f;
		if (val < 1f)
		{
			num *= 1.525f;
			return end / 2f * (val * val * ((num + 1f) * val - num)) + start;
		}
		val -= 2f;
		num *= 1.525f;
		return end / 2f * (val * val * ((num + 1f) * val + num) + 2f) + start;
	}

	// Token: 0x0600315A RID: 12634 RVA: 0x000D31D4 File Offset: 0x000D13D4
	public static float easeInElastic(float start, float end, float val)
	{
		end -= start;
		float num = 1f;
		float num2 = num * 0.3f;
		float num3 = 0f;
		if (val == 0f)
		{
			return start;
		}
		val /= num;
		if (val == 1f)
		{
			return start + end;
		}
		float num4;
		if (num3 == 0f || num3 < Mathf.Abs(end))
		{
			num3 = end;
			num4 = num2 / 4f;
		}
		else
		{
			num4 = num2 / 6.2831855f * Mathf.Asin(end / num3);
		}
		val -= 1f;
		return -(num3 * Mathf.Pow(2f, 20f * val) * Mathf.Sin((val * num - num4) * 6.2831855f / num2)) + start;
	}

	// Token: 0x0600315B RID: 12635 RVA: 0x000D328C File Offset: 0x000D148C
	public static float easeOutElastic(float start, float end, float val)
	{
		end -= start;
		float num = 1f;
		float num2 = num * 0.3f;
		float num3 = 0f;
		if (val == 0f)
		{
			return start;
		}
		val /= num;
		if (val == 1f)
		{
			return start + end;
		}
		float num4;
		if (num3 == 0f || num3 < Mathf.Abs(end))
		{
			num3 = end;
			num4 = num2 / 4f;
		}
		else
		{
			num4 = num2 / 6.2831855f * Mathf.Asin(end / num3);
		}
		return num3 * Mathf.Pow(2f, -20f * val) * Mathf.Sin((val * num - num4) * 6.2831855f / num2) + end + start;
	}

	// Token: 0x0600315C RID: 12636 RVA: 0x000D333C File Offset: 0x000D153C
	public static float easeInOutElastic(float start, float end, float val)
	{
		end -= start;
		float num = 1f;
		float num2 = num * 0.3f;
		float num3 = 0f;
		if (val == 0f)
		{
			return start;
		}
		val /= num / 2f;
		if (val == 2f)
		{
			return start + end;
		}
		float num4;
		if (num3 == 0f || num3 < Mathf.Abs(end))
		{
			num3 = end;
			num4 = num2 / 4f;
		}
		else
		{
			num4 = num2 / 6.2831855f * Mathf.Asin(end / num3);
		}
		if (val < 1f)
		{
			val -= 1f;
			return -0.5f * (num3 * Mathf.Pow(2f, 10f * val) * Mathf.Sin((val * num - num4) * 6.2831855f / num2)) + start;
		}
		val -= 1f;
		return num3 * Mathf.Pow(2f, -10f * val) * Mathf.Sin((val * num - num4) * 6.2831855f / num2) * 0.5f + end + start;
	}

	// Token: 0x04001F31 RID: 7985
	public static bool throwErrors = true;

	// Token: 0x04001F32 RID: 7986
	private static LeanTweenDescr[] tweens;

	// Token: 0x04001F33 RID: 7987
	private static int tweenMaxSearch = 0;

	// Token: 0x04001F34 RID: 7988
	private static int maxTweens = 400;

	// Token: 0x04001F35 RID: 7989
	private static int frameRendered = -1;

	// Token: 0x04001F36 RID: 7990
	private static GameObject tweenEmpty;

	// Token: 0x04001F37 RID: 7991
	private static float dtEstimated;

	// Token: 0x04001F38 RID: 7992
	private static float dt;

	// Token: 0x04001F39 RID: 7993
	private static float dtActual;

	// Token: 0x04001F3A RID: 7994
	private static LeanTweenDescr tween;

	// Token: 0x04001F3B RID: 7995
	private static int i;

	// Token: 0x04001F3C RID: 7996
	private static int j;

	// Token: 0x04001F3D RID: 7997
	private static AnimationCurve punch = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(0.112586f, 0.9976035f),
		new Keyframe(0.3120486f, -0.1720615f),
		new Keyframe(0.4316337f, 0.07030682f),
		new Keyframe(0.5524869f, -0.03141804f),
		new Keyframe(0.6549395f, 0.003909959f),
		new Keyframe(0.770987f, -0.009817753f),
		new Keyframe(0.8838775f, 0.001939224f),
		new Keyframe(1f, 0f)
	});

	// Token: 0x04001F3E RID: 7998
	private static Hashtable emptyHash = new Hashtable();

	// Token: 0x04001F3F RID: 7999
	private static Action onUpdateF;

	// Token: 0x04001F40 RID: 8000
	private static Transform trans;

	// Token: 0x04001F41 RID: 8001
	private static float timeTotal;

	// Token: 0x04001F42 RID: 8002
	private static int tweenAction;

	// Token: 0x04001F43 RID: 8003
	private static Hashtable optionalItems;

	// Token: 0x04001F44 RID: 8004
	private static AnimationCurve animationCurve;

	// Token: 0x04001F45 RID: 8005
	private static float ratioPassed;

	// Token: 0x04001F46 RID: 8006
	private static float from;

	// Token: 0x04001F47 RID: 8007
	private static float to;

	// Token: 0x04001F48 RID: 8008
	private static float val;

	// Token: 0x04001F49 RID: 8009
	private static Vector3 newVect;

	// Token: 0x04001F4A RID: 8010
	private static bool isTweenFinished;

	// Token: 0x04001F4B RID: 8011
	private static GameObject target;

	// Token: 0x04001F4C RID: 8012
	private static GameObject customTarget;

	// Token: 0x04001F4D RID: 8013
	public static int startSearch = 0;

	// Token: 0x04001F4E RID: 8014
	public static int lastMax = 0;

	// Token: 0x02000947 RID: 2375
	// (Invoke) Token: 0x06003CED RID: 15597
	public delegate float DelFunc(float fromVect, float toVect, float ratioPassed);
}
