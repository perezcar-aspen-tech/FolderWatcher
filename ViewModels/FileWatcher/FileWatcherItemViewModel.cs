using FolderWatcher.Enumerations;
using FolderWatcher.Infrastructure;
using FolderWatcher.Utilities;
using System.Diagnostics;
using System.IO;
using System.Windows.Input;
using System.Windows.Media;
using Color = System.Windows.Media.Color;

namespace FolderWatcher.ViewModels.FileWatcher
{
	public class FileWatcherItemViewModel : ViewModelBase
	{
		private readonly List<Color> colors = [
			Colors.Orange,
			Colors.Aquamarine,
			Colors.Fuchsia,
			Colors.DeepSkyBlue,
		];
		
		public FileWatcherItemViewModel(FileWatcherViewModel parentViewModel)
		{
			ParentViewModel = parentViewModel;
			SelectedDestinationType = DestinationType.DMC3Builder;
		}

		private static int index = -1;

		private SolidColorBrush viewBorderBrush;
		public SolidColorBrush ViewBorderBrush
		{
			get
			{
				if (viewBorderBrush == null)
				{
					index++;
					if (index == colors.Count)
						index = 0;

					viewBorderBrush = new SolidColorBrush(colors[index]);
				}
				return viewBorderBrush;
			}
		}

		private DestinationType selectedDestinationType;
		public DestinationType SelectedDestinationType
		{
			get
			{
				return selectedDestinationType;
			}

			set
			{
				selectedDestinationType = value;
				
				if (System.Windows.Application.Current?.MainWindow?.DataContext is MainViewModel vm)
				{
					var mapping = vm.FolderMappingViewModel.FolderMappings.FirstOrDefault(m => m.DestinationType == value);
					if (mapping != null)
						Destination = mapping.FolderPath;
				}
				
				RaisePropertyChanged();
				RaisePropertyChanged(nameof(Destination));
			}
		}

		private FileWatcherViewModel ParentViewModel { get; }

		public List<string> TargetExtensions { get; } = new List<string>() { ".dll", ".pdb" };

		public string Source { get; set; } = string.Empty;

		public string Destination { get; set; } = string.Empty;

		public string FileNameHint { get; set; } = string.Empty;

		public bool IsActive { get; set; } = true;

		private bool ProcessingFileNameHint { get; set; }

		private ICommand selectFolderCommand;
		public ICommand SelectFolderCommand => selectFolderCommand ??= new DelegateCommand(OnSelectFolder);

		private ICommand deleteCommand;
		public ICommand DeleteCommand => deleteCommand ??= new DelegateCommand(OnDelete);

		private ICommand defaultDestinationCommand;
		public ICommand DefaultDestinationCommand => defaultDestinationCommand ??= new DelegateCommand(OnDefaultDestination);

		private void OnSelectFolder(object param)
		{
			using var dialog = new FolderBrowserDialog();
			bool isChangingDestination = false;
			
			if (dialog.ShowDialog() == DialogResult.OK)
			{
				if (param.ToString() == "Source")
				{
					Source = dialog.SelectedPath;
					RaisePropertyChanged(nameof(Source));
				}
				else
				{
					isChangingDestination = true;
					Destination = dialog.SelectedPath;
					RaisePropertyChanged(nameof(Destination));
				}
			}

			if (!string.IsNullOrEmpty(Source) && !string.IsNullOrEmpty(Destination))
			{
				DirectoryInfo di = null;
				if (!isChangingDestination)
				{
					di = new DirectoryInfo(Source);
					if (!di.Exists)
					{
						Debug.WriteLine("Invalid Source");
						return;
					}
				}

				di = new DirectoryInfo(Destination);
				if (!di.Exists)
				{
					Debug.WriteLine("Invalid DestinationType");
					return;
				}

				if (isChangingDestination)
				{
					bool found = false;
					if (System.Windows.Application.Current?.MainWindow?.DataContext is MainViewModel mainViewModel)
					{
						var mappings = mainViewModel.FolderMappingViewModel.FolderMappings;
						foreach (var m in mappings)
						{
							if (m.FolderPath == Destination)
							{
								SelectedDestinationType = m.DestinationType;
								found = true;
								break;
							}
						}
					}

					if (!found)
						SelectedDestinationType = DestinationType.Custom;
				}
			}
		}

