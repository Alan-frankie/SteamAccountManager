using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace SteamAccountManager.WinUI.Controls;

public sealed partial class SegmentedAccountProgress : UserControl
{
	private sealed class AccountSegment
	{
		public string AccountName { get; }

		public QueryAccountProgressState State { get; set; }

		public int CompletedStages { get; set; }

		public int TotalStages { get; set; } = 1;

		public string Status { get; set; } = string.Empty;

		public string StageName { get; set; } = string.Empty;

		public AccountSegment(string accountName)
		{
			AccountName = accountName;
		}
	}

	private sealed class ProgressBin
	{
		public int StartIndex { get; }

		public int Count { get; }

		public Border Shell { get; }

		public Grid Fill { get; }

		public Border CompletedFill { get; }

		public Border RunningFill { get; }

		public Border FailedFill { get; }

		public ProgressBin(int startIndex, int count, Border shell, Grid fill, Border completedFill, Border runningFill, Border failedFill)
		{
			StartIndex = startIndex;
			Count = count;
			Shell = shell;
			Fill = fill;
			CompletedFill = completedFill;
			RunningFill = runningFill;
			FailedFill = failedFill;
		}
	}

	public const int MaxVisualSegments = 50;

	public const double BarHeight = 4.0;

	private readonly Grid _root = new Grid
	{
		Height = 4.0,
		MinHeight = 4.0,
		HorizontalAlignment = HorizontalAlignment.Stretch,
		VerticalAlignment = VerticalAlignment.Center
	};

	private readonly List<AccountSegment> _segments = new List<AccountSegment>();

	private readonly List<ProgressBin> _bins = new List<ProgressBin>();

	private Brush _pendingBrush;

	private Brush _runningBrush;

	private Brush _failureBrush;

	private Brush _completedBrush;

	private Color _runningColor;

	private Color _failureColor;

	private Color _completedColor;

	private int _groupSize = 1;

	public int SegmentCount => _segments.Count;

	public int VisualSegmentCount => _bins.Count;

	public Color RunningColor => _runningColor;

	public Color FailureColor => _failureColor;

	public Color CompletedColor => _completedColor;

	public SegmentedAccountProgress()
	{
		base.HorizontalContentAlignment = HorizontalAlignment.Stretch;
		base.VerticalContentAlignment = VerticalAlignment.Stretch;
		base.IsTabStop = false;
		base.MinHeight = 4.0;
		base.MaxHeight = 4.0;
		base.Content = _root;
		RefreshThemeBrushes();
		base.ActualThemeChanged += delegate
		{
			RefreshThemeBrushes();
		};
	}

	public void Clear()
	{
		_root.Children.Clear();
		_root.ColumnDefinitions.Clear();
		_segments.Clear();
		_bins.Clear();
		_groupSize = 1;
	}

	public void SetAccounts(IEnumerable<string> accountNames, int totalStages = 1)
	{
		ArgumentNullException.ThrowIfNull(accountNames, "accountNames");
		Clear();
		List<string> list = accountNames.Select((string name, int index) => string.IsNullOrWhiteSpace(name) ? $"账号 {index + 1}" : name.Trim()).ToList();
		int totalStages2 = Math.Max(1, totalStages);
		if (list.Count != 0)
		{
			for (int num = 0; num < list.Count; num++)
			{
				_segments.Add(new AccountSegment(list[num])
				{
					TotalStages = totalStages2
				});
			}
			_groupSize = Math.Max(1, (int)Math.Ceiling((double)list.Count / 50.0));
			_root.ColumnSpacing = ((list.Count <= 24) ? 1 : 0);
			for (int num2 = 0; num2 < _segments.Count; num2 += _groupSize)
			{
				int count = Math.Min(_groupSize, _segments.Count - num2);
				_root.ColumnDefinitions.Add(new ColumnDefinition
				{
					Width = new GridLength(1.0, GridUnitType.Star)
				});
				ProgressBin progressBin = CreateBin(num2, count);
				_bins.Add(progressBin);
				_root.Children.Add(progressBin.Shell);
				Grid.SetColumn(progressBin.Shell, _bins.Count - 1);
				ApplyBin(progressBin);
			}
		}
	}

