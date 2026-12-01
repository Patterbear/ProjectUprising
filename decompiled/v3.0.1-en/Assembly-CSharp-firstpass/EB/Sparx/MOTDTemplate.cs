using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000560 RID: 1376
	public class MOTDTemplate
	{
		// Token: 0x060024DA RID: 9434 RVA: 0x00097AEC File Offset: 0x00095CEC
		public MOTDTemplate(Hashtable data = null)
		{
			this.Name = string.Empty;
			this.Title = string.Empty;
			this.CallToAction = string.Empty;
			this.ActionButton = string.Empty;
			this.ActionImage = string.Empty;
			this.ActionColour = Color.white;
			this.Params = new Hashtable();
			this.CDN = string.Empty;
			if (data != null)
			{
				this.Name = Dot.String("name", data, string.Empty);
				this.Title = Dot.String("title", data, string.Empty);
				this.CallToAction = Dot.String("calltoaction", data, string.Empty);
				this.ActionButton = Dot.String("actionbutton", data, string.Empty);
				this.CDN = Dot.String("cdn", data, string.Empty);
				this.ActionImage = Dot.String("actionimage", data, string.Empty);
				if (!string.IsNullOrEmpty(this.ActionImage))
				{
					this.ActionImage = Uri.Combine(this.CDN, this.ActionImage);
				}
				this.ActionColour = Dot.Colour("actioncolour", data, Color.white);
				this.Params = Dot.Object("params", data, Dot.EmptyObject);
			}
		}

		// Token: 0x060024DB RID: 9435 RVA: 0x00097C34 File Offset: 0x00095E34
		public string GetParamAsImage(string param)
		{
			string result = string.Empty;
			string text = Dot.String(param, this.Params, string.Empty);
			if (!string.IsNullOrEmpty(text))
			{
				bool flag = Dot.Bool(param + "_s3", this.Params, true);
				if (flag)
				{
					if (!string.IsNullOrEmpty(this.CDN))
					{
						try
						{
							result = Uri.Combine(this.CDN, text);
						}
						catch (ArgumentException ex)
						{
							Debug.LogError(string.Concat(new string[]
							{
								"Bad data: ",
								ex.Message,
								" CDN: ",
								this.CDN,
								" value: ",
								text
							}), new object[0]);
						}
						catch (Exception ex2)
						{
							Debug.LogError(string.Concat(new string[]
							{
								"exception: ",
								ex2.Message,
								" CDN: ",
								this.CDN,
								" value: ",
								text
							}), new object[0]);
						}
					}
				}
				else
				{
					result = text;
				}
			}
			return result;
		}

		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x060024DC RID: 9436 RVA: 0x00097D78 File Offset: 0x00095F78
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Name);
			}
		}

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x060024DD RID: 9437 RVA: 0x00097D88 File Offset: 0x00095F88
		// (set) Token: 0x060024DE RID: 9438 RVA: 0x00097D90 File Offset: 0x00095F90
		public string Name { get; private set; }

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x060024DF RID: 9439 RVA: 0x00097D9C File Offset: 0x00095F9C
		// (set) Token: 0x060024E0 RID: 9440 RVA: 0x00097DA4 File Offset: 0x00095FA4
		public string Title { get; private set; }

		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x060024E1 RID: 9441 RVA: 0x00097DB0 File Offset: 0x00095FB0
		// (set) Token: 0x060024E2 RID: 9442 RVA: 0x00097DB8 File Offset: 0x00095FB8
		public string CallToAction { get; private set; }

		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x060024E3 RID: 9443 RVA: 0x00097DC4 File Offset: 0x00095FC4
		// (set) Token: 0x060024E4 RID: 9444 RVA: 0x00097DCC File Offset: 0x00095FCC
		public string ActionButton { get; private set; }

		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x060024E5 RID: 9445 RVA: 0x00097DD8 File Offset: 0x00095FD8
		// (set) Token: 0x060024E6 RID: 9446 RVA: 0x00097DE0 File Offset: 0x00095FE0
		public string ActionImage { get; private set; }

		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x060024E7 RID: 9447 RVA: 0x00097DEC File Offset: 0x00095FEC
		// (set) Token: 0x060024E8 RID: 9448 RVA: 0x00097DF4 File Offset: 0x00095FF4
		public Color ActionColour { get; private set; }

		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x060024E9 RID: 9449 RVA: 0x00097E00 File Offset: 0x00096000
		// (set) Token: 0x060024EA RID: 9450 RVA: 0x00097E08 File Offset: 0x00096008
		private string CDN { get; set; }

		// Token: 0x040016FD RID: 5885
		public readonly Hashtable Params;
	}
}
