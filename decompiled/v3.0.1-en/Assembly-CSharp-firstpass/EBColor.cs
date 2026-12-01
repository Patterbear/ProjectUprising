using System;
using UnityEngine;

// Token: 0x020002D0 RID: 720
public struct EBColor
{
	// Token: 0x060010B0 RID: 4272 RVA: 0x00044978 File Offset: 0x00042B78
	public EBColor(Color c)
	{
		this.rgba = new float[]
		{
			c.r,
			c.g,
			c.b,
			c.a
		};
	}

	// Token: 0x060010B1 RID: 4273 RVA: 0x000449BC File Offset: 0x00042BBC
	public EBColor(float i)
	{
		this.rgba = new float[]
		{
			i,
			i,
			i,
			1f
		};
	}

	// Token: 0x060010B2 RID: 4274 RVA: 0x000449EC File Offset: 0x00042BEC
	public EBColor(float r, float g, float b)
	{
		this.rgba = new float[]
		{
			r,
			g,
			b,
			1f
		};
	}

	// Token: 0x060010B3 RID: 4275 RVA: 0x00044A1C File Offset: 0x00042C1C
	public EBColor(float r, float g, float b, float a)
	{
		this.rgba = new float[]
		{
			r,
			g,
			b,
			a
		};
	}

	// Token: 0x170001CD RID: 461
	// (get) Token: 0x060010B4 RID: 4276 RVA: 0x00044A3C File Offset: 0x00042C3C
	// (set) Token: 0x060010B5 RID: 4277 RVA: 0x00044A48 File Offset: 0x00042C48
	public float r
	{
		get
		{
			return this.rgba[0];
		}
		set
		{
			this.rgba[0] = value;
		}
	}

	// Token: 0x170001CE RID: 462
	// (get) Token: 0x060010B6 RID: 4278 RVA: 0x00044A54 File Offset: 0x00042C54
	// (set) Token: 0x060010B7 RID: 4279 RVA: 0x00044A60 File Offset: 0x00042C60
	public float g
	{
		get
		{
			return this.rgba[1];
		}
		set
		{
			this.rgba[1] = value;
		}
	}

	// Token: 0x170001CF RID: 463
	// (get) Token: 0x060010B8 RID: 4280 RVA: 0x00044A6C File Offset: 0x00042C6C
	// (set) Token: 0x060010B9 RID: 4281 RVA: 0x00044A78 File Offset: 0x00042C78
	public float b
	{
		get
		{
			return this.rgba[2];
		}
		set
		{
			this.rgba[2] = value;
		}
	}

	// Token: 0x170001D0 RID: 464
	// (get) Token: 0x060010BA RID: 4282 RVA: 0x00044A84 File Offset: 0x00042C84
	// (set) Token: 0x060010BB RID: 4283 RVA: 0x00044A90 File Offset: 0x00042C90
	public float a
	{
		get
		{
			return this.rgba[3];
		}
		set
		{
			this.rgba[3] = value;
		}
	}

	// Token: 0x170001D1 RID: 465
	public float this[int i]
	{
		get
		{
			return this.rgba[i];
		}
		set
		{
			this.rgba[i] = value;
		}
	}

	// Token: 0x060010BE RID: 4286 RVA: 0x00044AB4 File Offset: 0x00042CB4
	public void Saturate()
	{
		this.r = Mathf.Clamp01(this.r);
		this.g = Mathf.Clamp01(this.g);
		this.b = Mathf.Clamp01(this.b);
		this.a = Mathf.Clamp01(this.a);
	}

	// Token: 0x060010BF RID: 4287 RVA: 0x00044B08 File Offset: 0x00042D08
	public EBColor Saturated()
	{
		return new EBColor(Mathf.Clamp01(this.r), Mathf.Clamp01(this.g), Mathf.Clamp01(this.b), Mathf.Clamp01(this.a));
	}

	// Token: 0x060010C0 RID: 4288 RVA: 0x00044B48 File Offset: 0x00042D48
	public float Luminance()
	{
		return this.r * 0.299f + this.g * 0.587f + this.b * 0.114f;
	}

	// Token: 0x060010C1 RID: 4289 RVA: 0x00044B7C File Offset: 0x00042D7C
	public static EBColor Lerp(EBColor c1, EBColor c2, float f)
	{
		return new EBColor(Mathf.Lerp(c1.r, c2.r, f), Mathf.Lerp(c1.g, c2.g, f), Mathf.Lerp(c1.b, c2.b, f), Mathf.Lerp(c1.a, c2.a, f));
	}

