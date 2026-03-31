using System.Windows;
using System.Windows.Threading;
using Microsoft.Xaml.Behaviors;

namespace FolderWatcher.Behaviors
{
	public class SetFocusBehavior : Behavior<FrameworkElement>
	{
		public static readonly DependencyProperty IsFocusedProperty =
			DependencyProperty.Register(nameof(IsFocused), typeof(bool),
			typeof(SetFocusBehavior), new PropertyMetadata(false, OnIsFocusedChanged));

		public bool IsFocused
		{
			get => (bool)GetValue(IsFocusedProperty);
			set => SetValue(IsFocusedProperty, value);
		}

		private static void OnIsFocusedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (d is SetFocusBehavior behavior && (bool)e.NewValue)
			{
				behavior.SetElementFocus();
			}
		}

		protected override void OnAttached()
		{
			base.OnAttached();
			AssociatedObject.Loaded += AssociatedObject_Loaded;
			AssociatedObject.IsVisibleChanged += AssociatedObject_IsVisibleChanged;
		}

		protected override void OnDetaching()
		{
			AssociatedObject.Loaded -= AssociatedObject_Loaded;
			AssociatedObject.IsVisibleChanged -= AssociatedObject_IsVisibleChanged;
			base.OnDetaching();
		}

		private void AssociatedObject_Loaded(object sender, RoutedEventArgs e)
		{
			SetFocusCore();
		}

		private void AssociatedObject_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			SetFocusCore();
		}

		private void SetFocusCore()
		{
			if (IsFocused)
				SetElementFocus();
		}
		
		private void SetElementFocus()
		{
			if (AssociatedObject == null) return;
			if (!AssociatedObject.IsVisible) return;

			// Use Dispatcher to ensure focus is set after layout is ready
			AssociatedObject.Dispatcher.BeginInvoke(DispatcherPriority.Input,
				new Action(() =>
				{
					AssociatedObject.Focus();

					if (AssociatedObject is System.Windows.Controls.TextBox tb)
					{
						tb.SelectAll(); 
					}
				}));
		}
	}
}
