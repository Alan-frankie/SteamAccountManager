using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace SteamAccountManager.WinUI.Models;

public sealed partial class ClashNodeItem : ObservableObject
{
	private string _name = string.Empty;

	private string _type = string.Empty;

	private int _delay;

	private bool _isCurrent;

	private bool _canSwitch = true;

	private bool _hasDelayResult;

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			SetProperty(ref _name, value, "Name");
		}
	}

	public string Type
	{
		get
		{
			return _type;
		}
		set
		{
			SetProperty(ref _type, value, "Type");
		}
	}

	public int Delay
	{
		get
		{
			return _delay;
		}
		set
		{
			if (SetProperty(ref _delay, value, "Delay"))
			{
				OnPropertyChanged("DelayText");
				OnPropertyChanged("DelayForeground");
			}
		}
	}

	public bool IsCurrent
	{
		get
		{
			return _isCurrent;
		}
		set
		{
			if (SetProperty(ref _isCurrent, value, "IsCurrent"))
			{
				OnPropertyChanged("StateText");
				OnPropertyChanged("StateForeground");
			}
		}
	}

	public bool HasDelayResult
	{
		get
		{
			return _hasDelayResult;
		}
		set
		{
			if (SetProperty(ref _hasDelayResult, value, "HasDelayResult"))
			{
				OnPropertyChanged("DelayText");
				OnPropertyChanged("DelayForeground");
			}
		}
	}

	public bool CanSwitch
	{
		get
		{
			return _canSwitch;
		}
		set
		{
			SetProperty(ref _canSwitch, value, "CanSwitch");
		}
	}

	public string DelayText
	{
		get
		{
			if (Delay > 0)
			{
				return $"{Delay} ms";
			}
			if (!HasDelayResult)
			{
				return "未测试";
			}
			return "不可达";
		}
	}

	public Brush DelayForeground
	{
		get
		{
			if (Delay > 0)
			{
				if (Delay >= 100)
				{
					if (Delay >= 300)
					{
						if (Delay >= 500)
						{
							return new SolidColorBrush(Color.FromArgb(byte.MaxValue, 225, 92, 92));
						}
						return new SolidColorBrush(Color.FromArgb(byte.MaxValue, 224, 158, 66));
					}
					return new SolidColorBrush(Color.FromArgb(byte.MaxValue, 92, 174, 235));
				}
				return new SolidColorBrush(Color.FromArgb(byte.MaxValue, 62, 189, 119));
			}
			return new SolidColorBrush(HasDelayResult ? Color.FromArgb(byte.MaxValue, 225, 92, 92) : Color.FromArgb(190, 150, 150, 150));
		}
	}

	public string StateText
	{
		get
		{
			if (!IsCurrent)
			{
				return string.Empty;
			}
			return "当前节点";
		}
	}

	public Brush StateForeground => new SolidColorBrush(IsCurrent ? Color.FromArgb(byte.MaxValue, 62, 189, 119) : Color.FromArgb(0, 0, 0, 0));
}
