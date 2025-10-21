
using System;
using System.Reactive;
using System.Reactive.Linq;

using ReactiveUI;
using ReactiveUI.Validation.Abstractions;
using ReactiveUI.Validation.Contexts;
using ReactiveUI.Validation.Extensions;

namespace Avalonia.ReactiveUI.Validation.TestApp.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private string _email = "";

    public string Email
    {
        get => _email;
        set => this.RaiseAndSetIfChanged(ref _email, value);
    }

    public IObservable<bool> HasErrors { get; }

    public ValidationContext ValidationContext { get; } = new ValidationContext();

    public MainWindowViewModel()
    {
        // Setup validation rule
        this.ValidationRule(
            vm => vm.Email,
            email => !string.IsNullOrWhiteSpace(email),
            "Email is required");

        this.ValidationRule(
            vm => vm.Email,
            email => email.Contains("@"),
            "Email must contain @");

        // Observable to check if field has errors
        HasErrors = this.WhenAnyValue(x => x.Email)
            .Select(_ => ValidationContext.IsValid)
            .Select(isValid => !isValid)
            .ObserveOn(RxApp.MainThreadScheduler);
    }

}
