using System.Collections.ObjectModel;

namespace TabbedPageDemo;

public class MonkeyDataModel
{
    public string? Name { set; get; }

    public string? Family { set; get; }

    public string? Subfamily { set; get; }

    public string? Tribe { set; get; }

    public string? Genus { set; get; }

    public string? PhotoUrl { set; get; }

    public static IList<MonkeyDataModel> All { set; get; }

    static MonkeyDataModel()
    {
        All = new ObservableCollection<MonkeyDataModel>
        {
            new MonkeyDataModel
            {
                Name = "Chimpanzee",
                Family = "Hominidae",
                Subfamily = "Homininae",
                Tribe = "Panini",
                Genus = "Pan",
                PhotoUrl = "monkey_face.png"
            },
            new MonkeyDataModel
            {
                Name = "Orangutan",
                Family = "Hominidae",
                Subfamily = "Ponginae",
                Genus = "Pongo",
                PhotoUrl = "orangutan.png"
            },
            new MonkeyDataModel
            {
                Name = "Tamarin",
                Family = "Callitrichidae",
                Genus = "Saguinus",
                PhotoUrl = "speak_no_evil_monkey.png"
            }
        };
    }
}
