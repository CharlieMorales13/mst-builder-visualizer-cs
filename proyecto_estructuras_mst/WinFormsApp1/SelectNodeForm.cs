namespace WinFormsApp1
{
    public class SelectNodeForm : Form
    {
        private List<Node> nodes;
        private ComboBox comboBox;

        public SelectNodeForm(List<Node> nodes)
        {
            this.nodes = nodes;
            this.Text = "Selecciona el nodo inicial.";
            this.Size = new Size(400, 200);
            this.StartPosition = FormStartPosition.CenterParent;

            // Suspende el diseño del formulario para evitar que se dibujen los controles mientras se añaden
            this.SuspendLayout();

            Label label1 = new Label();
            label1.Text = "Nodo inicial:";
            label1.Size = new Size(150, 20);
            label1.Location = new Point(30, 40);
            this.Controls.Add(label1);

            comboBox = new ComboBox();
            comboBox.DropDownStyle = ComboBoxStyle.DropDown;
            comboBox.DataSource = nodes;
            comboBox.DisplayMember = "Label";
            comboBox.Location = new Point(180, 40);
            this.Controls.Add(comboBox);

            Button button1 = new Button();
            button1.Text = "Formar MST";
            button1.Location = new Point(200, 100);
            button1.Size = new Size(400, 40);
            button1.Dock = DockStyle.Bottom;
            button1.Click += button1_Click;
            this.Controls.Add(button1);

            // ResumeLayout restaura el diseño del formulario y dibuja los controles
            this.ResumeLayout();
        }

        public Node SelectedNode
        {
            get { return (Node)comboBox.SelectedItem; }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
