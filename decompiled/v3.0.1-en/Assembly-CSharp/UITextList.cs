using System;
using System.Text;
using UnityEngine;

// Token: 0x0200018B RID: 395
[AddComponentMenu("NGUI/UI/Text List")]
public class UITextList : MonoBehaviour
{
	// Token: 0x17000223 RID: 547
	// (get) Token: 0x06000ED5 RID: 3797 RVA: 0x0007DE28 File Offset: 0x0007C028
	public bool isValid
	{
		get
		{
			return this.textLabel != null && this.textLabel.ambigiousFont != null;
		}
	}

	// Token: 0x17000224 RID: 548
	// (get) Token: 0x06000ED6 RID: 3798 RVA: 0x0007DE50 File Offset: 0x0007C050
	// (set) Token: 0x06000ED7 RID: 3799 RVA: 0x0007DE58 File Offset: 0x0007C058
	public float scrollValue
	{
		get
		{
			return this.mScroll;
		}
		set
		{
			value = Mathf.Clamp01(value);
			if (this.isValid && this.mScroll != value)
			{
				if (this.scrollBar != null)
				{
					this.scrollBar.value = value;
				}
				else
				{
					this.mScroll = value;
					this.UpdateVisibleText();
				}
			}
		}
	}

	// Token: 0x17000225 RID: 549
	// (get) Token: 0x06000ED8 RID: 3800 RVA: 0x0007DEB4 File Offset: 0x0007C0B4
	protected float lineHeight
	{
		get
		{
			return (!(this.textLabel != null)) ? 20f : ((float)(this.textLabel.fontSize + this.textLabel.spacingY));
		}
	}

	// Token: 0x17000226 RID: 550
	// (get) Token: 0x06000ED9 RID: 3801 RVA: 0x0007DEEC File Offset: 0x0007C0EC
	protected int scrollHeight
	{
		get
		{
			if (!this.isValid)
			{
				return 0;
			}
			int num = Mathf.FloorToInt((float)this.textLabel.height / this.lineHeight);
			return Mathf.Max(0, this.mTotalLines - num);
		}
	}

	// Token: 0x06000EDA RID: 3802 RVA: 0x0007DF30 File Offset: 0x0007C130
	public void Clear()
	{
		this.mParagraphs.Clear();
		this.UpdateVisibleText();
	}

	// Token: 0x06000EDB RID: 3803 RVA: 0x0007DF44 File Offset: 0x0007C144
	private void Start()
	{
		if (this.textLabel == null)
		{
			this.textLabel = base.GetComponentInChildren<UILabel>();
		}
		if (this.scrollBar != null)
		{
			EventDelegate.Add(this.scrollBar.onChange, new EventDelegate.Callback(this.OnScrollBar));
		}
		this.textLabel.overflowMethod = UILabel.Overflow.ClampContent;
		if (this.style == UITextList.Style.Chat)
		{
			this.textLabel.pivot = UIWidget.Pivot.BottomLeft;
			this.scrollValue = 1f;
		}
		else
		{
			this.textLabel.pivot = UIWidget.Pivot.TopLeft;
			this.scrollValue = 0f;
		}
	}

	// Token: 0x06000EDC RID: 3804 RVA: 0x0007DFE8 File Offset: 0x0007C1E8
	private void Update()
	{
		if (this.isValid && (this.textLabel.width != this.mLastWidth || this.textLabel.height != this.mLastHeight))
		{
			this.mLastWidth = this.textLabel.width;
			this.mLastHeight = this.textLabel.height;
			this.Rebuild();
		}
	}

	// Token: 0x06000EDD RID: 3805 RVA: 0x0007E054 File Offset: 0x0007C254
	public void OnScroll(float val)
	{
		int scrollHeight = this.scrollHeight;
		if (scrollHeight != 0)
		{
			val *= this.lineHeight;
			this.scrollValue = this.mScroll - val / (float)scrollHeight;
		}
	}

	// Token: 0x06000EDE RID: 3806 RVA: 0x0007E08C File Offset: 0x0007C28C
	public void OnDrag(Vector2 delta)
	{
		int scrollHeight = this.scrollHeight;
		if (scrollHeight != 0)
		{
			float num = delta.y / this.lineHeight;
			this.scrollValue = this.mScroll + num / (float)scrollHeight;
		}
	}

	// Token: 0x06000EDF RID: 3807 RVA: 0x0007E0C8 File Offset: 0x0007C2C8
	private void OnScrollBar()
	{
		this.mScroll = UIProgressBar.current.value;
		this.UpdateVisibleText();
	}

	// Token: 0x06000EE0 RID: 3808 RVA: 0x0007E0E0 File Offset: 0x0007C2E0
	public void Add(string text)
	{
		this.Add(text, true);
	}

