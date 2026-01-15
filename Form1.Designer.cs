namespace File2Base64
{
    partial class Form1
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
            this.txtFile = new System.Windows.Forms.TextBox();
            this.btn2base64 = new System.Windows.Forms.Button();
            this.btn2file = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtFile
            // 
            this.txtFile.AllowDrop = true;
            this.txtFile.Location = new System.Drawing.Point(15, 15);
            this.txtFile.Name = "txtFile";
            this.txtFile.ReadOnly = true;
            this.txtFile.Size = new System.Drawing.Size(353, 23);
            this.txtFile.TabIndex = 0;
            this.txtFile.DragDrop += new System.Windows.Forms.DragEventHandler(this.txtFile_DragDrop);
            this.txtFile.DragEnter += new System.Windows.Forms.DragEventHandler(this.txtFile_DragEnter);
            // 
            // btn2base64
            // 
            this.btn2base64.Location = new System.Drawing.Point(15, 53);
            this.btn2base64.Name = "btn2base64";
            this.btn2base64.Size = new System.Drawing.Size(123, 40);
            this.btn2base64.TabIndex = 2;
            this.btn2base64.Text = "file to base64";
            this.btn2base64.UseVisualStyleBackColor = true;
            this.btn2base64.Click += new System.EventHandler(this.btn2base64_Click);
            // 
            // btn2file
            // 
            this.btn2file.Location = new System.Drawing.Point(245, 53);
            this.btn2file.Name = "btn2file";
            this.btn2file.Size = new System.Drawing.Size(123, 40);
            this.btn2file.TabIndex = 3;
            this.btn2file.Text = "base64 to file";
            this.btn2file.UseVisualStyleBackColor = true;
            this.btn2file.Click += new System.EventHandler(this.btn2file_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(386, 104);
            this.Controls.Add(this.btn2file);
            this.Controls.Add(this.btn2base64);
            this.Controls.Add(this.txtFile);
            this.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "File2Base64";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtFile;
        private System.Windows.Forms.Button btn2base64;
        private System.Windows.Forms.Button btn2file;
    }
}

