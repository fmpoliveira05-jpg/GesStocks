namespace GesStocksApp
{
    partial class EntityListForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblFilterId = new System.Windows.Forms.Label();
            this.txtFilterId = new System.Windows.Forms.TextBox();
            this.lblFilterName = new System.Windows.Forms.Label();
            this.txtFilterName = new System.Windows.Forms.TextBox();
            this.grpFilters = new System.Windows.Forms.GroupBox();
            this.btnApply = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.dgvEntities = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEntities)).BeginInit();
            this.grpFilters.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblFilterId
            // 
            this.lblFilterId.AutoSize = true;
            this.lblFilterId.Location = new System.Drawing.Point(20, 20);
            this.lblFilterId.Name = "lblFilterId";
            this.lblFilterId.Size = new System.Drawing.Size(60, 13);
            this.lblFilterId.TabIndex = 0;
            this.lblFilterId.Text = "Id";
            // 
            // txtFilterId
            // 
            this.txtFilterId.Location = new System.Drawing.Point(70, 17);
            this.txtFilterId.Name = "txtFilterId";
            this.txtFilterId.Size = new System.Drawing.Size(80, 20);
            this.txtFilterId.TabIndex = 1;
            // 
            // lblFilterName
            // 
            this.lblFilterName.AutoSize = true;
            this.lblFilterName.Location = new System.Drawing.Point(20, 48);
            this.lblFilterName.Name = "lblFilterName";
            this.lblFilterName.Size = new System.Drawing.Size(60, 13);
            this.lblFilterName.TabIndex = 2;
            this.lblFilterName.Text = "Nome";
            // 
            // txtFilterName
            // 
            this.txtFilterName.Location = new System.Drawing.Point(70, 45);
            this.txtFilterName.Name = "txtFilterName";
            this.txtFilterName.Size = new System.Drawing.Size(250, 20);
            this.txtFilterName.TabIndex = 3;
            // 
            // grpFilters
            // 
            this.grpFilters.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.grpFilters.Controls.Add(this.btnApply);
            this.grpFilters.Controls.Add(this.btnClear);
            this.grpFilters.Location = new System.Drawing.Point(600, 8);
            this.grpFilters.Name = "grpFilters";
            this.grpFilters.Size = new System.Drawing.Size(180, 58);
            this.grpFilters.TabIndex = 4;
            this.grpFilters.TabStop = false;
            this.grpFilters.Text = "Filtros";
            // 
            // btnApply
            // 
            this.btnApply.Location = new System.Drawing.Point(10, 22);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(75, 23);
            this.btnApply.TabIndex = 0;
            this.btnApply.Text = "Aplicar";
            this.btnApply.UseVisualStyleBackColor = true;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(92, 22);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 23);
            this.btnClear.TabIndex = 1;
            this.btnClear.Text = "Limpar";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // dgvEntities
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dgvEntities.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvEntities.AllowUserToResizeRows = false;
            this.dgvEntities.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvEntities.RowHeadersVisible = false;
            this.dgvEntities.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvEntities.AllowUserToAddRows = false;
            this.dgvEntities.AllowUserToDeleteRows = false;
            this.dgvEntities.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEntities.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.dgvEntities.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEntities.Location = new System.Drawing.Point(12, 76);
            this.dgvEntities.Name = "dgvEntities";
            this.dgvEntities.ReadOnly = true;
            this.dgvEntities.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEntities.Size = new System.Drawing.Size(776, 332);
            this.dgvEntities.TabIndex = 5;
            // 
            // EntityListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 420);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Listar Entidades";
            this.Controls.Add(this.dgvEntities);
            this.Controls.Add(this.grpFilters);
            this.Controls.Add(this.txtFilterName);
            this.Controls.Add(this.lblFilterName);
            this.Controls.Add(this.txtFilterId);
            this.Controls.Add(this.lblFilterId);
            this.Name = "EntityListForm";
            this.Load += new System.EventHandler(this.EntityListForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEntities)).EndInit();
            this.grpFilters.ResumeLayout(false);
            this.grpFilters.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblFilterId;
        private System.Windows.Forms.TextBox txtFilterId;
        private System.Windows.Forms.Label lblFilterName;
        private System.Windows.Forms.TextBox txtFilterName;
        private System.Windows.Forms.GroupBox grpFilters;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridView dgvEntities;
    }
}
