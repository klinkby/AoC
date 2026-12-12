using System.Drawing;

namespace Klinkby.AoC2026.Utils;

internal static class PointExtensions
{
    extension(Point p)
    {
        /// <summary>True when the position lies inside a grid of <paramref name="size" />.</summary>
        public bool Within(Size size) => p.X >= 0 && p.Y >= 0 && p.X < size.Width && p.Y < size.Height;

        /// <summary>Where a position at most one step outside a grid of <paramref name="size" /> lands in the neighbouring grid.</summary>
        public Point Wrap(Size size) => new((p.X + size.Width) % size.Width, (p.Y + size.Height) % size.Height);
    }
}
