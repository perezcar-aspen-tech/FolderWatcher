using FolderWatcher.Helpers;
using FolderWatcher.Infrastructure;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Windows.Data;
using System.Windows.Input;

namespace FolderWatcher.ViewModels.Notes;

public class NotesViewModel : ViewModelBase, IDisposable
{
	private bool IsDeserializing { get; set; }

	public NotesViewModel()
	{
		Notes = new ObservableCollection<NotesItemViewModel>();
		var collection = (ListCollectionView)CollectionViewSource.GetDefaultView(Notes);
		collection.SortDescriptions.Add(new SortDescription("Topic", ListSortDirection.Ascending));
	}

	public ObservableCollection<NotesItemViewModel> Notes { get; }
	
	private NotesItemViewModel selectedNote;
	public NotesItemViewModel SelectedNote
	{
		get => selectedNote;

		set
		{
			if (selectedNote == value) return;
			selectedNote = value;
			RaisePropertyChanged();
		}
	}

	public bool CanEditDescription
	{
		get
		{
			if (SelectedNote == null) return false;
			return SelectedNote.CanEditDescription;
		}
	}

	public bool IsDescriptionReadOnly => !CanEditDescription;

	private ICommand addCommand;
	public ICommand AddCommand => addCommand ??= new DelegateCommand(OnAddCommand);

	private void OnAddCommand(object param)
	{
		AddNote();
	}

	private ICommand deleteCommand;
	public ICommand DeleteCommand => deleteCommand ??= new DelegateCommand(OnDeleteCommand);

	private void OnDeleteCommand(object param)
	{
		if (SelectedNote != null)
		{
			Notes.Remove(SelectedNote);
			SelectedNote = null;
			if (Notes.Any())
			{
				SelectedNote = Notes.LastOrDefault();
			}
			
			SerializeToFile();
		}
	}

	public void FirePropertyChanged(string propertyName)
	{
		RaisePropertyChanged(propertyName);
	}

	public void AddNote()
	{
		var note = new NotesItemViewModel($"Note {Notes.Count + 1}", this);
		Notes.Add(note);
		SelectedNote = note;
		SerializeToFile();
	}
	
	public void SerializeToFile()
	{
		if (IsDeserializing) return;

		List<NoteInfo> infos = new List<NoteInfo>();
		foreach (var n in Notes)
			infos.Add(new NoteInfo
			{
				Topic = n.Topic,
				Description = n.Description
			});

		var json = System.Text.Json.JsonSerializer.Serialize(infos,
			new System.Text.Json.JsonSerializerOptions { WriteIndented = true });

		var filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
			"NotesViewModelData.json");
		File.WriteAllText(filePath, json);
	}

	public void DeserializeFromFile()
	{
		IsDeserializing = true;
		var filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
			"NotesViewModelData.json");

		Notes.Clear();
		var fi = new FileInfo(filePath);
		if (!fi.Exists) return;

		try
		{
			using var fs = new FileStream(filePath, FileMode.Open);
			using var reader = new StreamReader(fs);
			var json = reader.ReadToEnd();
			var notes = System.Text.Json.JsonSerializer.Deserialize<List<NoteInfo>>(json);
			if (notes == null) return;

			foreach (var n in notes)
			{
				if (string.IsNullOrEmpty(n.Topic) && string.IsNullOrEmpty(n.Description))
					continue;
				var vm = new NotesItemViewModel(n.Topic, this);
				vm.Description = n.Description;
				Notes.Add(vm);
			}

			if (Notes.Any())
				SelectedNote = Notes.First();

			IsDeserializing = false;
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message);
		}
	}

	public void Dispose()
	{
		Notes.Clear();
	}
}