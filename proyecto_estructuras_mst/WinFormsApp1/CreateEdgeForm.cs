using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1
{
    public class CreateEdgeForm : Form
    {
        private List<Node> nodes;
        private Node node1;
        private Point originPosition;
        private ComboBox comboBox2;
        private TextBox textBox1;

        public CreateEdgeForm(List<Node> nodes, Node originNode, Point originPosition)
        {
            this.nodes = nodes;
            this.node1 = originNode; // Initialize node1 with originNode
            this.originPosition = originPosition;
            this.Text = "Create Edge";
            this.Size = new Size(400, 300);
            this.StartPosition = FormStartPosition.CenterParent;

            this.SuspendLayout();

            Label label2 = new Label();
            label2.Text = "Nodo destino:";
            label2.Size = new Size(150, 20);
            label2.Location = new Point(50, 40);
            this.Controls.Add(label2);

            Label label3 = new Label();
            label3.Text = "Peso:";
            label3.Location = new Point(50, 80);
            this.Controls.Add(label3);

            comboBox2 = new ComboBox();
            comboBox2.DropDownStyle = ComboBoxStyle.DropDown;
            comboBox2.DataSource = nodes.Except(new[] { originNode }).ToList();
            comboBox2.DisplayMember = "Label";
            comboBox2.Location = new Point(230, 40);
            this.Controls.Add(comboBox2);

            textBox1 = new TextBox();
            textBox1.Location = new Point(230, 80);
            this.Controls.Add(textBox1);

            Button button1 = new Button();
            button1.Text = "Crear arista";
            button1.Location = new Point(200, 100);
            button1.Size = new Size(400, 40);
            button1.Dock = DockStyle.Bottom;
            button1.Click += button1_Click;
            this.Controls.Add(button1);

            this.ResumeLayout();
        }

        public void CreateEdge(Node node1, Node node2, int weight)
        {
            if (node2 != null) // Check if node2 is not null before creating the Edge objects
            {
                Edge edge = new Edge(node1, node2, weight);
                node1.Edges.Add(edge);
                node2.Edges.Add(new Edge(node2, node1, weight));
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Node node2 = (Node)comboBox2.SelectedItem;
            int weight;
            if (int.TryParse(textBox1.Text, out weight))
            {
                CreateEdge(node1, node2, weight);
                this.Close();
            }
        }
    }
}
