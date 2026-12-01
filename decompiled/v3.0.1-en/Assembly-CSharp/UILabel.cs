using System;
using System.Collections.Generic;
using System.Globalization;
using EB;
using UnityEngine;

// Token: 0x0200017B RID: 379
[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/NGUI Label")]
public class UILabel : UIWidget
{
	// Token: 0x170001CE RID: 462
	// (get) Token: 0x06000DCF RID: 3535 RVA: 0x00076FE8 File Offset: 0x000751E8
	// (set) Token: 0x06000DD0 RID: 3536 RVA: 0x00077020 File Offset: 0x00075220
	private Font mTrueTypeFont
	{
		get
		{
			if (!this._wasFontCached)
			{
				this._wasFontCached = true;
				this._cachedFont = FusionLoader.Load<Font>(this.mTrueTypeFontReference, eFileExtension.TTF);
			}
			return this._cachedFont;
		}
		set
		{
			this._cachedFont = value;
		}
	}

	// Token: 0x170001CF RID: 463
	// (get) Token: 0x06000DD1 RID: 3537 RVA: 0x0007702C File Offset: 0x0007522C
	// (set) Token: 0x06000DD2 RID: 3538 RVA: 0x00077034 File Offset: 0x00075234
	private bool shouldBeProcessed
	{
		get
		{
			return this.mShouldBeProcessed;
		}
		set
		{
			if (value)
			{
				this.mChanged = true;
				this.mShouldBeProcessed = true;
			}
			else
			{
				this.mShouldBeProcessed = false;
			}
		}
	}

	// Token: 0x170001D0 RID: 464
	// (get) Token: 0x06000DD3 RID: 3539 RVA: 0x00077064 File Offset: 0x00075264
	public override bool isAnchoredHorizontally
	{
		get
		{
			return base.isAnchoredHorizontally || this.mOverflow == UILabel.Overflow.ResizeFreely;
		}
	}

	// Token: 0x170001D1 RID: 465
	// (get) Token: 0x06000DD4 RID: 3540 RVA: 0x00077080 File Offset: 0x00075280
	public override bool isAnchoredVertically
	{
		get
		{
			return base.isAnchoredVertically || this.mOverflow == UILabel.Overflow.ResizeFreely || this.mOverflow == UILabel.Overflow.ResizeHeight;
		}
	}

	// Token: 0x170001D2 RID: 466
	// (get) Token: 0x06000DD5 RID: 3541 RVA: 0x000770A8 File Offset: 0x000752A8
	// (set) Token: 0x06000DD6 RID: 3542 RVA: 0x00077108 File Offset: 0x00075308
	public override Material material
	{
		get
		{
			if (this.mMaterial != null)
			{
				return this.mMaterial;
			}
			if (this.mFont != null)
			{
				return this.mFont.material;
			}
			if (this.mTrueTypeFont != null)
			{
				return this.mTrueTypeFont.material;
			}
			return null;
		}
		set
		{
			if (this.mMaterial != value)
			{
				this.MarkAsChanged();
				this.mMaterial = value;
				this.MarkAsChanged();
			}
		}
	}

	// Token: 0x170001D3 RID: 467
	// (get) Token: 0x06000DD7 RID: 3543 RVA: 0x0007713C File Offset: 0x0007533C
	// (set) Token: 0x06000DD8 RID: 3544 RVA: 0x00077144 File Offset: 0x00075344
	[Obsolete("Use UILabel.bitmapFont instead")]
	public UIFont font
	{
		get
		{
			return this.bitmapFont;
		}
		set
		{
			this.bitmapFont = value;
		}
	}

	// Token: 0x170001D4 RID: 468
	// (get) Token: 0x06000DD9 RID: 3545 RVA: 0x00077150 File Offset: 0x00075350
	// (set) Token: 0x06000DDA RID: 3546 RVA: 0x00077158 File Offset: 0x00075358
	public UIFont bitmapFont
	{
		get
		{
			return this.mFont;
		}
		set
		{
			if (this.mFont != value)
			{
				base.RemoveFromPanel();
				this.mFont = value;
				this.mTrueTypeFont = null;
				this.MarkAsChanged();
			}
		}
	}

	// Token: 0x170001D5 RID: 469
	// (get) Token: 0x06000DDB RID: 3547 RVA: 0x00077188 File Offset: 0x00075388
	// (set) Token: 0x06000DDC RID: 3548 RVA: 0x000771D0 File Offset: 0x000753D0
	public Font trueTypeFont
	{
		get
		{
			if (this.mTrueTypeFont != null)
			{
				return this.mTrueTypeFont;
			}
			return (!(this.mFont != null)) ? null : this.mFont.dynamicFont;
		}
		set
		{
			if (this.mTrueTypeFont != value)
			{
				this.SetActiveFont(null);
				base.RemoveFromPanel();
				this.mTrueTypeFont = value;
				this.shouldBeProcessed = true;
				this.mFont = null;
				this.SetActiveFont(value);
				this.ProcessAndRequest();
				if (this.mActiveTTF != null)
				{
					base.MarkAsChanged();
				}
			}
		}
	}

	// Token: 0x170001D6 RID: 470
	// (get) Token: 0x06000DDD RID: 3549 RVA: 0x00077234 File Offset: 0x00075434
	// (set) Token: 0x06000DDE RID: 3550 RVA: 0x00077264 File Offset: 0x00075464
	public UnityEngine.Object ambigiousFont
	{
		get
		{
			return (!(this.mFont != null)) ? this.mTrueTypeFont : this.mFont;
		}
		set
		{
			UIFont uifont = value as UIFont;
			if (uifont != null)
			{
				this.bitmapFont = uifont;
			}
			else
			{
				this.trueTypeFont = (value as Font);
			}
		}
	}

	// Token: 0x170001D7 RID: 471
	// (set) Token: 0x06000DDF RID: 3551 RVA: 0x0007729C File Offset: 0x0007549C
	public string LiteralText
	{
		set
		{
			this.SetLiteralText(value);
		}
	}

	// Token: 0x170001D8 RID: 472
	// (get) Token: 0x06000DE0 RID: 3552 RVA: 0x000772A8 File Offset: 0x000754A8
	// (set) Token: 0x06000DE1 RID: 3553 RVA: 0x000772B0 File Offset: 0x000754B0
	public string text
	{
		get
		{
			return this.mText;
		}
		set
		{
			this.SetLocalizedText(value, false);
		}
	}

	// Token: 0x170001D9 RID: 473
	// (get) Token: 0x06000DE2 RID: 3554 RVA: 0x000772BC File Offset: 0x000754BC
	public int defaultFontSize
	{
		get
		{
			return (!(this.trueTypeFont != null)) ? ((!(this.mFont != null)) ? 16 : this.mFont.defaultSize) : this.mFontSize;
		}
	}

	// Token: 0x170001DA RID: 474
	// (get) Token: 0x06000DE3 RID: 3555 RVA: 0x00077308 File Offset: 0x00075508
	// (set) Token: 0x06000DE4 RID: 3556 RVA: 0x00077310 File Offset: 0x00075510
	public int fontSize
	{
		get
		{
			return this.mFontSize;
		}
		set
		{
			value = Mathf.Clamp(value, 0, 256);
			if (this.mFontSize != value)
			{
				this.mFontSize = value;
				this.shouldBeProcessed = true;
				this.ProcessAndRequest();
			}
		}
	}

	// Token: 0x170001DB RID: 475
	// (get) Token: 0x06000DE5 RID: 3557 RVA: 0x0007734C File Offset: 0x0007554C
	// (set) Token: 0x06000DE6 RID: 3558 RVA: 0x00077354 File Offset: 0x00075554
	public int minimumFontSize
	{
		get
		{
			return this.mMinimumFontSize;
		}
		set
		{
			value = Mathf.Clamp(value, 1, 256);
			if (this.mMinimumFontSize != value)
			{
				this.mMinimumFontSize = value;
				this.shouldBeProcessed = true;
				this.ProcessAndRequest();
			}
		}
	}

	// Token: 0x170001DC RID: 476
	// (get) Token: 0x06000DE7 RID: 3559 RVA: 0x00077390 File Offset: 0x00075590
	// (set) Token: 0x06000DE8 RID: 3560 RVA: 0x00077398 File Offset: 0x00075598
	public FontStyle fontStyle
	{
		get
		{
			return this.mFontStyle;
		}
		set
		{
			if (this.mFontStyle != value)
			{
				this.mFontStyle = value;
				this.shouldBeProcessed = true;
				this.ProcessAndRequest();
			}
		}
	}

	// Token: 0x170001DD RID: 477
	// (get) Token: 0x06000DE9 RID: 3561 RVA: 0x000773C8 File Offset: 0x000755C8
	// (set) Token: 0x06000DEA RID: 3562 RVA: 0x000773D0 File Offset: 0x000755D0
	public NGUIText.Alignment alignment
	{
		get
		{
			return this.mAlignment;
		}
		set
		{
			if (this.mAlignment != value)
			{
				this.mAlignment = value;
				this.shouldBeProcessed = true;
				this.ProcessAndRequest();
			}
		}
	}

	// Token: 0x170001DE RID: 478
	// (get) Token: 0x06000DEB RID: 3563 RVA: 0x00077400 File Offset: 0x00075600
	// (set) Token: 0x06000DEC RID: 3564 RVA: 0x00077408 File Offset: 0x00075608
	public bool applyGradient
	{
		get
		{
			return this.mApplyGradient;
		}
		set
		{
			if (this.mApplyGradient != value)
			{
				this.mApplyGradient = value;
				this.MarkAsChanged();
			}
		}
	}

	// Token: 0x170001DF RID: 479
	// (get) Token: 0x06000DED RID: 3565 RVA: 0x00077424 File Offset: 0x00075624
	// (set) Token: 0x06000DEE RID: 3566 RVA: 0x0007742C File Offset: 0x0007562C
	public Color gradientTop
	{
		get
		{
			return this.mGradientTop;
		}
		set
		{
			if (this.mGradientTop != value)
			{
				this.mGradientTop = value;
				if (this.mApplyGradient)
				{
					this.MarkAsChanged();
				}
			}
		}
	}

	// Token: 0x170001E0 RID: 480
	// (get) Token: 0x06000DEF RID: 3567 RVA: 0x00077458 File Offset: 0x00075658
	// (set) Token: 0x06000DF0 RID: 3568 RVA: 0x00077460 File Offset: 0x00075660
	public Color gradientBottom
	{
		get
		{
			return this.mGradientBottom;
		}
		set
		{
			if (this.mGradientBottom != value)
			{
				this.mGradientBottom = value;
				if (this.mApplyGradient)
				{
					this.MarkAsChanged();
				}
			}
		}
	}

	// Token: 0x170001E1 RID: 481
	// (get) Token: 0x06000DF1 RID: 3569 RVA: 0x0007748C File Offset: 0x0007568C
	// (set) Token: 0x06000DF2 RID: 3570 RVA: 0x00077494 File Offset: 0x00075694
	public int spacingX
	{
		get
		{
			return this.mSpacingX;
		}
		set
		{
			if (this.mSpacingX != value)
			{
				this.mSpacingX = value;
				this.MarkAsChanged();
			}
		}
	}

	// Token: 0x170001E2 RID: 482
	// (get) Token: 0x06000DF3 RID: 3571 RVA: 0x000774B0 File Offset: 0x000756B0
	// (set) Token: 0x06000DF4 RID: 3572 RVA: 0x000774B8 File Offset: 0x000756B8
	public int spacingY
	{
		get
		{
			return this.mSpacingY;
		}
		set
		{
			if (this.mSpacingY != value)
			{
				this.mSpacingY = value;
				this.MarkAsChanged();
			}
		}
	}

	// Token: 0x170001E3 RID: 483
	// (get) Token: 0x06000DF5 RID: 3573 RVA: 0x000774D4 File Offset: 0x000756D4
	private bool keepCrisp
	{
		get
		{
			return this.trueTypeFont != null && this.keepCrispWhenShrunk != UILabel.Crispness.Never && this.keepCrispWhenShrunk == UILabel.Crispness.Always;
		}
	}

	// Token: 0x170001E4 RID: 484
	// (get) Token: 0x06000DF6 RID: 3574 RVA: 0x00077500 File Offset: 0x00075700
	// (set) Token: 0x06000DF7 RID: 3575 RVA: 0x00077508 File Offset: 0x00075708
	public bool supportEncoding
	{
		get
		{
			return this.mEncoding;
		}
		set
		{
			if (this.mEncoding != value)
			{
				this.mEncoding = value;
				this.shouldBeProcessed = true;
			}
		}
	}

	// Token: 0x170001E5 RID: 485
	// (get) Token: 0x06000DF8 RID: 3576 RVA: 0x00077524 File Offset: 0x00075724
	// (set) Token: 0x06000DF9 RID: 3577 RVA: 0x0007752C File Offset: 0x0007572C
	public NGUIText.SymbolStyle symbolStyle
	{
		get
		{
			return this.mSymbols;
		}
		set
		{
			if (this.mSymbols != value)
			{
				this.mSymbols = value;
				this.shouldBeProcessed = true;
			}
		}
	}

	// Token: 0x170001E6 RID: 486
	// (get) Token: 0x06000DFA RID: 3578 RVA: 0x00077548 File Offset: 0x00075748
	// (set) Token: 0x06000DFB RID: 3579 RVA: 0x00077550 File Offset: 0x00075750
	public UILabel.Overflow overflowMethod
	{
		get
		{
			return this.mOverflow;
		}
		set
		{
			if (this.mOverflow != value)
			{
				this.mOverflow = value;
				this.shouldBeProcessed = true;
			}
		}
	}

	// Token: 0x170001E7 RID: 487
	// (get) Token: 0x06000DFC RID: 3580 RVA: 0x0007756C File Offset: 0x0007576C
	// (set) Token: 0x06000DFD RID: 3581 RVA: 0x00077574 File Offset: 0x00075774
	[Obsolete("Use 'width' instead")]
	public int lineWidth
	{
		get
		{
			return base.width;
		}
		set
		{
			base.width = value;
		}
	}

	// Token: 0x170001E8 RID: 488
	// (get) Token: 0x06000DFE RID: 3582 RVA: 0x00077580 File Offset: 0x00075780
	// (set) Token: 0x06000DFF RID: 3583 RVA: 0x00077588 File Offset: 0x00075788
	[Obsolete("Use 'height' instead")]
	public int lineHeight
	{
		get
		{
			return base.height;
		}
		set
		{
			base.height = value;
		}
	}

	// Token: 0x170001E9 RID: 489
	// (get) Token: 0x06000E00 RID: 3584 RVA: 0x00077594 File Offset: 0x00075794
	// (set) Token: 0x06000E01 RID: 3585 RVA: 0x000775A4 File Offset: 0x000757A4
	public bool multiLine
	{
		get
		{
			return this.mMaxLineCount != 1;
		}
		set
		{
			if (this.mMaxLineCount != 1 != value)
			{
				this.mMaxLineCount = ((!value) ? 1 : 0);
				this.shouldBeProcessed = true;
			}
		}
	}

	// Token: 0x170001EA RID: 490
	// (get) Token: 0x06000E02 RID: 3586 RVA: 0x000775E0 File Offset: 0x000757E0
	public override Vector3[] localCorners
	{
		get
		{
			if (this.shouldBeProcessed)
			{
				this.ProcessText();
			}
			return base.localCorners;
		}
	}

	// Token: 0x170001EB RID: 491
	// (get) Token: 0x06000E03 RID: 3587 RVA: 0x000775FC File Offset: 0x000757FC
	public override Vector3[] worldCorners
	{
		get
		{
			if (this.shouldBeProcessed)
			{
				this.ProcessText();
			}
			return base.worldCorners;
		}
	}

	// Token: 0x170001EC RID: 492
	// (get) Token: 0x06000E04 RID: 3588 RVA: 0x00077618 File Offset: 0x00075818
	public override Vector4 drawingDimensions
	{
		get
		{
			if (this.shouldBeProcessed)
			{
				this.ProcessText();
			}
			return base.drawingDimensions;
		}
	}

	// Token: 0x170001ED RID: 493
	// (get) Token: 0x06000E05 RID: 3589 RVA: 0x00077634 File Offset: 0x00075834
	// (set) Token: 0x06000E06 RID: 3590 RVA: 0x0007763C File Offset: 0x0007583C
	public int maxLineCount
	{
		get
		{
			return this.mMaxLineCount;
		}
		set
		{
			if (this.mMaxLineCount != value)
			{
				this.mMaxLineCount = Mathf.Max(value, 0);
				this.shouldBeProcessed = true;
				if (this.overflowMethod == UILabel.Overflow.ShrinkContent)
				{
					this.MakePixelPerfect();
				}
			}
		}
	}

	// Token: 0x170001EE RID: 494
	// (get) Token: 0x06000E07 RID: 3591 RVA: 0x00077670 File Offset: 0x00075870
	// (set) Token: 0x06000E08 RID: 3592 RVA: 0x00077678 File Offset: 0x00075878
	public UILabel.Effect effectStyle
	{
		get
		{
			return this.mEffectStyle;
		}
		set
		{
			if (this.mEffectStyle != value)
			{
				this.mEffectStyle = value;
				this.shouldBeProcessed = true;
			}
		}
	}

	// Token: 0x170001EF RID: 495
	// (get) Token: 0x06000E09 RID: 3593 RVA: 0x00077694 File Offset: 0x00075894
	// (set) Token: 0x06000E0A RID: 3594 RVA: 0x0007769C File Offset: 0x0007589C
	public Color effectColor
	{
		get
		{
			return this.mEffectColor;
		}
		set
		{
			if (this.mEffectColor != value)
			{
				this.mEffectColor = value;
				if (this.mEffectStyle != UILabel.Effect.None)
				{
					this.shouldBeProcessed = true;
				}
			}
		}
	}

	// Token: 0x170001F0 RID: 496
	// (get) Token: 0x06000E0B RID: 3595 RVA: 0x000776D4 File Offset: 0x000758D4
	// (set) Token: 0x06000E0C RID: 3596 RVA: 0x000776DC File Offset: 0x000758DC
	public Vector2 effectDistance
	{
		get
		{
			return this.mEffectDistance;
		}
		set
		{
			if (this.mEffectDistance != value)
			{
				this.mEffectDistance = value;
				this.shouldBeProcessed = true;
			}
		}
	}

	// Token: 0x170001F1 RID: 497
	// (get) Token: 0x06000E0D RID: 3597 RVA: 0x00077700 File Offset: 0x00075900
	// (set) Token: 0x06000E0E RID: 3598 RVA: 0x0007770C File Offset: 0x0007590C
	[Obsolete("Use 'overflowMethod == UILabel.Overflow.ShrinkContent' instead")]
	public bool shrinkToFit
	{
		get
		{
			return this.mOverflow == UILabel.Overflow.ShrinkContent;
		}
		set
		{
			if (value)
			{
				this.overflowMethod = UILabel.Overflow.ShrinkContent;
			}
		}
	}

	// Token: 0x170001F2 RID: 498
	// (get) Token: 0x06000E0F RID: 3599 RVA: 0x0007771C File Offset: 0x0007591C
	public string processedText
	{
		get
		{
			if (this.mLastWidth != this.mWidth || this.mLastHeight != this.mHeight)
			{
				this.mLastWidth = this.mWidth;
				this.mLastHeight = this.mHeight;
				this.mShouldBeProcessed = true;
			}
			if (this.shouldBeProcessed)
			{
				this.ProcessText();
			}
			return this.mProcessedText;
		}
	}

	// Token: 0x170001F3 RID: 499
	// (get) Token: 0x06000E10 RID: 3600 RVA: 0x00077784 File Offset: 0x00075984
	public Vector2 printedSize
	{
		get
		{
			if (this.shouldBeProcessed)
			{
				this.ProcessText();
			}
			return this.mCalculatedSize;
		}
	}

	// Token: 0x170001F4 RID: 500
	// (get) Token: 0x06000E11 RID: 3601 RVA: 0x000777A0 File Offset: 0x000759A0
	public override Vector2 localSize
	{
		get
		{
			if (this.shouldBeProcessed)
			{
				this.ProcessText();
			}
			return base.localSize;
		}
	}

	// Token: 0x170001F5 RID: 501
	// (get) Token: 0x06000E12 RID: 3602 RVA: 0x000777BC File Offset: 0x000759BC
	private bool isValid
	{
		get
		{
			return this.mFont != null || this.mTrueTypeFont != null;
		}
	}

	// Token: 0x06000E13 RID: 3603 RVA: 0x000777EC File Offset: 0x000759EC
	protected override void OnInit()
	{
		base.OnInit();
		UILabel.mList.Add(this);
		this.SetActiveFont(this.trueTypeFont);
	}

	// Token: 0x06000E14 RID: 3604 RVA: 0x00077818 File Offset: 0x00075A18
	protected override void OnDisable()
	{
		this.SetActiveFont(null);
		UILabel.mList.Remove(this);
		base.OnDisable();
	}

	// Token: 0x06000E15 RID: 3605 RVA: 0x00077834 File Offset: 0x00075A34
	protected void SetActiveFont(Font fnt)
	{
		if (this.mActiveTTF != fnt)
		{
			int num;
			if (this.mActiveTTF != null && UILabel.mFontUsage.TryGetValue(this.mActiveTTF, out num))
			{
				num = Mathf.Max(0, --num);
				if (num == 0)
				{
					UILabel.mFontUsage.Remove(this.mActiveTTF);
				}
				else
				{
					UILabel.mFontUsage[this.mActiveTTF] = num;
				}
			}
			this.mActiveTTF = fnt;
			if (this.mActiveTTF != null)
			{
				int num2 = 0;
				UILabel.mFontUsage[this.mActiveTTF] = num2 + 1;
			}
		}
	}

	// Token: 0x06000E16 RID: 3606 RVA: 0x000778E4 File Offset: 0x00075AE4
	private static void OnFontChanged(Font font)
	{
		for (int i = 0; i < UILabel.mList.size; i++)
		{
			UILabel uilabel = UILabel.mList[i];
			if (uilabel != null)
			{
				Font trueTypeFont = uilabel.trueTypeFont;
				if (trueTypeFont != null)
				{
					trueTypeFont.RequestCharactersInTexture(uilabel.mText, uilabel.mPrintedSize, uilabel.mFontStyle);
				}
			}
		}
		for (int j = 0; j < UILabel.mList.size; j++)
		{
			UILabel uilabel2 = UILabel.mList[j];
			if (uilabel2 != null)
			{
				Font trueTypeFont2 = uilabel2.trueTypeFont;
				if (trueTypeFont2 == font)
				{
					uilabel2.RemoveFromPanel();
					uilabel2.CreatePanel();
				}
			}
		}
	}

	// Token: 0x06000E17 RID: 3607 RVA: 0x000779AC File Offset: 0x00075BAC
	protected override void OnEnable()
	{
		base.OnEnable();
		if (!UILabel.mTexRebuildAdded)
		{
			UILabel.mTexRebuildAdded = true;
			Font.textureRebuilt += UILabel.OnFontChanged;
		}
	}

	// Token: 0x06000E18 RID: 3608 RVA: 0x000779D8 File Offset: 0x00075BD8
	public string GetLocalizedID()
	{
		return this._id;
	}

	// Token: 0x06000E19 RID: 3609 RVA: 0x000779E0 File Offset: 0x00075BE0
	public bool HasLocalizedID()
	{
		return string.Empty != this._id;
	}

	// Token: 0x06000E1A RID: 3610 RVA: 0x000779F4 File Offset: 0x00075BF4
	public void SetLiteralText(string literalText)
	{
		this._id = string.Empty;
		this._isTextLiteral = true;
		this.SetTextInternal(literalText);
	}

	// Token: 0x06000E1B RID: 3611 RVA: 0x00077A10 File Offset: 0x00075C10
	public void SetFormattedText(string ID, params object[] args)
	{
		this._id = ID;
		this._isTextLiteral = false;
		this.SetTextInternal(StringUtils.ReplaceTokens(Localizer.Format(this._id, args)));
	}

	// Token: 0x06000E1C RID: 3612 RVA: 0x00077A38 File Offset: 0x00075C38
	public void SetTextToLocalizedText()
	{
		this.SetLocalizedText(this.mText, false);
	}

	// Token: 0x06000E1D RID: 3613 RVA: 0x00077A48 File Offset: 0x00075C48
	private void SetLocalizedText(string value, bool requirePrefix)
	{
		this._isTextLiteral = false;
		this._id = string.Empty;
		if (Application.isPlaying && !string.IsNullOrEmpty(value))
		{
			if (Localizer.IsID(value))
			{
				this._id = value;
				value = GlobalStringData.GetLocalizedString(value, true);
			}
			else
			{
				int num = 0;
				if (!int.TryParse(value, out num) && requirePrefix)
				{
					value = string.Format("MS_{0}", value);
				}
				else
				{
					this._isTextLiteral = true;
				}
			}
		}
		this.SetTextInternal(value);
	}

	// Token: 0x06000E1E RID: 3614 RVA: 0x00077AD4 File Offset: 0x00075CD4
	private void SetTextInternal(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			if (!string.IsNullOrEmpty(this.mText))
			{
				this.mText = string.Empty;
				this.shouldBeProcessed = true;
				this.ProcessAndRequest();
			}
			return;
		}
		if (Application.isPlaying)
		{
			if (this.mCase == UILabel.Case.Upper)
			{
				if (Localizer.Current == Language.Turkish)
				{
					value = value.ToUpper(this.m_turkishCultureInfo);
				}
				else
				{
					value = value.ToUpper();
				}
			}
			else if (this.mCase == UILabel.Case.Lower)
			{
				if (Localizer.Current == Language.Turkish)
				{
					value = value.ToLower(this.m_turkishCultureInfo);
				}
				else
				{
					value = value.ToLower();
				}
			}
		}
		if (this.mText != value)
		{
			this.mText = value;
			this.shouldBeProcessed = true;
			this.ProcessAndRequest();
		}
	}

	// Token: 0x06000E1F RID: 3615 RVA: 0x00077BB0 File Offset: 0x00075DB0
	public override Vector3[] GetSides(Transform relativeTo)
	{
		if (this.shouldBeProcessed)
		{
			this.ProcessText();
		}
		return base.GetSides(relativeTo);
	}

	// Token: 0x06000E20 RID: 3616 RVA: 0x00077BCC File Offset: 0x00075DCC
	protected override void UpgradeFrom265()
	{
		this.ProcessText(true, true);
		if (this.mShrinkToFit)
		{
			this.overflowMethod = UILabel.Overflow.ShrinkContent;
			this.mMaxLineCount = 0;
		}
		if (this.mMaxLineWidth != 0)
		{
			base.width = this.mMaxLineWidth;
			this.overflowMethod = ((this.mMaxLineCount <= 0) ? UILabel.Overflow.ShrinkContent : UILabel.Overflow.ResizeHeight);
		}
		else
		{
			this.overflowMethod = UILabel.Overflow.ResizeFreely;
		}
		if (this.mMaxLineHeight != 0)
		{
			base.height = this.mMaxLineHeight;
		}
		if (this.mFont != null)
		{
			int defaultSize = this.mFont.defaultSize;
			if (base.height < defaultSize)
			{
				base.height = defaultSize;
			}
			this.fontSize = defaultSize;
		}
		this.mMaxLineWidth = 0;
		this.mMaxLineHeight = 0;
		this.mShrinkToFit = false;
		NGUITools.UpdateWidgetCollider(base.gameObject, true);
	}

	// Token: 0x06000E21 RID: 3617 RVA: 0x00077CA8 File Offset: 0x00075EA8
	protected override void OnAnchor()
	{
		if (this.mOverflow == UILabel.Overflow.ResizeFreely)
		{
			if (base.isFullyAnchored)
			{
				this.mOverflow = UILabel.Overflow.ShrinkContent;
			}
		}
		else if (this.mOverflow == UILabel.Overflow.ResizeHeight && this.topAnchor.target != null && this.bottomAnchor.target != null)
		{
			this.mOverflow = UILabel.Overflow.ShrinkContent;
		}
		base.OnAnchor();
	}

	// Token: 0x06000E22 RID: 3618 RVA: 0x00077D20 File Offset: 0x00075F20
	private void ProcessAndRequest()
	{
		if (this.ambigiousFont != null)
		{
			this.ProcessText();
		}
	}

	// Token: 0x06000E23 RID: 3619 RVA: 0x00077D3C File Offset: 0x00075F3C
	protected override void OnStart()
	{
		base.OnStart();
		if (this.mLineWidth > 0f)
		{
			this.mMaxLineWidth = Mathf.RoundToInt(this.mLineWidth);
			this.mLineWidth = 0f;
		}
		if (!this.mMultiline)
		{
			this.mMaxLineCount = 1;
			this.mMultiline = true;
		}
		if (!this.DoesTextHaveGoodValue())
		{
			this.SetLocalizedText(this.mText, true);
		}
		this.mPremultiply = (this.material != null && this.material.shader != null && this.material.shader.name.Contains("Premultiplied"));
		this.ProcessAndRequest();
	}

	// Token: 0x06000E24 RID: 3620 RVA: 0x00077E00 File Offset: 0x00076000
	public bool DoesTextHaveGoodValue()
	{
		return !string.IsNullOrEmpty(this._id) || this._isTextLiteral;
	}

	// Token: 0x06000E25 RID: 3621 RVA: 0x00077E1C File Offset: 0x0007601C
	public override void MarkAsChanged()
	{
		this.shouldBeProcessed = true;
		base.MarkAsChanged();
	}

	// Token: 0x06000E26 RID: 3622 RVA: 0x00077E2C File Offset: 0x0007602C
	public void ProcessText()
	{
		this.ProcessText(false, true);
	}

	// Token: 0x06000E27 RID: 3623 RVA: 0x00077E38 File Offset: 0x00076038
	private void ProcessText(bool legacyMode, bool full)
	{
		if (!this.isValid)
		{
			return;
		}
		this.mChanged = true;
		this.shouldBeProcessed = false;
		float num = this.mDrawRegion.z - this.mDrawRegion.x;
		float num2 = this.mDrawRegion.w - this.mDrawRegion.y;
		NGUIText.rectWidth = ((!legacyMode) ? base.width : ((this.mMaxLineWidth == 0) ? 1000000 : this.mMaxLineWidth));
		NGUIText.rectHeight = ((!legacyMode) ? base.height : ((this.mMaxLineHeight == 0) ? 1000000 : this.mMaxLineHeight));
		NGUIText.regionWidth = ((num == 1f) ? NGUIText.rectWidth : Mathf.RoundToInt((float)NGUIText.rectWidth * num));
		NGUIText.regionHeight = ((num2 == 1f) ? NGUIText.rectHeight : Mathf.RoundToInt((float)NGUIText.rectHeight * num2));
		this.mPrintedSize = Mathf.Abs((!legacyMode) ? this.defaultFontSize : Mathf.RoundToInt(base.cachedTransform.localScale.x));
		this.mScale = 1f;
		if (NGUIText.regionWidth < 1 || NGUIText.regionHeight < 0)
		{
			this.mProcessedText = string.Empty;
			return;
		}
		bool flag = this.trueTypeFont != null;
		if (flag && this.keepCrisp)
		{
			UIRoot root = base.root;
			if (root != null)
			{
				this.mDensity = ((!(root != null)) ? 1f : root.pixelSizeAdjustment);
			}
		}
		else
		{
			this.mDensity = 1f;
		}
		if (full)
		{
			this.UpdateNGUIText();
		}
		if (this.mOverflow == UILabel.Overflow.ResizeFreely)
		{
			NGUIText.rectWidth = 1000000;
			NGUIText.regionWidth = 1000000;
		}
		if (this.mOverflow == UILabel.Overflow.ResizeFreely || this.mOverflow == UILabel.Overflow.ResizeHeight)
		{
			NGUIText.rectHeight = 1000000;
			NGUIText.regionHeight = 1000000;
		}
		if (this.mPrintedSize > 0)
		{
			bool keepCrisp = this.keepCrisp;
			for (int i = this.mPrintedSize; i > 0; i--)
			{
				if (keepCrisp)
				{
					this.mPrintedSize = i;
					NGUIText.fontSize = this.mPrintedSize;
				}
				else
				{
					this.mScale = (float)i / (float)this.mPrintedSize;
					NGUIText.fontScale = ((!flag) ? ((float)this.mFontSize / (float)this.mFont.defaultSize * this.mScale) : this.mScale);
				}
				NGUIText.Update(false);
				bool flag2 = NGUIText.WrapText(this.mText, out this.mProcessedText, true);
				if (this.mOverflow != UILabel.Overflow.ShrinkContent || flag2)
				{
					if (this.mOverflow == UILabel.Overflow.ResizeFreely)
					{
						this.mCalculatedSize = NGUIText.CalculatePrintedSize(this.mProcessedText);
						this.mWidth = Mathf.Max(this.minWidth, Mathf.RoundToInt(this.mCalculatedSize.x));
						if (num != 1f)
						{
							this.mWidth = Mathf.RoundToInt((float)this.mWidth / num);
						}
						this.mHeight = Mathf.Max(this.minHeight, Mathf.RoundToInt(this.mCalculatedSize.y));
						if (num2 != 1f)
						{
							this.mHeight = Mathf.RoundToInt((float)this.mHeight / num2);
						}
						if ((this.mWidth & 1) == 1)
						{
							this.mWidth++;
						}
						if ((this.mHeight & 1) == 1)
						{
							this.mHeight++;
						}
					}
					else if (this.mOverflow == UILabel.Overflow.ResizeHeight)
					{
						this.mCalculatedSize = NGUIText.CalculatePrintedSize(this.mProcessedText);
						this.mHeight = Mathf.Max(this.minHeight, Mathf.RoundToInt(this.mCalculatedSize.y));
						if (num2 != 1f)
						{
							this.mHeight = Mathf.RoundToInt((float)this.mHeight / num2);
						}
						if ((this.mHeight & 1) == 1)
						{
							this.mHeight++;
						}
					}
					else
					{
						if (!flag2 && this.mUseOverflowPostfix)
						{
							int num3 = Mathf.Min(this.mOverflowPostfix.Length, this.mProcessedText.Length);
							this.mProcessedText = this.mProcessedText.Remove(this.mProcessedText.Length - num3, num3);
							this.mProcessedText += this.mOverflowPostfix;
						}
						this.mCalculatedSize = NGUIText.CalculatePrintedSize(this.mProcessedText);
					}
					if (legacyMode)
					{
						base.width = Mathf.RoundToInt(this.mCalculatedSize.x);
						base.height = Mathf.RoundToInt(this.mCalculatedSize.y);
						base.cachedTransform.localScale = Vector3.one;
					}
					break;
				}
				if (--i <= this.mMinimumFontSize)
				{
					break;
				}
			}
		}
		else
		{
			base.cachedTransform.localScale = Vector3.one;
			this.mProcessedText = string.Empty;
			this.mScale = 1f;
		}
		if (full)
		{
			NGUIText.bitmapFont = null;
			NGUIText.dynamicFont = null;
		}
	}

	// Token: 0x06000E28 RID: 3624 RVA: 0x00078388 File Offset: 0x00076588
	public override void MakePixelPerfect()
	{
		if (this.ambigiousFont != null)
		{
			Vector3 localPosition = base.cachedTransform.localPosition;
			localPosition.x = (float)Mathf.RoundToInt(localPosition.x);
			localPosition.y = (float)Mathf.RoundToInt(localPosition.y);
			localPosition.z = (float)Mathf.RoundToInt(localPosition.z);
			base.cachedTransform.localPosition = localPosition;
			base.cachedTransform.localScale = Vector3.one;
			if (this.mOverflow == UILabel.Overflow.ResizeFreely)
			{
				this.AssumeNaturalSize();
			}
			else
			{
				int width = base.width;
				int height = base.height;
				UILabel.Overflow overflow = this.mOverflow;
				if (overflow != UILabel.Overflow.ResizeHeight)
				{
					this.mWidth = 100000;
				}
				this.mHeight = 100000;
				this.mOverflow = UILabel.Overflow.ShrinkContent;
				this.ProcessText(false, true);
				this.mOverflow = overflow;
				int num = Mathf.RoundToInt(this.mCalculatedSize.x);
				int num2 = Mathf.RoundToInt(this.mCalculatedSize.y);
				num = Mathf.Max(num, base.minWidth);
				num2 = Mathf.Max(num2, base.minHeight);
				this.mWidth = Mathf.Max(width, num);
				this.mHeight = Mathf.Max(height, num2);
				this.MarkAsChanged();
			}
		}
		else
		{
			base.MakePixelPerfect();
		}
	}

	// Token: 0x06000E29 RID: 3625 RVA: 0x000784D8 File Offset: 0x000766D8
	public void AssumeNaturalSize()
	{
		if (this.ambigiousFont != null)
		{
			this.mWidth = 100000;
			this.mHeight = 100000;
			this.ProcessText(false, true);
			this.mWidth = Mathf.RoundToInt(this.mCalculatedSize.x);
			this.mHeight = Mathf.RoundToInt(this.mCalculatedSize.y);
			if ((this.mWidth & 1) == 1)
			{
				this.mWidth++;
			}
			if ((this.mHeight & 1) == 1)
			{
				this.mHeight++;
			}
			this.MarkAsChanged();
		}
	}

	// Token: 0x06000E2A RID: 3626 RVA: 0x00078580 File Offset: 0x00076780
	[Obsolete("Use UILabel.GetCharacterAtPosition instead")]
	public int GetCharacterIndex(Vector3 worldPos)
	{
		return this.GetCharacterIndexAtPosition(worldPos, false);
	}

	// Token: 0x06000E2B RID: 3627 RVA: 0x0007858C File Offset: 0x0007678C
	[Obsolete("Use UILabel.GetCharacterAtPosition instead")]
	public int GetCharacterIndex(Vector2 localPos)
	{
		return this.GetCharacterIndexAtPosition(localPos, false);
	}

	// Token: 0x06000E2C RID: 3628 RVA: 0x00078598 File Offset: 0x00076798
	public int GetCharacterIndexAtPosition(Vector3 worldPos, bool precise)
	{
		Vector2 localPos = base.cachedTransform.InverseTransformPoint(worldPos);
		return this.GetCharacterIndexAtPosition(localPos, precise);
	}

	// Token: 0x06000E2D RID: 3629 RVA: 0x000785C0 File Offset: 0x000767C0
	public int GetCharacterIndexAtPosition(Vector2 localPos, bool precise)
	{
		if (this.isValid)
		{
			string processedText = this.processedText;
			if (string.IsNullOrEmpty(processedText))
			{
				return 0;
			}
			this.UpdateNGUIText();
			if (precise)
			{
				NGUIText.PrintExactCharacterPositions(processedText, UILabel.mTempVerts, UILabel.mTempIndices);
			}
			else
			{
				NGUIText.PrintApproximateCharacterPositions(processedText, UILabel.mTempVerts, UILabel.mTempIndices);
			}
			if (UILabel.mTempVerts.size > 0)
			{
				this.ApplyOffset(UILabel.mTempVerts, 0);
				int result = (!precise) ? NGUIText.GetApproximateCharacterIndex(UILabel.mTempVerts, UILabel.mTempIndices, localPos) : NGUIText.GetExactCharacterIndex(UILabel.mTempVerts, UILabel.mTempIndices, localPos);
				UILabel.mTempVerts.Clear();
				UILabel.mTempIndices.Clear();
				NGUIText.bitmapFont = null;
				NGUIText.dynamicFont = null;
				return result;
			}
			NGUIText.bitmapFont = null;
			NGUIText.dynamicFont = null;
		}
		return 0;
	}

	// Token: 0x06000E2E RID: 3630 RVA: 0x00078698 File Offset: 0x00076898
	public string GetWordAtPosition(Vector3 worldPos)
	{
		int characterIndexAtPosition = this.GetCharacterIndexAtPosition(worldPos, true);
		return this.GetWordAtCharacterIndex(characterIndexAtPosition);
	}

	// Token: 0x06000E2F RID: 3631 RVA: 0x000786B8 File Offset: 0x000768B8
	public string GetWordAtPosition(Vector2 localPos)
	{
		int characterIndexAtPosition = this.GetCharacterIndexAtPosition(localPos, true);
		return this.GetWordAtCharacterIndex(characterIndexAtPosition);
	}

	// Token: 0x06000E30 RID: 3632 RVA: 0x000786D8 File Offset: 0x000768D8
	public string GetWordAtCharacterIndex(int characterIndex)
	{
		if (characterIndex != -1 && characterIndex < this.mText.Length)
		{
			int num = this.mText.LastIndexOfAny(new char[]
			{
				' ',
				'\n'
			}, characterIndex) + 1;
			int num2 = this.mText.IndexOfAny(new char[]
			{
				' ',
				'\n',
				',',
				'.'
			}, characterIndex);
			if (num2 == -1)
			{
				num2 = this.mText.Length;
			}
			if (num != num2)
			{
				int num3 = num2 - num;
				if (num3 > 0)
				{
					string text = this.mText.Substring(num, num3);
					return NGUIText.StripSymbols(text);
				}
			}
		}
		return null;
	}

	// Token: 0x06000E31 RID: 3633 RVA: 0x00078778 File Offset: 0x00076978
	public string GetUrlAtPosition(Vector3 worldPos)
	{
		return this.GetUrlAtCharacterIndex(this.GetCharacterIndexAtPosition(worldPos, true));
	}

	// Token: 0x06000E32 RID: 3634 RVA: 0x00078788 File Offset: 0x00076988
	public string GetUrlAtPosition(Vector2 localPos)
	{
		return this.GetUrlAtCharacterIndex(this.GetCharacterIndexAtPosition(localPos, true));
	}

	// Token: 0x06000E33 RID: 3635 RVA: 0x00078798 File Offset: 0x00076998
	public string GetUrlAtCharacterIndex(int characterIndex)
	{
		if (characterIndex != -1 && characterIndex < this.mText.Length - 6)
		{
			int num;
			if (this.mText[characterIndex] == '[' && this.mText[characterIndex + 1] == 'u' && this.mText[characterIndex + 2] == 'r' && this.mText[characterIndex + 3] == 'l' && this.mText[characterIndex + 4] == '=')
			{
				num = characterIndex;
			}
			else
			{
				num = this.mText.LastIndexOf("[url=", characterIndex);
			}
			if (num == -1)
			{
				return null;
			}
			num += 5;
			int num2 = this.mText.IndexOf("]", num);
			if (num2 == -1)
			{
				return null;
			}
			int num3 = this.mText.IndexOf("[/url]", num2);
			if (num3 == -1 || characterIndex <= num3)
			{
				return this.mText.Substring(num, num2 - num);
			}
		}
		return null;
	}

	// Token: 0x06000E34 RID: 3636 RVA: 0x00078898 File Offset: 0x00076A98
	public int GetCharacterIndex(int currentIndex, KeyCode key)
	{
		if (this.isValid)
		{
			string processedText = this.processedText;
			if (string.IsNullOrEmpty(processedText))
			{
				return 0;
			}
			int defaultFontSize = this.defaultFontSize;
			this.UpdateNGUIText();
			NGUIText.PrintApproximateCharacterPositions(processedText, UILabel.mTempVerts, UILabel.mTempIndices);
			if (UILabel.mTempVerts.size > 0)
			{
				this.ApplyOffset(UILabel.mTempVerts, 0);
				int i = 0;
				while (i < UILabel.mTempIndices.size)
				{
					if (UILabel.mTempIndices[i] == currentIndex)
					{
						Vector2 pos = UILabel.mTempVerts[i];
						if (key == KeyCode.UpArrow)
						{
							pos.y += (float)(defaultFontSize + this.spacingY);
						}
						else if (key == KeyCode.DownArrow)
						{
							pos.y -= (float)(defaultFontSize + this.spacingY);
						}
						else if (key == KeyCode.Home)
						{
							pos.x -= 1000f;
						}
						else if (key == KeyCode.End)
						{
							pos.x += 1000f;
						}
						int approximateCharacterIndex = NGUIText.GetApproximateCharacterIndex(UILabel.mTempVerts, UILabel.mTempIndices, pos);
						if (approximateCharacterIndex == currentIndex)
						{
							break;
						}
						UILabel.mTempVerts.Clear();
						UILabel.mTempIndices.Clear();
						return approximateCharacterIndex;
					}
					else
					{
						i++;
					}
				}
				UILabel.mTempVerts.Clear();
				UILabel.mTempIndices.Clear();
			}
			NGUIText.bitmapFont = null;
			NGUIText.dynamicFont = null;
			if (key == KeyCode.UpArrow || key == KeyCode.Home)
			{
				return 0;
			}
			if (key == KeyCode.DownArrow || key == KeyCode.End)
			{
				return processedText.Length;
			}
		}
		return currentIndex;
	}

	// Token: 0x06000E35 RID: 3637 RVA: 0x00078A58 File Offset: 0x00076C58
	public void PrintOverlay(int start, int end, UIGeometry caret, UIGeometry highlight, Color caretColor, Color highlightColor)
	{
		if (caret != null)
		{
			caret.Clear();
		}
		if (highlight != null)
		{
			highlight.Clear();
		}
		if (!this.isValid)
		{
			return;
		}
		string processedText = this.processedText;
		this.UpdateNGUIText();
		int size = caret.verts.size;
		Vector2 item = new Vector2(0.5f, 0.5f);
		float finalAlpha = this.finalAlpha;
		if (highlight != null && start != end)
		{
			int size2 = highlight.verts.size;
			NGUIText.PrintCaretAndSelection(processedText, start, end, caret.verts, highlight.verts);
			if (highlight.verts.size > size2)
			{
				this.ApplyOffset(highlight.verts, size2);
				Color32 item2 = new Color(highlightColor.r, highlightColor.g, highlightColor.b, highlightColor.a * finalAlpha);
				for (int i = size2; i < highlight.verts.size; i++)
				{
					highlight.uvs.Add(item);
					highlight.cols.Add(item2);
				}
			}
		}
		else
		{
			NGUIText.PrintCaretAndSelection(processedText, start, end, caret.verts, null);
		}
		this.ApplyOffset(caret.verts, size);
		Color32 item3 = new Color(caretColor.r, caretColor.g, caretColor.b, caretColor.a * finalAlpha);
		for (int j = size; j < caret.verts.size; j++)
		{
			caret.uvs.Add(item);
			caret.cols.Add(item3);
		}
		NGUIText.bitmapFont = null;
		NGUIText.dynamicFont = null;
	}

	// Token: 0x06000E36 RID: 3638 RVA: 0x00078C08 File Offset: 0x00076E08
	public override void OnFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols)
	{
		if (!this.isValid)
		{
			return;
		}
		int num = verts.size;
		Color color = base.color;
		color.a = this.finalAlpha;
		if (this.mFont != null && this.mFont.premultipliedAlphaShader)
		{
			color = NGUITools.ApplyPMA(color);
		}
		if (QualitySettings.activeColorSpace == ColorSpace.Linear)
		{
			color.r = Mathf.Pow(color.r, 2.2f);
			color.g = Mathf.Pow(color.g, 2.2f);
			color.b = Mathf.Pow(color.b, 2.2f);
		}
		string processedText = this.processedText;
		int size = verts.size;
		this.UpdateNGUIText();
		NGUIText.tint = color;
		NGUIText.Print(processedText, verts, uvs, cols);
		NGUIText.bitmapFont = null;
		NGUIText.dynamicFont = null;
		Vector2 vector = this.ApplyOffset(verts, size);
		if (this.mFont != null && this.mFont.packedFontShader)
		{
			return;
		}
		if (this.effectStyle != UILabel.Effect.None)
		{
			int size2 = verts.size;
			vector.x = this.mEffectDistance.x;
			vector.y = this.mEffectDistance.y;
			this.ApplyShadow(verts, uvs, cols, num, size2, vector.x, -vector.y);
			if (this.effectStyle == UILabel.Effect.Outline)
			{
				num = size2;
				size2 = verts.size;
				this.ApplyShadow(verts, uvs, cols, num, size2, -vector.x, vector.y);
				num = size2;
				size2 = verts.size;
				this.ApplyShadow(verts, uvs, cols, num, size2, vector.x, vector.y);
				num = size2;
				size2 = verts.size;
				this.ApplyShadow(verts, uvs, cols, num, size2, -vector.x, -vector.y);
			}
		}
		if (this.onPostFill != null)
		{
			this.onPostFill(this, num, verts, uvs, cols);
		}
	}

	// Token: 0x06000E37 RID: 3639 RVA: 0x00078E00 File Offset: 0x00077000
	public Vector2 ApplyOffset(BetterList<Vector3> verts, int start)
	{
		Vector2 pivotOffset = base.pivotOffset;
		float num = Mathf.Lerp(0f, (float)(-(float)this.mWidth), pivotOffset.x);
		float num2 = Mathf.Lerp((float)this.mHeight, 0f, pivotOffset.y) + Mathf.Lerp(this.mCalculatedSize.y - (float)this.mHeight, 0f, pivotOffset.y);
		num = Mathf.Round(num);
		num2 = Mathf.Round(num2);
		for (int i = start; i < verts.size; i++)
		{
			Vector3[] buffer = verts.buffer;
			int num3 = i;
			buffer[num3].x = buffer[num3].x + num;
			Vector3[] buffer2 = verts.buffer;
			int num4 = i;
			buffer2[num4].y = buffer2[num4].y + num2;
		}
		return new Vector2(num, num2);
	}

	// Token: 0x06000E38 RID: 3640 RVA: 0x00078ECC File Offset: 0x000770CC
	public void ApplyShadow(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols, int start, int end, float x, float y)
	{
		Color color = this.mEffectColor;
		color.a *= this.finalAlpha;
		Color32 color2 = (!(this.bitmapFont != null) || !this.bitmapFont.premultipliedAlphaShader) ? color : NGUITools.ApplyPMA(color);
		for (int i = start; i < end; i++)
		{
			verts.Add(verts.buffer[i]);
			uvs.Add(uvs.buffer[i]);
			cols.Add(cols.buffer[i]);
			Vector3 vector = verts.buffer[i];
			vector.x += x;
			vector.y += y;
			verts.buffer[i] = vector;
			Color32 color3 = cols.buffer[i];
			if (color3.a == 255)
			{
				cols.buffer[i] = color2;
			}
			else
			{
				Color color4 = color;
				color4.a = (float)color3.a / 255f * color.a;
				cols.buffer[i] = ((!(this.bitmapFont != null) || !this.bitmapFont.premultipliedAlphaShader) ? color4 : NGUITools.ApplyPMA(color4));
			}
		}
	}

	// Token: 0x06000E39 RID: 3641 RVA: 0x00079064 File Offset: 0x00077264
	public int CalculateOffsetToFit(string text)
	{
		this.UpdateNGUIText();
		NGUIText.encoding = false;
		NGUIText.symbolStyle = NGUIText.SymbolStyle.None;
		int result = NGUIText.CalculateOffsetToFit(text);
		NGUIText.bitmapFont = null;
		NGUIText.dynamicFont = null;
		return result;
	}

	// Token: 0x06000E3A RID: 3642 RVA: 0x00079098 File Offset: 0x00077298
	public void SetCurrentProgress()
	{
		if (UIProgressBar.current != null)
		{
			this.text = UIProgressBar.current.value.ToString("F");
		}
	}

	// Token: 0x06000E3B RID: 3643 RVA: 0x000790D4 File Offset: 0x000772D4
	public void SetCurrentPercent()
	{
		if (UIProgressBar.current != null)
		{
			this.text = Mathf.RoundToInt(UIProgressBar.current.value * 100f) + "%";
		}
	}

	// Token: 0x06000E3C RID: 3644 RVA: 0x0007911C File Offset: 0x0007731C
	public void SetCurrentSelection()
	{
		if (UIPopupList.current != null)
		{
			if (UIPopupList.current.isLocalized)
			{
				this.text = UIPopupList.current.value;
			}
			else
			{
				this.LiteralText = UIPopupList.current.value;
			}
		}
	}

	// Token: 0x06000E3D RID: 3645 RVA: 0x00079170 File Offset: 0x00077370
	public bool Wrap(string text, out string final)
	{
		return this.Wrap(text, out final, 1000000);
	}

	// Token: 0x06000E3E RID: 3646 RVA: 0x00079180 File Offset: 0x00077380
	public bool Wrap(string text, out string final, int height)
	{
		this.UpdateNGUIText();
		NGUIText.rectHeight = height;
		NGUIText.regionHeight = height;
		bool result = NGUIText.WrapText(text, out final);
		NGUIText.bitmapFont = null;
		NGUIText.dynamicFont = null;
		return result;
	}

	// Token: 0x06000E3F RID: 3647 RVA: 0x000791B4 File Offset: 0x000773B4
	public void UpdateNGUIText()
	{
		Font trueTypeFont = this.trueTypeFont;
		bool flag = trueTypeFont != null;
		NGUIText.fontSize = this.mPrintedSize;
		NGUIText.fontStyle = this.mFontStyle;
		NGUIText.rectWidth = this.mWidth;
		NGUIText.rectHeight = this.mHeight;
		NGUIText.regionWidth = Mathf.RoundToInt((float)this.mWidth * (this.mDrawRegion.z - this.mDrawRegion.x));
		NGUIText.regionHeight = Mathf.RoundToInt((float)this.mHeight * (this.mDrawRegion.w - this.mDrawRegion.y));
		NGUIText.gradient = (this.mApplyGradient && (this.mFont == null || !this.mFont.packedFontShader));
		NGUIText.gradientTop = this.mGradientTop;
		NGUIText.gradientBottom = this.mGradientBottom;
		NGUIText.encoding = this.mEncoding;
		NGUIText.premultiply = this.mPremultiply;
		NGUIText.symbolStyle = this.mSymbols;
		NGUIText.maxLines = this.mMaxLineCount;
		NGUIText.spacingX = (float)this.mSpacingX;
		NGUIText.spacingY = (float)this.mSpacingY;
		NGUIText.fontScale = ((!flag) ? ((float)this.mFontSize / (float)this.mFont.defaultSize * this.mScale) : this.mScale);
		if (this.mFont != null)
		{
			NGUIText.bitmapFont = this.mFont;
			for (;;)
			{
				UIFont replacement = NGUIText.bitmapFont.replacement;
				if (replacement == null)
				{
					break;
				}
				NGUIText.bitmapFont = replacement;
			}
			if (NGUIText.bitmapFont.isDynamic)
			{
				NGUIText.dynamicFont = NGUIText.bitmapFont.dynamicFont;
				NGUIText.bitmapFont = null;
			}
			else
			{
				NGUIText.dynamicFont = null;
			}
		}
		else
		{
			NGUIText.dynamicFont = trueTypeFont;
			NGUIText.bitmapFont = null;
		}
		if (flag && this.keepCrisp)
		{
			UIRoot root = base.root;
			if (root != null)
			{
				NGUIText.pixelDensity = ((!(root != null)) ? 1f : root.pixelSizeAdjustment);
			}
		}
		else
		{
			NGUIText.pixelDensity = 1f;
		}
		if (this.mDensity != NGUIText.pixelDensity)
		{
			this.ProcessText(false, false);
			NGUIText.rectWidth = this.mWidth;
			NGUIText.rectHeight = this.mHeight;
			NGUIText.regionWidth = Mathf.RoundToInt((float)this.mWidth * (this.mDrawRegion.z - this.mDrawRegion.x));
			NGUIText.regionHeight = Mathf.RoundToInt((float)this.mHeight * (this.mDrawRegion.w - this.mDrawRegion.y));
		}
		if (this.alignment == NGUIText.Alignment.Automatic)
		{
			UIWidget.Pivot pivot = base.pivot;
			if (pivot == UIWidget.Pivot.Left || pivot == UIWidget.Pivot.TopLeft || pivot == UIWidget.Pivot.BottomLeft)
			{
				NGUIText.alignment = NGUIText.Alignment.Left;
			}
			else if (pivot == UIWidget.Pivot.Right || pivot == UIWidget.Pivot.TopRight || pivot == UIWidget.Pivot.BottomRight)
			{
				NGUIText.alignment = NGUIText.Alignment.Right;
			}
			else
			{
				NGUIText.alignment = NGUIText.Alignment.Center;
			}
		}
		else
		{
			NGUIText.alignment = this.alignment;
		}
		NGUIText.Update();
	}

	// Token: 0x04000B1A RID: 2842
	public UILabel.Crispness keepCrispWhenShrunk = UILabel.Crispness.OnDesktop;

	// Token: 0x04000B1B RID: 2843
	private Font _cachedFont;

	// Token: 0x04000B1C RID: 2844
	private bool _wasFontCached;

	// Token: 0x04000B1D RID: 2845
	[HideInInspector]
	[SerializeField]
	private string mTrueTypeFontReference;

	// Token: 0x04000B1E RID: 2846
	[HideInInspector]
	[SerializeField]
	private UIFont mFont;

	// Token: 0x04000B1F RID: 2847
	[SerializeField]
	[Multiline(6)]
	[HideInInspector]
	private string mText = string.Empty;

	// Token: 0x04000B20 RID: 2848
	[HideInInspector]
	[SerializeField]
	private int mFontSize = 16;

	// Token: 0x04000B21 RID: 2849
	[SerializeField]
	[HideInInspector]
	private int mMinimumFontSize = 1;

	// Token: 0x04000B22 RID: 2850
	[HideInInspector]
	[SerializeField]
	private FontStyle mFontStyle;

	// Token: 0x04000B23 RID: 2851
	[SerializeField]
	[HideInInspector]
	private NGUIText.Alignment mAlignment;

	// Token: 0x04000B24 RID: 2852
	[HideInInspector]
	[SerializeField]
	private UILabel.Case mCase;

	// Token: 0x04000B25 RID: 2853
	[HideInInspector]
	[SerializeField]
	private bool mEncoding = true;

	// Token: 0x04000B26 RID: 2854
	[HideInInspector]
	[SerializeField]
	private int mMaxLineCount;

	// Token: 0x04000B27 RID: 2855
	[HideInInspector]
	[SerializeField]
	private UILabel.Effect mEffectStyle;

	// Token: 0x04000B28 RID: 2856
	[HideInInspector]
	[SerializeField]
	private Color mEffectColor = Color.black;

	// Token: 0x04000B29 RID: 2857
	[SerializeField]
	[HideInInspector]
	private NGUIText.SymbolStyle mSymbols = NGUIText.SymbolStyle.Normal;

	// Token: 0x04000B2A RID: 2858
	[SerializeField]
	[HideInInspector]
	private Vector2 mEffectDistance = Vector2.one;

	// Token: 0x04000B2B RID: 2859
	[SerializeField]
	[HideInInspector]
	private UILabel.Overflow mOverflow;

	// Token: 0x04000B2C RID: 2860
	[HideInInspector]
	[SerializeField]
	private Material mMaterial;

	// Token: 0x04000B2D RID: 2861
	[HideInInspector]
	[SerializeField]
	private bool mApplyGradient;

	// Token: 0x04000B2E RID: 2862
	[HideInInspector]
	[SerializeField]
	private Color mGradientTop = Color.white;

	// Token: 0x04000B2F RID: 2863
	[HideInInspector]
	[SerializeField]
	private Color mGradientBottom = new Color(0.7f, 0.7f, 0.7f);

	// Token: 0x04000B30 RID: 2864
	[HideInInspector]
	[SerializeField]
	private int mSpacingX;

	// Token: 0x04000B31 RID: 2865
	[SerializeField]
	[HideInInspector]
	private int mSpacingY;

	// Token: 0x04000B32 RID: 2866
	[HideInInspector]
	[SerializeField]
	private bool mShrinkToFit;

	// Token: 0x04000B33 RID: 2867
	[HideInInspector]
	[SerializeField]
	private int mMaxLineWidth;

	// Token: 0x04000B34 RID: 2868
	[HideInInspector]
	[SerializeField]
	private int mMaxLineHeight;

	// Token: 0x04000B35 RID: 2869
	[SerializeField]
	[HideInInspector]
	private float mLineWidth;

	// Token: 0x04000B36 RID: 2870
	[HideInInspector]
	[SerializeField]
	private bool mMultiline = true;

	// Token: 0x04000B37 RID: 2871
	[NonSerialized]
	private Font mActiveTTF;

	// Token: 0x04000B38 RID: 2872
	private float mDensity = 1f;

	// Token: 0x04000B39 RID: 2873
	private bool mShouldBeProcessed = true;

	// Token: 0x04000B3A RID: 2874
	private string mProcessedText;

	// Token: 0x04000B3B RID: 2875
	private bool mPremultiply;

	// Token: 0x04000B3C RID: 2876
	private Vector2 mCalculatedSize = Vector2.zero;

	// Token: 0x04000B3D RID: 2877
	private float mScale = 1f;

	// Token: 0x04000B3E RID: 2878
	private int mPrintedSize;

	// Token: 0x04000B3F RID: 2879
	private int mLastWidth;

	// Token: 0x04000B40 RID: 2880
	private int mLastHeight;

	// Token: 0x04000B41 RID: 2881
	private string _id = string.Empty;

	// Token: 0x04000B42 RID: 2882
	private bool _isTextLiteral;

	// Token: 0x04000B43 RID: 2883
	[HideInInspector]
	[SerializeField]
	private bool mUseOverflowPostfix;

	// Token: 0x04000B44 RID: 2884
	[SerializeField]
	[HideInInspector]
	private string mOverflowPostfix = "...";

	// Token: 0x04000B45 RID: 2885
	private CultureInfo m_turkishCultureInfo = new CultureInfo("tr-TR", false);

	// Token: 0x04000B46 RID: 2886
	private static BetterList<UILabel> mList = new BetterList<UILabel>();

	// Token: 0x04000B47 RID: 2887
	private static Dictionary<Font, int> mFontUsage = new Dictionary<Font, int>();

	// Token: 0x04000B48 RID: 2888
	private static bool mTexRebuildAdded = false;

	// Token: 0x04000B49 RID: 2889
	private static BetterList<Vector3> mTempVerts = new BetterList<Vector3>();

	// Token: 0x04000B4A RID: 2890
	private static BetterList<int> mTempIndices = new BetterList<int>();

	// Token: 0x0200017C RID: 380
	public enum Effect
	{
		// Token: 0x04000B4C RID: 2892
		None,
		// Token: 0x04000B4D RID: 2893
		Shadow,
		// Token: 0x04000B4E RID: 2894
		Outline
	}

	// Token: 0x0200017D RID: 381
	public enum Overflow
	{
		// Token: 0x04000B50 RID: 2896
		ShrinkContent,
		// Token: 0x04000B51 RID: 2897
		ClampContent,
		// Token: 0x04000B52 RID: 2898
		ResizeFreely,
		// Token: 0x04000B53 RID: 2899
		ResizeHeight
	}

	// Token: 0x0200017E RID: 382
	public enum Crispness
	{
		// Token: 0x04000B55 RID: 2901
		Never,
		// Token: 0x04000B56 RID: 2902
		OnDesktop,
		// Token: 0x04000B57 RID: 2903
		Always
	}

	// Token: 0x0200017F RID: 383
	public enum Case
	{
		// Token: 0x04000B59 RID: 2905
		NoChange,
		// Token: 0x04000B5A RID: 2906
		Upper,
		// Token: 0x04000B5B RID: 2907
		Lower
	}
}
