using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Media.Imaging;

namespace ClipSnip.Core
{
    /// <summary>
    /// Thread-safe, strictly in-memory FIFO/MRU screenshot store capped at 5 items.
    /// Zero disk persistence by design.
    /// </summary>
    public sealed class HistoryStore
    {
        public const int MaxItems = 5;

        private readonly object _sync = new object();
        private readonly List<HistoryItem> _items = new List<HistoryItem>(MaxItems);

        public event EventHandler? Changed;

        public Guid? LastCopiedId { get; private set; }

        public int Count
        {
            get
            {
                lock (_sync)
                {
                    return _items.Count;
                }
            }
        }

        public HistoryItem Add(BitmapSource image)
        {
            if (image == null) throw new ArgumentNullException(nameof(image));

            if (!image.IsFrozen && image.CanFreeze)
            {
                image.Freeze();
            }

            BitmapSource thumbnail = ScreenCapture.CreateThumbnail(image, 440, 280);
            var item = new HistoryItem(image, thumbnail, DateTime.Now);

            lock (_sync)
            {
                _items.Insert(0, item);
                while (_items.Count > MaxItems)
                {
                    _items.RemoveAt(_items.Count - 1);
                }

                LastCopiedId = item.Id;
            }

            Changed?.Invoke(this, EventArgs.Empty);
            return item;
        }

        public void MarkCopied(Guid id)
        {
            lock (_sync)
            {
                if (_items.Any(i => i.Id == id))
                {
                    LastCopiedId = id;
                }
            }

            Changed?.Invoke(this, EventArgs.Empty);
        }

        public bool Remove(Guid id)
        {
            bool removed;
            lock (_sync)
            {
                int idx = _items.FindIndex(i => i.Id == id);
                removed = idx >= 0;
                if (removed)
                {
                    _items.RemoveAt(idx);
                    if (LastCopiedId == id)
                    {
                        LastCopiedId = _items.FirstOrDefault()?.Id;
                    }
                }
            }

            if (removed)
            {
                Changed?.Invoke(this, EventArgs.Empty);
            }

            return removed;
        }

        public void Clear()
        {
            bool hadItems;
            lock (_sync)
            {
                hadItems = _items.Count > 0;
                _items.Clear();
                LastCopiedId = null;
            }

            if (hadItems)
            {
                GC.Collect(2, GCCollectionMode.Optimized, blocking: false);
                Changed?.Invoke(this, EventArgs.Empty);
            }
        }

        public IReadOnlyList<HistoryItem> Snapshot()
        {
            lock (_sync)
            {
                return _items.ToArray();
            }
        }
    }
}
