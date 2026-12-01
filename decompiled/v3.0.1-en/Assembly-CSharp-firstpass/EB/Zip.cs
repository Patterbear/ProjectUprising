using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using EB.FileSystem;
using ICSharpCode.SharpZipLib.Zip;
using UnityEngine;

namespace EB
{
	// Token: 0x020003A0 RID: 928
	public class Zip
	{
		// Token: 0x06001729 RID: 5929 RVA: 0x00061B6C File Offset: 0x0005FD6C
		static Zip()
		{
			Zip._outDataPath = Path.Combine(DriveInfo.persistentDataPath, "zip_cache");
			if (string.IsNullOrEmpty(Zip._outDataPath))
			{
				Manager.FatalError(Error.StorageMissing);
			}
			try
			{
				Directory.CreateDirectory(Zip._outDataPath);
			}
			catch
			{
			}
		}

		// Token: 0x0600172A RID: 5930 RVA: 0x00061BE8 File Offset: 0x0005FDE8
		public static IStaticDataSource GetSource(string filename)
		{
			return new Zip.FileSource(filename);
		}

		// Token: 0x0600172B RID: 5931 RVA: 0x00061BF0 File Offset: 0x0005FDF0
		public static Coroutine Extract(string url, Action<string, string> cb)
		{
			if (string.IsNullOrEmpty(Zip._outDataPath))
			{
				Manager.FatalError(Error.StorageMissing);
			}
			return Coroutines.Run(Zip._Extract(url, cb));
		}

		// Token: 0x0600172C RID: 5932 RVA: 0x00061C14 File Offset: 0x0005FE14
		public static bool ExtractSync(string url, out string cacheUrl)
		{
			cacheUrl = string.Empty;
			Zip.ZipInfo zipInfo = Zip._GetInfo(url);
			if (zipInfo == null)
			{
				Debug.LogError("Invalid Entry: " + url, new object[0]);
				return false;
			}
			ZipEntry entry = zipInfo.entry;
			string outFilename = Zip.GetOutFilename(zipInfo);
			FileInfo fi = null;
			if (Zip.NeedsCopy(outFilename, entry.Crc, out fi))
			{
				Debug.Log("[CoreZip] Writing file " + outFilename, new object[0]);
				try
				{
					using (Stream inputStream = zipInfo.file.GetInputStream(entry))
					{
						using (FileStream fileStream = File.Create(outFilename))
						{
							int num = 0;
							byte[] array = new byte[1232896];
							int num2;
							while ((num2 = inputStream.Read(array, 0, array.Length)) > 0)
							{
								fileStream.Write(array, 0, num2);
								num += num2;
							}
							Debug.Log(string.Concat(new object[]
							{
								"[CoreZip] Wrote: ",
								num,
								" ",
								entry.Size
							}), new object[0]);
						}
					}
				}
				catch (IOException ex)
				{
					Debug.LogError("[CoreZip] ExtractSync caught an exception: " + ex.StackTrace + " : " + ex.Message, new object[0]);
					if (Zip.RanOutOfSpace(ex))
					{
						Manager.FatalError(Error.NoSpace);
						return false;
					}
				}
				Zip.WriteHashData(fi, entry.Crc);
			}
			cacheUrl = "file://" + outFilename;
			return true;
		}

		// Token: 0x0600172D RID: 5933 RVA: 0x00061DF8 File Offset: 0x0005FFF8
		public static long GetUncompressedFileOffset(string url, ref string filename)
		{
			Zip.ZipInfo zipInfo = Zip._GetInfo(url);
			if (zipInfo == null)
			{
				return -1L;
			}
			filename = zipInfo.filename;
			if (zipInfo.entry.CompressionMethod != CompressionMethod.Stored)
			{
				return -1L;
			}
			long result = -1L;
			try
			{
				using (Stream inputStream = zipInfo.file.GetInputStream(zipInfo.entry))
				{
					result = inputStream.Seek(0L, SeekOrigin.Begin);
				}
			}
			catch
			{
			}
			return result;
		}

