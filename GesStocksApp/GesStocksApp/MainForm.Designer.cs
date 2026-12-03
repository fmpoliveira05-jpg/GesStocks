namespace GesStocksApp
{
    partial class MainForm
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuTables = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCountries = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuUnitsOfMeasure = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCategories = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuProducts = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEntities = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMovements = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSearches = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMovementSearch = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            //
            // menuStrip1
            //
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuTables,
            this.mnuMovements,
            this.mnuSearches});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(584, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            //
            // mnuTables
            //
            this.mnuTables.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuCountries,
            this.mnuUnitsOfMeasure,
            this.mnuCategories,
            this.mnuProducts,
            this.mnuEntities});
            this.mnuTables.Name = "mnuTables";
            this.mnuTables.Size = new System.Drawing.Size(57, 20);
            this.mnuTables.Text = "Tabelas";
            //
            // mnuCountries
            //
            this.mnuCountries.Name = "mnuCountries";
            this.mnuCountries.Size = new System.Drawing.Size(180, 22);
            this.mnuCountries.Text = "Paises";
            this.mnuCountries.Click += new System.EventHandler(this.mnuCountries_Click);
            //
            // mnuUnitsOfMeasure
            //
            this.mnuUnitsOfMeasure.Name = "mnuUnitsOfMeasure";
            this.mnuUnitsOfMeasure.Size = new System.Drawing.Size(180, 22);
            this.mnuUnitsOfMeasure.Text = "Unidade de Medida";
            this.mnuUnitsOfMeasure.Click += new System.EventHandler(this.mnuUnitsOfMeasure_Click);
            //
            // mnuCategories
            //
            this.mnuCategories.Name = "mnuCategories";
            this.mnuCategories.Size = new System.Drawing.Size(180, 22);
            this.mnuCategories.Text = "Categorias";
            this.mnuCategories.Click += new System.EventHandler(this.mnuCategories_Click);
            //
            // mnuProducts
            //
            this.mnuProducts.Name = "mnuProducts";
            this.mnuProducts.Size = new System.Drawing.Size(180, 22);
            this.mnuProducts.Text = "Produtos";
            this.mnuProducts.Click += new System.EventHandler(this.mnuProducts_Click);
            //
            // mnuEntities
            //
            this.mnuEntities.Name = "mnuEntities";
            this.mnuEntities.Size = new System.Drawing.Size(180, 22);
            this.mnuEntities.Text = "Entidades";
            this.mnuEntities.Click += new System.EventHandler(this.mnuEntities_Click);
            //
            // mnuMovements
            //
            this.mnuMovements.Name = "mnuMovements";
            this.mnuMovements.Size = new System.Drawing.Size(83, 20);
            this.mnuMovements.Text = "Movimentos";
            this.mnuMovements.Click += new System.EventHandler(this.mnuMovements_Click);
            //
            // mnuSearches
            //
            this.mnuSearches.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuMovementSearch});
            this.mnuSearches.Name = "mnuSearches";
            this.mnuSearches.Size = new System.Drawing.Size(70, 20);
            this.mnuSearches.Text = "Pesquisas";
            //
            // mnuMovementSearch
            //
            this.mnuMovementSearch.Name = "mnuMovementSearch";
            this.mnuMovementSearch.Size = new System.Drawing.Size(180, 22);
            this.mnuMovementSearch.Text = "Movimentos";
            this.mnuMovementSearch.Click += new System.EventHandler(this.mnuMovementSearch_Click);
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 311);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Menu Principal";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuTables;
        private System.Windows.Forms.ToolStripMenuItem mnuCountries;
        private System.Windows.Forms.ToolStripMenuItem mnuUnitsOfMeasure;
        private System.Windows.Forms.ToolStripMenuItem mnuCategories;
        private System.Windows.Forms.ToolStripMenuItem mnuProducts;
        private System.Windows.Forms.ToolStripMenuItem mnuEntities;
        private System.Windows.Forms.ToolStripMenuItem mnuMovements;
        private System.Windows.Forms.ToolStripMenuItem mnuSearches;
        private System.Windows.Forms.ToolStripMenuItem mnuMovementSearch;
    }
}
