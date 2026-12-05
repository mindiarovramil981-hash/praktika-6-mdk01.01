using System;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Practice6
{
    public sealed class TV
    {
        private readonly Channel[] channels;
        public int ChannelIndex { get; private set; }
        public bool IsOn { get; private set; } = true;
        public void TogglePower() => IsOn = !IsOn;
        public Uri Source => channels[ChannelIndex].Source;

        public TV(Channel[] channels)
        {
            if (channels == null || channels.Length == 0)
                throw new ArgumentException("Нужен хотя бы один канал.", nameof(channels));
            this.channels = (Channel[])channels.Clone();
        }

        public void NextChannel() => ChannelIndex = (ChannelIndex + 1) % channels.Length;
        public void BackChannel() => ChannelIndex = (ChannelIndex + channels.Length - 1) % channels.Length;
    }
}

