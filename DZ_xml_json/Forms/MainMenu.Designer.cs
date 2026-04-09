namespace DZ_xml_json
{
    partial class MainMenu

    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.TreeNode treeNode1 = new System.Windows.Forms.TreeNode("Тарифы");
            System.Windows.Forms.TreeNode treeNode2 = new System.Windows.Forms.TreeNode("Клиенты");
            System.Windows.Forms.TreeNode treeNode3 = new System.Windows.Forms.TreeNode("Операторы");
            this.splitContainer = new System.Windows.Forms.SplitContainer();
            this.pictureBox = new System.Windows.Forms.PictureBox();
            this.treeView = new System.Windows.Forms.TreeView();
            this.LoadJSON_Btn = new System.Windows.Forms.Button();
            this.ShowInfo_Btn = new System.Windows.Forms.Button();
            this.LoadXML_Btn = new System.Windows.Forms.Button();
            this.dataGridView = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainer
            // 
            this.splitContainer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer.IsSplitterFixed = true;
            this.splitContainer.Location = new System.Drawing.Point(0, 0);
            this.splitContainer.Margin = new System.Windows.Forms.Padding(4);
            this.splitContainer.Name = "splitContainer";
            // 
            // splitContainer.Panel1
            // 
            this.splitContainer.Panel1.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.splitContainer.Panel1.Controls.Add(this.pictureBox);
            this.splitContainer.Panel1.Controls.Add(this.treeView);
            // 
            // splitContainer.Panel2
            // 
            this.splitContainer.Panel2.Controls.Add(this.LoadJSON_Btn);
            this.splitContainer.Panel2.Controls.Add(this.ShowInfo_Btn);
            this.splitContainer.Panel2.Controls.Add(this.LoadXML_Btn);
            this.splitContainer.Panel2.Controls.Add(this.dataGridView);
            this.splitContainer.Size = new System.Drawing.Size(1067, 554);
            this.splitContainer.SplitterDistance = 170;
            this.splitContainer.SplitterWidth = 5;
            this.splitContainer.TabIndex = 0;
            // 
            // pictureBox
            // 
            this.pictureBox.Image = global::DZ_xml_json.Properties.Resources.icon;
            this.pictureBox.Location = new System.Drawing.Point(0, -1);
            this.pictureBox.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox.Name = "pictureBox";
            this.pictureBox.Size = new System.Drawing.Size(166, 112);
            this.pictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox.TabIndex = 0;
            this.pictureBox.TabStop = false;
            // 
            // treeView
            // 
            this.treeView.BackColor = System.Drawing.Color.White;
            this.treeView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.treeView.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.treeView.Location = new System.Drawing.Point(0, 107);
            this.treeView.Margin = new System.Windows.Forms.Padding(4);
            this.treeView.Name = "treeView";
            treeNode1.Name = "Rates";
            treeNode1.Text = "Тарифы";
            treeNode2.Name = "Clients";
            treeNode2.Text = "Клиенты";
            treeNode3.Name = "Operators";
            treeNode3.Text = "Операторы";
            this.treeView.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
            treeNode1,
            treeNode2,
            treeNode3});
            this.treeView.Size = new System.Drawing.Size(166, 445);
            this.treeView.TabIndex = 6;
            this.treeView.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeView_AfterSelect);
            // 
            // LoadJSON_Btn
            // 
            this.LoadJSON_Btn.Location = new System.Drawing.Point(227, 8);
            this.LoadJSON_Btn.Name = "LoadJSON_Btn";
            this.LoadJSON_Btn.Size = new System.Drawing.Size(176, 91);
            this.LoadJSON_Btn.TabIndex = 3;
            this.LoadJSON_Btn.Text = "Загрузить JSON";
            this.LoadJSON_Btn.UseVisualStyleBackColor = true;
            this.LoadJSON_Btn.Click += new System.EventHandler(this.LoadJSONInfo_Click);
            // 
            // ShowInfo_Btn
            // 
            this.ShowInfo_Btn.Location = new System.Drawing.Point(438, 8);
            this.ShowInfo_Btn.Margin = new System.Windows.Forms.Padding(4);
            this.ShowInfo_Btn.Name = "ShowInfo_Btn";
            this.ShowInfo_Btn.Size = new System.Drawing.Size(176, 91);
            this.ShowInfo_Btn.TabIndex = 1;
            this.ShowInfo_Btn.Text = "Показать информацию";
            this.ShowInfo_Btn.UseVisualStyleBackColor = true;
            this.ShowInfo_Btn.Click += new System.EventHandler(this.ShowInfo_Btn_Click);
            // 
            // LoadXML_Btn
            // 
            this.LoadXML_Btn.Location = new System.Drawing.Point(29, 9);
            this.LoadXML_Btn.Margin = new System.Windows.Forms.Padding(4);
            this.LoadXML_Btn.Name = "LoadXML_Btn";
            this.LoadXML_Btn.Size = new System.Drawing.Size(176, 91);
            this.LoadXML_Btn.TabIndex = 1;
            this.LoadXML_Btn.Text = "Загрузить XML";
            this.LoadXML_Btn.UseVisualStyleBackColor = true;
            this.LoadXML_Btn.Click += new System.EventHandler(this.LoadXMLInfo_Click);
            // 
            // dataGridView
            // 
            this.dataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView.Location = new System.Drawing.Point(-1, 107);
            this.dataGridView.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.RowHeadersWidth = 51;
            this.dataGridView.Size = new System.Drawing.Size(888, 448);
            this.dataGridView.TabIndex = 0;
            // 
            // MainMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 554);
            this.Controls.Add(this.splitContainer);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "MainMenu";
            this.Text = "Главное меню";
            this.splitContainer.Panel1.ResumeLayout(false);
            this.splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).EndInit();
            this.splitContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            this.ResumeLayout(false);

        }
        #endregion
        private System.Windows.Forms.SplitContainer splitContainer;
        private System.Windows.Forms.TreeView treeView;
        private System.Windows.Forms.PictureBox pictureBox;
        private System.Windows.Forms.DataGridView dataGridView;
        private System.Windows.Forms.Button LoadXML_Btn;
        private System.Windows.Forms.Button ShowInfo_Btn;
        private System.Windows.Forms.Button LoadJSON_Btn;
    }
}

