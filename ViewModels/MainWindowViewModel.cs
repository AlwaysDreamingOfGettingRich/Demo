using AtomUI.Desktop.Controls;
using BugDemo.Models;
using System.Collections.Generic;

namespace BugDemo.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        public string Greeting { get; } = "Welcome to Avalonia!";
        public List<TestModel> DataList { get; set; } = new List<TestModel>()
        {
            new TestModel(),
            new TestModel(),
            new TestModel(),
            new TestModel(),
            new TestModel(),
            new TestModel(),
            new TestModel(),
            new TestModel(),
            new TestModel(),
            new TestModel(),
            new TestModel(),
            new TestModel(),
            new TestModel(),
            new TestModel(),
            new TestModel(),
        };
    }
}
