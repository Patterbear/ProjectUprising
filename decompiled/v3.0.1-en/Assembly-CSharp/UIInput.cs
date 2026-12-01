using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

// Token: 0x02000176 RID: 374
[AddComponentMenu("NGUI/UI/Input Field")]
public class UIInput : MonoBehaviour
{
	// Token: 0x170001C4 RID: 452
	// (get) Token: 0x06000D9D RID: 3485 RVA: 0x00074E80 File Offset: 0x00073080
	// (set) Token: 0x06000D9E RID: 3486 RVA: 0x00074E88 File Offset: 0x00073088
	public string defaultText
	{
		get
		{
			return this.mDefaultText;
		}
		set
		{
			if (this.mDoInit)
			{
				this.Init();
			}
			this.mDefaultText = value;
			this.UpdateLabel();
		}
	}

	// Token: 0x170001C5 RID: 453
	// (get) Token: 0x06000D9F RID: 3487 RVA: 0x00074EA8 File Offset: 0x000730A8
	public bool inputShouldBeHidden
	{
		get
		{
			return this.hideInput && this.label != null && !this.label.multiLine && this.inputType != UIInput.InputType.Password;
		}
	}

	// Token: 0x170001C6 RID: 454
	// (get) Token: 0x06000DA0 RID: 3488 RVA: 0x00074EE8 File Offset: 0x000730E8
	// (set) Token: 0x06000DA1 RID: 3489 RVA: 0x00074EF0 File Offset: 0x000730F0
	[Obsolete("Use UIInput.value instead")]
	public string text
	{
		get
		{
			return this.value;
		}
		set
		{
			this.value = value;
		}
	}

	// Token: 0x170001C7 RID: 455
	// (get) Token: 0x06000DA2 RID: 3490 RVA: 0x00074EFC File Offset: 0x000730FC
	// (set) Token: 0x06000DA3 RID: 3491 RVA: 0x00074F18 File Offset: 0x00073118
	public string value
	{
		get
		{
			if (this.mDoInit)
			{
				this.Init();
			}
			return this.mValue;
		}
		set
		{
			if (this.mDoInit)
			{
				this.Init();
			}
			UIInput.mDrawStart = 0;
			if (Application.platform == RuntimePlatform.BlackBerryPlayer)
			{
				value = value.Replace("\\b", "\b");
			}
			value = this.Validate(value);
			if (this.isSelected && UIInput.mKeyboard != null && this.mCached != value)
			{
				UIInput.mKeyboard.text = value;
				this.mCached = value;
			}
			if (this.mValue != value)
			{
				this.mValue = value;
				this.mLoadSavedValue = false;
				if (this.isSelected)
				{
					if (string.IsNullOrEmpty(value))
					{
						this.mSelectionStart = 0;
						this.mSelectionEnd = 0;
					}
					else
					{
						this.mSelectionStart = value.Length;
						this.mSelectionEnd = this.mSelectionStart;
					}
				}
				else
				{
					this.SaveToPlayerPrefs(value);
				}
				this.UpdateLabel();
				this.ExecuteOnChange();
			}
		}
	}

	// Token: 0x170001C8 RID: 456
	// (get) Token: 0x06000DA4 RID: 3492 RVA: 0x00075014 File Offset: 0x00073214
	// (set) Token: 0x06000DA5 RID: 3493 RVA: 0x0007501C File Offset: 0x0007321C
	[Obsolete("Use UIInput.isSelected instead")]
	public bool selected
	{
		get
		{
			return this.isSelected;
		}
		set
		{
			this.isSelected = value;
		}
	}

	// Token: 0x170001C9 RID: 457
	// (get) Token: 0x06000DA6 RID: 3494 RVA: 0x00075028 File Offset: 0x00073228
	// (set) Token: 0x06000DA7 RID: 3495 RVA: 0x00075038 File Offset: 0x00073238
	public bool isSelected
	{
		get
		{
			return UIInput.selection == this;
		}
		set
		{
			if (!value)
			{
				if (this.isSelected)
				{
					UICamera.selectedObject = null;
				}
			}
			else
			{
				UICamera.selectedObject = base.gameObject;
			}
		}
	}

	// Token: 0x170001CA RID: 458
	// (get) Token: 0x06000DA8 RID: 3496 RVA: 0x00075064 File Offset: 0x00073264
	// (set) Token: 0x06000DA9 RID: 3497 RVA: 0x000750B4 File Offset: 0x000732B4
	public int cursorPosition
	{
		get
		{
			if (UIInput.mKeyboard != null && !this.inputShouldBeHidden)
			{
				return this.value.Length;
			}
			return (!this.isSelected) ? this.value.Length : this.mSelectionEnd;
		}
		set
		{
			if (this.isSelected)
			{
				if (UIInput.mKeyboard != null && !this.inputShouldBeHidden)
				{
					return;
				}
				this.mSelectionEnd = value;
				this.UpdateLabel();
			}
		}
	}

	// Token: 0x170001CB RID: 459
	// (get) Token: 0x06000DAA RID: 3498 RVA: 0x000750F0 File Offset: 0x000732F0
	// (set) Token: 0x06000DAB RID: 3499 RVA: 0x00075138 File Offset: 0x00073338
	public int selectionStart
	{
		get
		{
			if (UIInput.mKeyboard != null && !this.inputShouldBeHidden)
			{
				return 0;
			}
			return (!this.isSelected) ? this.value.Length : this.mSelectionStart;
		}
		set
		{
			if (this.isSelected)
			{
				if (UIInput.mKeyboard != null && !this.inputShouldBeHidden)
				{
					return;
				}
				this.mSelectionStart = value;
				this.UpdateLabel();
			}
		}
	}

