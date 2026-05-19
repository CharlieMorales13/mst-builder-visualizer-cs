namespace WinFormsApp1
{
    public class Node
    {
        public string Label { get; set; }
        public Point Location { get; set; }
        public List<Edge> Edges { get; set; }
        public Size Size { get; set; }
        public Color Color { get; set; } = Color.Black;

        public Node(string label, Point location)
        {
            Label = label;
            Location = location;
            Edges = new List<Edge>();
            Size = new Size(30, 30);
        }

        public void RemoveEdges()
        {
            foreach (Edge edge in Edges.ToList())
            {
                edge.RemoveEdge(this);
            }
        }

        public bool IsPointInNode(Point point)
        {
            return Math.Pow(point.X - Location.X, 2) + Math.Pow(point.Y - Location.Y, 2) <= Math.Pow(Size.Width / 2, 2);
        }

        

        public void DrawNode(Graphics graphics)
        {
            using (Brush brush = new SolidBrush(Color))
            {
                graphics.FillEllipse(brush, Location.X - Size.Width / 2, Location.Y - Size.Height / 2, Size.Width, Size.Height);
            }
            using (Pen pen = new Pen(Color.Black))
            {
                graphics.DrawString(Label, new Font("Arial", 10), Brushes.Black, Location.X + Size.Width / 2 + 5, Location.Y - Size.Height / 2 - 10);
            }
        }
    }
}