using System;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Practice6
{

    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            var tv = new TV(new[]
            {
                new Channel(new Uri("https://storage.googleapis.com/gtv-videos-bucket/sample/BigBuckBunny.mp4")),
                new Channel(new Uri("https://storage.googleapis.com/gtv-videos-bucket/sample/ElephantsDream.mp4"))
            });
            void Refresh()
            {
                channel.Text = $"Канал {tv.ChannelIndex + 1}";
                media.Source = tv.Source;
                media.Play();
            }

            previous.Click += (_, __) => { tv.BackChannel(); Refresh(); };
            next.Click += (_, __) => { tv.NextChannel(); Refresh(); };
            media.MediaFailed += (_, __) => channel.Text = $"Канал {tv.ChannelIndex + 1} · видео недоступно";


            Loaded += (_, __) => Refresh();
            Closed += (_, __) => media.Close();
        }
    }
}




