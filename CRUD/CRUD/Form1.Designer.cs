namespace CRUD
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtNome = new TextBox();
            txtEmail = new TextBox();
            txtTelefone = new TextBox();
            btnSalvar = new Button();
            btnAtualizar = new Button();
            btnConsultar = new Button();
            label4 = new Label();
            txtLocalizar = new TextBox();
            lstContatos = new ListView();
            ID = new Label();
            txtID = new TextBox();
            btnLimpar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(53, 129);
            label1.Name = "label1";
            label1.Size = new Size(40, 15);
            label1.TabIndex = 0;
            label1.Text = "Nome";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(53, 172);
            label2.Name = "label2";
            label2.Size = new Size(36, 15);
            label2.TabIndex = 1;
            label2.Text = "Email";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(53, 213);
            label3.Name = "label3";
            label3.Size = new Size(51, 15);
            label3.TabIndex = 2;
            label3.Text = "Telefone";
            // 
            // txtNome
            // 
            txtNome.Location = new Point(109, 126);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(178, 23);
            txtNome.TabIndex = 3;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(109, 169);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(178, 23);
            txtEmail.TabIndex = 4;
            // 
            // txtTelefone
            // 
            txtTelefone.Location = new Point(109, 210);
            txtTelefone.Name = "txtTelefone";
            txtTelefone.Size = new Size(178, 23);
            txtTelefone.TabIndex = 5;
            // 
            // btnSalvar
            // 
            btnSalvar.Location = new Point(109, 292);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(86, 23);
            btnSalvar.TabIndex = 6;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = true;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // btnAtualizar
            // 
            btnAtualizar.Location = new Point(158, 321);
            btnAtualizar.Name = "btnAtualizar";
            btnAtualizar.Size = new Size(86, 23);
            btnAtualizar.TabIndex = 7;
            btnAtualizar.Text = "Atualizar";
            btnAtualizar.UseVisualStyleBackColor = true;
            btnAtualizar.Click += btnAtualizar_Click;
            // 
            // btnConsultar
            // 
            btnConsultar.Location = new Point(661, 44);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(87, 23);
            btnConsultar.TabIndex = 9;
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(386, 26);
            label4.Name = "label4";
            label4.Size = new Size(53, 15);
            label4.TabIndex = 10;
            label4.Text = "Localizar";
            // 
            // txtLocalizar
            // 
            txtLocalizar.Location = new Point(386, 44);
            txtLocalizar.Name = "txtLocalizar";
            txtLocalizar.Size = new Size(269, 23);
            txtLocalizar.TabIndex = 11;
            // 
            // lstContatos
            // 
            lstContatos.Location = new Point(386, 73);
            lstContatos.Name = "lstContatos";
            lstContatos.Size = new Size(539, 343);
            lstContatos.TabIndex = 12;
            lstContatos.UseCompatibleStateImageBehavior = false;
            // 
            // ID
            // 
            ID.AutoSize = true;
            ID.Location = new Point(53, 252);
            ID.Name = "ID";
            ID.Size = new Size(18, 15);
            ID.TabIndex = 13;
            ID.Text = "ID";
            // 
            // txtID
            // 
            txtID.Location = new Point(109, 249);
            txtID.Name = "txtID";
            txtID.Size = new Size(178, 23);
            txtID.TabIndex = 14;
            // 
            // btnLimpar
            // 
            btnLimpar.Location = new Point(201, 292);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(86, 23);
            btnLimpar.TabIndex = 15;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(973, 450);
            Controls.Add(btnLimpar);
            Controls.Add(txtID);
            Controls.Add(ID);
            Controls.Add(lstContatos);
            Controls.Add(txtLocalizar);
            Controls.Add(label4);
            Controls.Add(btnConsultar);
            Controls.Add(btnAtualizar);
            Controls.Add(btnSalvar);
            Controls.Add(txtTelefone);
            Controls.Add(txtEmail);
            Controls.Add(txtNome);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtNome;
        private TextBox txtEmail;
        private TextBox txtTelefone;
        private Button btnSalvar;
        private Button btnAtualizar;
        private Button btnConsultar;
        private Label label4;
        private TextBox txtLocalizar;
        private ListView lstContatos;
        private Label ID;
        private TextBox txtID;
        private Button btnLimpar;
    }
}
