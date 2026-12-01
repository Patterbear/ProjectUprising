using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using EB;
using ICSharpCode.SharpZipLib.Zip;
using UnityEngine;

// Token: 0x0200003C RID: 60
public class JarExtractor
{
	// Token: 0x06000226 RID: 550 RVA: 0x00008C8C File Offset: 0x00006E8C
	static JarExtractor()
	{
		JarExtractor._outDataPath = Application.persistentDataPath;
	}

	// Token: 0x1700005B RID: 91
	// (get) Token: 0x06000227 RID: 551 RVA: 0x00008CAC File Offset: 0x00006EAC
	public static bool IsValid
	{
		get
		{
			if (JarExtractor.DetectAndroidJNI == null)
			{
				JarExtractor.DetectAndroidJNI = new AndroidJavaClass("android.os.Build");
			}
			return JarExtractor.DetectAndroidJNI.GetRawClass() != IntPtr.Zero;
		}
	}

	// Token: 0x06000228 RID: 552 RVA: 0x00008CDC File Offset: 0x00006EDC
	private static int GenerateJarLoadID(string jarPath, string filePath)
	{
		return Hash.StringHash(jarPath + ":" + filePath);
	}

	// Token: 0x06000229 RID: 553 RVA: 0x00008CF0 File Offset: 0x00006EF0
	private static string GetOutFilename(string filename)
	{
		return Path.Combine(JarExtractor._outDataPath, Path.GetFileName(filename));
	}

	// Token: 0x0600022A RID: 554 RVA: 0x00008D04 File Offset: 0x00006F04
	private static bool NeedsCopy(string filePath, int expectedHash, out FileInfo hashfileInfo)
	{
		string fileName = Path.Combine(JarExtractor._outDataPath, Path.GetFileName(filePath + ".hash"));
		hashfileInfo = new FileInfo(fileName);
		if (hashfileInfo.Exists)
		{
			int num = JarExtractor.ReadHashData(hashfileInfo);
			EB.Debug.Log(string.Concat(new object[]
			{
				"[JarExtractor] JAR: expected: ",
				expectedHash,
				" read: ",
				num,
				" reloading jar - ",
				(num == expectedHash) ? "FALSE" : "TRUE"
			}), new object[0]);
			return num != expectedHash;
		}
		EB.Debug.Log("[JarExtractor] no hash information found", new object[0]);
		return true;
	}

	// Token: 0x0600022B RID: 555 RVA: 0x00008DBC File Offset: 0x00006FBC
	public static IEnumerator SyncLoadFromJar(string jarPath, string filePath, string outputPath, int expectedHash, EB.Action<bool> callback)
	{
		bool success = false;
		if (JarExtractor.IsValid)
		{
			EB.Debug.Log(string.Format("[JarExtractor] SyncLoadFromJar ExpectedHash:{0} filePath:{1}, outputPath:{2}", expectedHash, filePath, outputPath), new object[0]);
			FileInfo hashfileInfo = null;
			if (JarExtractor.NeedsCopy(filePath, expectedHash, out hashfileInfo))
			{
				AndroidJavaObject jarExtractionJNI = new AndroidJavaObject("com.explodingbarrel.android.JarExtraction", new object[]
				{
					jarPath,
					filePath,
					outputPath
				});
				if (jarExtractionJNI != null)
				{
					success = jarExtractionJNI.Call<bool>("StartExtractFromJar", new object[0]);
					if (success)
					{
						bool complete = false;
						do
						{
							yield return 1;
							complete = jarExtractionJNI.Call<bool>("StepExtractFromJar", new object[]
							{
								51200
							});
						}
						while (!complete);
						jarExtractionJNI.Call("CompleteExtractFromJar", new object[0]);
						EB.Debug.Log("[JarExtractor] writing hash information for " + filePath + " => ", new object[0]);
						EB.Debug.Log("[JarExtractor] JAR: writing HASH: " + expectedHash, new object[0]);
						JarExtractor.WriteHashData(hashfileInfo, expectedHash);
					}
				}
			}
			else
			{
				success = true;
			}
		}
		callback(success);
		yield break;
	}

