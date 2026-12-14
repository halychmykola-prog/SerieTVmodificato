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
            System.Windows.Forms.ListViewItem listViewItem1 = new System.Windows.Forms.ListViewItem("");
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
            this.ColumnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.textBoxMod = new System.Windows.Forms.TextBox();
            this.textBoxCanc = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // OutputElement
            // 
            this.OutputElement.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.ColumnHeader1});
            this.OutputElement.HideSelection = false;
            this.OutputElement.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem1});
            this.OutputElement.Location = new System.Drawing.Point(501, 10);
            this.OutputElement.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.OutputElement.Name = "OutputElement";
            this.OutputElement.Size = new System.Drawing.Size(320, 428);
            this.OutputElement.TabIndex = 0;
            this.OutputElement.UseCompatibleStateImageBehavior = false;
            this.OutputElement.View = System.Windows.Forms.View.Details;
            this.OutputElement.SelectedIndexChanged += new System.EventHandler(this.listView1_SelectedIndexChanged);
            // 
            // AggiungiButton
            // 
            this.AggiungiButton.Location = new System.Drawing.Point(86, 138);
            this.AggiungiButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.AggiungiButton.Name = "AggiungiButton";
            this.AggiungiButton.Size = new System.Drawing.Size(56, 19);
            this.AggiungiButton.TabIndex = 1;
            this.AggiungiButton.Text = "Aggiungi";
            this.AggiungiButton.UseVisualStyleBackColor = true;
            this.AggiungiButton.Click += new System.EventHandler(this.AggiungiButton_Click);
            // 
            // textBoxNome
            // 
            this.textBoxNome.Location = new System.Drawing.Point(75, 93);
            this.textBoxNome.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.textBoxNome.Name = "textBoxNome";
            this.textBoxNome.Size = new System.Drawing.Size(76, 20);
            this.textBoxNome.TabIndex = 2;
            // 
            // textBoxEpisodi
            // 
            this.textBoxEpisodi.Location = new System.Drawing.Point(222, 93);
            this.textBoxEpisodi.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.textBoxEpisodi.Name = "textBoxEpisodi";
            this.textBoxEpisodi.Size = new System.Drawing.Size(76, 20);
            this.textBoxEpisodi.TabIndex = 3;
            // 
            // textBoxVoto
            // 
            this.textBoxVoto.Location = new System.Drawing.Point(367, 93);
            this.textBoxVoto.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.textBoxVoto.Name = "textBoxVoto";
            this.textBoxVoto.Size = new System.Drawing.Size(76, 20);
            this.textBoxVoto.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(94, 77);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "Nome";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(233, 77);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "№ Episodi";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(390, 77);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(29, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "Voto";
            // 
            // VisualizzaButton
            // 
            this.VisualizzaButton.Location = new System.Drawing.Point(86, 174);
            this.VisualizzaButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.VisualizzaButton.Name = "VisualizzaButton";
            this.VisualizzaButton.Size = new System.Drawing.Size(56, 19);
            this.VisualizzaButton.TabIndex = 8;
            this.VisualizzaButton.Text = "Visualizza";
            this.VisualizzaButton.UseVisualStyleBackColor = true;
            this.VisualizzaButton.Click += new System.EventHandler(this.VisualizzaButton_Click);
            // 
            // ModificaButton
            // 
            this.ModificaButton.Location = new System.Drawing.Point(86, 212);
            this.ModificaButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.ModificaButton.Name = "ModificaButton";
            this.ModificaButton.Size = new System.Drawing.Size(65, 19);
            this.ModificaButton.TabIndex = 9;
            this.ModificaButton.Text = "Modifica";
            this.ModificaButton.UseVisualStyleBackColor = true;
            this.ModificaButton.Click += new System.EventHandler(this.ModificaButton_Click);
            // 
            // CancellaButton
            // 
            this.CancellaButton.Location = new System.Drawing.Point(86, 248);
            this.CancellaButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.CancellaButton.Name = "CancellaButton";
            this.CancellaButton.Size = new System.Drawing.Size(56, 19);
            this.CancellaButton.TabIndex = 10;
            this.CancellaButton.Text = "Cancella";
            this.CancellaButton.UseVisualStyleBackColor = true;
            // 
            // VotoMaxButton
            // 
            this.VotoMaxButton.Location = new System.Drawing.Point(86, 280);
            this.VotoMaxButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.VotoMaxButton.Name = "VotoMaxButton";
            this.VotoMaxButton.Size = new System.Drawing.Size(65, 19);
            this.VotoMaxButton.TabIndex = 11;
            this.VotoMaxButton.Text = "VotoMax";
            this.VotoMaxButton.UseVisualStyleBackColor = true;
            // 
            // MediaVotiButton
            // 
            this.MediaVotiButton.Location = new System.Drawing.Point(85, 309);
            this.MediaVotiButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MediaVotiButton.Name = "MediaVotiButton";
            this.MediaVotiButton.Size = new System.Drawing.Size(66, 19);
            this.MediaVotiButton.TabIndex = 12;
            this.MediaVotiButton.Text = "MediaVoti";
            this.MediaVotiButton.UseVisualStyleBackColor = true;
            // 
            // ClearButton
            // 
            this.ClearButton.Location = new System.Drawing.Point(440, 418);
            this.ClearButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.ClearButton.Name = "ClearButton";
            this.ClearButton.Size = new System.Drawing.Size(56, 19);
            this.ClearButton.TabIndex = 13;
            this.ClearButton.Text = "Clear";
            this.ClearButton.UseVisualStyleBackColor = true;
            this.ClearButton.Click += new System.EventHandler(this.ClearButton_Click);
            // 
            // ColumnHeader1
            // 
            this.ColumnHeader1.Text = "";
            this.ColumnHeader1.Width = 310;
            // 
            // textBoxMod
            // 
            this.textBoxMod.Location = new System.Drawing.Point(188, 211);
            this.textBoxMod.Name = "textBoxMod";
            this.textBoxMod.Size = new System.Drawing.Size(100, 20);
            this.textBoxMod.TabIndex = 14;
            // 
            // textBoxCanc
            // 
            this.textBoxCanc.Location = new System.Drawing.Point(188, 248);
            this.textBoxCanc.Name = "textBoxCanc";
            this.textBoxCanc.Size = new System.Drawing.Size(100, 20);
            this.textBoxCanc.TabIndex = 15;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(305, 214);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(137, 13);
            this.label4.TabIndex = 16;
            this.label4.Text = "Nome di serie da modificare";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(305, 254);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(138, 13);
            this.label5.TabIndex = 17;
            this.label5.Text = "Nome di serie da cancellare";
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(830, 447);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.textBoxCanc);
            this.Controls.Add(this.textBoxMod);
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
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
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
        private System.Windows.Forms.ColumnHeader ColumnHeader1;
        private System.Windows.Forms.TextBox textBoxMod;
        private System.Windows.Forms.TextBox textBoxCanc;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
    }
}