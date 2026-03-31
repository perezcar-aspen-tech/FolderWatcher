using FolderWatcher.Enumerations;

namespace FolderWatcher.Helpers
{
	public class WatcherInfo
	{
		public string Source { get; set; }
		
		public DestinationType SelectedDestinationType { get; set; }

		public string Destination { get; set; }

		public string FileNameHint { get; set; }

		public bool IsActive { get; set; }
	}
}