	// Token: 0x060010C2 RID: 4290 RVA: 0x00044BE0 File Offset: 0x00042DE0
	public static EBColor Min(EBColor c1, EBColor c2)
	{
		return new EBColor(Mathf.Min(c1.r, c2.r), Mathf.Min(c1.g, c2.g), Mathf.Min(c1.b, c2.b), Mathf.Min(c1.a, c2.a));
	}

	// Token: 0x060010C3 RID: 4291 RVA: 0x00044C40 File Offset: 0x00042E40
	public static EBColor Max(EBColor c1, EBColor c2)
	{
		return new EBColor(Mathf.Max(c1.r, c2.r), Mathf.Max(c1.g, c2.g), Mathf.Max(c1.b, c2.b), Mathf.Max(c1.a, c2.a));
	}

	// Token: 0x060010C4 RID: 4292 RVA: 0x00044CA0 File Offset: 0x00042EA0
	public static EBColor Pow(EBColor c, float exponent)
	{
		return new EBColor(Mathf.Pow(c.r, exponent), Mathf.Pow(c.g, exponent), Mathf.Pow(c.b, exponent), Mathf.Pow(c.a, exponent));
	}

	// Token: 0x060010C5 RID: 4293 RVA: 0x00044CE8 File Offset: 0x00042EE8
	public static EBColor Abs(EBColor c)
	{
		return new EBColor(Mathf.Abs(c.r), Mathf.Abs(c.g), Mathf.Abs(c.b), Mathf.Abs(c.a));
	}

	// Token: 0x060010C6 RID: 4294 RVA: 0x00044D2C File Offset: 0x00042F2C
	public static float Dot(EBColor c1, EBColor c2)
	{
		return c1.r * c2.r + c1.g * c2.g + c1.b * c2.b + c1.a * c2.a;
	}

	// Token: 0x060010C7 RID: 4295 RVA: 0x00044D78 File Offset: 0x00042F78
	public static EBColor FromTemperature(float kelvin)
	{
		EBColor result = new EBColor(1f);
		kelvin = Mathf.Clamp(kelvin, 1000f, 40000f) / 100f;
		if (kelvin < 66f)
		{
			result.r = 1f;
		}
		else
		{
			float num = kelvin - 55f;
			result.r = Mathf.Clamp01(1.3803016f + 0.00044786846f * num - 0.15785751f * Mathf.Log(num));
		}
		if (kelvin < 66f)
		{
			float num2 = kelvin - 2f;
			result.g = Mathf.Clamp01(-0.60884255f - 0.0017489f * num2 + 0.40977317f * Mathf.Log(num2));
		}
		else
		{
			float num3 = kelvin - 50f;
			result.g = Mathf.Clamp01(1.2762722f + 0.0003115081f * num3 - 0.11013842f * Mathf.Log(num3));
		}
		if (kelvin >= 66f)
		{
			result.b = 1f;
		}
		else if (kelvin <= 20f)
		{
			result.b = 0f;
		}
		else
		{
			float num4 = kelvin - 10f;
			result.b = Mathf.Clamp01(-0.9990955f + 0.0032447434f * num4 + 0.45364684f * Mathf.Log(num4));
		}
		return result;
	}

	// Token: 0x060010C8 RID: 4296 RVA: 0x00044ECC File Offset: 0x000430CC
	public static float EstimateTemperature(EBColor color)
	{
		float num = 1f;
		float num2 = 1000f;
		for (float num3 = 1000f; num3 < 40000f; num3 += 100f)
		{
			float num4 = EBColor.Distance(EBColor.FromTemperature(num3), color);
			if (num4 < num)
			{
				num2 = num3;
				num = num4;
			}
		}
		float num5 = Mathf.Max(1000f, num2 - 50f);
		float num6 = Mathf.Min(40000f, num2 + 50f);
		for (float num7 = num5; num7 <= num6; num7 += 1f)
		{
			float num8 = EBColor.Distance(EBColor.FromTemperature(num7), color);
			if (num8 < num)
			{
				num2 = num7;
				num = num8;
			}
		}
		return num2;
	}

	// Token: 0x060010C9 RID: 4297 RVA: 0x00044F80 File Offset: 0x00043180
	public static float Distance(EBColor c1, EBColor c2)
	{
		EBColor c3 = new EBColor(0.299f, 0.587f, 0.114f, 0f);
		return EBColor.Dot(c3, EBColor.Abs(c1 - c2));
	}

	// Token: 0x060010CA RID: 4298 RVA: 0x00044FBC File Offset: 0x000431BC
	public Texture2D AsTexture(int width, int height)
	{
		Texture2D texture2D = new Texture2D(width, height);
		for (int i = 0; i < width; i++)
		{
			for (int j = 0; j < width; j++)
			{
				texture2D.SetPixel(i, j, (Color)this);
			}
		}
		texture2D.Apply();
		return texture2D;
	}

