using FolderWatcher.Enumerations;
using FolderWatcher.Infrastructure;
using System.Diagnostics;
using System.IO;
using System.Windows.Input;

namespace FolderWatcher.ViewModels.FolderMapping
{
	public class FolderMappingItemViewModel : ViewModelBase
	{
		public DestinationType DestinationType { get; set; }

		public string FolderPath { get; set; }

		private ICommand selectFolderCommand;
		public ICommand SelectFolderCommand => selectFolderCommand ??= new DelegateCommand(OnSelectFolder);

		private void OnSelectFolder(object param)
		{
			using var dialog = new FolderBrowserDialog();
			if (dialog.ShowDialog() != DialogResult.OK) return;

			FolderPath = dialog.SelectedPath;
			RaisePropertyChanged(nameof(FolderPath));

			if (!string.IsNullOrEmpty(FolderPath))
			{
				var fi = new FileInfo(FolderPath);
				if (!fi.Exists)
				{
					Debug.WriteLine("Invalid Folder Path");
				}
			}
		}
	}
}
