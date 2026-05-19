using System;
using System.Drawing;
using System.Windows.Forms.VisualStyles;
using Timer = System.Windows.Forms.Timer;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private List<Node> nodes = new List<Node>();
        private List<Edge> edges = new List<Edge>();
        private Node selectedNode = null;
        private Button buttonInsertNode;
        private bool insertMode = false;
        private Point mouseOffset;
        private Button buttonDeleteNode;
        private bool deleteMode = false;
        private Button buttonPrim;
        private Timer timer;
        private Timer timer2 = new Timer();
        private Button buttonReset;
        private Button ButtonRandomGraph;
        private Button ButtonClear;

        public Form1()
        {

            this.MouseDown += Form1_MouseDown;
            this.SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.UserPaint |
            ControlStyles.DoubleBuffer, true);

            timer = new Timer();
            timer.Interval = 50; // Set the interval to 1 second
            timer.Enabled = true; // Start the timer
            timer.Tick += timer_Tick;

            InitializeComponent();
            this.FormClosing += new FormClosingEventHandler(Form1_FormClosing);


        }


        private void Form1_Load(object sender, EventArgs e)
        {
            this.MouseMove += Form1_MouseMove;
            this.MouseUp += Form1_MouseUp;
        }
        private void ButtonClear_Click(object sender, EventArgs e)
        {
            nodes.Clear();
            this.Invalidate(); // Actualiza el lienzo
        }

        // ACCIONAMIENTO DE BOTONES
        private void ButtonInsertNode_Click(object sender, EventArgs e)
        {
            insertMode = !insertMode;
            if (deleteMode == true)
            {
                deleteMode = false;
                buttonDeleteNode.Text = "Eliminar Nodo";
            }

            if (insertMode)
            {
                buttonInsertNode.Text = "Desactivar inserción";
            }
            else
            {
                buttonInsertNode.Text = "Insertar Nodo";
            }
        }
        private void ButtonDeleteNode_Click(object sender, EventArgs e)
        {
            deleteMode = !deleteMode;

            if (insertMode == true)
            {
                insertMode = false;
                buttonInsertNode.Text = "Insertar nodo";
            }

            if (deleteMode)
            {
                buttonDeleteNode.Text = "Desactivar Eliminar";
            }
            else
            {
                buttonDeleteNode.Text = "Eliminar Nodo";
            }
        }
        private void timer_Tick(object sender, EventArgs e)
        {
            this.Refresh();
        }
        private void ButtonRandomGraph_Click(object sender, EventArgs e)
        {
            nodes.Clear();
            edges.Clear();
            Random random = new Random();
            int numNodes = random.Next(5, 8); // Genera un número aleatorio de nodos entre 5 y 15
            int numEdges = numNodes - 1; // Genera un número aleatorio de aristas entre numNodes y el máximo posible

            // Crea los nodos
            for (int i = 0; i < numNodes; i++)
            {
                int x = random.Next(400, 1400); // Genera x entre 50 y 1223 (1273 - 50)
                int y = random.Next(50, 700); // Genera y entre 50 y 669 (719 - 50)
                Node node = new Node("Node " + (i + 1), new Point(x, y));
                nodes.Add(node);
            }

            // Crea las aristas
            for (int i = 0; i < numEdges; i++)
            {
                Node node1, node2;
                do
                {
                    node1 = nodes[random.Next(numNodes)];
                    node2 = nodes[random.Next(numNodes)];
                } while (node1 == node2 || EdgeExists(node1, node2)); // Verifica que no se cree una arista con el mismo nodo o que ya exista

                int weight = random.Next(1, 10); // Genera un peso aleatorio entre 1 y 10
                Edge edge = new Edge(node1, node2, weight);
                node1.Edges.Add(edge);
                node2.Edges.Add(edge);
                edges.Add(edge); // Agrega la arista a la lista de aristas existentes
            }

            
            Prim(nodes[0]);

            this.Invalidate(); // Actualiza el lienzo
        }
        private List<Edge> Primalg(Node startNode)
        {
            var mstEdges = new List<Edge>();
            var visitedNodes = new Dictionary<string, Node>();
            var mstEdgesSet = new HashSet<Edge>();
            var priorityQueue = new PriorityQueue<Edge, int>();

            visitedNodes[startNode.Label] = startNode;
            foreach (var edge in startNode.Edges)
            {
                priorityQueue.Enqueue(edge, edge.Weight);
            }

            while (priorityQueue.Count > 0)
            {
                var currentEdge = priorityQueue.Dequeue();
                var node2 = currentEdge.Node2;
                if (!visitedNodes.ContainsKey(node2.Label))
                {
                    mstEdges.Add(currentEdge);
                    mstEdgesSet.Add(currentEdge);
                    visitedNodes[node2.Label] = node2;
                    foreach (var edge in node2.Edges)
                    {
                        if (!mstEdgesSet.Contains(edge) && !visitedNodes.ContainsKey(edge.Node2.Label))
                        {
                            priorityQueue.Enqueue(edge, edge.Weight);
                        }
                    }
                }
            }

            if (mstEdges.Count < edges.Count)
            {
                // The graph is not connected.
                // Return a minimum spanning forest instead of a minimum spanning tree.
                var forests = new List<List<Edge>>();
                var unvisitedNodes = new HashSet<Node>(nodes);
                unvisitedNodes.RemoveWhere(n => visitedNodes.ContainsKey(n.Label));
                while (unvisitedNodes.Count > 0)
                {
                    var forest = new List<Edge>();
                    visitedNodes[startNode.Label] = startNode;
                    priorityQueue.Clear();
                    foreach (var edge in startNode.Edges)
                    {
                        priorityQueue.Enqueue(edge, edge.Weight);
                    }
                    while (priorityQueue.Count > 0)
                    {
                        var currentEdge = priorityQueue.Dequeue();
                        var node2 = currentEdge.Node2;
                        if (!visitedNodes.ContainsKey(node2.Label))
                        {
                            forest.Add(currentEdge);
                            mstEdgesSet.Add(currentEdge);
                            visitedNodes[node2.Label] = node2;
                            foreach (var edge in node2.Edges)
                            {
                                if (!mstEdgesSet.Contains(edge) && !visitedNodes.ContainsKey(edge.Node2.Label))
                                {
                                    priorityQueue.Enqueue(edge, edge.Weight);
                                }
                            }
                        }
                    }
                    forests.Add(forest);
                    unvisitedNodes.RemoveWhere(n => visitedNodes.ContainsKey(n.Label));
                }
                return forests.SelectMany(f => f).ToList();
            }
            else
            {
                return mstEdges;
            }
        }


        private bool EdgeExists(Node node1, Node node2)
        {
            foreach (Edge edge in edges)
            {
                if ((edge.Node1 == node1 && edge.Node2 == node2) || (edge.Node1 == node2 && edge.Node2 == node1))
                {
                    return true;
                }
            }
            return false;
        }

        private void ButtonPrim_Click(object sender, EventArgs e)
        {
            timer.Stop(); // Stop the timer
            Node startNode = null;
            using (var form = new SelectNodeForm(nodes))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    startNode = form.SelectedNode;
                }
                else
                {
                    return;
                }
            }
            Prim(startNode);
        }
        private void ButtonReset_Click(object sender, EventArgs e)
        {
            timer.Start();
        }


        private void DrawEdge(Edge edge, Pen pen)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<Edge, Pen>(DrawEdge), edge, pen);
                return;
            }

            this.CreateGraphics().DrawLine(pen, edge.Node1.Location, edge.Node2.Location);
        }

        // FUNCIÓN DEL ALGORITMO PRIM


        int puntaje;
        private void Prim(Node startNode)
        {
            var priorityQueue = new PriorityQueue<Edge, int>();

            var visitedNodes = new HashSet<Node>();

            var mstEdges = new List<Edge>();

            foreach (var edge in startNode.Edges)
            {
                priorityQueue.Enqueue(edge, edge.Weight);
            }

            visitedNodes.Add(startNode);

            while (priorityQueue.Count > 0)
            {
                var currentEdge = priorityQueue.Dequeue();

                if (!visitedNodes.Contains(currentEdge.Node2))
                {
                    mstEdges.Add(currentEdge);

                    visitedNodes.Add(currentEdge.Node2);

                    foreach (var edge in currentEdge.Node2.Edges)
                    {
                        if (!visitedNodes.Contains(edge.Node2))
                        {
                            priorityQueue.Enqueue(edge, edge.Weight);
                        }
                    }
                }
            }

            List<Node> nodesList = nodes.Where(n => !visitedNodes.Contains(n)).ToList();
            Node[] nodesArray = nodesList.ToArray();
            List<Edge> mstEdgesCopy = new List<Edge>(mstEdges);

            int iterationCounter = 0;
            bool showForm = false;

            foreach (var edge in mstEdgesCopy)
            {
                ComboBox comboBox = new ComboBox();
                iterationCounter++;
                Form form = new Form();
                Button button = new Button();
                showForm = iterationCounter % 2 == 0;

                if (showForm)
                {
                    form.Size = new Size(400, 200);
                    Label label = new Label();
                    label.Size = new Size(500, 40);
                    label.Location = new Point(30, 20);
                    label.Text = "¿Qué nodo será visitado a continuación?";

                    form.Controls.Add(label);

                    comboBox.DataSource = nodes.ToList();
                    comboBox.DisplayMember = "Label";
                    comboBox.Location = new Point(30, 60);
                    comboBox.Size = new Size(150, 50);
                    comboBox.DropDownStyle = ComboBoxStyle.DropDown;

                    form.Controls.Add(comboBox);

                    button.Text = "Checar";
                    button.Location = new Point(30, 100);
                    button.Size = new Size(150, 50);
                    button.DialogResult = DialogResult.OK;
                    button.Click += (sender, e) =>
                    {
                        // Get the selected node from the combo box
                        Node selectedNode = (Node)comboBox.SelectedItem;
                        // Compare the selected node with the destination node of the edge
                        if (selectedNode == edge.Node2)
                        {
                            // Do something if the nodes are the same
                            DrawEdge(edge, new Pen(Color.Red, 4));
                            MessageBox.Show("Correcto, el " + edge.Node2.Label + " es siguiente nodo a visitar del recorrido");
                            Thread.Sleep(1500);
                            puntaje = puntaje + 10;
                            labelpuntaje.Text = puntaje.ToString();

                        }
                        else
                        {
                            // Do something if the nodes are different
                            MessageBox.Show("Incorrecto, el nodo correcto es: " + edge.Node2.Label);
                        }
                    };
                    form.Controls.Add(button);
                    form.Visible = false;
                    DialogResult result = form.ShowDialog();


                    if (result == DialogResult.OK)
                    {
                        // Get the selected node from the combo box
                        Node selectedNode = (Node)comboBox.SelectedItem;
                        // Do something with the selected node
                        DrawEdge(edge, new Pen(Color.Red, 4));
                        Thread.Sleep(1500);
                    }
                    else
                    {
                        break;
                    }
                }
                else
                {
                    // Get the selected node from the combo box
                    Node selectedNode = (Node)comboBox.SelectedItem;
                    // Do something with the selected node
                    DrawEdge(edge, new Pen(Color.Red, 4));
                    Thread.Sleep(1500);
                }
            }
            MessageBox.Show("Recorrido minimum spanning tree desde: " + startNode.Label, Name);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            foreach (Node node in nodes)
            {
                node.DrawNode(e.Graphics);
            }

            foreach (Node node in nodes)
            {
                foreach (Edge edge in node.Edges)
                {
                    edge.DrawEdge(e.Graphics);
                }
            }
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (insertMode && e.Button == MouseButtons.Left)
            {
                Node node = new Node("Node " + (nodes.Count + 1), e.Location);
                nodes.Add(node);
                this.Invalidate();
            }
            else if (e.Button == MouseButtons.Right)
            {
                buttonInsertNode.Text = "Insertar nodo";
                buttonDeleteNode.Text = "Eliminar nodo";
                insertMode = false;
                deleteMode = false;
                // Select a node
                foreach (Node node in nodes)
                {
                    if (node.IsPointInNode(e.Location))
                    {
                        selectedNode = node;
                        break;
                    }
                }
                if (selectedNode != null)
                {
                    // Check if there's already an edge between the selected node and the node at the mouse position
                    Node nodeAtMousePosition = GetNodeAtMousePosition(e.Location);
                    // Create an edge
                    CreateEdgeForm form = new CreateEdgeForm(nodes, selectedNode, e.Location);
                    form.Show();
                    selectedNode = null;
                }
            }
            else if (e.Button == MouseButtons.Left && deleteMode)
            {
                foreach (Node node in nodes)
                {
                    if (node.IsPointInNode(e.Location))
                    {
                        nodes.Remove(node);
                        this.Invalidate();
                        break;
                    }
                }
            }
            else if (e.Button == MouseButtons.Left && !insertMode)
            {
                // Select a node
                foreach (Node node in nodes)
                {
                    if (node.IsPointInNode(e.Location))
                    {
                        selectedNode = node;
                        mouseOffset = new Point(e.X - selectedNode.Location.X, e.Y - selectedNode.Location.Y);
                        break;
                    }
                }
            }
        }

        private Node GetNodeAtMousePosition(Point point)
        {
            foreach (Node node in nodes)
            {
                if (node.IsPointInNode(point))
                {
                    return node;
                }
            }
            return null;
        }
        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (selectedNode != null && !insertMode)
            {
                selectedNode.Location = new Point(e.X - mouseOffset.X, e.Y - mouseOffset.Y);
                this.Invalidate();
            }
        }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
        }
        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            selectedNode = null;
        }

    }
}