	// Token: 0x060010CB RID: 4299 RVA: 0x00045010 File Offset: 0x00043210
	public override bool Equals(object o)
	{
		bool result;
		try
		{
			result = (this == (EBColor)o);
		}
		catch
		{
			result = false;
		}
		return result;
	}

	// Token: 0x060010CC RID: 4300 RVA: 0x00045064 File Offset: 0x00043264
	public override int GetHashCode()
	{
		return (this.r + this.g + this.b + this.a).GetHashCode();
	}

	// Token: 0x060010CD RID: 4301 RVA: 0x00045094 File Offset: 0x00043294
	public string ToString(string format)
	{
		return string.Concat(new string[]
		{
			this.r.ToString(format),
			", ",
			this.g.ToString(format),
			", ",
			this.b.ToString(format),
			", ",
			this.a.ToString(format)
		});
	}

	// Token: 0x060010CE RID: 4302 RVA: 0x0004510C File Offset: 0x0004330C
	public override string ToString()
	{
		return this.ToString("0.00");
	}

	// Token: 0x170001D2 RID: 466
	// (get) Token: 0x060010CF RID: 4303 RVA: 0x0004511C File Offset: 0x0004331C
	public static EBColor Black
	{
		get
		{
			return new EBColor(0f, 0f, 0f, 1f);
		}
	}

	// Token: 0x170001D3 RID: 467
	// (get) Token: 0x060010D0 RID: 4304 RVA: 0x00045138 File Offset: 0x00043338
	public static EBColor White
	{
		get
		{
			return new EBColor(1f, 1f, 1f, 1f);
		}
	}

	// Token: 0x060010D1 RID: 4305 RVA: 0x00045154 File Offset: 0x00043354
	public static implicit operator EBColor(Color c)
	{
		return new EBColor(c);
	}

	// Token: 0x060010D2 RID: 4306 RVA: 0x0004515C File Offset: 0x0004335C
	public static implicit operator EBColor(Vector4 v)
	{
		return new EBColor(v.x, v.y, v.z, v.w);
	}

	// Token: 0x060010D3 RID: 4307 RVA: 0x00045180 File Offset: 0x00043380
	public static explicit operator Color(EBColor c)
	{
		return new Color(c.r, c.g, c.b, c.a);
	}

	// Token: 0x060010D4 RID: 4308 RVA: 0x000451B0 File Offset: 0x000433B0
	public static explicit operator Vector4(EBColor c)
	{
		return new Vector4(c.r, c.g, c.b, c.a);
	}

	// Token: 0x060010D5 RID: 4309 RVA: 0x000451E0 File Offset: 0x000433E0
	public static EBColor operator +(EBColor c1, EBColor c2)
	{
		return new EBColor(c1.r + c2.r, c1.g + c2.g, c1.b + c2.b, c1.a + c2.a);
	}

	// Token: 0x060010D6 RID: 4310 RVA: 0x00045230 File Offset: 0x00043430
	public static EBColor operator +(Color c1, EBColor c2)
	{
		return new EBColor(c1.r + c2.r, c1.g + c2.g, c1.b + c2.b, c1.a + c2.a);
	}

	// Token: 0x060010D7 RID: 4311 RVA: 0x00045280 File Offset: 0x00043480
	public static EBColor operator +(EBColor c1, Color c2)
	{
		return new EBColor(c1.r + c2.r, c1.g + c2.g, c1.b + c2.b, c1.a + c2.a);
	}

	// Token: 0x060010D8 RID: 4312 RVA: 0x000452D0 File Offset: 0x000434D0
	public static EBColor operator +(float f1, EBColor c2)
	{
		return new EBColor(f1 + c2.r, f1 + c2.g, f1 + c2.b, f1 + c2.a);
	}

	// Token: 0x060010D9 RID: 4313 RVA: 0x00045308 File Offset: 0x00043508
	public static EBColor operator +(EBColor c1, float f2)
	{
		return new EBColor(c1.r + f2, c1.g + f2, c1.b + f2, c1.a + f2);
	}

	// Token: 0x060010DA RID: 4314 RVA: 0x00045340 File Offset: 0x00043540
	public static EBColor operator -(EBColor c1, EBColor c2)
	{
		return new EBColor(c1.r - c2.r, c1.g - c2.g, c1.b - c2.b, c1.a - c2.a);
	}

	// Token: 0x060010DB RID: 4315 RVA: 0x00045390 File Offset: 0x00043590
	public static EBColor operator -(Color c1, EBColor c2)
	{
		return new EBColor(c1.r - c2.r, c1.g - c2.g, c1.b - c2.b, c1.a - c2.a);
	}

