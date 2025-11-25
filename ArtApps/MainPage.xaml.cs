using System.Collections.ObjectModel;

namespace ArtApps;

public partial class MainPage : ContentPage
{
    public class ArtWork
    {
        public string Title { get; set; }
        public string Price { get; set; }
        public string ImageUrl { get; set; }
    }

    public ObservableCollection<ArtWork> ArtWorks { get; set; }
    private bool isExpanded = false;

    public MainPage()
    {
        InitializeComponent();

        // FIXED: Image names match your uploaded files
        ArtWorks = new ObservableCollection<ArtWork>
        {
            new ArtWork { Title = "Peach Tree in Blossom", Price = "$950,000", ImageUrl = "drawfive.jpeg" },
            new ArtWork { Title = "The Starry Night", Price = "$100,000,000", ImageUrl = "drawtwo.jpeg" },
            new ArtWork { Title = "Sunflowers", Price = "$84,000,000", ImageUrl = "drawsix.jpeg" },
            new ArtWork { Title = "Wheat Field", Price = "$50,000,000", ImageUrl = "drawfour.jpeg" }
        };

        WorksCollection.ItemsSource = ArtWorks;
    }

    private void OnReadMoreTapped(object sender, EventArgs e)
    {
        if (isExpanded)
        {
            BioLabel.MaxLines = 2;
            ReadMoreLabel.Text = "Read More";
        }
        else
        {
            BioLabel.MaxLines = 100;
            ReadMoreLabel.Text = "Read Less";
        }
        isExpanded = !isExpanded;
    }
}