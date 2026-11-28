using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;

namespace SteamAccountManager.WinUI.Helpers;

internal sealed class SnapshotObservableCollection<T> : ObservableCollection<T>
{
	public void ReplaceAll(IEnumerable<T> source)
	{
		List<T> list = source.ToList();
		if (this.SequenceEqual(list))
		{
			return;
		}
		CheckReentrancy();
		base.Items.Clear();
		foreach (T item in list)
		{
			base.Items.Add(item);
		}
		OnPropertyChanged(new PropertyChangedEventArgs("Count"));
		OnPropertyChanged(new PropertyChangedEventArgs("Item[]"));
		OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
	}
}
