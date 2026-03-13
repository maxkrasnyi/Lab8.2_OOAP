namespace Lab8._2_OOAP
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
            lstLog = new ListBox();
            btnCustomerRequest = new Button();
            btnProgrammerDone = new Button();
            btnTesterBug = new Button();
            SuspendLayout();
            // 
            // lstLog
            // 
            lstLog.FormattingEnabled = true;
            lstLog.Location = new Point(12, 14);
            lstLog.Name = "lstLog";
            lstLog.Size = new Size(910, 324);
            lstLog.TabIndex = 0;
            // 
            // btnCustomerRequest
            // 
            btnCustomerRequest.Location = new Point(112, 343);
            btnCustomerRequest.Name = "btnCustomerRequest";
            btnCustomerRequest.Size = new Size(114, 29);
            btnCustomerRequest.TabIndex = 1;
            btnCustomerRequest.Text = "Замовник";
            btnCustomerRequest.UseVisualStyleBackColor = true;
            btnCustomerRequest.Click += btnCustomerRequest_Click;
            // 
            // btnProgrammerDone
            // 
            btnProgrammerDone.Location = new Point(112, 378);
            btnProgrammerDone.Name = "btnProgrammerDone";
            btnProgrammerDone.Size = new Size(114, 29);
            btnProgrammerDone.TabIndex = 2;
            btnProgrammerDone.Text = "Програміст";
            btnProgrammerDone.UseVisualStyleBackColor = true;
            btnProgrammerDone.Click += btnProgrammerDone_Click;
            // 
            // btnTesterBug
            // 
            btnTesterBug.Location = new Point(112, 413);
            btnTesterBug.Name = "btnTesterBug";
            btnTesterBug.Size = new Size(114, 29);
            btnTesterBug.TabIndex = 3;
            btnTesterBug.Text = "Тестувальник";
            btnTesterBug.UseVisualStyleBackColor = true;
            btnTesterBug.Click += btnTesterBug_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(935, 493);
            Controls.Add(btnTesterBug);
            Controls.Add(btnProgrammerDone);
            Controls.Add(btnCustomerRequest);
            Controls.Add(lstLog);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private ListBox lstLog;
        private Button btnCustomerRequest;
        private Button btnProgrammerDone;
        private Button btnTesterBug;
    }
}