	// Token: 0x0600022C RID: 556 RVA: 0x00008E18 File Offset: 0x00007018
	public static void ExtractAssetBundles(string jarfile, Dictionary<string, int> hashes, EB.Action<bool> callback)
	{
		System.Threading.ThreadPool.QueueUserWorkItem(delegate(object state)
		{
			try
			{
				byte[] array = new byte[1232896];
				UnityEngine.Debug.Log("[JarExtractor] Loading jar file: " + jarfile);
				using (ZipFile zipFile = new ZipFile(jarfile))
				{
					foreach (object obj in zipFile)
					{
						ZipEntry zipEntry = (ZipEntry)obj;
						if (zipEntry.IsFile && zipEntry.Name.EndsWith(".assetbundle"))
						{
							UnityEngine.Debug.Log(string.Concat(new object[]
							{
								"[JarExtractor] Got entry ",
								zipEntry.Name,
								" ",
								zipEntry.Size
							}));
							string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(zipEntry.Name);
							string outFilename = JarExtractor.GetOutFilename(Path.GetFileName(zipEntry.Name));
							string directoryName = Path.GetDirectoryName(outFilename);
							if (!Directory.Exists(directoryName))
							{
								Directory.CreateDirectory(directoryName);
							}
							if (!hashes.ContainsKey(fileNameWithoutExtension))
							{
								UnityEngine.Debug.Log("[JarExtractor] Skipping " + zipEntry.Name);
							}
							else
							{
								int num = hashes[fileNameWithoutExtension];
								FileInfo fi = null;
								if (JarExtractor.NeedsCopy(outFilename, num, out fi))
								{
									UnityEngine.Debug.Log("[JarExtractor] Writing file " + outFilename);
									using (Stream inputStream = zipFile.GetInputStream(zipEntry))
									{
										using (FileStream fileStream = File.Create(outFilename))
										{
											int num2 = 0;
											int num3;
											while ((num3 = inputStream.Read(array, 0, array.Length)) > 0)
											{
												fileStream.Write(array, 0, num3);
												num2 += num3;
											}
											UnityEngine.Debug.Log(string.Concat(new object[]
											{
												"[JarExtractor] Wrote: ",
												num2,
												" ",
												zipEntry.Size
											}));
										}
									}
									JarExtractor.WriteHashData(fi, num);
								}
							}
						}
					}
				}
				callback(true);
			}
			catch (Exception arg)
			{
				UnityEngine.Debug.LogError("[JarExtractor] Failed to extract bundles!" + arg);
				callback(false);
			}
		});
	}

	// Token: 0x0600022D RID: 557 RVA: 0x00008E54 File Offset: 0x00007054
	private static ZipFile GetZipFile(string jarFile)
	{
		ZipFile value = null;
		if (!JarExtractor._zipFiles.TryGetValue(jarFile, out value))
		{
			try
			{
				value = new ZipFile(jarFile);
				JarExtractor._zipFiles[jarFile] = value;
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError("[JarExtractor] Failed to create zip file " + ex.ToString());
			}
		}
		return null;
	}

	// Token: 0x0600022E RID: 558 RVA: 0x00008EC8 File Offset: 0x000070C8
	private static void WriteHashData(FileInfo fi, int hash)
	{
		try
		{
			if (fi.Exists)
			{
				fi.Delete();
			}
			StreamWriter streamWriter = new StreamWriter(fi.Create());
			streamWriter.Write(hash);
			streamWriter.Close();
		}
		catch (Exception ex)
		{
			EB.Debug.LogError("[JarExtractor] WriteHashData caught an exception, skipping write: " + ex.StackTrace + " : " + ex.Message, new object[0]);
		}
	}

	// Token: 0x0600022F RID: 559 RVA: 0x00008F4C File Offset: 0x0000714C
	private static int ReadHashData(FileInfo fi)
	{
		int result = 0;
		StreamReader streamReader = null;
		try
		{
			streamReader = new StreamReader(fi.OpenRead());
			string s = streamReader.ReadToEnd();
			int.TryParse(s, out result);
			streamReader.Close();
		}
		catch (Exception ex)
		{
			if (streamReader != null)
			{
				streamReader.Close();
			}
			EB.Debug.LogError("[JarExtractor] ReadHashData caught an exception, skipping read: " + ex.Message, new object[0]);
		}
		return result;
	}

	// Token: 0x040000B1 RID: 177
	private static AndroidJavaClass DetectAndroidJNI;

	// Token: 0x040000B2 RID: 178
	private static string _outDataPath = string.Empty;

	// Token: 0x040000B3 RID: 179
	private static Dictionary<string, ZipFile> _zipFiles = new Dictionary<string, ZipFile>();
}
