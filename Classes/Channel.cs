using System;

namespace Practice6
{
    public sealed class Channel
    {
        public Uri Source { get; }

        public Channel(Uri source)
        {
            Source = source ?? throw new ArgumentNullException(nameof(source));
        }
    }
}
