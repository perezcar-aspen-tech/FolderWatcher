using System.Collections.ObjectModel;
using System.IO;
using System.Windows.Input;
using FolderWatcher.Enumerations;
using FolderWatcher.Helpers;
using FolderWatcher.Infrastructure;

namespace FolderWatcher.ViewModels.FileWatcher
{
	public class FileWatcherViewModel : ViewModelBase, IDisposable
	{
		public static List<FileWatcherItemFilter> FilterTypes { get; set; }

		static FileWatcherViewModel()
		{
			FilterTypes = Enum.GetValues(typeof(FileWatcherItemFilter)).Cast<FileWatcherItemFilter>().ToList();
		}

		private static int Counter { get; set; }

		private FileWatcherItemFilter selectedFilter = FileWatcherItemFilter.Active;

		public FileWatcherItemFilter SelectedFilter
		{
			get => selectedFilter;

			set
			{
				if (value == selectedFilter) return;
				selectedFilter = value;

				VisibleFileWatcherItems.Clear();
				foreach (var item in FileWatcherItems)
					AddVisibleItem(item);

				RaisePropertyChanged();
			}
		}

		private ICommand addCommand;
		public ICommand AddCommand => addCommand ??= new DelegateCommand(OnAddCommand);

		public ObservableCollection<FileWatcherItemViewModel> FileWatcherItems { get; }
			= new ObservableCollection<FileWatcherItemViewModel>();

		public ObservableCollection<FileWatcherItemViewModel> VisibleFileWatcherItems { get; }
			= new ObservableCollection<FileWatcherItemViewModel>();

		public ObservableCollection<string> FilesMoved { get; } = new ObservableCollection<string>();

		private ICommand clearCommand;
		public ICommand ClearCommand => clearCommand ??= new DelegateCommand(OnClear);

		private ICommand copyAllCommand;
		public ICommand CopyAllCommand => copyAllCommand ??= new DelegateCommand(OnCopyAll);

		private void OnCopyAll(object param)
		{
			foreach (var fwi in FileWatcherItems)
			{
				if (!fwi.IsActive) continue;
				fwi.CopyManualCommand.Execute(null);
			}
		}

		private void OnClear(object param)
		{
			FilesMoved.Clear();
		}

		private void OnAddCommand(object param)
		{
			var info = new FileWatcherItemViewModel(this);
			FileWatcherItems.Add(info);
			AddVisibleItem(info);
		}

		public void AddFileMovedMessage(string msg)
		{
			string finalMessage = $"{++Counter}: {msg}";
			FilesMoved.Insert(0, finalMessage);
		}

		public void SerializeToFile()
		{
			List<WatcherInfo> infos = new List<WatcherInfo>();
			foreach (var wim in FileWatcherItems)
				infos.Add(new WatcherInfo
				{
					Source = wim.Source,
					Destination = wim.Destination,
					FileNameHint = wim.FileNameHint,
					IsActive = wim.IsActive,
					SelectedDestinationType = wim.SelectedDestinationType
				});

			var json = System.Text.Json.JsonSerializer.Serialize(infos,
				new System.Text.Json.JsonSerializerOptions { WriteIndented = true });

			var filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
				"WatcherViewModelData.json");
			File.WriteAllText(filePath, json);
		}

		public void DeserializeFromFile()
		{
			var filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
				"WatcherViewModelData.json");

			FileWatcherItems.Clear();
			var fi = new FileInfo(filePath);
			if (!fi.Exists) return;

			try
			{
				using var fs = new FileStream(filePath, FileMode.Open);
				using var reader = new StreamReader(fs);
				var json = reader.ReadToEnd();
				var infos = System.Text.Json.JsonSerializer.Deserialize<List<WatcherInfo>>(json) as List<WatcherInfo>;
				if (infos == null) return;

				List<string> mappedPaths = null;
				if (System.Windows.Application.Current?.MainWindow?.DataContext is MainViewModel mainViewModel)
				{
					mappedPaths = mainViewModel.FolderMappingViewModel.FolderMappings
						.Where(inf => inf.DestinationType != DestinationType.Custom).Select(i => i.FolderPath).ToList();
				}
				
				foreach (var item in infos)
				{
					if (string.IsNullOrEmpty(item.Source) && string.IsNullOrEmpty(item.Destination))
						continue;
					var vm = new FileWatcherItemViewModel(this);
					vm.Source = item.Source;
					vm.Destination = item.Destination;
					vm.FileNameHint = item.FileNameHint;
					vm.IsActive = item.IsActive;
					vm.SelectedDestinationType = item.SelectedDestinationType;

					if (mappedPaths?.Contains(vm.Destination) == false)
						vm.SelectedDestinationType = DestinationType.Custom;

					FileWatcherItems.Add(vm);
					AddVisibleItem(vm);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		public void RemoveItem(FileWatcherItemViewModel item)
		{
			FileWatcherItems.Remove(item);
			VisibleFileWatcherItems.Remove(item);
		}

		private void AddVisibleItem(FileWatcherItemViewModel item)
		{
			if (SelectedFilter == FileWatcherItemFilter.All)
			{
				VisibleFileWatcherItems.Add(item);
			}
			else if (SelectedFilter == FileWatcherItemFilter.Active)
			{
				if (item.IsActive)
					VisibleFileWatcherItems.Add(item);
			}
			else if (SelectedFilter == FileWatcherItemFilter.Inactive)
			{
				if (!item.IsActive)
					VisibleFileWatcherItems.Add(item);
			}
		}

		public void Dispose()
		{
			FileWatcherItems.Clear();
		}
	}
}