using FolderWatcher.Infrastructure;
using System.Windows.Data;
using System.Windows.Input;

namespace FolderWatcher.ViewModels.Notes;

public class NotesItemViewModel : ViewModelBase
{
	public NotesItemViewModel(string topic, NotesViewModel parentViewModel)
	{
		IsInitializing = true;
		ParentViewModel = parentViewModel;
		Topic = topic;
		Description = $"Provide a description for {Topic}";
		IsInitializing = false;
	}

	private bool IsInitializing { get; }

	public NotesViewModel ParentViewModel { get; }

	private string topic;
	public string Topic
	{
		get => topic;

		set
		{
			if (topic == value) return;
			topic = value;
			RaisePropertyChanged();
			Save();
		}
	}

	public int Index
	{
		get
		{
			var collection = (ListCollectionView)CollectionViewSource.GetDefaultView(ParentViewModel.Notes);
			return collection.IndexOf(this) + 1;
		}
	} 

	private string description;
	public string Description
	{
		get => description;

		set
		{
			if (description == value) return;
			description = value;
			Save();
			RaisePropertyChanged();
		}
	}

	private ICommand editCommand;
	public ICommand EditCommand => editCommand ??= new DelegateCommand(OnEditCommand);

	private void OnEditCommand(object param)
	{
		CanEdit = !CanEdit;
	}
	
	private bool canEdit;
	public bool CanEdit
	{
		get => canEdit;

		set
		{
			if (canEdit == value) return;
			canEdit = value;
			Save();
			RaisePropertyChanged();
		}
	}

	private ICommand editDescriptionCommand;
	public ICommand EditDescriptionCommand => editDescriptionCommand ??= new DelegateCommand(OnEditDescriptionCommand);

	private void OnEditDescriptionCommand(object param)
	{
		CanEditDescription = !CanEditDescription;
	}

	private bool canEditDescription;
	public bool CanEditDescription
	{
		get => canEditDescription;

		set
		{
			if (canEditDescription == value) return;
			canEditDescription = value;
			Save();
			RaiseParentPropertyChanges();
			RaisePropertyChanged();
		}
	}

	public void RaiseParentPropertyChanges()
	{
		ParentViewModel.FirePropertyChanged(nameof(CanEditDescription));
		ParentViewModel.FirePropertyChanged(nameof(ParentViewModel.IsDescriptionReadOnly));
	}

	private void Save()
	{
		if (IsInitializing) return;
		ParentViewModel.SerializeToFile();
	}
}