using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000AC4 RID: 2756
public abstract class TooltipController : FusionScreenUI, ITooltipController
{
	// Token: 0x06005470 RID: 21616 RVA: 0x001B34DC File Offset: 0x001B16DC
	public virtual void Awake()
	{
		base.StartCoroutine(this.HideWhileRepositioning());
	}

	// Token: 0x06005471 RID: 21617 RVA: 0x001B34EC File Offset: 0x001B16EC
	public virtual void SetTooltipPosition(GameObject go)
	{
		this._currentTooltipArrow = this._tooltipArrow;
		this._targetPosition = go.transform.position;
		if (this.autoPosition)
		{
			if (this._targetPosition.x <= 0f)
			{
				this.FlipArrow();
			}
			Bounds bounds = NGUIMath.CalculateAbsoluteWidgetBounds(base.transform);
			if (this._targetPosition.x > 0f)
			{
				base.transform.position = this._targetPosition + new Vector3(base.transform.position.x - bounds.max.x, 0f, 0f);
				base.transform.localPosition += new Vector3(-this._panelOffsetX, 0f, 0f);
			}
			else
			{
				base.transform.position = this._targetPosition + new Vector3(base.transform.position.x - bounds.min.x, 0f, 0f);
				base.transform.localPosition += new Vector3(this._panelOffsetX, 0f, 0f);
			}
			bounds = NGUIMath.CalculateAbsoluteWidgetBounds(base.transform);
			this._tooltipContentObj.transform.position += new Vector3(0f, -(bounds.center.y - base.transform.position.y), 0f);
			this._tooltipContentObj.transform.localPosition += new Vector3(0f, this._panleOffsetY, 0f);
		}
		else
		{
			if (this._targetPosition.x > 0f)
			{
				this._offsetX = -this._panelOffsetX;
			}
			else
			{
				this._offsetX = this._panelOffsetX;
				this.FlipArrow();
			}
			base.transform.position = this._targetPosition + new Vector3(this._offsetX, 0f, 0f);
			this._tooltipContentObj.transform.position += new Vector3(0f, this._offsetY, 0f);
		}
		base.StartCoroutine(this.WaitAndForceOnScreen());
	}

	// Token: 0x06005472 RID: 21618 RVA: 0x001B377C File Offset: 0x001B197C
	public virtual void FlipArrow()
	{
		if (this.leftArrow != null)
		{
			this.leftArrow.SetActive(true);
			this._tooltipArrow.SetActive(false);
			this._currentTooltipArrow = this.leftArrow;
		}
		else
		{
			UIWidget component = this._tooltipArrow.GetComponent<UIWidget>();
			if (component != null)
			{
				component.ResetAnchors();
			}
			component.alpha = 0f;
			if (this != null && this._tooltipArrow != null)
			{
				this._tooltipArrow.transform.Rotate(Vector3.up * 180f);
				this._tooltipArrow.transform.localPosition = new Vector3(-this._tooltipArrow.transform.localPosition.x, 0f, 0f);
				component.alpha = 1f;
			}
		}
	}

	// Token: 0x06005473 RID: 21619 RVA: 0x001B386C File Offset: 0x001B1A6C
	protected IEnumerator HideWhileRepositioning()
	{
		UIPanel panel = base.GetComponent<UIPanel>();
		if (panel != null)
		{
			panel.alpha = 0f;
			yield return null;
			panel.alpha = 1f;
		}
		yield break;
	}

	// Token: 0x06005474 RID: 21620 RVA: 0x001B3888 File Offset: 0x001B1A88
	protected IEnumerator WaitAndForceOnScreen()
	{
		UIRect[] allrects = base.GetComponentsInChildren<UIRect>();
		foreach (UIRect rect in allrects)
		{
			rect.UpdateAnchors();
		}
		foreach (UIRectContainer cont in base.GetComponentsInChildren<UIRectContainer>())
		{
			cont.ForceRefreshBounds();
		}
		foreach (UIRect rect2 in allrects)
		{
			rect2.UpdateAnchors();
		}
		yield return null;
		this.ForceOnScreen();
		yield break;
	}

	// Token: 0x06005475 RID: 21621 RVA: 0x001B38A4 File Offset: 0x001B1AA4
	protected void ForceOnScreen()
	{
		Bounds bounds = NGUIMath.CalculateAbsoluteWidgetBounds(base.transform);
		Vector3[] worldCorners = UIHierarchyHelper.Instance.hudStaticContainer.GetComponent<UIPanel>().worldCorners;
		float y = worldCorners[2].y;
		float x = worldCorners[2].x;
		Vector3 center = bounds.center;
		Vector3 b = base.transform.position - center;
		if (bounds.max.y > y)
		{
			center.y = y - bounds.size.y / 2f;
		}
		else if (bounds.min.y < -y)
		{
			center.y = -y + bounds.size.y / 2f;
		}
		if (bounds.max.x > x)
		{
			center.x = x - bounds.size.x / 2f;
		}
		else if (bounds.min.x < -x)
		{
			center.x = -x + bounds.size.x / 2f;
		}
		base.transform.position = center + b;
		if (this._currentTooltipArrow != null)
		{
			Vector3 position = this._currentTooltipArrow.transform.position;
			position.y = this._targetPosition.y;
			this._currentTooltipArrow.transform.position = position;
		}
	}

	// Token: 0x040058FF RID: 22783
	public GameObject _tooltipContentObj;

	// Token: 0x04005900 RID: 22784
	public GameObject _tooltipArrow;

	// Token: 0x04005901 RID: 22785
	public GameObject leftArrow;

	// Token: 0x04005902 RID: 22786
	public bool autoPosition;

	// Token: 0x04005903 RID: 22787
	public float _panelOffsetX = 0.8f;

	// Token: 0x04005904 RID: 22788
	public float _panleOffsetY = 0.3f;

	// Token: 0x04005905 RID: 22789
	protected float _offsetX;

	// Token: 0x04005906 RID: 22790
	protected float _offsetY;

	// Token: 0x04005907 RID: 22791
	private GameObject _currentTooltipArrow;

	// Token: 0x04005908 RID: 22792
	private Vector3 _targetPosition;
}