		// Token: 0x0600172E RID: 5934 RVA: 0x00061EA4 File Offset: 0x000600A4
		public static Zip.ZipInfo _GetInfo(string url)
		{
			Zip.ZipInfo zipInfo = new Zip.ZipInfo();
			if (!url.StartsWith("jar:"))
			{
				return null;
			}
			url = url.Substring("jar:".Length);
			if (!url.StartsWith("file://"))
			{
				return null;
			}
			url = url.Substring("file://".Length);
			string[] array = url.Split(new char[]
			{
				'!'
			});
			if (array.Length != 2)
			{
				return null;
			}
			zipInfo.filename = array[0];
			zipInfo.entryname = array[1];
			zipInfo.file = Zip.GetZipFile(zipInfo.filename);
			if (zipInfo.file == null)
			{
				return null;
			}
			if (zipInfo.entryname.StartsWith("/"))
			{
				zipInfo.entryname = zipInfo.entryname.Substring(1);
			}
			zipInfo.entry = zipInfo.file.GetEntry(zipInfo.entryname);
			if (zipInfo.entry == null)
			{
				return null;
			}
			return zipInfo;
		}

		// Token: 0x0600172F RID: 5935 RVA: 0x00061F98 File Offset: 0x00060198
		public static IEnumerator _Extract(string url, Action<string, string> cb)
		{
			Zip.ZipInfo info = Zip._GetInfo(url);
			if (info == null)
			{
				cb("invalid zip entry", null);
				yield break;
			}
			ZipEntry entry = info.entry;
			string outPath = Zip.GetOutFilename(info);
			FileInfo hashInfo = null;
			if (Zip.NeedsCopy(outPath, entry.Crc, out hashInfo))
			{
				Debug.Log("[CoreZip] Writing file " + outPath, new object[0]);
				try
				{
					using (Stream input = info.file.GetInputStream(entry))
					{
						using (FileStream output = File.Create(outPath))
						{
							int written = 0;
							byte[] buffer = new byte[1232896];
							int read;
							while ((read = input.Read(buffer, 0, buffer.Length)) > 0)
							{
								output.Write(buffer, 0, read);
								written += read;
							}
							Debug.Log(string.Concat(new object[]
							{
								"[CoreZip] Wrote: ",
								written,
								" ",
								entry.Size
							}), new object[0]);
						}
					}
					Zip.WriteHashData(hashInfo, entry.Crc);
				}
				catch (IOException ex2)
				{
					IOException ex = ex2;
					if (Zip.RanOutOfSpace(ex))
					{
						Manager.FatalError(Error.NoSpace);
						yield break;
					}
				}
			}
			cb(null, "file://" + outPath);
			yield break;
		}

		// Token: 0x06001730 RID: 5936 RVA: 0x00061FC8 File Offset: 0x000601C8
		private static bool RanOutOfSpace(IOException ex)
		{
			int num = Marshal.GetHRForException(ex) & 65535;
			return num == 39 || num == 112;
		}

		// Token: 0x06001731 RID: 5937 RVA: 0x00061FF4 File Offset: 0x000601F4
		private static ZipFile GetZipFile(string filename)
		{
			ZipFile zipFile = null;
			if (!Zip._zipFiles.TryGetValue(filename, out zipFile))
			{
				try
				{
					zipFile = new ZipFile(filename);
					Zip._zipFiles[filename] = zipFile;
				}
				catch (Exception ex)
				{
					Debug.LogError("[CoreZip] Failed to create zip file " + ex.ToString(), new object[0]);
				}
			}
			return zipFile;
		}

		// Token: 0x06001732 RID: 5938 RVA: 0x0006206C File Offset: 0x0006026C
		public static string GetOutDir()
		{
			return Zip._outDataPath;
		}

		// Token: 0x06001733 RID: 5939 RVA: 0x00062074 File Offset: 0x00060274
		public static string GetOutFilename(Zip.ZipInfo info)
		{
			string fileName = Path.GetFileName(info.entry.Name);
			return Path.Combine(Zip._outDataPath, fileName);
		}

