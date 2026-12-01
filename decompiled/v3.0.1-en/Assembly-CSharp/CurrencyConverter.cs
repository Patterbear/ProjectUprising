using System;
using System.Threading;
using UnityEngine;

// Token: 0x020002C3 RID: 707
public static class CurrencyConverter
{
	// Token: 0x060017CB RID: 6091 RVA: 0x000A6B6C File Offset: 0x000A4D6C
	public static void ConvertToUSCurrency(decimal amountInNonUSD, string fromCurrency, CurrencyConverter.ConversionToUSDollarsDelegate dollarsCallback, CurrencyConverter.ConversionToUSCentsDelegate centsCallback)
	{
		if (dollarsCallback != null || centsCallback != null)
		{
			if (CurrencyConverter._conversions == null || DateTime.Today != CurrencyConverter._lastCached)
			{
				CurrencyConverter.CacheConversions();
			}
			decimal num = CurrencyConverter.ConvertToUSD(amountInNonUSD, fromCurrency);
			if (dollarsCallback != null)
			{
				dollarsCallback(num);
			}
			if (centsCallback != null)
			{
				decimal amountInUSCents = Math.Round(num * 100m, 0, MidpointRounding.ToEven);
				centsCallback(amountInUSCents);
			}
		}
	}

	// Token: 0x060017CC RID: 6092 RVA: 0x000A6BE0 File Offset: 0x000A4DE0
	private static decimal ConvertToUSD(decimal amountInNONUSD, string fromCurrency)
	{
		if (string.IsNullOrEmpty(fromCurrency) || fromCurrency.Length != 3)
		{
			throw new ArgumentException("CurrencyConverter.ConvertToUSD() : bad three digit currency code");
		}
		string value = "USD," + fromCurrency;
		int i = 0;
		while (i < CurrencyConverter._conversions.Length)
		{
			if (CurrencyConverter._conversions[i].StartsWith(value))
			{
				string[] array = CurrencyConverter._conversions[i].Split(new char[]
				{
					','
				});
				string value2 = array[4];
				decimal num = Convert.ToDecimal(value2);
				if (num <= 0m)
				{
					throw new Exception("CurrencyConverter.ConvertToUSD() : conversion could not be found");
				}
				return Math.Round(amountInNONUSD / num, 2, MidpointRounding.ToEven);
			}
			else
			{
				i++;
			}
		}
		throw new Exception("CurrencyConverter.ConvertToUSD() : conversion could not be found");
	}

	// Token: 0x060017CD RID: 6093 RVA: 0x000A6CA4 File Offset: 0x000A4EA4
	private static void CacheConversions()
	{
		CurrencyConverter._conversions = null;
		WWW www = new WWW("https://www.oanda.com/cgi-bin/fxcsv/fxcsv?client_id=dekabam&expr=USD&exch=");
		while (!www.isDone)
		{
			Thread.Sleep(10);
		}
		if (!string.IsNullOrEmpty(www.error))
		{
			string message = string.Concat(new object[]
			{
				"CurrencyConverter.CacheConversions() : WWW Failed: ",
				www.url,
				" Error: ",
				www.error,
				" Headers: {0}",
				www.responseHeaders
			});
			Debug.LogError(message);
			throw new Exception(message);
		}
		CurrencyConverter._conversions = www.text.Split(new char[]
		{
			'\n'
		});
		CurrencyConverter._lastCached = DateTime.Today;
	}

	// Token: 0x04001323 RID: 4899
	private const string _CurrencyConverterURL = "https://www.oanda.com/cgi-bin/fxcsv/fxcsv?client_id=dekabam&expr=USD&exch=";

	// Token: 0x04001324 RID: 4900
	private static string[] _conversions;

	// Token: 0x04001325 RID: 4901
	private static DateTime _lastCached;

	// Token: 0x02000B62 RID: 2914
	// (Invoke) Token: 0x060058C4 RID: 22724
	public delegate void ConversionToUSDollarsDelegate(decimal amountInUSDollars);

	// Token: 0x02000B63 RID: 2915
	// (Invoke) Token: 0x060058C8 RID: 22728
	public delegate void ConversionToUSCentsDelegate(decimal amountInUSCents);
}
