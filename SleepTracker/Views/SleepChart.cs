using SleepTracker.Models;

namespace SleepTracker.Views;

/// <summary>График продолжительности и качества сна по выбранному периоду.</summary>
public class SleepChart : IDrawable
{
    public IReadOnlyList<ChartPoint> Points { get; set; } = Array.Empty<ChartPoint>();

    private static readonly Color Poor = Color.FromArgb("#E5484D");
    private static readonly Color Fair = Color.FromArgb("#F5A524");
    private static readonly Color Good = Color.FromArgb("#30A46C");
    private static readonly Color Text = Color.FromArgb("#98A2B8");
    private static readonly Color Grid = Color.FromArgb("#394150");

    /// <summary>Рисует оси, сетку и столбики с учётом доступной ширины.</summary>
    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        if (Points.Count == 0 || dirtyRect.Width < 80 || dirtyRect.Height < 80) return;

        const float left = 30, right = 6, top = 12, bottom = 28;
        float width = dirtyRect.Width - left - right;
        float height = dirtyRect.Height - top - bottom;
        float maxHours = (float)Math.Max(4, Math.Ceiling(Points.Max(p => p.Hours) / 4) * 4);
        canvas.FontColor = Text;
        canvas.FontSize = 10;
        canvas.StrokeColor = Grid;
        canvas.StrokeSize = 1;

        for (int i = 0; i <= 4; i++)
        {
            float y = top + height - height * i / 4;
            canvas.DrawLine(left, y, left + width, y);
            canvas.DrawString((maxHours * i / 4).ToString("0.#"), 0, y - 8, left - 5, 16,
                HorizontalAlignment.Right, VerticalAlignment.Center);
        }

        float step = width / Points.Count;
        float barWidth = Math.Min(Points.Count > 12 ? 8 : 16, step * 0.65f);
        // Подписи прореживаются в зависимости от ширины, не отрезая столбики.
        int labelEvery = Math.Max(1, (int)Math.Ceiling(46 / step));
        for (int i = 0; i < Points.Count; i++)
        {
            var point = Points[i];
            float x = left + step * (i + 0.5f);
            if (point.Hours > 0)
            {
                float barHeight = (float)(point.Hours / maxHours) * height;
                var quality = Math.Round(point.Quality, MidpointRounding.AwayFromZero);
                canvas.FillColor = quality <= 4 ? Poor : quality <= 7 ? Fair : Good;
                canvas.FillRoundedRectangle(x - barWidth / 2, top + height - barHeight,
                    barWidth, barHeight, Math.Min(4, barWidth / 2));
            }
            if (i % labelEvery == 0)
            {
                float labelWidth = Math.Min(46, width);
                float labelX = Math.Clamp(x - labelWidth / 2, left, left + width - labelWidth);
                canvas.DrawString(point.Label, labelX, top + height + 5, labelWidth, 18,
                    HorizontalAlignment.Center, VerticalAlignment.Center);
            }
        }
    }
}
