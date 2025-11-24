using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Input;
using Gerege_Desktop_App.Views;

namespace Gerege_Desktop_App.ViewModels
{
 public class ShellViewModel : INotifyPropertyChanged
 {
 private string? _currentUserDisplay;
 public string? CurrentUserDisplay
 {
 get => _currentUserDisplay;
 set { _currentUserDisplay = value; OnPropertyChanged(); }
 }

 public ObservableCollection<ModuleViewModel> Modules { get; } = new();

 private ModuleViewModel? _selectedModule;
 public ModuleViewModel? SelectedModule
 {
 get => _selectedModule;
 set { _selectedModule = value; OnPropertyChanged(); }
 }

 public ICommand ShowLoginCommand { get; }

 public ShellViewModel()
 {
 ShowLoginCommand = new RelayCommand(_ => ShowLogin());
 // seed modules (RBAC will later filter)
 Modules.Add(new ModuleViewModel { Id = "sales", Title = "Sales", Content = new SalesView() });
 Modules.Add(new ModuleViewModel { Id = "payments", Title = "Payments", Content = new PaymentsView() });
 }

 private void ShowLogin()
 {
 var w = new LoginWindow();
 w.Owner = System.Windows.Application.Current?.MainWindow;
 if (w.ShowDialog() == true)
 {
 // read user from login window
 CurrentUserDisplay = w.ResultUser;
 // simple RBAC: if user contains "admin" show admin module
 if (CurrentUserDisplay?.ToLower().Contains("admin") == true)
 {
 if (!Modules.Any(m => m.Id == "admin"))
 {
 Modules.Add(new ModuleViewModel { Id = "admin", Title = "Admin", Content = new AdminView() });
 }
 }
 else
 {
 // remove admin if exists
 var admin = Modules.FirstOrDefault(m => m.Id == "admin");
 if (admin != null) Modules.Remove(admin);
 }
 }
 }

 #region INotify
 public event PropertyChangedEventHandler? PropertyChanged;
 private void OnPropertyChanged([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
 #endregion
 }
}
