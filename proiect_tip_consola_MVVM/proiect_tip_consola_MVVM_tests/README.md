# Teste NUnit pentru Student Management System

Acest proiect con?ine teste unitare pentru aplica?ia Student Management System utilizând NUnit framework.

## Structura Testelor

### Models Tests
- **StudentTests.cs**: Teste pentru modelul `Student`
  - Constructor validation
  - Property getter/setter tests
  - Edge cases (null, empty values)

### Store Tests
- **StudentsStoreTests.cs**: Teste pentru `StudentsStore`
  - Add student functionality
  - Event notifications
  - Collection management

### ViewModels Tests
- **MainViewModelTests.cs**: Teste pentru `MainViewModel`
  - Property change notifications
  - Grade input conversion (string to int)
  - Commands initialization
  - INotifyPropertyChanged implementation

- **DisplayStudentsViewModelTests.cs**: Teste pentru `DisplayStudentsViewModel`
  - ObservableCollection initialization
  - Data loading from store
  - Collection independence

- **ViewModelBaseTests.cs**: Teste pentru clasa de baz? `ViewModelBase`
  - PropertyChanged event
  - INotifyPropertyChanged implementation

### Commands Tests
- **CommandBaseTests.cs**: Teste pentru clasa abstract? `CommandBase`
  - ICommand implementation
  - CanExecute functionality
  - Event handling

- **ExitCommandTests.cs**: Teste pentru `ExitCommand`
  - Command creation
  - Basic functionality

- **ExportTheListOfStudentsCommandTests.cs**: Teste pentru `ExportTheListOfStudentsCommand`
  - CSV export functionality
  - Student sorting
  - File I/O operations
  - Edge cases (empty lists, special characters)

## Rularea Testelor

### Visual Studio
1. Deschide?i Test Explorer (Test > Test Explorer)
2. Click pe "Run All" pentru a rula toate testele

### Command Line
```bash
dotnet test
```

### Cu coverage
```bash
dotnet test /p:CollectCoverage=true
```

## Dependin?e

- NUnit 4.3.2
- NUnit3TestAdapter 5.0.0
- Microsoft.NET.Test.Sdk 17.14.0
- coverlet.collector 6.0.4

## Note

- Testele pentru `ExitCommand.Execute()` sunt limitate deoarece metoda apeleaz? `Application.Current.Shutdown()` care necesit? context WPF
- Testele pentru `DisplayStudentsCommand.Execute()` ?i `ExportTheListOfStudentsCommand.Execute()` sunt limitate deoarece afi?eaz? MessageBox-uri
- Pentru teste complete E2E, ar fi necesare teste de integrare sau UI automation tests

## Acoperire

Testele acoper?:
- ? Models (Student)
- ? Store (StudentsStore)
- ? ViewModels (MainViewModel, DisplayStudentsViewModel, ViewModelBase)
- ? Commands (CommandBase, ExitCommand, ExportTheListOfStudentsCommand)
- ? Business logic (grade conversion, sorting, CSV export)
- ?? UI Logic (necesit? integration tests)

## Conven?ii

- **SetUp**: Folosit pentru ini?ializarea obiectelor înainte de fiecare test
- **TearDown**: Folosit pentru cur??area resurselor dup? fiecare test
- **Naming**: Testele urmeaz? pattern-ul `MethodName_Scenario_ExpectedResult`
- **AAA Pattern**: Arrange, Act, Assert

## Exemple de Rulare

```bash
# Run all tests
dotnet test

# Run tests from a specific class
dotnet test --filter "FullyQualifiedName~StudentTests"

# Run tests with detailed output
dotnet test --logger "console;verbosity=detailed"
```
