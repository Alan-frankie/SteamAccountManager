namespace SteamAccountManager.WinUI.Services;

public sealed record WorkQueueStatistics(int Processed, int WorkerCount, int Capacity, int PeakActive, int PeakBuffered);