	public void UpdateSegment(int index, QueryAccountProgressState state, int completedStages, int totalStages, string? status, string? stageName = null)
	{
		if (index >= 0 && index < _segments.Count)
		{
			AccountSegment accountSegment = _segments[index];
			int num = Math.Max(1, totalStages);
			accountSegment.State = state;
			accountSegment.CompletedStages = Math.Clamp(completedStages, 0, num);
			accountSegment.TotalStages = num;
			string text = (string.IsNullOrWhiteSpace(status) ? string.Empty : status.Trim());
			if (!string.IsNullOrWhiteSpace(stageName))
			{
				accountSegment.StageName = stageName.Trim();
			}
			else if (state == QueryAccountProgressState.Running)
			{
				accountSegment.StageName = text;
			}
			accountSegment.Status = text;
			int num2 = index / _groupSize;
			if (num2 >= 0 && num2 < _bins.Count)
			{
				ApplyBin(_bins[num2]);
			}
		}
	}

	public QueryAccountProgressState GetSegmentState(int index)
	{
		if (index < 0 || index >= _segments.Count)
		{
			return QueryAccountProgressState.Pending;
		}
		return _segments[index].State;
	}

	public int GetSegmentCompletedStages(int index)
	{
		if (index < 0 || index >= _segments.Count)
		{
			return 0;
		}
		return _segments[index].CompletedStages;
	}

	public int GetSegmentTotalStages(int index)
	{
		if (index < 0 || index >= _segments.Count)
		{
			return 0;
		}
		return _segments[index].TotalStages;
	}

	public string GetSegmentStatus(int index)
	{
		if (index < 0 || index >= _segments.Count)
		{
			return string.Empty;
		}
		return _segments[index].Status;
	}

	public string GetSegmentStageName(int index)
	{
		if (index < 0 || index >= _segments.Count)
		{
			return string.Empty;
		}
		return _segments[index].StageName;
	}

	public string GetSegmentAccountName(int index)
	{
		if (index < 0 || index >= _segments.Count)
		{
			return string.Empty;
		}
		return _segments[index].AccountName;
	}

	public string GetSegmentToolTip(int index)
	{
		if (index < 0 || index >= _segments.Count)
		{
			return string.Empty;
		}
		return BuildSegmentToolTip(_segments[index]);
	}

	public int Count(QueryAccountProgressState state)
	{
		return _segments.Count((AccountSegment segment) => segment.State == state);
	}

