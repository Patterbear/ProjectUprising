using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000D5 RID: 213
[AddComponentMenu("NGUI/Examples/HUD Text")]
public class HUDText : MonoBehaviour
{
	// Token: 0x0600079F RID: 1951 RVA: 0x00046288 File Offset: 0x00044488
	private static int Comparison(HUDText.Entry a, HUDText.Entry b)
	{
		if (a.movementStart < b.movementStart)
		{
			return -1;
		}
		if (a.movementStart > b.movementStart)
		{
			return 1;
		}
		return 0;
	}

	// Token: 0x170000BD RID: 189
	// (get) Token: 0x060007A0 RID: 1952 RVA: 0x000462BC File Offset: 0x000444BC
	public bool isVisible
	{
		get
		{
			return this.mList.Count != 0;
		}
	}

	// Token: 0x060007A1 RID: 1953 RVA: 0x000462D0 File Offset: 0x000444D0
	private HUDText.Entry Create()
	{
		if (this.mUnused.Count > 0)
		{
			HUDText.Entry entry = this.mUnused[this.mUnused.Count - 1];
			this.mUnused.RemoveAt(this.mUnused.Count - 1);
			entry.time = Time.realtimeSinceStartup;
			entry.label.depth = NGUITools.CalculateNextDepth(base.gameObject);
			NGUITools.SetActive(entry.label.gameObject, true);
			entry.offset = 0f;
			this.mList.Add(entry);
			return entry;
		}
		HUDText.Entry entry2 = new HUDText.Entry();
		entry2.time = Time.realtimeSinceStartup;
		entry2.label = NGUITools.AddWidget<UILabel>(base.gameObject);
		entry2.label.name = this.counter.ToString();
		entry2.label.effectStyle = this.effect;
		entry2.label.bitmapFont = this.font;
		entry2.label.cachedTransform.localScale = new Vector3(0.01f, 0.01f, 0.01f);
		this.mList.Add(entry2);
		this.counter++;
		return entry2;
	}

	// Token: 0x060007A2 RID: 1954 RVA: 0x00046404 File Offset: 0x00044604
	private void Delete(HUDText.Entry ent)
	{
		this.mList.Remove(ent);
		this.mUnused.Add(ent);
		NGUITools.SetActive(ent.label.gameObject, false);
	}

	// Token: 0x060007A3 RID: 1955 RVA: 0x0004643C File Offset: 0x0004463C
	public void Add(object obj, Color c, float stayDuration)
	{
		if (!base.enabled)
		{
			return;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		bool flag = false;
		float num = 0f;
		if (obj is float)
		{
			flag = true;
			num = (float)obj;
		}
		else if (obj is int)
		{
			flag = true;
			num = (float)((int)obj);
		}
		if (flag)
		{
			if (num == 0f)
			{
				return;
			}
			int i = this.mList.Count;
			while (i > 0)
			{
				HUDText.Entry entry = this.mList[--i];
				if (entry.time + 1f >= realtimeSinceStartup)
				{
					if (entry.val != 0f)
					{
						if (entry.val < 0f && num < 0f)
						{
							entry.val += num;
							entry.label.text = Mathf.RoundToInt(entry.val).ToString();
							return;
						}
						if (entry.val > 0f && num > 0f)
						{
							entry.val += num;
							entry.label.text = "+" + Mathf.RoundToInt(entry.val);
							return;
						}
					}
				}
			}
		}
		HUDText.Entry entry2 = this.Create();
		entry2.stay = stayDuration;
		entry2.label.color = c;
		entry2.val = num;
		if (flag)
		{
			entry2.label.text = ((num >= 0f) ? ("+" + Mathf.RoundToInt(entry2.val)) : Mathf.RoundToInt(entry2.val).ToString());
		}
		else
		{
			entry2.label.text = obj.ToString();
		}
		this.mList.Sort(new Comparison<HUDText.Entry>(HUDText.Comparison));
	}

	// Token: 0x060007A4 RID: 1956 RVA: 0x0004663C File Offset: 0x0004483C
	private void OnDisable()
	{
		int i = this.mList.Count;
		while (i > 0)
		{
			HUDText.Entry entry = this.mList[--i];
			if (entry.label != null)
			{
				entry.label.enabled = false;
			}
			else
			{
				this.mList.RemoveAt(i);
			}
		}
	}

	// Token: 0x060007A5 RID: 1957 RVA: 0x000466A0 File Offset: 0x000448A0
	private void Update()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		Keyframe[] keys = this.offsetCurve.keys;
		Keyframe[] keys2 = this.alphaCurve.keys;
		Keyframe[] keys3 = this.scaleCurve.keys;
		float time = keys[keys.Length - 1].time;
		float time2 = keys2[keys2.Length - 1].time;
		float time3 = keys3[keys3.Length - 1].time;
		float num = Mathf.Max(time3, Mathf.Max(time, time2));
		int i = this.mList.Count;
		while (i > 0)
		{
			HUDText.Entry entry = this.mList[--i];
			float num2 = realtimeSinceStartup - entry.movementStart;
			entry.offset = this.offsetCurve.Evaluate(num2);
			entry.label.alpha = this.alphaCurve.Evaluate(num2);
			float num3 = this.scaleCurve.Evaluate(realtimeSinceStartup - entry.time) * (float)entry.label.bitmapFont.defaultSize;
			if (num3 < 0.001f)
			{
				num3 = 0.001f;
			}
			entry.label.cachedTransform.localScale = new Vector3(num3, num3, num3);
			if (num2 > num)
			{
				this.Delete(entry);
			}
			else
			{
				entry.label.enabled = true;
			}
		}
		float num4 = 0f;
		int j = this.mList.Count;
		while (j > 0)
		{
			HUDText.Entry entry2 = this.mList[--j];
			num4 = Mathf.Max(num4, entry2.offset);
			entry2.label.cachedTransform.localPosition = new Vector3(0f, num4, 0f);
			num4 += Mathf.Round(entry2.label.cachedTransform.localScale.y);
		}
	}

	// Token: 0x040005DA RID: 1498
	public UIFont font;

	// Token: 0x040005DB RID: 1499
	public UILabel.Effect effect;

	// Token: 0x040005DC RID: 1500
	public AnimationCurve offsetCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(3f, 40f)
	});

	// Token: 0x040005DD RID: 1501
	public AnimationCurve alphaCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(1f, 1f),
		new Keyframe(3f, 0f)
	});

	// Token: 0x040005DE RID: 1502
	public AnimationCurve scaleCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(0.25f, 1f)
	});

	// Token: 0x040005DF RID: 1503
	private List<HUDText.Entry> mList = new List<HUDText.Entry>();

	// Token: 0x040005E0 RID: 1504
	private List<HUDText.Entry> mUnused = new List<HUDText.Entry>();

	// Token: 0x040005E1 RID: 1505
	private int counter;

	// Token: 0x020000D6 RID: 214
	protected class Entry
	{
		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060007A7 RID: 1959 RVA: 0x00046894 File Offset: 0x00044A94
		public float movementStart
		{
			get
			{
				return this.time + this.stay;
			}
		}

		// Token: 0x040005E2 RID: 1506
		public float time;

		// Token: 0x040005E3 RID: 1507
		public float stay;

		// Token: 0x040005E4 RID: 1508
		public float offset;

		// Token: 0x040005E5 RID: 1509
		public float val;

		// Token: 0x040005E6 RID: 1510
		public UILabel label;
	}
}
