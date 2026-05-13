namespace Task_2.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private string _name = "";
    private string _age = "";
    private string _city = "";
    private string _resultText = "";
    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }
    public string Age
    {
        get => _age;
        set => SetProperty(ref _age, value);
    }
    public string City
    {
        get => _city;
        set => SetProperty(ref _city, value);
    }
    public string Greeting
    {
        get => _resultText;
        set => SetProperty(ref _resultText, value);
    }

    public void ShowCard()
    {
        if (string.IsNullOrEmpty(Name))
        {
            Name = "None";
        }

        if (string.IsNullOrEmpty(Age))
        {
            Age = "None";
        }

        if (string.IsNullOrEmpty(City))
        {
            City = "None";
        }
        
        Greeting = "Your Card: \n" +
                   $"Name: {Name} \n" +
                   $"Age: {Age} \n" +
                   $"City: {City} \n";
    }
}