		// Token: 0x06001734 RID: 5940 RVA: 0x000620A0 File Offset: 0x000602A0
		private static bool NeedsCopy(string filePath, long expectedHash, out FileInfo hashfileInfo)
		{
			string fileName = Path.Combine(Zip._outDataPath, Path.GetFileName(filePath + ".hash"));
			hashfileInfo = new FileInfo(fileName);
			if (hashfileInfo.Exists)
			{
				long num = Zip.ReadHashData(hashfileInfo);
				return num != expectedHash;
			}
			return true;
		}

		// Token: 0x06001735 RID: 5941 RVA: 0x000620F0 File Offset: 0x000602F0
		private static void WriteHashData(FileInfo fi, long hash)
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
				Manager.FatalError(Error.DataDownloadFailed);
				Debug.LogError("[CoreZip] WriteHashData caught an exception, skipping write: " + ex.StackTrace + " : " + ex.Message, new object[0]);
			}
		}

		// Token: 0x06001736 RID: 5942 RVA: 0x0006217C File Offset: 0x0006037C
		private static long ReadHashData(FileInfo fi)
		{
			long result = 0L;
			StreamReader streamReader = null;
			try
			{
				streamReader = new StreamReader(fi.OpenRead());
				string s = streamReader.ReadToEnd();
				long.TryParse(s, out result);
			}
			catch (Exception ex)
			{
				Debug.LogError("[CoreZip] ReadHashData caught an exception, skipping read: " + ex.Message, new object[0]);
			}
			finally
			{
				if (streamReader != null)
				{
					streamReader.Close();
				}
			}
			return result;
		}

		// Token: 0x06001737 RID: 5943 RVA: 0x00062214 File Offset: 0x00060414
		public static void CleanZipCacheDirectory()
		{
			Debug.Log("[CoreZip] Deleting zip cache " + Zip._outDataPath, new object[0]);
			try
			{
				if (Directory.Exists(Zip._outDataPath))
				{
					Directory.Delete(Zip._outDataPath, true);
				}
				Directory.CreateDirectory(Zip._outDataPath);
			}
			catch (Exception ex)
			{
				Debug.LogError("[CoreZip] Error deleting zip cache, err " + ex.ToString(), new object[0]);
			}
		}

		// Token: 0x06001738 RID: 5944 RVA: 0x000622A4 File Offset: 0x000604A4
		public static void CleanLegacyZipCacheDirectory()
		{
			string text = Path.Combine(DriveInfo.publicPersistentDataPath, "zip_cache");
			Debug.Log("[CoreZip] Deleting legacy zip cache " + text, new object[0]);
			try
			{
				if (Directory.Exists(text))
				{
					Directory.Delete(text, true);
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("[CoreZip] Error deleting legacy zip cache, err " + ex.ToString(), new object[0]);
			}
		}

		// Token: 0x04000ED6 RID: 3798
		public const string kJarPrefix = "jar:";

		// Token: 0x04000ED7 RID: 3799
		public const string kFilePrefix = "file://";

		// Token: 0x04000ED8 RID: 3800
		private static Dictionary<string, ZipFile> _zipFiles = new Dictionary<string, ZipFile>();

		// Token: 0x04000ED9 RID: 3801
		private static string _outDataPath = string.Empty;

		// Token: 0x020003A1 RID: 929
		public class ZipInfo
		{
			// Token: 0x04000EDA RID: 3802
			public ZipFile file;

			// Token: 0x04000EDB RID: 3803
			public ZipEntry entry;

			// Token: 0x04000EDC RID: 3804
			public string entryname;

			// Token: 0x04000EDD RID: 3805
			public string filename;
		}

		// Token: 0x020003A2 RID: 930
		private class FileSource : IStaticDataSource
		{
			// Token: 0x0600173A RID: 5946 RVA: 0x00062334 File Offset: 0x00060534
			public FileSource(string filename)
			{
				this._path = filename;
			}

			// Token: 0x0600173B RID: 5947 RVA: 0x00062344 File Offset: 0x00060544
			public Stream GetSource()
			{
				return new FileInfo(this._path).OpenRead();
			}

			// Token: 0x04000EDE RID: 3806
			private string _path;
		}
	}
}
