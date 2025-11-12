using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows.Input;
using System.Xml.Linq;

namespace counterOC.ViewModels
{
    public class CounterModel : INotifyPropertyChanged
    {
        private string name;
        private int value;
        private string colorHex;

        public string Name
        {
            get => name;
            set
            {
                if (name != value)
                {
                    name = value;
                    OnPropertyChanged(nameof(Name));
                }
            }
        }

        public int Value
        {
            get => value;
            set
            {
                if (this.value != value)
                {
                    this.value = value;
                    OnPropertyChanged(nameof(Value));
                }
            }
        }

        public string ColorHex
        {
            get => colorHex;
            set
            {
                if (colorHex != value)
                {
                    colorHex = value;
                    OnPropertyChanged(nameof(ColorHex));
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public class MainPageViewModel
    {
        public ObservableCollection<CounterModel> Counters { get; } = new ObservableCollection<CounterModel>();

        private readonly string filePath;

        public ICommand IncrementCommand { get; }
        public ICommand DecrementCommand { get; }

        public MainPageViewModel()
        {
            filePath = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "counters.xml"));

            IncrementCommand = new Command<CounterModel>(OnIncrement);
            DecrementCommand = new Command<CounterModel>(OnDecrement);

            LoadCounters();
        }

        public void AddCounter(string name, int startValue, string colorHex)
        {
            var newCounter = new CounterModel
            {
                Name = name,
                Value = startValue,
                ColorHex = string.IsNullOrWhiteSpace(colorHex) ? "#D3D3D3" : colorHex
            };

            Counters.Add(newCounter);
            SaveCounters();
        }

        private void OnIncrement(CounterModel counter)
        {
            if (counter == null) return;
            counter.Value++;
            SaveCounters();
        }

        private void OnDecrement(CounterModel counter)
        {
            if (counter == null) return;
            counter.Value--;
            SaveCounters();
        }

        private void SaveCounters()
        {
            try
            {
                var doc = new XDocument(
                    new XElement("Counters",
                        Counters.Select(c =>
                            new XElement("Counter",
                                new XAttribute("Name", c.Name),
                                new XAttribute("Value", c.Value),
                                new XAttribute("ColorHex", c.ColorHex)
                            )
                        )
                    )
                );

                doc.Save(filePath);
            }
            catch (Exception)
            {
                
            }
        }

        private void LoadCounters()
        {
            if (!File.Exists(filePath))
            {
                System.Diagnostics.Debug.WriteLine($"Plik nie istnieje: {filePath}");
                return;
            }

            try
            {
                var doc = XDocument.Load(filePath);
                var loaded = doc.Root.Elements("Counter")
                    .Select(x => new CounterModel
                    {
                        Name = (string)x.Attribute("Name"),
                        Value = (int?)x.Attribute("Value") ?? 0,
                        ColorHex = (string)x.Attribute("ColorHex") ?? "#D3D3D3"
                    });

                foreach (var c in loaded)
                    Counters.Add(c);

                System.Diagnostics.Debug.WriteLine($"Wczytano liczników: {Counters.Count}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"B³¹d wczytywania: {ex}");
            }
        }
    }
}