		private void OnDefaultDestination(object param)
		{
			Destination = Constants.DEFAULT_DESTINATION;
			RaisePropertyChanged(nameof(Destination));
		}

		private void OnDelete(object param)
		{
			ParentViewModel.RemoveItem(this);
		}

		private ICommand copyManualCommand;
		public ICommand CopyManualCommand => copyManualCommand ??= new DelegateCommand(OnCopyManual);

		private void OnCopyManual(object param)
		{
			foreach (string ext in TargetExtensions)
				CopyOneFile(ext);
		}

		private void CopyOneFile(string ext)
		{
			if (string.IsNullOrEmpty(FileNameHint))
			{
				DispatchMessage("Root FileName must be provided");
				return;
			}

			if (string.IsNullOrEmpty(Destination))
			{
				DispatchMessage("Error, DestinationType must be provided");
				return;
			}

			var fileName = $"{FileNameHint}{ext}";

			var fi = new FileInfo(Path.Combine(Source, fileName));
			if (ext == ".dll" && !fi.Exists)
			{
				DispatchMessage($"File does not exists: {fileName}");

				// Try .exe
				fileName = $"{FileNameHint}.exe";
				fi = new FileInfo(Path.Combine(Source, fileName));
			}
			
			if (!fi.Exists)
			{
				DispatchMessage($"File does not exists: {fileName}");
				return;
			}

			var finalSource = Path.Combine(Source, fileName);
			var finalDestination = Path.Combine(Destination, fileName);
			CopyFile(fileName, finalSource, finalDestination);
		}

		private void CopyFile(string fileName, string source, string destination)
		{
			try
			{
				var fi = new FileInfo(source);
				if (!fi.Exists)
				{
					DispatchMessage($"File does not exists: {source}");
					return;
				}

				File.Copy(source, destination, true);
				DispatchFileCopyMessage(fileName);
			}
			catch (Exception ex)
			{
				RetryLoop(fileName, source, destination, ex);
			}
		}

		private void DispatchFileCopyMessage(string fileName)
		{
			// This needs to go to the UI Thread
			var uiDispatcher = System.Windows.Application.Current.Dispatcher;
			uiDispatcher.Invoke(() =>
			{
				var finalDestination = Path.Combine(Destination, fileName);
				var dt = File.GetLastWriteTime(finalDestination);

				var msg = CreateLogMessage(fileName, Destination, $"{dt.ToShortDateString()} {dt.ToShortTimeString()}");
				ParentViewModel.AddFileMovedMessage(msg);
			});
		}

		private string CreateLogMessage(string fileName, string destinationPath, string modifiedTime)
		{
			string msg = $"File: {fileName}\nCopied to: {destinationPath}\nLast Modified Time: {modifiedTime}";
			return msg;
		}

		private void DispatchMessage(string msg)
		{
			// This needs to go to the UI Thread
			var uiDispatcher = System.Windows.Application.Current.Dispatcher;
			uiDispatcher.Invoke(() =>
			{
				ParentViewModel.AddFileMovedMessage(msg);
			});
		}

		private void RetryLoop(string fileName, string source, string destination, Exception ex)
		{
			int counter = 3;
			bool failed = false;
			while (counter > 0)
			{
				Thread.Sleep(2000);
				counter--;
				try
				{
					File.Copy(source, destination, true);
					break;
				}
				catch (Exception ex2)
				{
					failed = true;
					Debug.WriteLine($"Retry attempt failed: {ex2.Message}");
				}
			}

			if (failed)
			{
				var uiDispatcher = System.Windows.Application.Current.Dispatcher;
				uiDispatcher.Invoke(() =>
				{
					ParentViewModel.AddFileMovedMessage($"Error: {ex.Message}");
				});
			}
		}
	}
}
