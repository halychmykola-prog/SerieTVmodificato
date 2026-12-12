namespace SerieTVmodificato
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.OutputElement = new System.Windows.Forms.ListView();
            this.AggiungiButton = new System.Windows.Forms.Button();
            this.textBoxNome = new System.Windows.Forms.TextBox();
            this.textBoxEpisodi = new System.Windows.Forms.TextBox();
            this.textBoxVoto = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.VisualizzaButton = new System.Windows.Forms.Button();
            this.ModificaButton = new System.Windows.Forms.Button();
            this.CancellaButton = new System.Windows.Forms.Button();
            this.VotoMaxButton = new System.Windows.Forms.Button();
            this.MediaVotiButton = new System.Windows.Forms.Button();
            this.ClearButton = new System.Windows.Forms.Button();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.SuspendLayout();
            // 
            // OutputElement
            // 
            this.OutputElement.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1});
            this.OutputElement.HideSelection = false;
            this.OutputElement.Location = new System.Drawing.Point(668, 12);
            this.OutputElement.Name = "OutputElement";
            this.OutputElement.Size = new System.Drawing.Size(426, 526);
            this.OutputElement.TabIndex = 0;
            this.OutputElement.UseCompatibleStateImageBehavior = false;
            this.OutputElement.View = System.Windows.Forms.View.Details;
            this.OutputElement.SelectedIndexChanged += new System.EventHandler(this.listView1_SelectedIndexChanged);
            // 
            // AggiungiButton
            // 
            this.AggiungiButton.Location = new System.Drawing.Point(115, 170);
            this.AggiungiButton.Name = "AggiungiButton";
            this.AggiungiButton.Size = new System.Drawing.Size(75, 23);
            this.AggiungiButton.TabIndex = 1;
            this.AggiungiButton.Text = "Aggiungi";
            this.AggiungiButton.UseVisualStyleBackColor = true;
            this.AggiungiButton.Click += new System.EventHandler(this.AggiungiButton_Click);
            // 
            // textBoxNome
            // 
            this.textBoxNome.Location = new System.Drawing.Point(100, 114);
            this.textBoxNome.Name = "textBoxNome";
            this.textBoxNome.Size = new System.Drawing.Size(100, 22);
            this.textBoxNome.TabIndex = 2;
            // 
            // textBoxEpisodi
            // 
            this.textBoxEpisodi.Location = new System.Drawing.Point(296, 114);
            this.textBoxEpisodi.Name = "textBoxEpisodi";
            this.textBoxEpisodi.Size = new System.Drawing.Size(100, 22);
            this.textBoxEpisodi.TabIndex = 3;
            // 
            // textBoxVoto
            // 
            this.textBoxVoto.Location = new System.Drawing.Point(489, 114);
            this.textBoxVoto.Name = "textBoxVoto";
            this.textBoxVoto.Size = new System.Drawing.Size(100, 22);
            this.textBoxVoto.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(125, 95);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 16);
            this.label1.TabIndex = 5;
            this.label1.Text = "Nome";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(311, 95);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(70, 16);
            this.label2.TabIndex = 6;
            this.label2.Text = "№ Episodi";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(520, 95);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 16);
            this.label3.TabIndex = 7;
            this.label3.Text = "Voto";
            // 
            // VisualizzaButton
            // 
            this.VisualizzaButton.Location = new System.Drawing.Point(314, 170);
            this.VisualizzaButton.Name = "VisualizzaButton";
            this.VisualizzaButton.Size = new System.Drawing.Size(75, 23);
            this.VisualizzaButton.TabIndex = 8;
            this.VisualizzaButton.Text = "Visualizza";
            this.VisualizzaButton.UseVisualStyleBackColor = true;
            this.VisualizzaButton.Click += new System.EventHandler(this.VisualizzaButton_Click);
            // 
            // ModificaButton
            // 
            this.ModificaButton.Location = new System.Drawing.Point(489, 170);
            this.ModificaButton.Name = "ModificaButton";
            this.ModificaButton.Size = new System.Drawing.Size(87, 23);
            this.ModificaButton.TabIndex = 9;
            this.ModificaButton.Text = "Modifica";
            this.ModificaButton.UseVisualStyleBackColor = true;
            this.ModificaButton.Click += new System.EventHandler(this.ModificaButton_Click);
            // 
            // CancellaButton
            // 
            this.CancellaButton.Location = new System.Drawing.Point(115, 245);
            this.CancellaButton.Name = "CancellaButton";
            this.CancellaButton.Size = new System.Drawing.Size(75, 23);
            this.CancellaButton.TabIndex = 10;
            this.CancellaButton.Text = "Cancella";
            this.CancellaButton.UseVisualStyleBackColor = true;
            // 
            // VotoMaxButton
            // 
            this.VotoMaxButton.Location = new System.Drawing.Point(314, 245);
            this.VotoMaxButton.Name = "VotoMaxButton";
            this.VotoMaxButton.Size = new System.Drawing.Size(75, 23);
            this.VotoMaxButton.TabIndex = 11;
            this.VotoMaxButton.Text = "Voto Max";
            this.VotoMaxButton.UseVisualStyleBackColor = true;
            // 
            // MediaVotiButton
            // 
            this.MediaVotiButton.Location = new System.Drawing.Point(489, 245);
            this.MediaVotiButton.Name = "MediaVotiButton";
            this.MediaVotiButton.Size = new System.Drawing.Size(88, 23);
            this.MediaVotiButton.TabIndex = 12;
            this.MediaVotiButton.Text = "MediaVoti";
            this.MediaVotiButton.UseVisualStyleBackColor = true;
            // 
            // ClearButton
            // 
            this.ClearButton.Location = new System.Drawing.Point(587, 515);
            this.ClearButton.Name = "ClearButton";
            this.ClearButton.Size = new System.Drawing.Size(75, 23);
            this.ClearButton.TabIndex = 13;
            this.ClearButton.Text = "Clear";
            this.ClearButton.UseVisualStyleBackColor = true;
            this.ClearButton.Click += new System.EventHandler(this.ClearButton_Click);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "";
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1106, 550);
            this.Controls.Add(this.ClearButton);
            this.Controls.Add(this.MediaVotiButton);
            this.Controls.Add(this.VotoMaxButton);
            this.Controls.Add(this.CancellaButton);
            this.Controls.Add(this.ModificaButton);
            this.Controls.Add(this.VisualizzaButton);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBoxVoto);
            this.Controls.Add(this.textBoxEpisodi);
            this.Controls.Add(this.textBoxNome);
            this.Controls.Add(this.AggiungiButton);
            this.Controls.Add(this.OutputElement);
            this.Name = "Form2";
            this.Text = "Form2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView OutputElement;
        private System.Windows.Forms.Button AggiungiButton;
        private System.Windows.Forms.TextBox textBoxNome;
        private System.Windows.Forms.TextBox textBoxEpisodi;
        private System.Windows.Forms.TextBox textBoxVoto;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button VisualizzaButton;
        private System.Windows.Forms.Button ModificaButton;
        private System.Windows.Forms.Button CancellaButton;
        private System.Windows.Forms.Button VotoMaxButton;
        private System.Windows.Forms.Button MediaVotiButton;
        private System.Windows.Forms.Button ClearButton;
        private System.Windows.Forms.ColumnHeader columnHeader1;
    }
}