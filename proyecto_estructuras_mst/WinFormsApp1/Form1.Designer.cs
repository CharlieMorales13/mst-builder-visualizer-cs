namespace WinFormsApp1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            buttonInsertNode = new Button();
            buttonDeleteNode = new Button();
            buttonPrim = new Button();
            buttonReset = new Button();
            label1 = new Label();
            labelpuntaje = new Label();
            ButtonRandomGraph = new Button();
            ButtonClear = new Button();
            SuspendLayout();
            // 
            // buttonInsertNode
            // 
            buttonInsertNode.BackColor = SystemColors.GradientActiveCaption;
            buttonInsertNode.Font = new Font("Unispace", 11F, FontStyle.Bold, GraphicsUnit.Point);
            buttonInsertNode.ForeColor = SystemColors.ActiveCaptionText;
            buttonInsertNode.Location = new Point(12, 12);
            buttonInsertNode.Name = "buttonInsertNode";
            buttonInsertNode.Size = new Size(354, 76);
            buttonInsertNode.TabIndex = 0;
            buttonInsertNode.Text = "Insertar nodos.";
            buttonInsertNode.UseVisualStyleBackColor = false;
            buttonInsertNode.Click += ButtonInsertNode_Click;
            // 
            // buttonDeleteNode
            // 
            buttonDeleteNode.BackColor = Color.IndianRed;
            buttonDeleteNode.Font = new Font("Unispace", 11F, FontStyle.Bold, GraphicsUnit.Point);
            buttonDeleteNode.ForeColor = SystemColors.ActiveCaptionText;
            buttonDeleteNode.Location = new Point(14, 94);
            buttonDeleteNode.Name = "buttonDeleteNode";
            buttonDeleteNode.Size = new Size(352, 76);
            buttonDeleteNode.TabIndex = 1;
            buttonDeleteNode.Text = "Eliminar nodos.";
            buttonDeleteNode.UseVisualStyleBackColor = false;
            buttonDeleteNode.Click += ButtonDeleteNode_Click;
            // 
            // buttonPrim
            // 
            buttonPrim.BackColor = Color.YellowGreen;
            buttonPrim.Font = new Font("Unispace", 11F, FontStyle.Bold, GraphicsUnit.Point);
            buttonPrim.ForeColor = SystemColors.ActiveCaptionText;
            buttonPrim.Location = new Point(12, 258);
            buttonPrim.Name = "buttonPrim";
            buttonPrim.Size = new Size(352, 76);
            buttonPrim.TabIndex = 2;
            buttonPrim.Text = "Generar MST.";
            buttonPrim.UseVisualStyleBackColor = false;
            buttonPrim.Click += ButtonPrim_Click;
            // 
            // buttonReset
            // 
            buttonReset.BackColor = Color.Gray;
            buttonReset.Font = new Font("Unispace", 11F, FontStyle.Bold, GraphicsUnit.Point);
            buttonReset.ForeColor = SystemColors.ActiveCaptionText;
            buttonReset.Location = new Point(12, 176);
            buttonReset.Name = "buttonReset";
            buttonReset.Size = new Size(352, 76);
            buttonReset.TabIndex = 3;
            buttonReset.Text = "Reiniciar recorrido.";
            buttonReset.UseVisualStyleBackColor = false;
            buttonReset.Click += ButtonReset_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 706);
            label1.Name = "label1";
            label1.Size = new Size(74, 25);
            label1.TabIndex = 4;
            label1.Text = "Puntaje:";
            // 
            // labelpuntaje
            // 
            labelpuntaje.AutoSize = true;
            labelpuntaje.Location = new Point(94, 706);
            labelpuntaje.Name = "labelpuntaje";
            labelpuntaje.Size = new Size(22, 25);
            labelpuntaje.TabIndex = 5;
            labelpuntaje.Text = "0";
            // 
            // ButtonRandomGraph
            // 
            ButtonRandomGraph.BackColor = Color.Goldenrod;
            ButtonRandomGraph.Font = new Font("Unispace", 11F, FontStyle.Bold, GraphicsUnit.Point);
            ButtonRandomGraph.Location = new Point(12, 340);
            ButtonRandomGraph.Name = "ButtonRandomGraph";
            ButtonRandomGraph.Size = new Size(352, 67);
            ButtonRandomGraph.TabIndex = 0;
            ButtonRandomGraph.Text = "Generar grafo aleatorio";
            ButtonRandomGraph.UseVisualStyleBackColor = false;
            ButtonRandomGraph.Click += ButtonRandomGraph_Click;
            // 
            // ButtonClear
            // 
            ButtonClear.BackColor = Color.Turquoise;
            ButtonClear.Font = new Font("Unispace", 11F, FontStyle.Bold, GraphicsUnit.Point);
            ButtonClear.Location = new Point(12, 413);
            ButtonClear.Name = "ButtonClear";
            ButtonClear.Size = new Size(352, 67);
            ButtonClear.TabIndex = 0;
            ButtonClear.Text = "Limpiar todo.";
            ButtonClear.UseVisualStyleBackColor = false;
            ButtonClear.Click += ButtonClear_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.MenuBar;
            ClientSize = new Size(1678, 744);
            Controls.Add(ButtonClear);
            Controls.Add(ButtonRandomGraph);
            Controls.Add(labelpuntaje);
            Controls.Add(label1);
            Controls.Add(buttonInsertNode);
            Controls.Add(buttonDeleteNode);
            Controls.Add(buttonPrim);
            Controls.Add(buttonReset);
            Name = "Form1";
            Text = "Form1";
            TransparencyKey = Color.White;
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label labelpuntaje;
    }
}