using System;

// Token: 0x02000AD3 RID: 2771
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Field, AllowMultiple = true)]
public class TutorialAttribute : Attribute
{
	// Token: 0x060054B2 RID: 21682 RVA: 0x001B54A0 File Offset: 0x001B36A0
	public TutorialAttribute(string displayName, string selectionPredicate = null, string editorMethod = null, bool endField = true, int highlightPositionRecursionDepth = -1, string highlightPositionMarkerName = null)
	{
		this.DisplayName = displayName;
		this.SelectionPredicate = selectionPredicate;
		this.EditorMethod = editorMethod;
		this.EndField = endField;
		this.HighlightPositionRecursionDepth = highlightPositionRecursionDepth;
		this.HighlightPositionMarkerName = highlightPositionMarkerName;
	}

	// Token: 0x17000D7D RID: 3453
	// (get) Token: 0x060054B3 RID: 21683 RVA: 0x001B54E0 File Offset: 0x001B36E0
	// (set) Token: 0x060054B4 RID: 21684 RVA: 0x001B54E8 File Offset: 0x001B36E8
	public string DisplayName { get; private set; }

	// Token: 0x17000D7E RID: 3454
	// (get) Token: 0x060054B5 RID: 21685 RVA: 0x001B54F4 File Offset: 0x001B36F4
	// (set) Token: 0x060054B6 RID: 21686 RVA: 0x001B54FC File Offset: 0x001B36FC
	public string SelectionPredicate { get; private set; }

	// Token: 0x17000D7F RID: 3455
	// (get) Token: 0x060054B7 RID: 21687 RVA: 0x001B5508 File Offset: 0x001B3708
	// (set) Token: 0x060054B8 RID: 21688 RVA: 0x001B5510 File Offset: 0x001B3710
	public string EditorMethod { get; private set; }

	// Token: 0x17000D80 RID: 3456
	// (get) Token: 0x060054B9 RID: 21689 RVA: 0x001B551C File Offset: 0x001B371C
	// (set) Token: 0x060054BA RID: 21690 RVA: 0x001B5524 File Offset: 0x001B3724
	public bool EndField { get; private set; }

	// Token: 0x17000D81 RID: 3457
	// (get) Token: 0x060054BB RID: 21691 RVA: 0x001B5530 File Offset: 0x001B3730
	// (set) Token: 0x060054BC RID: 21692 RVA: 0x001B5538 File Offset: 0x001B3738
	public int HighlightPositionRecursionDepth { get; private set; }

	// Token: 0x17000D82 RID: 3458
	// (get) Token: 0x060054BD RID: 21693 RVA: 0x001B5544 File Offset: 0x001B3744
	// (set) Token: 0x060054BE RID: 21694 RVA: 0x001B554C File Offset: 0x001B374C
	public string HighlightPositionMarkerName { get; private set; }
}
