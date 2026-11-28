using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace SteamAccountManager.WinUI.Services;

public static class BoundedWorkQueue
{
	public static async Task<WorkQueueStatistics> RunAsync<T>(IReadOnlyList<T> items, int concurrency, int capacity, Func<T, CancellationToken, Task> action, CancellationToken cancellationToken = default(CancellationToken))
	{
		ArgumentNullException.ThrowIfNull(items, "items");
		ArgumentNullException.ThrowIfNull(action, "action");
		if (concurrency < 1 || concurrency > 1024)
		{
			throw new ArgumentOutOfRangeException("concurrency");
		}
		if (capacity < 1)
		{
			throw new ArgumentOutOfRangeException("capacity");
		}
		cancellationToken.ThrowIfCancellationRequested();
		if (items.Count == 0)
		{
			return new WorkQueueStatistics(0, 0, capacity, 0, 0);
		}
		CancellationTokenSource stop;
		Channel<T> channel;
		int active;
		int peakActive;
		int peakBuffered;
		int processed;
		using (PerformanceTelemetry.Measure(PerformanceOperation.QueryQueue, items.Count))
		{
			stop = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
			try
			{
				channel = Channel.CreateBounded<T>(new BoundedChannelOptions(capacity)
				{
					FullMode = BoundedChannelFullMode.Wait,
					SingleWriter = true,
					SingleReader = (concurrency == 1),
					AllowSynchronousContinuations = false
				});
				active = 0;
				peakActive = 0;
				peakBuffered = 0;
				processed = 0;
				int workers = Math.Min(concurrency, items.Count);
				Task[] tasks = new Task[workers + 1];
				for (int i = 0; i < workers; i++)
				{
					tasks[i] = ConsumeAsync();
				}
				tasks[^1] = ProduceAsync();
				try
				{
					await Task.WhenAll(tasks);
				}
				catch
				{
					Exception ex = tasks.Where((Task task) => task.IsFaulted).SelectMany((Task task) => task.Exception.Flatten().InnerExceptions).FirstOrDefault((Exception error) => !(error is OperationCanceledException) && !(error is ChannelClosedException));
					if (ex != null)
					{
						ExceptionDispatchInfo.Capture(ex).Throw();
					}
					cancellationToken.ThrowIfCancellationRequested();
					throw;
				}
				return new WorkQueueStatistics(processed, workers, capacity, peakActive, peakBuffered);
			}
			finally
			{
				if (stop != null)
				{
					((IDisposable)stop).Dispose();
				}
			}
		}
		async Task ConsumeAsync()
		{
			_ = 2;
			try
			{
				await foreach (T item in channel.Reader.ReadAllAsync(stop.Token))
				{
					stop.Token.ThrowIfCancellationRequested();
					Max(ref peakActive, Interlocked.Increment(ref active));
					try
					{
						await action(item, stop.Token);
						Interlocked.Increment(ref processed);
					}
					finally
					{
						Interlocked.Decrement(ref active);
					}
				}
			}
			catch
			{
				stop.Cancel();
				throw;
			}
		}
		static void Max(ref int destination, int value)
		{
			int num;
			do
			{
				num = Volatile.Read(in destination);
			}
			while (num < value && Interlocked.CompareExchange(ref destination, value, num) != num);
		}
		async Task ProduceAsync()
		{
			try
			{
				foreach (T item2 in items)
				{
					await channel.Writer.WriteAsync(item2, stop.Token);
					Max(ref peakBuffered, channel.Reader.Count);
				}
				channel.Writer.TryComplete();
			}
			catch (Exception error)
			{
				channel.Writer.TryComplete(error);
				stop.Cancel();
				throw;
			}
		}
	}
}
