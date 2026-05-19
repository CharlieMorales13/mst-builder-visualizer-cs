namespace WinFormsApp1
{
    public class Edge
    {
    public Node Node1 { get; set; }
    public Node Node2 { get; set; }
    public int Weight { get; set; }
    public Pen Pen { get; internal set; }

    public Edge(Node node1, Node node2, int weight)
    {
        Node1 = node1;
        Node2 = node2;
        Weight = weight;
    }

        public void DrawEdge(Graphics graphics)
        {
            using (Pen pen = new Pen(Color.Black,4))
            {
                graphics.DrawLine(pen, Node1.Location, Node2.Location);
            }
            using (Brush brush = new SolidBrush(Color.Black))
            {
                graphics.DrawString(Weight.ToString(), new Font("Arial", 13), brush, (Node1.Location.X + Node2.Location.X) / 2, (Node1.Location.Y + Node2.Location.Y) /2);
            }
        }
        public void RemoveEdge(Node deletedNode)
        {
            if (Node1 == deletedNode || Node2 == deletedNode)
            {
                Node1.Edges.Remove(this);
                Node2.Edges.Remove(this);
                Pen.Dispose();
            }
        }
    }
}
