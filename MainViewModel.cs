using System.Collections.ObjectModel;
using FolderWatcher.Infrastructure;
using FolderWatcher.ViewModels.FileWatcher;
using FolderWatcher.ViewModels.FolderMapping;
using FolderWatcher.ViewModels.Notes;

namespace FolderWatcher
{
	public class MainViewModel : ViewModelBase, IDisposable
	{
		public MainViewModel()
		{
			Features = new ObservableCollection<string>() { "File Watcher", "Destination Mapping", "DMC3 Builder Notes" };
			SelectedFeature = Features[0];
			FileWatcherViewModel.DeserializeFromFile();
			FolderMappingViewModel.DeserializeFromFile();
			NotesViewModel.DeserializeFromFile();
		}

		public ObservableCollection<string> Features { get; }

		public FileWatcherViewModel FileWatcherViewModel { get; } = new ();

		public FolderMappingViewModel FolderMappingViewModel { get; } = new ();

		public NotesViewModel NotesViewModel { get; } = new();

		private string selectedFeature;
		public string SelectedFeature
		{
			get => selectedFeature;

			set
			{
				if (selectedFeature == value) return;
				selectedFeature = value;

				if (selectedFeature == "File Watcher")
				{
					SelectedViewModel = FileWatcherViewModel;
				}
				else if (selectedFeature == "Destination Mapping")
				{
					SelectedViewModel = FolderMappingViewModel;
				}
				else
				{
					SelectedViewModel = NotesViewModel;
				}

				RaisePropertyChanged();
				RaisePropertyChanged(nameof(SelectedViewModel));
			}
		}

		public ViewModelBase SelectedViewModel { get; set; }

		public void Dispose()
		{
			var watcher= FileWatcherViewModel;
			if (watcher != null)
			{
				watcher.SerializeToFile();
				watcher.Dispose();
			}

			var mappings = FolderMappingViewModel;
			if (mappings != null)
			{
				mappings.SerializeToFile();
				mappings.Dispose();
			}

			var notes = NotesViewModel;
			if (notes != null)
			{
				notes.SerializeToFile();
				notes.Dispose();
			}
		}
	}
}
