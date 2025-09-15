namespace distributed_control_system.Forms
{
    partial class History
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
            GB_SEARCH = new System.Windows.Forms.GroupBox();
            TXT_START = new System.Windows.Forms.DateTimePicker();
            label1 = new System.Windows.Forms.Label();
            TXT_END = new System.Windows.Forms.DateTimePicker();
            label2 = new System.Windows.Forms.Label();
            BTN_SEARCH = new System.Windows.Forms.Button();
            DGV_HISTORY = new System.Windows.Forms.DataGridView();
            GB_SEARCH.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DGV_HISTORY).BeginInit();
            SuspendLayout();
            // 
            // GB_SEARCH
            // 
            GB_SEARCH.BackColor = System.Drawing.Color.White;
            GB_SEARCH.Controls.Add(BTN_SEARCH);
            GB_SEARCH.Controls.Add(label2);
            GB_SEARCH.Controls.Add(label1);
            GB_SEARCH.Controls.Add(TXT_END);
            GB_SEARCH.Controls.Add(TXT_START);
            GB_SEARCH.Dock = System.Windows.Forms.DockStyle.Top;
            GB_SEARCH.Location = new System.Drawing.Point(0, 0);
            GB_SEARCH.Name = "GB_SEARCH";
            GB_SEARCH.Size = new System.Drawing.Size(848, 73);
            GB_SEARCH.TabIndex = 0;
            GB_SEARCH.TabStop = false;
            GB_SEARCH.Text = "Search";
            // 
            // TXT_START
            // 
            TXT_START.Location = new System.Drawing.Point(109, 28);
            TXT_START.Name = "TXT_START";
            TXT_START.Size = new System.Drawing.Size(200, 23);
            TXT_START.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(37, 32);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(58, 15);
            label1.TabIndex = 1;
            label1.Text = "Start Date";
            label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // TXT_END
            // 
            TXT_END.Location = new System.Drawing.Point(452, 28);
            TXT_END.Name = "TXT_END";
            TXT_END.Size = new System.Drawing.Size(200, 23);
            TXT_END.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(380, 32);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(54, 15);
            label2.TabIndex = 1;
            label2.Text = "End Date";
            label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // BTN_SEARCH
            // 
            BTN_SEARCH.BackColor = System.Drawing.Color.DarkSlateBlue;
            BTN_SEARCH.ForeColor = System.Drawing.Color.White;
            BTN_SEARCH.Location = new System.Drawing.Point(689, 18);
            BTN_SEARCH.Name = "BTN_SEARCH";
            BTN_SEARCH.Size = new System.Drawing.Size(113, 42);
            BTN_SEARCH.TabIndex = 2;
            BTN_SEARCH.Text = "Search";
            BTN_SEARCH.UseVisualStyleBackColor = false;
            BTN_SEARCH.Click += BTN_SEARCH_Click;
            // 
            // DGV_HISTORY
            // 
            DGV_HISTORY.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGV_HISTORY.Dock = System.Windows.Forms.DockStyle.Fill;
            DGV_HISTORY.Location = new System.Drawing.Point(0, 73);
            DGV_HISTORY.Name = "DGV_HISTORY";
            DGV_HISTORY.Size = new System.Drawing.Size(848, 360);
            DGV_HISTORY.TabIndex = 1;
            // 
            // History
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.SystemColors.MenuBar;
            ClientSize = new System.Drawing.Size(848, 433);
            Controls.Add(DGV_HISTORY);
            Controls.Add(GB_SEARCH);
            Name = "History";
            Text = "History";
            GB_SEARCH.ResumeLayout(false);
            GB_SEARCH.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DGV_HISTORY).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox GB_SEARCH;
        private System.Windows.Forms.DateTimePicker TXT_START;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker TXT_END;
        private System.Windows.Forms.Button BTN_SEARCH;
        private System.Windows.Forms.DataGridView DGV_HISTORY;
    }
}