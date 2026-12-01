using System;
using UnityEngine;

// Token: 0x0200010E RID: 270
[AddComponentMenu("NGUI/Interaction/Key Binding")]
public class UIKeyBinding : MonoBehaviour
{
	// Token: 0x06000966 RID: 2406 RVA: 0x0005482C File Offset: 0x00052A2C
	private void Start()
	{
		UIInput component = base.GetComponent<UIInput>();
		this.mIsInput = (component != null);
		if (component != null)
		{
			EventDelegate.Add(component.onSubmit, new EventDelegate.Callback(this.OnSubmit));
		}
	}

	// Token: 0x06000967 RID: 2407 RVA: 0x00054874 File Offset: 0x00052A74
	private void OnSubmit()
	{
		if (UICamera.currentKey == this.keyCode && this.IsModifierActive())
		{
			this.mIgnoreUp = true;
		}
	}

	// Token: 0x06000968 RID: 2408 RVA: 0x000548A4 File Offset: 0x00052AA4
	private bool IsModifierActive()
	{
		if (this.modifier == UIKeyBinding.Modifier.None)
		{
			return true;
		}
		if (this.modifier == UIKeyBinding.Modifier.Alt)
		{
			if (Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt))
			{
				return true;
			}
		}
		else if (this.modifier == UIKeyBinding.Modifier.Control)
		{
			if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl))
			{
				return true;
			}
		}
		else if (this.modifier == UIKeyBinding.Modifier.Shift && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)))
		{
			return true;
		}
		return false;
	}

	// Token: 0x06000969 RID: 2409 RVA: 0x00054950 File Offset: 0x00052B50
	private void Update()
	{
		if (this.keyCode == KeyCode.None || !this.IsModifierActive())
		{
			return;
		}
		if (this.action == UIKeyBinding.Action.PressAndClick)
		{
			if (UICamera.inputHasFocus)
			{
				return;
			}
			UICamera.currentTouch = UICamera.controller;
			UICamera.currentScheme = UICamera.ControlScheme.Mouse;
			UICamera.currentTouch.current = base.gameObject;
			if (Input.GetKeyDown(this.keyCode))
			{
				this.mPress = true;
				UICamera.Notify(base.gameObject, "OnPress", true);
			}
			if (Input.GetKeyUp(this.keyCode))
			{
				UICamera.Notify(base.gameObject, "OnPress", false);
				if (this.mPress)
				{
					UICamera.Notify(base.gameObject, "OnClick", null);
					this.mPress = false;
				}
			}
			UICamera.currentTouch.current = null;
		}
		else if (this.action == UIKeyBinding.Action.Select && Input.GetKeyUp(this.keyCode))
		{
			if (this.mIsInput)
			{
				if (!this.mIgnoreUp && !UICamera.inputHasFocus)
				{
					UICamera.selectedObject = base.gameObject;
				}
				this.mIgnoreUp = false;
			}
			else
			{
				UICamera.selectedObject = base.gameObject;
			}
		}
	}

	// Token: 0x04000779 RID: 1913
	public KeyCode keyCode;

	// Token: 0x0400077A RID: 1914
	public UIKeyBinding.Modifier modifier;

	// Token: 0x0400077B RID: 1915
	public UIKeyBinding.Action action;

	// Token: 0x0400077C RID: 1916
	private bool mIgnoreUp;

	// Token: 0x0400077D RID: 1917
	private bool mIsInput;

	// Token: 0x0400077E RID: 1918
	private bool mPress;

	// Token: 0x0200010F RID: 271
	public enum Action
	{
		// Token: 0x04000780 RID: 1920
		PressAndClick,
		// Token: 0x04000781 RID: 1921
		Select
	}

	// Token: 0x02000110 RID: 272
	public enum Modifier
	{
		// Token: 0x04000783 RID: 1923
		None,
		// Token: 0x04000784 RID: 1924
		Shift,
		// Token: 0x04000785 RID: 1925
		Control,
		// Token: 0x04000786 RID: 1926
		Alt
	}
}