	// Token: 0x06000EE1 RID: 3809 RVA: 0x0007E0EC File Offset: 0x0007C2EC
	protected void Add(string text, bool updateVisible)
	{
		UITextList.Paragraph paragraph;
		if (this.mParagraphs.size < this.paragraphHistory)
		{
			paragraph = new UITextList.Paragraph();
		}
		else
		{
			paragraph = this.mParagraphs[0];
			this.mParagraphs.RemoveAt(0);
		}
		paragraph.text = text;
		this.mParagraphs.Add(paragraph);
		this.Rebuild();
	}

	// Token: 0x06000EE2 RID: 3810 RVA: 0x0007E150 File Offset: 0x0007C350
	protected void Rebuild()
	{
		if (this.isValid)
		{
			this.textLabel.UpdateNGUIText();
			NGUIText.rectHeight = 1000000;
			this.mTotalLines = 0;
			for (int i = 0; i < this.mParagraphs.size; i++)
			{
				UITextList.Paragraph paragraph = this.mParagraphs.buffer[i];
				string text;
				NGUIText.WrapText(paragraph.text, out text);
				paragraph.lines = text.Split(new char[]
				{
					'\n'
				});
				this.mTotalLines += paragraph.lines.Length;
			}
			this.mTotalLines = 0;
			int j = 0;
			int size = this.mParagraphs.size;
			while (j < size)
			{
				this.mTotalLines += this.mParagraphs.buffer[j].lines.Length;
				j++;
			}
			if (this.scrollBar != null)
			{
				UIScrollBar uiscrollBar = this.scrollBar as UIScrollBar;
				if (uiscrollBar != null)
				{
					uiscrollBar.barSize = ((this.mTotalLines != 0) ? (1f - (float)this.scrollHeight / (float)this.mTotalLines) : 1f);
				}
			}
			this.UpdateVisibleText();
		}
	}

	// Token: 0x06000EE3 RID: 3811 RVA: 0x0007E294 File Offset: 0x0007C494
	protected void UpdateVisibleText()
	{
		if (this.isValid)
		{
			if (this.mTotalLines == 0)
			{
				this.textLabel.text = string.Empty;
				return;
			}
			int num = Mathf.FloorToInt((float)this.textLabel.height / this.lineHeight);
			int num2 = Mathf.Max(0, this.mTotalLines - num);
			int num3 = Mathf.RoundToInt(this.mScroll * (float)num2);
			if (num3 < 0)
			{
				num3 = 0;
			}
			StringBuilder stringBuilder = new StringBuilder();
			int num4 = 0;
			int size = this.mParagraphs.size;
			while (num > 0 && num4 < size)
			{
				UITextList.Paragraph paragraph = this.mParagraphs.buffer[num4];
				int num5 = 0;
				int num6 = paragraph.lines.Length;
				while (num > 0 && num5 < num6)
				{
					string value = paragraph.lines[num5];
					if (num3 > 0)
					{
						num3--;
					}
					else
					{
						if (stringBuilder.Length > 0)
						{
							stringBuilder.Append("\n");
						}
						stringBuilder.Append(value);
						num--;
					}
					num5++;
				}
				num4++;
			}
			this.textLabel.text = stringBuilder.ToString();
		}
	}

	// Token: 0x04000BCE RID: 3022
	public UILabel textLabel;

	// Token: 0x04000BCF RID: 3023
	public UIProgressBar scrollBar;

	// Token: 0x04000BD0 RID: 3024
	public UITextList.Style style;

	// Token: 0x04000BD1 RID: 3025
	public int paragraphHistory = 50;

	// Token: 0x04000BD2 RID: 3026
	protected char[] mSeparator = new char[]
	{
		'\n'
	};

	// Token: 0x04000BD3 RID: 3027
	protected BetterList<UITextList.Paragraph> mParagraphs = new BetterList<UITextList.Paragraph>();

	// Token: 0x04000BD4 RID: 3028
	protected float mScroll;

	// Token: 0x04000BD5 RID: 3029
	protected int mTotalLines;

	// Token: 0x04000BD6 RID: 3030
	protected int mLastWidth;

	// Token: 0x04000BD7 RID: 3031
	protected int mLastHeight;

	// Token: 0x0200018C RID: 396
	public enum Style
	{
		// Token: 0x04000BD9 RID: 3033
		Text,
		// Token: 0x04000BDA RID: 3034
		Chat
	}

	// Token: 0x0200018D RID: 397
	protected class Paragraph
	{
		// Token: 0x04000BDB RID: 3035
		public string text;

		// Token: 0x04000BDC RID: 3036
		public string[] lines;
	}
}