	// Token: 0x170001CC RID: 460
	// (get) Token: 0x06000DAC RID: 3500 RVA: 0x00075174 File Offset: 0x00073374
	// (set) Token: 0x06000DAD RID: 3501 RVA: 0x000751C4 File Offset: 0x000733C4
	public int selectionEnd
	{
		get
		{
			if (UIInput.mKeyboard != null && !this.inputShouldBeHidden)
			{
				return this.value.Length;
			}
			return (!this.isSelected) ? this.value.Length : this.mSelectionEnd;
		}
		set
		{
			if (this.isSelected)
			{
				if (UIInput.mKeyboard != null && !this.inputShouldBeHidden)
				{
					return;
				}
				this.mSelectionEnd = value;
				this.UpdateLabel();
			}
		}
	}

	// Token: 0x170001CD RID: 461
	// (get) Token: 0x06000DAE RID: 3502 RVA: 0x00075200 File Offset: 0x00073400
	public UITexture caret
	{
		get
		{
			return this.mCaret;
		}
	}

	// Token: 0x06000DAF RID: 3503 RVA: 0x00075208 File Offset: 0x00073408
	public string Validate(string val)
	{
		if (string.IsNullOrEmpty(val))
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder(val.Length);
		foreach (char c in val)
		{
			if (this.onValidate != null)
			{
				c = this.onValidate(stringBuilder.ToString(), stringBuilder.Length, c);
			}
			else if (this.validation != UIInput.Validation.None)
			{
				c = this.Validate(stringBuilder.ToString(), stringBuilder.Length, c);
			}
			if (c != '\0')
			{
				stringBuilder.Append(c);
			}
		}
		if (this.characterLimit > 0 && stringBuilder.Length > this.characterLimit)
		{
			return stringBuilder.ToString(0, this.characterLimit);
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06000DB0 RID: 3504 RVA: 0x000752D8 File Offset: 0x000734D8
	private void Start()
	{
		if (this.mLoadSavedValue && !string.IsNullOrEmpty(this.savedAs))
		{
			this.LoadValue();
		}
		else
		{
			this.value = this.mValue.Replace("\\n", "\n");
		}
	}

	// Token: 0x06000DB1 RID: 3505 RVA: 0x00075328 File Offset: 0x00073528
	protected void Init()
	{
		if (this.mDoInit && this.label != null)
		{
			this.mDoInit = false;
			if (!this.label.DoesTextHaveGoodValue())
			{
				this.label.text = this.label.text;
			}
			this.mDefaultText = ((!this.label.HasLocalizedID()) ? this.label.text : GlobalStringData.GetLocalizedString(this.label.GetLocalizedID(), true));
			this.mDefaultColor = this.label.color;
			this.label.supportEncoding = false;
			if (this.label.alignment == NGUIText.Alignment.Justified)
			{
				this.label.alignment = NGUIText.Alignment.Left;
				Debug.LogWarning("Input fields using labels with justified alignment are not supported at this time", this);
			}
			this.mPivot = this.label.pivot;
			this.mPosition = this.label.cachedTransform.localPosition.x;
			this.UpdateLabel();
		}
	}

	// Token: 0x06000DB2 RID: 3506 RVA: 0x00075430 File Offset: 0x00073630
	protected void SaveToPlayerPrefs(string val)
	{
		if (!string.IsNullOrEmpty(this.savedAs))
		{
			if (string.IsNullOrEmpty(val))
			{
				PlayerPrefs.DeleteKey(this.savedAs);
			}
			else
			{
				PlayerPrefs.SetString(this.savedAs, val);
			}
		}
	}

	// Token: 0x06000DB3 RID: 3507 RVA: 0x0007546C File Offset: 0x0007366C
	protected virtual void OnSelect(bool isSelected)
	{
		if (isSelected)
		{
			this.OnSelectEvent();
		}
		else
		{
			this.OnDeselectEvent();
		}
	}

	// Token: 0x06000DB4 RID: 3508 RVA: 0x00075488 File Offset: 0x00073688
	protected void OnSelectEvent()
	{
		UIInput.selection = this;
		if (this.mDoInit)
		{
			this.Init();
		}
		if (this.label != null && NGUITools.GetActive(this))
		{
			this.mSelectMe = Time.frameCount;
		}
	}

	// Token: 0x06000DB5 RID: 3509 RVA: 0x000754D4 File Offset: 0x000736D4
	protected void OnDeselectEvent()
	{
		if (this.mDoInit)
		{
			this.Init();
		}
		if (this.label != null && NGUITools.GetActive(this))
		{
			this.mValue = this.value;
			if (UIInput.mKeyboard != null)
			{
				UIInput.mWaitForKeyboard = false;
				UIInput.mKeyboard.active = false;
				UIInput.mKeyboard = null;
			}
			if (string.IsNullOrEmpty(this.mValue))
			{
				this.label.text = this.mDefaultText;
				this.label.color = this.mDefaultColor;
			}
			else
			{
				this.label.SetLiteralText(this.mValue);
			}
			Input.imeCompositionMode = IMECompositionMode.Auto;
			this.RestoreLabelPivot();
		}
		UIInput.selection = null;
		this.UpdateLabel();
	}

	// Token: 0x06000DB6 RID: 3510 RVA: 0x0007559C File Offset: 0x0007379C
	private void Update()
	{
		if (this.isSelected)
		{
			if (this.mDoInit)
			{
				this.Init();
			}
			if (UIInput.mWaitForKeyboard)
			{
				if (UIInput.mKeyboard != null && !UIInput.mKeyboard.active)
				{
					return;
				}
				UIInput.mWaitForKeyboard = false;
			}
			if (this.mSelectMe != -1 && this.mSelectMe != Time.frameCount)
			{
				this.mSelectMe = -1;
				this.mSelectionStart = 0;
				this.mSelectionEnd = ((!string.IsNullOrEmpty(this.mValue)) ? this.mValue.Length : 0);
				UIInput.mDrawStart = 0;
				this.label.color = this.activeTextColor;
				if (Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.WP8Player || Application.platform == RuntimePlatform.BlackBerryPlayer || Application.platform == RuntimePlatform.MetroPlayerARM || Application.platform == RuntimePlatform.MetroPlayerX64 || Application.platform == RuntimePlatform.MetroPlayerX86)
				{
					TouchScreenKeyboardType touchScreenKeyboardType;
					string text;
					if (this.inputShouldBeHidden)
					{
						TouchScreenKeyboard.hideInput = true;
						touchScreenKeyboardType = (TouchScreenKeyboardType)this.keyboardType;
						text = "|";
					}
					else if (this.inputType == UIInput.InputType.Password)
					{
						TouchScreenKeyboard.hideInput = false;
						touchScreenKeyboardType = TouchScreenKeyboardType.Default;
						text = this.mValue;
						this.mSelectionStart = this.mSelectionEnd;
					}
					else
					{
						TouchScreenKeyboard.hideInput = false;
						touchScreenKeyboardType = (TouchScreenKeyboardType)this.keyboardType;
						text = this.mValue;
						this.mSelectionStart = this.mSelectionEnd;
					}
					UIInput.mWaitForKeyboard = true;
					UIInput.mKeyboard = ((this.inputType != UIInput.InputType.Password) ? TouchScreenKeyboard.Open(text, touchScreenKeyboardType, !this.inputShouldBeHidden && this.inputType == UIInput.InputType.AutoCorrect, this.label.multiLine && !this.hideInput, false, false, this.defaultText) : TouchScreenKeyboard.Open(text, touchScreenKeyboardType, false, false, true));
				}
				else
				{
					Vector2 compositionCursorPos = (!(UICamera.current != null) || !(UICamera.current.cachedCamera != null)) ? this.label.worldCorners[0] : UICamera.current.cachedCamera.WorldToScreenPoint(this.label.worldCorners[0]);
					compositionCursorPos.y = (float)Screen.height - compositionCursorPos.y;
					Input.imeCompositionMode = IMECompositionMode.On;
					Input.compositionCursorPos = compositionCursorPos;
				}
				this.UpdateLabel();
				return;
			}
			if (UIInput.mKeyboard != null)
			{
				string text2 = UIInput.mKeyboard.text;
				if (text2.Length > 0 && text2.Contains("￼"))
				{
					text2 = text2.Replace("￼", string.Empty);
				}
				if (this.inputShouldBeHidden)
				{
					if (text2 != "|")
					{
						if (!string.IsNullOrEmpty(text2))
						{
							this.Insert(text2.Substring(1));
						}
						else
						{
							this.DoBackspace();
						}
						UIInput.mKeyboard.text = "|";
					}
				}
				else if (this.mCached != text2)
				{
					this.mCached = text2;
					this.value = text2;
				}
				if (UIInput.mKeyboard.done || !UIInput.mKeyboard.active)
				{
					if (!UIInput.mKeyboard.wasCanceled && UIInput.mKeyboard.done)
					{
						this.Submit();
					}
					UIInput.mKeyboard = null;
					this.isSelected = false;
					this.mCached = string.Empty;
				}
			}
			else
			{
				if (this.selectOnTab != null && Input.GetKeyDown(KeyCode.Tab))
				{
					UICamera.selectedObject = this.selectOnTab;
					return;
				}
				string compositionString = Input.compositionString;
				if (string.IsNullOrEmpty(compositionString) && !string.IsNullOrEmpty(Input.inputString))
				{
					foreach (char c in Input.inputString)
					{
						if (c >= ' ')
						{
							if (c != '')
							{
								if (c != '')
								{
									if (c != '')
									{
										if (c != '')
										{
											this.Insert(c.ToString());
										}
									}
								}
							}
						}
					}
				}
				if (UIInput.mLastIME != compositionString)
				{
					this.mSelectionEnd = ((!string.IsNullOrEmpty(compositionString)) ? (this.mValue.Length + compositionString.Length) : this.mSelectionStart);
					UIInput.mLastIME = compositionString;
					this.UpdateLabel();
					this.ExecuteOnChange();
				}
			}
			if (this.mCaret != null && this.mNextBlink < RealTime.time)
			{
				this.mNextBlink = RealTime.time + 0.5f;
				this.mCaret.enabled = !this.mCaret.enabled;
			}
			if (this.isSelected && this.mLastAlpha != this.label.finalAlpha)
			{
				this.UpdateLabel();
			}
		}
	}

	// Token: 0x06000DB7 RID: 3511 RVA: 0x00075ACC File Offset: 0x00073CCC
	private void OnGUI()
	{
		if (this.isSelected && Event.current.rawType == EventType.KeyDown)
		{
			this.ProcessEvent(Event.current);
		}
	}

	// Token: 0x06000DB8 RID: 3512 RVA: 0x00075B00 File Offset: 0x00073D00
	protected void DoBackspace()
	{
		if (!string.IsNullOrEmpty(this.mValue))
		{
			if (this.mSelectionStart == this.mSelectionEnd)
			{
				if (this.mSelectionStart < 1)
				{
					return;
				}
				this.mSelectionEnd--;
			}
			this.Insert(string.Empty);
		}
	}

	// Token: 0x06000DB9 RID: 3513 RVA: 0x00075B54 File Offset: 0x00073D54
	public virtual bool ProcessEvent(Event ev)
	{
		if (this.label == null)
		{
			return false;
		}
		RuntimePlatform platform = Application.platform;
		bool flag = platform == RuntimePlatform.OSXEditor || platform == RuntimePlatform.OSXPlayer || platform == RuntimePlatform.OSXWebPlayer;
		bool flag2 = (!flag) ? ((ev.modifiers & EventModifiers.Control) != EventModifiers.None) : ((ev.modifiers & EventModifiers.Command) != EventModifiers.None);
		bool flag3 = (ev.modifiers & EventModifiers.Shift) != EventModifiers.None;
		KeyCode keyCode = ev.keyCode;
		switch (keyCode)
		{
		case KeyCode.KeypadEnter:
			break;
		default:
			switch (keyCode)
			{
			case KeyCode.A:
				if (flag2)
				{
					ev.Use();
					this.mSelectionStart = 0;
					this.mSelectionEnd = this.mValue.Length;
					this.UpdateLabel();
				}
				return true;
			default:
				switch (keyCode)
				{
				case KeyCode.V:
					if (flag2)
					{
						ev.Use();
						this.Insert(NGUITools.clipboard);
					}
					return true;
				default:
					if (keyCode == KeyCode.Backspace)
					{
						ev.Use();
						this.DoBackspace();
						return true;
					}
					if (keyCode != KeyCode.Return)
					{
						if (keyCode != KeyCode.Delete)
						{
							return false;
						}
						ev.Use();
						if (!string.IsNullOrEmpty(this.mValue))
						{
							if (this.mSelectionStart == this.mSelectionEnd)
							{
								if (this.mSelectionStart >= this.mValue.Length)
								{
									return true;
								}
								this.mSelectionEnd++;
							}
							this.Insert(string.Empty);
						}
						return true;
					}
					break;
				case KeyCode.X:
					if (flag2)
					{
						ev.Use();
						NGUITools.clipboard = this.GetSelection();
						this.Insert(string.Empty);
					}
					return true;
				}
				break;
			case KeyCode.C:
				if (flag2)
				{
					ev.Use();
					NGUITools.clipboard = this.GetSelection();
				}
				return true;
			}
			break;
		case KeyCode.UpArrow:
			ev.Use();
			if (!string.IsNullOrEmpty(this.mValue))
			{
				this.mSelectionEnd = this.label.GetCharacterIndex(this.mSelectionEnd, KeyCode.UpArrow);
				if (this.mSelectionEnd != 0)
				{
					this.mSelectionEnd += UIInput.mDrawStart;
				}
				if (!flag3)
				{
					this.mSelectionStart = this.mSelectionEnd;
				}
				this.UpdateLabel();
			}
			return true;
		case KeyCode.DownArrow:
			ev.Use();
			if (!string.IsNullOrEmpty(this.mValue))
			{
				this.mSelectionEnd = this.label.GetCharacterIndex(this.mSelectionEnd, KeyCode.DownArrow);
				if (this.mSelectionEnd != this.label.processedText.Length)
				{
					this.mSelectionEnd += UIInput.mDrawStart;
				}
				else
				{
					this.mSelectionEnd = this.mValue.Length;
				}
				if (!flag3)
				{
					this.mSelectionStart = this.mSelectionEnd;
				}
				this.UpdateLabel();
			}
			return true;
		case KeyCode.RightArrow:
			ev.Use();
			if (!string.IsNullOrEmpty(this.mValue))
			{
				this.mSelectionEnd = Mathf.Min(this.mSelectionEnd + 1, this.mValue.Length);
				if (!flag3)
				{
					this.mSelectionStart = this.mSelectionEnd;
				}
				this.UpdateLabel();
			}
			return true;
		case KeyCode.LeftArrow:
			ev.Use();
			if (!string.IsNullOrEmpty(this.mValue))
			{
				this.mSelectionEnd = Mathf.Max(this.mSelectionEnd - 1, 0);
				if (!flag3)
				{
					this.mSelectionStart = this.mSelectionEnd;
				}
				this.UpdateLabel();
			}
			return true;
		case KeyCode.Home:
			ev.Use();
			if (!string.IsNullOrEmpty(this.mValue))
			{
				if (this.label.multiLine)
				{
					this.mSelectionEnd = this.label.GetCharacterIndex(this.mSelectionEnd, KeyCode.Home);
				}
				else
				{
					this.mSelectionEnd = 0;
				}
				if (!flag3)
				{
					this.mSelectionStart = this.mSelectionEnd;
				}
				this.UpdateLabel();
			}
			return true;
		case KeyCode.End:
			ev.Use();
			if (!string.IsNullOrEmpty(this.mValue))
			{
				if (this.label.multiLine)
				{
					this.mSelectionEnd = this.label.GetCharacterIndex(this.mSelectionEnd, KeyCode.End);
				}
				else
				{
					this.mSelectionEnd = this.mValue.Length;
				}
				if (!flag3)
				{
					this.mSelectionStart = this.mSelectionEnd;
				}
				this.UpdateLabel();
			}
			return true;
		case KeyCode.PageUp:
			ev.Use();
			if (!string.IsNullOrEmpty(this.mValue))
			{
				this.mSelectionEnd = 0;
				if (!flag3)
				{
					this.mSelectionStart = this.mSelectionEnd;
				}
				this.UpdateLabel();
			}
			return true;
		case KeyCode.PageDown:
			ev.Use();
			if (!string.IsNullOrEmpty(this.mValue))
			{
				this.mSelectionEnd = this.mValue.Length;
				if (!flag3)
				{
					this.mSelectionStart = this.mSelectionEnd;
				}
				this.UpdateLabel();
			}
			return true;
		}
		ev.Use();
		bool flag4 = this.onReturnKey == UIInput.OnReturnKey.NewLine || (this.onReturnKey == UIInput.OnReturnKey.Default && this.label.multiLine && !flag2 && this.label.overflowMethod != UILabel.Overflow.ClampContent && this.validation == UIInput.Validation.None);
		if (flag4)
		{
			this.Insert("\n");
		}
		else
		{
			UICamera.currentScheme = UICamera.ControlScheme.Controller;
			UICamera.currentKey = ev.keyCode;
			this.Submit();
			UICamera.currentKey = KeyCode.None;
		}
		return true;
	}

	// Token: 0x06000DBA RID: 3514 RVA: 0x000760A4 File Offset: 0x000742A4
	protected virtual void Insert(string text)
	{
		string leftText = this.GetLeftText();
		string rightText = this.GetRightText();
		int length = rightText.Length;
		StringBuilder stringBuilder = new StringBuilder(leftText.Length + rightText.Length + text.Length);
		stringBuilder.Append(leftText);
		int i = 0;
		int length2 = text.Length;
		while (i < length2)
		{
			char c = text[i];
			if (c == '\b')
			{
				this.DoBackspace();
			}
			else
			{
				if (this.characterLimit > 0 && stringBuilder.Length + length >= this.characterLimit)
				{
					break;
				}
				if (this.onValidate != null)
				{
					c = this.onValidate(stringBuilder.ToString(), stringBuilder.Length, c);
				}
				else if (this.validation != UIInput.Validation.None)
				{
					c = this.Validate(stringBuilder.ToString(), stringBuilder.Length, c);
				}
				if (c != '\0')
				{
					stringBuilder.Append(c);
				}
			}
			i++;
		}
		this.mSelectionStart = stringBuilder.Length;
		this.mSelectionEnd = this.mSelectionStart;
		int j = 0;
		int length3 = rightText.Length;
		while (j < length3)
		{
			char c2 = rightText[j];
			if (this.onValidate != null)
			{
				c2 = this.onValidate(stringBuilder.ToString(), stringBuilder.Length, c2);
			}
			else if (this.validation != UIInput.Validation.None)
			{
				c2 = this.Validate(stringBuilder.ToString(), stringBuilder.Length, c2);
			}
			if (c2 != '\0')
			{
				stringBuilder.Append(c2);
			}
			j++;
		}
		this.mValue = stringBuilder.ToString();
		this.UpdateLabel();
		this.ExecuteOnChange();
	}

	// Token: 0x06000DBB RID: 3515 RVA: 0x0007625C File Offset: 0x0007445C
	protected string GetLeftText()
	{
		int num = Mathf.Min(this.mSelectionStart, this.mSelectionEnd);
		return (!string.IsNullOrEmpty(this.mValue) && num >= 0) ? this.mValue.Substring(0, num) : string.Empty;
	}

	// Token: 0x06000DBC RID: 3516 RVA: 0x000762AC File Offset: 0x000744AC
	protected string GetRightText()
	{
		int num = Mathf.Max(this.mSelectionStart, this.mSelectionEnd);
		return (!string.IsNullOrEmpty(this.mValue) && num < this.mValue.Length) ? this.mValue.Substring(num) : string.Empty;
	}

	// Token: 0x06000DBD RID: 3517 RVA: 0x00076304 File Offset: 0x00074504
	protected string GetSelection()
	{
		if (string.IsNullOrEmpty(this.mValue) || this.mSelectionStart == this.mSelectionEnd)
		{
			return string.Empty;
		}
		int num = Mathf.Min(this.mSelectionStart, this.mSelectionEnd);
		int num2 = Mathf.Max(this.mSelectionStart, this.mSelectionEnd);
		return this.mValue.Substring(num, num2 - num);
	}

	// Token: 0x06000DBE RID: 3518 RVA: 0x0007636C File Offset: 0x0007456C
	protected int GetCharUnderMouse()
	{
		Vector3[] worldCorners = this.label.worldCorners;
		Ray currentRay = UICamera.currentRay;
		Plane plane = new Plane(worldCorners[0], worldCorners[1], worldCorners[2]);
		float distance;
		return (!plane.Raycast(currentRay, out distance)) ? 0 : (UIInput.mDrawStart + this.label.GetCharacterIndexAtPosition(currentRay.GetPoint(distance), false));
	}

	// Token: 0x06000DBF RID: 3519 RVA: 0x000763E8 File Offset: 0x000745E8
	protected virtual void OnPress(bool isPressed)
	{
		if (isPressed && this.isSelected && this.label != null && (UICamera.currentScheme == UICamera.ControlScheme.Mouse || UICamera.currentScheme == UICamera.ControlScheme.Touch))
		{
			this.selectionEnd = this.GetCharUnderMouse();
			if (!Input.GetKey(KeyCode.LeftShift) && !Input.GetKey(KeyCode.RightShift))
			{
				this.selectionStart = this.mSelectionEnd;
			}
		}
	}

	// Token: 0x06000DC0 RID: 3520 RVA: 0x00076464 File Offset: 0x00074664
	protected virtual void OnDrag(Vector2 delta)
	{
		if (this.label != null && (UICamera.currentScheme == UICamera.ControlScheme.Mouse || UICamera.currentScheme == UICamera.ControlScheme.Touch))
		{
			this.selectionEnd = this.GetCharUnderMouse();
		}
	}

	// Token: 0x06000DC1 RID: 3521 RVA: 0x000764A4 File Offset: 0x000746A4
	private void OnDisable()
	{
		this.Cleanup();
	}

	// Token: 0x06000DC2 RID: 3522 RVA: 0x000764AC File Offset: 0x000746AC
	protected virtual void Cleanup()
	{
		if (this.mHighlight)
		{
			this.mHighlight.enabled = false;
		}
		if (this.mCaret)
		{
			this.mCaret.enabled = false;
		}
		if (this.mBlankTex)
		{
			NGUITools.Destroy(this.mBlankTex);
			this.mBlankTex = null;
		}
	}

	// Token: 0x06000DC3 RID: 3523 RVA: 0x00076514 File Offset: 0x00074714
	public void Submit()
	{
		if (NGUITools.GetActive(this))
		{
			this.mValue = this.value;
			if (UIInput.current == null)
			{
				UIInput.current = this;
				EventDelegate.Execute(this.onSubmit);
				UIInput.current = null;
			}
			this.SaveToPlayerPrefs(this.mValue);
		}
	}

	// Token: 0x06000DC4 RID: 3524 RVA: 0x0007656C File Offset: 0x0007476C
	public void UpdateLabel()
	{
		if (this.label != null)
		{
			if (this.mDoInit)
			{
				this.Init();
			}
			bool isSelected = this.isSelected;
			string value = this.value;
			bool flag = string.IsNullOrEmpty(value) && string.IsNullOrEmpty(Input.compositionString);
			this.label.color = ((!flag || isSelected) ? this.activeTextColor : this.mDefaultColor);
			string text;
			if (flag)
			{
				text = ((!isSelected) ? this.mDefaultText : string.Empty);
				this.RestoreLabelPivot();
			}
			else
			{
				if (this.inputType == UIInput.InputType.Password)
				{
					text = string.Empty;
					string str = "*";
					if (this.label.bitmapFont != null && this.label.bitmapFont.bmFont != null && this.label.bitmapFont.bmFont.GetGlyph(42) == null)
					{
						str = "x";
					}
					int i = 0;
					int length = value.Length;
					while (i < length)
					{
						text += str;
						i++;
					}
				}
				else
				{
					text = value;
				}
				int num = (!isSelected) ? 0 : Mathf.Min(text.Length, this.cursorPosition);
				string str2 = text.Substring(0, num);
				if (isSelected)
				{
					str2 += Input.compositionString;
				}
				text = str2 + text.Substring(num, text.Length - num);
				if (isSelected && this.label.overflowMethod == UILabel.Overflow.ClampContent && this.label.maxLineCount == 1)
				{
					int num2 = this.label.CalculateOffsetToFit(text);
					if (num2 == 0)
					{
						UIInput.mDrawStart = 0;
						this.RestoreLabelPivot();
					}
					else if (num < UIInput.mDrawStart)
					{
						UIInput.mDrawStart = num;
						this.SetPivotToLeft();
					}
					else if (num2 < UIInput.mDrawStart)
					{
						UIInput.mDrawStart = num2;
						this.SetPivotToLeft();
					}
					else
					{
						num2 = this.label.CalculateOffsetToFit(text.Substring(0, num));
						if (num2 > UIInput.mDrawStart)
						{
							UIInput.mDrawStart = num2;
							this.SetPivotToRight();
						}
					}
					if (UIInput.mDrawStart != 0)
					{
						text = text.Substring(UIInput.mDrawStart, text.Length - UIInput.mDrawStart);
					}
				}
				else
				{
					UIInput.mDrawStart = 0;
					this.RestoreLabelPivot();
				}
			}
			this.label.SetLiteralText(text);
			if (isSelected && (UIInput.mKeyboard == null || this.inputShouldBeHidden))
			{
				int num3 = this.mSelectionStart - UIInput.mDrawStart;
				int num4 = this.mSelectionEnd - UIInput.mDrawStart;
				if (this.mBlankTex == null)
				{
					this.mBlankTex = new Texture2D(2, 2, TextureFormat.ARGB32, false);
					for (int j = 0; j < 2; j++)
					{
						for (int k = 0; k < 2; k++)
						{
							this.mBlankTex.SetPixel(k, j, Color.white);
						}
					}
					this.mBlankTex.Apply();
				}
				if (num3 != num4)
				{
					if (this.mHighlight == null)
					{
						this.mHighlight = NGUITools.AddWidget<UITexture>(this.label.cachedGameObject);
						this.mHighlight.name = "Input Highlight";
						this.mHighlight.mainTexture = this.mBlankTex;
						this.mHighlight.fillGeometry = false;
						this.mHighlight.pivot = this.label.pivot;
						this.mHighlight.SetAnchor(this.label.cachedTransform);
					}
					else
					{
						this.mHighlight.pivot = this.label.pivot;
						this.mHighlight.mainTexture = this.mBlankTex;
						this.mHighlight.MarkAsChanged();
						this.mHighlight.enabled = true;
					}
				}
				if (this.mCaret == null)
				{
					this.mCaret = NGUITools.AddWidget<UITexture>(this.label.cachedGameObject);
					this.mCaret.name = "Input Caret";
					this.mCaret.mainTexture = this.mBlankTex;
					this.mCaret.fillGeometry = false;
					this.mCaret.pivot = this.label.pivot;
					this.mCaret.SetAnchor(this.label.cachedTransform);
				}
				else
				{
					this.mCaret.pivot = this.label.pivot;
					this.mCaret.mainTexture = this.mBlankTex;
					this.mCaret.MarkAsChanged();
					this.mCaret.enabled = true;
				}
				if (num3 != num4)
				{
					this.label.PrintOverlay(num3, num4, this.mCaret.geometry, this.mHighlight.geometry, this.caretColor, this.selectionColor);
					this.mHighlight.enabled = this.mHighlight.geometry.hasVertices;
				}
				else
				{
					this.label.PrintOverlay(num3, num4, this.mCaret.geometry, null, this.caretColor, this.selectionColor);
					if (this.mHighlight != null)
					{
						this.mHighlight.enabled = false;
					}
				}
				this.mNextBlink = RealTime.time + 0.5f;
				this.mLastAlpha = this.label.finalAlpha;
			}
			else
			{
				this.Cleanup();
			}
		}
	}

	// Token: 0x06000DC5 RID: 3525 RVA: 0x00076AF4 File Offset: 0x00074CF4
	protected void SetPivotToLeft()
	{
		Vector2 pivotOffset = NGUIMath.GetPivotOffset(this.mPivot);
		pivotOffset.x = 0f;
		this.label.pivot = NGUIMath.GetPivot(pivotOffset);
	}

	// Token: 0x06000DC6 RID: 3526 RVA: 0x00076B2C File Offset: 0x00074D2C
	protected void SetPivotToRight()
	{
		Vector2 pivotOffset = NGUIMath.GetPivotOffset(this.mPivot);
		pivotOffset.x = 1f;
		this.label.pivot = NGUIMath.GetPivot(pivotOffset);
	}

	// Token: 0x06000DC7 RID: 3527 RVA: 0x00076B64 File Offset: 0x00074D64
	protected void RestoreLabelPivot()
	{
		if (this.label != null && this.label.pivot != this.mPivot)
		{
			this.label.pivot = this.mPivot;
		}
	}

	// Token: 0x06000DC8 RID: 3528 RVA: 0x00076BAC File Offset: 0x00074DAC
	protected char Validate(string text, int pos, char ch)
	{
		if (this.validation == UIInput.Validation.None || !base.enabled)
		{
			return ch;
		}
		if (this.validation == UIInput.Validation.Integer)
		{
			if (ch >= '0' && ch <= '9')
			{
				return ch;
			}
			if (ch == '-' && pos == 0 && !text.Contains("-"))
			{
				return ch;
			}
		}
		else if (this.validation == UIInput.Validation.Float)
		{
			if (ch >= '0' && ch <= '9')
			{
				return ch;
			}
			if (ch == '-' && pos == 0 && !text.Contains("-"))
			{
				return ch;
			}
			if (ch == '.' && !text.Contains("."))
			{
				return ch;
			}
		}
		else if (this.validation == UIInput.Validation.Alphanumeric)
		{
			if (ch >= 'A' && ch <= 'Z')
			{
				return ch;
			}
			if (ch >= 'a' && ch <= 'z')
			{
				return ch;
			}
			if (ch >= '0' && ch <= '9')
			{
				return ch;
			}
		}
		else if (this.validation == UIInput.Validation.Username)
		{
			if (ch >= 'A' && ch <= 'Z')
			{
				return ch - 'A' + 'a';
			}
			if (ch >= 'a' && ch <= 'z')
			{
				return ch;
			}
			if (ch >= '0' && ch <= '9')
			{
				return ch;
			}
		}
		else if (this.validation == UIInput.Validation.Name)
		{
			char c = (text.Length <= 0) ? ' ' : text[Mathf.Clamp(pos, 0, text.Length - 1)];
			char c2 = (text.Length <= 0) ? '\n' : text[Mathf.Clamp(pos + 1, 0, text.Length - 1)];
			if (ch >= 'a' && ch <= 'z')
			{
				if (c == ' ')
				{
					return ch - 'a' + 'A';
				}
				return ch;
			}
			else if (ch >= 'A' && ch <= 'Z')
			{
				if (c != ' ' && c != '\'')
				{
					return ch - 'A' + 'a';
				}
				return ch;
			}
			else if (ch == '\'')
			{
				if (c != ' ' && c != '\'' && c2 != '\'' && !text.Contains("'"))
				{
					return ch;
				}
			}
			else if (ch == ' ' && c != ' ' && c != '\'' && c2 != ' ' && c2 != '\'')
			{
				return ch;
			}
		}
		return '\0';
	}

	// Token: 0x06000DC9 RID: 3529 RVA: 0x00076E18 File Offset: 0x00075018
	protected void ExecuteOnChange()
	{
		if (UIInput.current == null && EventDelegate.IsValid(this.onChange))
		{
			UIInput.current = this;
			EventDelegate.Execute(this.onChange);
			UIInput.current = null;
		}
	}

	// Token: 0x06000DCA RID: 3530 RVA: 0x00076E54 File Offset: 0x00075054
	public void RemoveFocus()
	{
		this.isSelected = false;
	}

	// Token: 0x06000DCB RID: 3531 RVA: 0x00076E60 File Offset: 0x00075060
	public void SaveValue()
	{
		this.SaveToPlayerPrefs(this.mValue);
	}

	// Token: 0x06000DCC RID: 3532 RVA: 0x00076E70 File Offset: 0x00075070
	public void LoadValue()
	{
		if (!string.IsNullOrEmpty(this.savedAs))
		{
			string text = this.mValue.Replace("\\n", "\n");
			this.mValue = string.Empty;
			this.value = ((!PlayerPrefs.HasKey(this.savedAs)) ? text : PlayerPrefs.GetString(this.savedAs));
		}
	}

	// Token: 0x04000ADD RID: 2781
	public static UIInput current;

	// Token: 0x04000ADE RID: 2782
	public static UIInput selection;

	// Token: 0x04000ADF RID: 2783
	public UILabel label;

	// Token: 0x04000AE0 RID: 2784
	public UIInput.InputType inputType;

	// Token: 0x04000AE1 RID: 2785
	public UIInput.OnReturnKey onReturnKey;

	// Token: 0x04000AE2 RID: 2786
	public UIInput.KeyboardType keyboardType;

	// Token: 0x04000AE3 RID: 2787
	public bool hideInput;

	// Token: 0x04000AE4 RID: 2788
	public UIInput.Validation validation;

	// Token: 0x04000AE5 RID: 2789
	public int characterLimit;

	// Token: 0x04000AE6 RID: 2790
	public string savedAs;

	// Token: 0x04000AE7 RID: 2791
	public GameObject selectOnTab;

	// Token: 0x04000AE8 RID: 2792
	public Color activeTextColor = Color.white;

	// Token: 0x04000AE9 RID: 2793
	public Color caretColor = new Color(1f, 1f, 1f, 0.8f);

	// Token: 0x04000AEA RID: 2794
	public Color selectionColor = new Color(1f, 0.8745098f, 0.5529412f, 0.5f);

	// Token: 0x04000AEB RID: 2795
	public List<EventDelegate> onSubmit = new List<EventDelegate>();

	// Token: 0x04000AEC RID: 2796
	public List<EventDelegate> onChange = new List<EventDelegate>();

	// Token: 0x04000AED RID: 2797
	public UIInput.OnValidate onValidate;

	// Token: 0x04000AEE RID: 2798
	[HideInInspector]
	[SerializeField]
	protected string mValue;

	// Token: 0x04000AEF RID: 2799
	[NonSerialized]
	protected string mDefaultText = string.Empty;

	// Token: 0x04000AF0 RID: 2800
	[NonSerialized]
	protected Color mDefaultColor = Color.white;

	// Token: 0x04000AF1 RID: 2801
	[NonSerialized]
	protected float mPosition;

	// Token: 0x04000AF2 RID: 2802
	[NonSerialized]
	protected bool mDoInit = true;

	// Token: 0x04000AF3 RID: 2803
	[NonSerialized]
	protected UIWidget.Pivot mPivot;

	// Token: 0x04000AF4 RID: 2804
	[NonSerialized]
	protected bool mLoadSavedValue = true;

	// Token: 0x04000AF5 RID: 2805
	protected static int mDrawStart;

	// Token: 0x04000AF6 RID: 2806
	protected static string mLastIME = string.Empty;

	// Token: 0x04000AF7 RID: 2807
	protected static TouchScreenKeyboard mKeyboard;

	// Token: 0x04000AF8 RID: 2808
	private static bool mWaitForKeyboard;

	// Token: 0x04000AF9 RID: 2809
	[NonSerialized]
	protected int mSelectionStart;

	// Token: 0x04000AFA RID: 2810
	[NonSerialized]
	protected int mSelectionEnd;

	// Token: 0x04000AFB RID: 2811
	[NonSerialized]
	protected UITexture mHighlight;

	// Token: 0x04000AFC RID: 2812
	[NonSerialized]
	protected UITexture mCaret;

	// Token: 0x04000AFD RID: 2813
	[NonSerialized]
	protected Texture2D mBlankTex;

	// Token: 0x04000AFE RID: 2814
	[NonSerialized]
	protected float mNextBlink;

	// Token: 0x04000AFF RID: 2815
	[NonSerialized]
	protected float mLastAlpha;

	// Token: 0x04000B00 RID: 2816
	[NonSerialized]
	protected string mCached = string.Empty;

	// Token: 0x04000B01 RID: 2817
	[NonSerialized]
	protected int mSelectMe = -1;

	// Token: 0x02000177 RID: 375
	public enum InputType
	{
		// Token: 0x04000B03 RID: 2819
		Standard,
		// Token: 0x04000B04 RID: 2820
		AutoCorrect,
		// Token: 0x04000B05 RID: 2821
		Password
	}

	// Token: 0x02000178 RID: 376
	public enum Validation
	{
		// Token: 0x04000B07 RID: 2823
		None,
		// Token: 0x04000B08 RID: 2824
		Integer,
		// Token: 0x04000B09 RID: 2825
		Float,
		// Token: 0x04000B0A RID: 2826
		Alphanumeric,
		// Token: 0x04000B0B RID: 2827
		Username,
		// Token: 0x04000B0C RID: 2828
		Name
	}

	// Token: 0x02000179 RID: 377
	public enum KeyboardType
	{
		// Token: 0x04000B0E RID: 2830
		Default,
		// Token: 0x04000B0F RID: 2831
		ASCIICapable,
		// Token: 0x04000B10 RID: 2832
		NumbersAndPunctuation,
		// Token: 0x04000B11 RID: 2833
		URL,
		// Token: 0x04000B12 RID: 2834
		NumberPad,
		// Token: 0x04000B13 RID: 2835
		PhonePad,
		// Token: 0x04000B14 RID: 2836
		NamePhonePad,
		// Token: 0x04000B15 RID: 2837
		EmailAddress
	}

	// Token: 0x0200017A RID: 378
	public enum OnReturnKey
	{
		// Token: 0x04000B17 RID: 2839
		Default,
		// Token: 0x04000B18 RID: 2840
		Submit,
		// Token: 0x04000B19 RID: 2841
		NewLine
	}

	// Token: 0x02000B4B RID: 2891
	// (Invoke) Token: 0x06005868 RID: 22632
	public delegate char OnValidate(string text, int charIndex, char addedChar);
}