	private ProgressBin CreateBin(int startIndex, int count)
	{
		Grid grid = new Grid();
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(0.0, GridUnitType.Star),
			MinWidth = 0.0
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(0.0, GridUnitType.Star),
			MinWidth = 0.0
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(0.0, GridUnitType.Star),
			MinWidth = 0.0
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star),
			MinWidth = 0.0
		});
		Border border = CreateFill();
		Border border2 = CreateFill();
		Border border3 = CreateFill();
		Grid.SetColumn(border, 0);
		Grid.SetColumn(border2, 1);
		Grid.SetColumn(border3, 2);
		grid.Children.Add(border);
		grid.Children.Add(border2);
		grid.Children.Add(border3);
		Border shell = new Border
		{
			Background = _pendingBrush,
			CornerRadius = new CornerRadius(2.0),
			HorizontalAlignment = HorizontalAlignment.Stretch,
			VerticalAlignment = VerticalAlignment.Stretch,
			Child = grid
		};
		return new ProgressBin(startIndex, count, shell, grid, border, border2, border3);
	}

	private static Border CreateFill()
	{
		return new Border
		{
			HorizontalAlignment = HorizontalAlignment.Stretch,
			VerticalAlignment = VerticalAlignment.Stretch
		};
	}

	private void ApplyBin(ProgressBin bin)
	{
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		for (int i = bin.StartIndex; i < bin.StartIndex + bin.Count; i++)
		{
			AccountSegment accountSegment = _segments[i];
			int num4 = Math.Max(1, accountSegment.TotalStages);
			int num5 = Math.Clamp(accountSegment.CompletedStages, 0, num4);
			switch (accountSegment.State)
			{
			case QueryAccountProgressState.Succeeded:
				num += 1.0;
				break;
			case QueryAccountProgressState.Running:
				num2 += (double)Math.Min(num4, num5 + 1) / (double)num4;
				break;
			case QueryAccountProgressState.Failed:
				num2 += (double)Math.Min(num4 - 1, num5) / (double)num4;
				num3 += 1.0 / (double)num4;
				break;
			case QueryAccountProgressState.Stopped:
				num2 += (double)num5 / (double)num4;
				break;
			}
		}
		double value = Math.Max(0.0, (double)bin.Count - num - num2 - num3);
		bin.Shell.Background = _pendingBrush;
		bin.CompletedFill.Background = _completedBrush;
		bin.RunningFill.Background = _runningBrush;
		bin.FailedFill.Background = _failureBrush;
		bin.Fill.ColumnDefinitions[0].Width = new GridLength(num, GridUnitType.Star);
		bin.Fill.ColumnDefinitions[1].Width = new GridLength(num2, GridUnitType.Star);
		bin.Fill.ColumnDefinitions[2].Width = new GridLength(num3, GridUnitType.Star);
		bin.Fill.ColumnDefinitions[3].Width = new GridLength(value, GridUnitType.Star);
		bin.Fill.ColumnDefinitions[1].MinWidth = ((num2 > 0.0) ? 1 : 0);
		bin.Fill.ColumnDefinitions[2].MinWidth = ((num3 > 0.0) ? 1 : 0);
		ToolTipService.SetToolTip(bin.Shell, BuildBinToolTip(bin));
	}

	private string BuildBinToolTip(ProgressBin bin)
	{
		if (bin.Count == 1)
		{
			return BuildSegmentToolTip(_segments[bin.StartIndex]);
		}
		AccountSegment accountSegment = _segments[bin.StartIndex];
		AccountSegment accountSegment2 = _segments[bin.StartIndex + bin.Count - 1];
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		for (int i = bin.StartIndex; i < bin.StartIndex + bin.Count; i++)
		{
			switch (_segments[i].State)
			{
			case QueryAccountProgressState.Succeeded:
				num++;
				break;
			case QueryAccountProgressState.Running:
				num2++;
				break;
			case QueryAccountProgressState.Failed:
				num3++;
				break;
			case QueryAccountProgressState.Stopped:
				num4++;
				break;
			default:
				num5++;
				break;
			}
		}
		List<string> list = new List<string>
		{
			$"账号组：{accountSegment.AccountName} … {accountSegment2.AccountName}（{bin.Count} 个）",
			$"成功：{num} · 查询中：{num2} · 失败：{num3}",
			$"已停止：{num4} · 待执行：{num5}"
		};
		if (SegmentCount > 50)
		{
			list.Add($"账号较多，已自动合并为 {VisualSegmentCount} 个可视段。");
		}
		return string.Join(Environment.NewLine, list);
	}

	private static string BuildSegmentToolTip(AccountSegment segment)
	{
		string text = segment.State switch
		{
			QueryAccountProgressState.Running => "查询中", 
			QueryAccountProgressState.Succeeded => "查询成功", 
			QueryAccountProgressState.Failed => "查询失败", 
			QueryAccountProgressState.Stopped => "已停止", 
			_ => "待执行", 
		};
		List<string> list = new List<string>
		{
			"账号：" + segment.AccountName,
			"状态：" + text
		};
		if (segment.TotalStages > 0)
		{
			string value = (string.IsNullOrWhiteSpace(segment.StageName) ? "等待" : segment.StageName);
			list.Add($"阶段：{value}（{segment.CompletedStages}/{segment.TotalStages}）");
		}
		if ((segment.State == QueryAccountProgressState.Succeeded || segment.State == QueryAccountProgressState.Failed || segment.State == QueryAccountProgressState.Stopped) && !string.IsNullOrWhiteSpace(segment.Status) && !string.Equals(segment.Status, text, StringComparison.Ordinal))
		{
			list.Add("结果：" + segment.Status);
		}
		return string.Join(Environment.NewLine, list);
	}

	private void RefreshThemeBrushes()
	{
		bool flag = base.ActualTheme == ElementTheme.Dark;
		_pendingBrush = new SolidColorBrush(flag ? Color.FromArgb(byte.MaxValue, 70, 81, 92) : Color.FromArgb(byte.MaxValue, 221, 227, 234));
		_runningColor = (flag ? Color.FromArgb(byte.MaxValue, 120, 196, 142) : Color.FromArgb(byte.MaxValue, 86, 183, 124));
		_failureColor = (flag ? Color.FromArgb(byte.MaxValue, 233, 155, 160) : Color.FromArgb(byte.MaxValue, 228, 125, 137));
		_completedColor = (flag ? Color.FromArgb(byte.MaxValue, 125, 187, byte.MaxValue) : Color.FromArgb(byte.MaxValue, 87, 157, 224));
		_runningBrush = new SolidColorBrush(_runningColor);
		_failureBrush = new SolidColorBrush(_failureColor);
		_completedBrush = new SolidColorBrush(_completedColor);
		foreach (ProgressBin bin in _bins)
		{
			ApplyBin(bin);
		}
	}

	private static Brush ResolveBrush(string key, Color fallback)
	{
		try
		{
			ResourceDictionary resourceDictionary = Application.Current?.Resources;
			if ((object)resourceDictionary != null && resourceDictionary.TryGetValue(key, out var value) && value is Brush result)
			{
				return result;
			}
		}
		catch
		{
		}
		return new SolidColorBrush(fallback);
	}
}