	// Token: 0x060010DC RID: 4316 RVA: 0x000453E0 File Offset: 0x000435E0
	public static EBColor operator -(EBColor c1, Color c2)
	{
		return new EBColor(c1.r - c2.r, c1.g - c2.g, c1.b - c2.b, c1.a - c2.a);
	}

	// Token: 0x060010DD RID: 4317 RVA: 0x00045430 File Offset: 0x00043630
	public static EBColor operator -(float f1, EBColor c2)
	{
		return new EBColor(f1 - c2.r, f1 - c2.g, f1 - c2.b, f1 - c2.a);
	}

	// Token: 0x060010DE RID: 4318 RVA: 0x00045468 File Offset: 0x00043668
	public static EBColor operator -(EBColor c1, float f2)
	{
		return new EBColor(c1.r - f2, c1.g - f2, c1.b - f2, c1.a - f2);
	}

	// Token: 0x060010DF RID: 4319 RVA: 0x000454A0 File Offset: 0x000436A0
	public static EBColor operator *(EBColor c1, EBColor c2)
	{
		return new EBColor(c1.r * c2.r, c1.g * c2.g, c1.b * c2.b, c1.a * c2.a);
	}

	// Token: 0x060010E0 RID: 4320 RVA: 0x000454F0 File Offset: 0x000436F0
	public static EBColor operator *(Color c1, EBColor c2)
	{
		return new EBColor(c1.r * c2.r, c1.g * c2.g, c1.b * c2.b, c1.a * c2.a);
	}

	// Token: 0x060010E1 RID: 4321 RVA: 0x00045540 File Offset: 0x00043740
	public static EBColor operator *(EBColor c1, Color c2)
	{
		return new EBColor(c1.r * c2.r, c1.g * c2.g, c1.b * c2.b, c1.a * c2.a);
	}

	// Token: 0x060010E2 RID: 4322 RVA: 0x00045590 File Offset: 0x00043790
	public static EBColor operator *(float f1, EBColor c2)
	{
		return new EBColor(f1 * c2.r, f1 * c2.g, f1 * c2.b, f1 * c2.a);
	}

	// Token: 0x060010E3 RID: 4323 RVA: 0x000455C8 File Offset: 0x000437C8
	public static EBColor operator *(EBColor c1, float f2)
	{
		return new EBColor(c1.r * f2, c1.g * f2, c1.b * f2, c1.a * f2);
	}

	// Token: 0x060010E4 RID: 4324 RVA: 0x00045600 File Offset: 0x00043800
	public static EBColor operator /(EBColor c1, EBColor c2)
	{
		return new EBColor(c1.r / c2.r, c1.g / c2.g, c1.b / c2.b, c1.a / c2.a);
	}

	// Token: 0x060010E5 RID: 4325 RVA: 0x00045650 File Offset: 0x00043850
	public static EBColor operator /(Color c1, EBColor c2)
	{
		return new EBColor(c1.r / c2.r, c1.g / c2.g, c1.b / c2.b, c1.a / c2.a);
	}

	// Token: 0x060010E6 RID: 4326 RVA: 0x000456A0 File Offset: 0x000438A0
	public static EBColor operator /(EBColor c1, Color c2)
	{
		return new EBColor(c1.r / c2.r, c1.g / c2.g, c1.b / c2.b, c1.a / c2.a);
	}

	// Token: 0x060010E7 RID: 4327 RVA: 0x000456F0 File Offset: 0x000438F0
	public static EBColor operator /(float f1, EBColor c2)
	{
		return new EBColor(f1 / c2.r, f1 / c2.g, f1 / c2.b, f1 / c2.a);
	}

	// Token: 0x060010E8 RID: 4328 RVA: 0x00045728 File Offset: 0x00043928
	public static EBColor operator /(EBColor c1, float f2)
	{
		return new EBColor(c1.r / f2, c1.g / f2, c1.b / f2, c1.a / f2);
	}

	// Token: 0x060010E9 RID: 4329 RVA: 0x00045760 File Offset: 0x00043960
	public static bool operator ==(EBColor c1, EBColor c2)
	{
		return c1.r == c2.r && c1.g == c2.g && c1.b == c2.b && c1.a == c2.a;
	}

	// Token: 0x060010EA RID: 4330 RVA: 0x000457BC File Offset: 0x000439BC
	public static bool operator !=(EBColor c1, EBColor c2)
	{
		return c1.r != c2.r || c1.g != c2.g || c1.b != c2.b || c1.a != c2.a;
	}

	// Token: 0x04000BF8 RID: 3064
	public const float MIN_KELVIN = 1000f;

	// Token: 0x04000BF9 RID: 3065
	public const float MAX_KELVIN = 40000f;

	// Token: 0x04000BFA RID: 3066
	private float[] rgba;
}
