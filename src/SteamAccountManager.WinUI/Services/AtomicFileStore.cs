using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SteamAccountManager.WinUI.Services;

public static class AtomicFileStore
{
	private static readonly UTF8Encoding Utf8WithoutBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

	public static async Task<AtomicWriteResult> WriteTextAsync(string targetPath, string content, bool createBackup, int keepBackups = 10, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (string.IsNullOrWhiteSpace(targetPath))
		{
			return new AtomicWriteResult(Success: false, "目标路径为空。");
		}
		string fullPath = Path.GetFullPath(targetPath);
		string directoryName = Path.GetDirectoryName(fullPath);
		if (string.IsNullOrWhiteSpace(directoryName))
		{
			return new AtomicWriteResult(Success: false, "目标路径没有有效目录。");
		}
		Directory.CreateDirectory(directoryName);
		string backupPath = null;
		string tempPath = Path.Combine(directoryName, $".{Path.GetFileName(fullPath)}.{Guid.NewGuid():N}.tmp");
		try
		{
			if (createBackup && File.Exists(fullPath))
			{
				backupPath = CreateBackup(fullPath, keepBackups);
			}
			await using (FileStream stream = new FileStream(tempPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 65536, FileOptions.WriteThrough | FileOptions.Asynchronous))
			{
				await using StreamWriter writer = new StreamWriter(stream, Utf8WithoutBom, 1024, leaveOpen: true);
				await writer.WriteAsync(content.AsMemory(), cancellationToken);
				await writer.FlushAsync(cancellationToken);
				stream.Flush(flushToDisk: true);
			}
			cancellationToken.ThrowIfCancellationRequested();
			if (File.Exists(fullPath))
			{
				try
				{
					File.Replace(tempPath, fullPath, null, ignoreMetadataErrors: true);
				}
				catch (PlatformNotSupportedException)
				{
					File.Move(tempPath, fullPath, overwrite: true);
				}
				catch (IOException)
				{
					File.Move(tempPath, fullPath, overwrite: true);
				}
			}
			else
			{
				File.Move(tempPath, fullPath);
			}
			return new AtomicWriteResult(Success: true, "写入成功。", backupPath);
		}
		catch (OperationCanceledException)
		{
			return new AtomicWriteResult(Success: false, "写入已取消。", backupPath);
		}
		catch (Exception ex4)
		{
			return new AtomicWriteResult(Success: false, "写入失败：" + ex4.Message, backupPath);
		}
		finally
		{
			try
			{
				if (File.Exists(tempPath))
				{
					File.Delete(tempPath);
				}
			}
			catch
			{
			}
		}
	}

	public static string? CreateBackup(string sourcePath, int keepBackups)
	{
		string fullPath = Path.GetFullPath(sourcePath);
		string? obj = Path.GetDirectoryName(fullPath) ?? throw new InvalidOperationException("文件没有有效目录。");
		string text = Path.Combine(obj, "backups");
		Directory.CreateDirectory(text);
		string path = $"{Path.GetFileNameWithoutExtension(fullPath)}_{DateTime.Now:yyyyMMdd_HHmmss_fff}_{Guid.NewGuid():N}{Path.GetExtension(fullPath)}.bak";
		string text2 = Path.Combine(text, path);
		File.Copy(fullPath, text2, overwrite: false);
		TrimBackups(obj, Path.GetFileNameWithoutExtension(fullPath), Math.Max(1, keepBackups), text2);
		return text2;
	}

	private static void TrimBackups(string sourceDirectory, string stem, int keep, string latestBackupPath)
	{
		string path = Path.Combine(sourceDirectory, "backups");
		if (!Directory.Exists(path))
		{
			return;
		}
		foreach (string item in (from a in Directory.EnumerateFiles(path, stem + "_*.bak", SearchOption.TopDirectoryOnly)
			orderby string.Equals(a, latestBackupPath, StringComparison.OrdinalIgnoreCase) descending
			select a).ThenByDescending((string path2) => File.GetLastWriteTimeUtc(path2)).ToList().Skip(keep))
		{
			try
			{
				File.Delete(item);
			}
			catch
			{
			}
		}
	}
}
