using FolderWatcher.Enumerations;
using FolderWatcher.Infrastructure;
using System.Collections.ObjectModel;
using System.IO;

namespace FolderWatcher.ViewModels.FolderMapping
{
	public class FolderMappingViewModel : ViewModelBase, IDisposable
	{
		public static List<DestinationType> DestinationTypes { get; set; }

		static FolderMappingViewModel()
		{
			DestinationTypes = Enum.GetValues(typeof(DestinationType)).Cast<DestinationType>().ToList();
		}

		public FolderMappingViewModel()
		{
			foreach(var d in DestinationTypes)
			{
				if (d == DestinationType.Custom) continue;
				FolderMappings.Add(new FolderMappingItemViewModel() { DestinationType = d });
			}
		}

		public ObservableCollection<FolderMappingItemViewModel> FolderMappings { get; }
			= new ObservableCollection<FolderMappingItemViewModel>();

		public void SerializeToFile()
		{
			List<Helpers.FolderMapping> infos = new List<Helpers.FolderMapping>();
			foreach (var fm in FolderMappings)
				infos.Add(new Helpers.FolderMapping
				{
					DestinationType = fm.DestinationType,
					FolderPath = fm.FolderPath
				});

			var json = System.Text.Json.JsonSerializer.Serialize(infos,
				new System.Text.Json.JsonSerializerOptions { WriteIndented = true });

			var filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
				"FolderMappingData.json");
			File.WriteAllText(filePath, json);
		}

		public void DeserializeFromFile()
		{
			var filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
				"FolderMappingData.json");

			var fi = new FileInfo(filePath);
			if (!fi.Exists) return;
		
			try
			{
				using var fs = new FileStream(filePath, FileMode.Open);
				using var reader = new StreamReader(fs);
				var json = reader.ReadToEnd();
				var infos = System.Text.Json.JsonSerializer.Deserialize<List<Helpers.FolderMapping>>(json) 
					as List<Helpers.FolderMapping>;
				if (infos == null || !infos.Any()) return;

				FolderMappings.Clear();
				foreach (var item in infos)
				{
					var vm = new FolderMappingItemViewModel();
					vm.DestinationType = item.DestinationType;
					vm.FolderPath = item.FolderPath;
					FolderMappings.Add(vm);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		public void Dispose()
		{
			FolderMappings.Clear();
		}
	}
}