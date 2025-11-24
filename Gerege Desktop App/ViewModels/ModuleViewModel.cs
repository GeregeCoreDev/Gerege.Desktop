using System.Windows.Controls;

namespace Gerege_Desktop_App.ViewModels
{
 public class ModuleViewModel
 {
 public string Id { get; set; } = string.Empty;
 public string Title { get; set; } = string.Empty;
 public UserControl Content { get; set; } = new UserControl();
 }
}
