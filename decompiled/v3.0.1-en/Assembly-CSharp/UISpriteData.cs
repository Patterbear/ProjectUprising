using System;

// Token: 0x02000188 RID: 392
[Serializable]
public class UISpriteData
{
	// Token: 0x17000221 RID: 545
	// (get) Token: 0x06000EC7 RID: 3783 RVA: 0x0007D2EC File Offset: 0x0007B4EC
	public bool hasBorder
	{
		get
		{
			return (this.borderLeft | this.borderRight | this.borderTop | this.borderBottom) != 0;
		}
	}

	// Token: 0x17000222 RID: 546
	// (get) Token: 0x06000EC8 RID: 3784 RVA: 0x0007D310 File Offset: 0x0007B510
	public bool hasPadding
	{
		get
		{
			return (this.paddingLeft | this.paddingRight | this.paddingTop | this.paddingBottom) != 0;
		}
	}

	// Token: 0x06000EC9 RID: 3785 RVA: 0x0007D334 File Offset: 0x0007B534
	public void SetRect(int x, int y, int width, int height)
	{
		this.x = x;
		this.y = y;
		this.width = width;
		this.height = height;
	}

	// Token: 0x06000ECA RID: 3786 RVA: 0x0007D354 File Offset: 0x0007B554
	public void SetPadding(int left, int bottom, int right, int top)
	{
		this.paddingLeft = left;
		this.paddingBottom = bottom;
		this.paddingRight = right;
		this.paddingTop = top;
	}

	// Token: 0x06000ECB RID: 3787 RVA: 0x0007D374 File Offset: 0x0007B574
	public void SetBorder(int left, int bottom, int right, int top)
	{
		this.borderLeft = left;
		this.borderBottom = bottom;
		this.borderRight = right;
		this.borderTop = top;
	}

	// Token: 0x06000ECC RID: 3788 RVA: 0x0007D394 File Offset: 0x0007B594
	public void CopyFrom(UISpriteData sd)
	{
		this.name = sd.name;
		this.x = sd.x;
		this.y = sd.y;
		this.width = sd.width;
		this.height = sd.height;
		this.borderLeft = sd.borderLeft;
		this.borderRight = sd.borderRight;
		this.borderTop = sd.borderTop;
		this.borderBottom = sd.borderBottom;
		this.paddingLeft = sd.paddingLeft;
		this.paddingRight = sd.paddingRight;
		this.paddingTop = sd.paddingTop;
		this.paddingBottom = sd.paddingBottom;
	}

	// Token: 0x06000ECD RID: 3789 RVA: 0x0007D440 File Offset: 0x0007B640
	public void CopyBorderFrom(UISpriteData sd)
	{
		this.borderLeft = sd.borderLeft;
		this.borderRight = sd.borderRight;
		this.borderTop = sd.borderTop;
		this.borderBottom = sd.borderBottom;
	}

	// Token: 0x04000BA9 RID: 2985
	public string name = "Sprite";

	// Token: 0x04000BAA RID: 2986
	public int x;

	// Token: 0x04000BAB RID: 2987
	public int y;

	// Token: 0x04000BAC RID: 2988
	public int width;

	// Token: 0x04000BAD RID: 2989
	public int height;

	// Token: 0x04000BAE RID: 2990
	public int borderLeft;

	// Token: 0x04000BAF RID: 2991
	public int borderRight;

	// Token: 0x04000BB0 RID: 2992
	public int borderTop;

	// Token: 0x04000BB1 RID: 2993
	public int borderBottom;

	// Token: 0x04000BB2 RID: 2994
	public int paddingLeft;

	// Token: 0x04000BB3 RID: 2995
	public int paddingRight;

	// Token: 0x04000BB4 RID: 2996
	public int paddingTop;

	// Token: 0x04000BB5 RID: 2997
	public int paddingBottom;
}
