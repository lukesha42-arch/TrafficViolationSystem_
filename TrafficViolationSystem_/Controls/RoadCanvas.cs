using System.Drawing.Drawing2D;
using TrafficViolationSystem.Models;
using TrafficViolationSystem.Models.Enums;
using TrafficViolationSystem.Simulation;

namespace TrafficViolationSystem.Controls;

public class RoadCanvas : Panel
{
    public SimulationEngine? Engine { get; set; }

    public RoadCanvas()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        Size = new Size(600, 600);
        BackColor = Color.FromArgb(56, 118, 62); // Колір газону
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        DrawRoadsAndMarkings(g);
        DrawRadarZone(g);

        if (Engine == null) return;

        DrawTrafficLights(g);
        DrawCars(g);
    }

    private static void DrawRoadsAndMarkings(Graphics g)
    {
        using var asphaltBrush = new SolidBrush(Color.FromArgb(52, 56, 64));
        using var borderPen = new Pen(Color.White, 2f);
        using var centerLinePen = new Pen(Color.FromArgb(230, 190, 40), 2f) { DashStyle = DashStyle.Dash };
        using var stopLinePen = new Pen(Color.White, 4f);

        // Полотно доріг (ширина 120px: від 240 до 360)
        g.FillRectangle(asphaltBrush, 240, 0, 120, 600); // Вертикальна дорога
        g.FillRectangle(asphaltBrush, 0, 240, 600, 120); // Горизонтальна дорога

        // Крайові лінії дороги
        g.DrawLine(borderPen, 240, 0, 240, 240);
        g.DrawLine(borderPen, 240, 360, 240, 600);
        g.DrawLine(borderPen, 360, 0, 360, 240);
        g.DrawLine(borderPen, 360, 360, 360, 600);

        g.DrawLine(borderPen, 0, 240, 240, 240);
        g.DrawLine(borderPen, 360, 240, 600, 240);
        g.DrawLine(borderPen, 0, 360, 240, 360);
        g.DrawLine(borderPen, 360, 360, 600, 360);

        // Осьові розділювальні лінії
        g.DrawLine(centerLinePen, 300, 0, 300, 230);
        g.DrawLine(centerLinePen, 300, 370, 300, 600);
        g.DrawLine(centerLinePen, 0, 300, 230, 300);
        g.DrawLine(centerLinePen, 370, 300, 600, 300);

        // Стоп-лінії перед перехрестям для кожної смуги
        g.DrawLine(stopLinePen, 242, 230, 298, 230); // NorthToSouth
        g.DrawLine(stopLinePen, 302, 370, 358, 370); // SouthToNorth
        g.DrawLine(stopLinePen, 230, 302, 230, 358); // WestToEast
        g.DrawLine(stopLinePen, 370, 242, 370, 298); // EastToWest
    }

    private static void DrawRadarZone(Graphics g)
    {
        using var radarPen = new Pen(Color.FromArgb(110, 255, 80, 80), 1.5f) { DashStyle = DashStyle.Dot };
        using var font = new Font("Segoe UI", 7.5f, FontStyle.Bold);
        using var textBrush = new SolidBrush(Color.FromArgb(180, 255, 255, 255));

        g.DrawRectangle(radarPen, 150, 150, 300, 300);
        g.DrawString("КАМЕРА / РАДАР (ЛІМІТ 50 КМ/ГОД)", font, textBrush, 154, 134);
    }

    private void DrawTrafficLights(Graphics g)
    {
        // Розміщення світлофорів на кутах перехрестя згідно з правостороннім рухом
        DrawSingleTrafficLight(g, Engine!.Lights[Direction.NorthToSouth], 210, 172);
        DrawSingleTrafficLight(g, Engine.Lights[Direction.SouthToNorth], 368, 372);
        DrawSingleTrafficLight(g, Engine.Lights[Direction.WestToEast], 210, 372);
        DrawSingleTrafficLight(g, Engine.Lights[Direction.EastToWest], 368, 172);
    }

    private static void DrawSingleTrafficLight(Graphics g, TrafficLight light, int x, int y)
    {
        using var boxBrush = new SolidBrush(Color.FromArgb(30, 30, 35));
        using var boxPen = new Pen(Color.Silver, 1.5f);

        // Корпус світлофора (22x56 px)
        g.FillRectangle(boxBrush, x, y, 22, 56);
        g.DrawRectangle(boxPen, x, y, 22, 56);

        bool redOn = light.State is LightState.Red or LightState.RedYellow;
        bool yellowOn = light.State is LightState.Yellow or LightState.RedYellow;
        bool greenOn = light.State == LightState.Green;

        DrawBulb(g, x + 5, y + 5, redOn ? Color.Red : Color.FromArgb(70, 20, 20));
        DrawBulb(g, x + 5, y + 22, yellowOn ? Color.Gold : Color.FromArgb(70, 60, 15));
        DrawBulb(g, x + 5, y + 39, greenOn ? Color.LimeGreen : Color.FromArgb(20, 65, 25));
    }

    private static void DrawBulb(Graphics g, int x, int y, Color color)
    {
        using var brush = new SolidBrush(color);
        g.FillEllipse(brush, x, y, 12, 12);
    }

    private void DrawCars(Graphics g)
    {
        using var plateFont = new Font("Consolas", 7f, FontStyle.Bold);
        using var plateBgBrush = new SolidBrush(Color.FromArgb(210, 255, 255, 255));
        using var plateTextBrush = new SolidBrush(Color.Black);
        using var glassBrush = new SolidBrush(Color.FromArgb(180, 30, 40, 50));
        using var violationPen = new Pen(Color.Red, 2.5f);
        using var normalPen = new Pen(Color.Black, 1f);

        foreach (var car in Engine!.GetAllCars())
        {
            var rect = new RectangleF(car.X, car.Y, car.Width, car.Height);

            // Кузов авто
            using (var bodyBrush = new SolidBrush(car.Color))
            {
                g.FillRectangle(bodyBrush, rect);
            }

            // Лобове скло (показує напрямок руху автомобіля)
            RectangleF windshield = car.Direction switch
            {
                Direction.NorthToSouth => new RectangleF(car.X + 3, car.Y + car.Height - 13, car.Width - 6, 8),
                Direction.SouthToNorth => new RectangleF(car.X + 3, car.Y + 5, car.Width - 6, 8),
                Direction.WestToEast => new RectangleF(car.X + car.Width - 13, car.Y + 3, 8, car.Height - 6),
                Direction.EastToWest => new RectangleF(car.X + 5, car.Y + 3, 8, car.Height - 6),
                _ => RectangleF.Empty
            };
            g.FillRectangle(glassBrush, windshield);

            // Контур (якщо зафіксовано порушення — яскрава червона рамка)
            bool hasViolation = car.RedLightViolationRecorded || car.SpeedingViolationRecorded;
            g.DrawRectangle(hasViolation ? violationPen : normalPen, car.X, car.Y, car.Width, car.Height);

            // Підпис держномера поруч із авто
            SizeF textSize = g.MeasureString(car.LicensePlate, plateFont);
            float labelX = car.X + (car.Width - textSize.Width) / 2f;
            float labelY = car.Y - textSize.Height - 2f;

            g.FillRectangle(plateBgBrush, labelX - 1, labelY, textSize.Width + 2, textSize.Height);
            g.DrawString(car.LicensePlate, plateFont, plateTextBrush, labelX, labelY);
        }
    }
}