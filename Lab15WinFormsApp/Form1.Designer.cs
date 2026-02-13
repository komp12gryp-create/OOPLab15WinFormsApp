namespace Lab15WinFormsApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            tabPage2 = new TabPage();
            tabPage3 = new TabPage();
            tabPage4 = new TabPage();
            tabPage5 = new TabPage();
            tabPage6 = new TabPage();
            tabPage7 = new TabPage();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox5 = new PictureBox();
            pictureBox6 = new PictureBox();
            pictureBox7 = new PictureBox();

            txtX1 = new TextBox();
            txtY1 = new TextBox();
            btnCalculate1 = new Button();
            lblResult1 = new Label();
            lblX1 = new Label();
            lblY1 = new Label();

            txtRadians2 = new TextBox();
            btnConvert2 = new Button();
            lblResult2 = new Label();
            lblInputRadians = new Label();

            txtNumber3 = new TextBox();
            btnCheck3 = new Button();
            lblResult3 = new Label();
            lblDetails3 = new Label();
            lblInputNumber3 = new Label();

            txtName4_1 = new TextBox();
            txtName4_2 = new TextBox();
            txtName4_3 = new TextBox();
            txtTime4_1 = new TextBox();
            txtTime4_2 = new TextBox();
            txtTime4_3 = new TextBox();
            btnFind4 = new Button();
            lblResult4 = new Label();
            lblSwimmer1 = new Label();
            lblSwimmer2 = new Label();
            lblSwimmer3 = new Label();
            lblNameHeader = new Label();
            lblTimeHeader = new Label();

            txtNumber5 = new TextBox();
            btnFind5 = new Button();
            listBox1 = new ListBox();
            lblCount5 = new Label();
            lblInputNumber5 = new Label();

            txtArray6 = new TextBox();
            btnProcess6 = new Button();
            listBox2 = new ListBox();
            lblMin6 = new Label();
            lblMax6 = new Label();
            lblMissing6 = new Label();
            lblInputArray6 = new Label();

            txtInput7 = new TextBox();
            btnCount7 = new Button();
            lblAsterisk7 = new Label();
            lblSemicolon7 = new Label();
            lblColon7 = new Label();
            lblTotal7 = new Label();
            lblInputString7 = new Label();

            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            tabPage3.SuspendLayout();
            tabPage4.SuspendLayout();
            tabPage5.SuspendLayout();
            tabPage6.SuspendLayout();
            tabPage7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            SuspendLayout();

            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Controls.Add(tabPage4);
            tabControl1.Controls.Add(tabPage5);
            tabControl1.Controls.Add(tabPage6);
            tabControl1.Controls.Add(tabPage7);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(841, 450);
            tabControl1.TabIndex = 0;

            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(lblY1);
            tabPage1.Controls.Add(lblX1);
            tabPage1.Controls.Add(lblResult1);
            tabPage1.Controls.Add(btnCalculate1);
            tabPage1.Controls.Add(txtY1);
            tabPage1.Controls.Add(txtX1);
            tabPage1.Controls.Add(pictureBox1);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(833, 422);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Завдання 1";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(806, 115);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // lblX1
            // 
            lblX1.AutoSize = true;
            lblX1.Location = new Point(20, 141);
            lblX1.Name = "lblX1";
            lblX1.Size = new Size(17, 15);
            lblX1.Text = "x:";
            // 
            // txtX1
            // 
            txtX1.Location = new Point(50, 138);
            txtX1.Name = "txtX1";
            txtX1.Size = new Size(120, 23);
            txtX1.TabIndex = 1;
            // 
            // lblY1
            // 
            lblY1.AutoSize = true;
            lblY1.Location = new Point(20, 181);
            lblY1.Name = "lblY1";
            lblY1.Size = new Size(17, 15);
            lblY1.Text = "y:";
            // 
            // txtY1
            // 
            txtY1.Location = new Point(50, 178);
            txtY1.Name = "txtY1";
            txtY1.Size = new Size(120, 23);
            txtY1.TabIndex = 2;
            // 
            // btnCalculate1
            // 
            btnCalculate1.Location = new Point(50, 220);
            btnCalculate1.Name = "btnCalculate1";
            btnCalculate1.Size = new Size(120, 28);
            btnCalculate1.TabIndex = 3;
            btnCalculate1.Text = "Обчислити";
            btnCalculate1.UseVisualStyleBackColor = true;
            btnCalculate1.Click += new EventHandler(btnCalculate1_Click);
            // 
            // lblResult1
            // 
            lblResult1.AutoSize = true;
            lblResult1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblResult1.Location = new Point(20, 265);
            lblResult1.Name = "lblResult1";
            lblResult1.Size = new Size(0, 19);
            lblResult1.TabIndex = 4;

            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(lblInputRadians);
            tabPage2.Controls.Add(lblResult2);
            tabPage2.Controls.Add(btnConvert2);
            tabPage2.Controls.Add(txtRadians2);
            tabPage2.Controls.Add(pictureBox2);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(833, 422);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Завдання 2";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(3, 0);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(806, 51);
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // lblInputRadians
            // 
            lblInputRadians.AutoSize = true;
            lblInputRadians.Location = new Point(20, 75);
            lblInputRadians.Name = "lblInputRadians";
            lblInputRadians.Text = "Кут (радіани):";
            // 
            // txtRadians2
            // 
            txtRadians2.Location = new Point(120, 72);
            txtRadians2.Name = "txtRadians2";
            txtRadians2.Size = new Size(150, 23);
            txtRadians2.TabIndex = 2;
            // 
            // btnConvert2
            // 
            btnConvert2.Location = new Point(120, 110);
            btnConvert2.Name = "btnConvert2";
            btnConvert2.Size = new Size(150, 28);
            btnConvert2.TabIndex = 3;
            btnConvert2.Text = "Перевести";
            btnConvert2.UseVisualStyleBackColor = true;
            btnConvert2.Click += new EventHandler(btnConvert2_Click);
            // 
            // lblResult2
            // 
            lblResult2.AutoSize = true;
            lblResult2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblResult2.Location = new Point(20, 160);
            lblResult2.Name = "lblResult2";
            lblResult2.Size = new Size(0, 19);
            lblResult2.TabIndex = 4;

            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(lblInputNumber3);
            tabPage3.Controls.Add(lblDetails3);
            tabPage3.Controls.Add(lblResult3);
            tabPage3.Controls.Add(btnCheck3);
            tabPage3.Controls.Add(txtNumber3);
            tabPage3.Controls.Add(pictureBox3);
            tabPage3.Location = new Point(4, 24);
            tabPage3.Name = "tabPage3";
            tabPage3.Size = new Size(833, 422);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Завдання 3";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(0, 0);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(806, 85);
            pictureBox3.TabIndex = 1;
            pictureBox3.TabStop = false;
            // 
            // lblInputNumber3
            // 
            lblInputNumber3.AutoSize = true;
            lblInputNumber3.Location = new Point(20, 105);
            lblInputNumber3.Name = "lblInputNumber3";
            lblInputNumber3.Text = "Тризначне число:";
            // 
            // txtNumber3
            // 
            txtNumber3.Location = new Point(140, 102);
            txtNumber3.Name = "txtNumber3";
            txtNumber3.Size = new Size(100, 23);
            txtNumber3.TabIndex = 2;
            // 
            // btnCheck3
            // 
            btnCheck3.Location = new Point(140, 140);
            btnCheck3.Name = "btnCheck3";
            btnCheck3.Size = new Size(100, 28);
            btnCheck3.TabIndex = 3;
            btnCheck3.Text = "Перевірити";
            btnCheck3.UseVisualStyleBackColor = true;
            btnCheck3.Click += new EventHandler(btnCheck3_Click);
            // 
            // lblResult3
            // 
            lblResult3.AutoSize = true;
            lblResult3.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblResult3.Location = new Point(20, 190);
            lblResult3.Name = "lblResult3";
            lblResult3.Size = new Size(0, 25);
            lblResult3.TabIndex = 4;
            // 
            // lblDetails3
            // 
            lblDetails3.AutoSize = true;
            lblDetails3.Location = new Point(20, 230);
            lblDetails3.Name = "lblDetails3";
            lblDetails3.Size = new Size(0, 15);
            lblDetails3.TabIndex = 5;

            // 
            // tabPage4
            // 
            tabPage4.Controls.Add(lblTimeHeader);
            tabPage4.Controls.Add(lblNameHeader);
            tabPage4.Controls.Add(lblSwimmer3);
            tabPage4.Controls.Add(lblSwimmer2);
            tabPage4.Controls.Add(lblSwimmer1);
            tabPage4.Controls.Add(lblResult4);
            tabPage4.Controls.Add(btnFind4);
            tabPage4.Controls.Add(txtTime4_3);
            tabPage4.Controls.Add(txtTime4_2);
            tabPage4.Controls.Add(txtTime4_1);
            tabPage4.Controls.Add(txtName4_3);
            tabPage4.Controls.Add(txtName4_2);
            tabPage4.Controls.Add(txtName4_1);
            tabPage4.Controls.Add(pictureBox4);
            tabPage4.Location = new Point(4, 24);
            tabPage4.Name = "tabPage4";
            tabPage4.Size = new Size(833, 422);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "Завдання 4";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(0, 0);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(806, 84);
            pictureBox4.TabIndex = 1;
            pictureBox4.TabStop = false;
            // 
            // lblNameHeader
            // 
            lblNameHeader.AutoSize = true;
            lblNameHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNameHeader.Location = new Point(120, 95);
            lblNameHeader.Text = "Ім'я";
            // 
            // lblTimeHeader
            // 
            lblTimeHeader.AutoSize = true;
            lblTimeHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTimeHeader.Location = new Point(250, 95);
            lblTimeHeader.Text = "Час (сек)";
            // 
            // lblSwimmer1
            // 
            lblSwimmer1.AutoSize = true;
            lblSwimmer1.Location = new Point(20, 123);
            lblSwimmer1.Text = "Спортсмен 1:";
            // 
            // txtName4_1
            // 
            txtName4_1.Location = new Point(120, 120);
            txtName4_1.Name = "txtName4_1";
            txtName4_1.Size = new Size(100, 23);
            txtName4_1.TabIndex = 2;
            // 
            // txtTime4_1
            // 
            txtTime4_1.Location = new Point(240, 120);
            txtTime4_1.Name = "txtTime4_1";
            txtTime4_1.Size = new Size(80, 23);
            txtTime4_1.TabIndex = 3;
            // 
            // lblSwimmer2
            // 
            lblSwimmer2.AutoSize = true;
            lblSwimmer2.Location = new Point(20, 158);
            lblSwimmer2.Text = "Спортсмен 2:";
            // 
            // txtName4_2
            // 
            txtName4_2.Location = new Point(120, 155);
            txtName4_2.Name = "txtName4_2";
            txtName4_2.Size = new Size(100, 23);
            txtName4_2.TabIndex = 4;
            // 
            // txtTime4_2
            // 
            txtTime4_2.Location = new Point(240, 155);
            txtTime4_2.Name = "txtTime4_2";
            txtTime4_2.Size = new Size(80, 23);
            txtTime4_2.TabIndex = 5;
            // 
            // lblSwimmer3
            // 
            lblSwimmer3.AutoSize = true;
            lblSwimmer3.Location = new Point(20, 193);
            lblSwimmer3.Text = "Спортсмен 3:";
            // 
            // txtName4_3
            // 
            txtName4_3.Location = new Point(120, 190);
            txtName4_3.Name = "txtName4_3";
            txtName4_3.Size = new Size(100, 23);
            txtName4_3.TabIndex = 6;
            // 
            // txtTime4_3
            // 
            txtTime4_3.Location = new Point(240, 190);
            txtTime4_3.Name = "txtTime4_3";
            txtTime4_3.Size = new Size(80, 23);
            txtTime4_3.TabIndex = 7;
            // 
            // btnFind4
            // 
            btnFind4.Location = new Point(120, 230);
            btnFind4.Name = "btnFind4";
            btnFind4.Size = new Size(150, 28);
            btnFind4.TabIndex = 8;
            btnFind4.Text = "Визначити переможця";
            btnFind4.UseVisualStyleBackColor = true;
            btnFind4.Click += new EventHandler(btnFind4_Click);
            // 
            // lblResult4
            // 
            lblResult4.AutoSize = true;
            lblResult4.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblResult4.Location = new Point(20, 280);
            lblResult4.Name = "lblResult4";
            lblResult4.Size = new Size(0, 20);
            lblResult4.TabIndex = 9;

            // 
            // tabPage5
            // 
            tabPage5.Controls.Add(lblInputNumber5);
            tabPage5.Controls.Add(lblCount5);
            tabPage5.Controls.Add(listBox1);
            tabPage5.Controls.Add(btnFind5);
            tabPage5.Controls.Add(txtNumber5);
            tabPage5.Controls.Add(pictureBox5);
            tabPage5.Location = new Point(4, 24);
            tabPage5.Name = "tabPage5";
            tabPage5.Size = new Size(833, 422);
            tabPage5.TabIndex = 4;
            tabPage5.Text = "Завдання 5";
            tabPage5.UseVisualStyleBackColor = true;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(0, 0);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(503, 29);
            pictureBox5.TabIndex = 1;
            pictureBox5.TabStop = false;
            // 
            // lblInputNumber5
            // 
            lblInputNumber5.AutoSize = true;
            lblInputNumber5.Location = new Point(20, 50);
            lblInputNumber5.Text = "Натуральне число n:";
            // 
            // txtNumber5
            // 
            txtNumber5.Location = new Point(160, 47);
            txtNumber5.Name = "txtNumber5";
            txtNumber5.Size = new Size(120, 23);
            txtNumber5.TabIndex = 2;
            // 
            // btnFind5
            // 
            btnFind5.Location = new Point(160, 85);
            btnFind5.Name = "btnFind5";
            btnFind5.Size = new Size(120, 28);
            btnFind5.TabIndex = 3;
            btnFind5.Text = "Знайти дільники";
            btnFind5.UseVisualStyleBackColor = true;
            btnFind5.Click += new EventHandler(btnFind5_Click);
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(20, 130);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(200, 180);
            listBox1.TabIndex = 4;
            // 
            // lblCount5
            // 
            lblCount5.AutoSize = true;
            lblCount5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCount5.Location = new Point(20, 320);
            lblCount5.Name = "lblCount5";
            lblCount5.Size = new Size(0, 19);
            lblCount5.TabIndex = 5;

            // 
            // tabPage6
            // 
            tabPage6.Controls.Add(lblInputArray6);
            tabPage6.Controls.Add(lblMissing6);
            tabPage6.Controls.Add(lblMax6);
            tabPage6.Controls.Add(lblMin6);
            tabPage6.Controls.Add(listBox2);
            tabPage6.Controls.Add(btnProcess6);
            tabPage6.Controls.Add(txtArray6);
            tabPage6.Controls.Add(pictureBox6);
            tabPage6.Location = new Point(4, 24);
            tabPage6.Name = "tabPage6";
            tabPage6.Size = new Size(833, 422);
            tabPage6.TabIndex = 5;
            tabPage6.Text = "Завдання 6";
            tabPage6.UseVisualStyleBackColor = true;
            // 
            // pictureBox6
            // 
            pictureBox6.Image = (Image)resources.GetObject("pictureBox6.Image");
            pictureBox6.Location = new Point(0, 0);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(795, 83);
            pictureBox6.TabIndex = 1;
            pictureBox6.TabStop = false;
            // 
            // lblInputArray6
            // 
            lblInputArray6.AutoSize = true;
            lblInputArray6.Location = new Point(20, 95);
            lblInputArray6.Text = "Масив (через пробіл або кому):";
            // 
            // txtArray6
            // 
            txtArray6.Location = new Point(20, 115);
            txtArray6.Name = "txtArray6";
            txtArray6.Size = new Size(350, 23);
            txtArray6.TabIndex = 2;
            // 
            // btnProcess6
            // 
            btnProcess6.Location = new Point(20, 150);
            btnProcess6.Name = "btnProcess6";
            btnProcess6.Size = new Size(100, 28);
            btnProcess6.TabIndex = 3;
            btnProcess6.Text = "Обробити";
            btnProcess6.UseVisualStyleBackColor = true;
            btnProcess6.Click += new EventHandler(btnProcess6_Click);
            // 
            // lblMin6
            // 
            lblMin6.AutoSize = true;
            lblMin6.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMin6.Location = new Point(20, 195);
            lblMin6.Name = "lblMin6";
            lblMin6.Size = new Size(0, 19);
            // 
            // lblMax6
            // 
            lblMax6.AutoSize = true;
            lblMax6.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMax6.Location = new Point(20, 220);
            lblMax6.Name = "lblMax6";
            lblMax6.Size = new Size(0, 19);
            // 
            // lblMissing6
            // 
            lblMissing6.AutoSize = true;
            lblMissing6.Location = new Point(20, 250);
            lblMissing6.Text = "Числа з інтервалу (t; M), яких немає в масиві:";
            // 
            // listBox2
            // 
            listBox2.FormattingEnabled = true;
            listBox2.Location = new Point(20, 270);
            listBox2.Name = "listBox2";
            listBox2.Size = new Size(200, 120);
            listBox2.TabIndex = 4;

            // 
            // tabPage7
            // 
            tabPage7.Controls.Add(lblInputString7);
            tabPage7.Controls.Add(lblTotal7);
            tabPage7.Controls.Add(lblColon7);
            tabPage7.Controls.Add(lblSemicolon7);
            tabPage7.Controls.Add(lblAsterisk7);
            tabPage7.Controls.Add(btnCount7);
            tabPage7.Controls.Add(txtInput7);
            tabPage7.Controls.Add(pictureBox7);
            tabPage7.Location = new Point(4, 24);
            tabPage7.Name = "tabPage7";
            tabPage7.Size = new Size(833, 422);
            tabPage7.TabIndex = 6;
            tabPage7.Text = "Завдання 7";
            tabPage7.UseVisualStyleBackColor = true;
            // 
            // pictureBox7
            // 
            pictureBox7.Image = (Image)resources.GetObject("pictureBox7.Image");
            pictureBox7.Location = new Point(0, 0);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(672, 29);
            pictureBox7.TabIndex = 1;
            pictureBox7.TabStop = false;
            // 
            // lblInputString7
            // 
            lblInputString7.AutoSize = true;
            lblInputString7.Location = new Point(20, 45);
            lblInputString7.Text = "Введіть рядок:";
            // 
            // txtInput7
            // 
            txtInput7.Location = new Point(20, 65);
            txtInput7.Multiline = true;
            txtInput7.Name = "txtInput7";
            txtInput7.Size = new Size(400, 80);
            txtInput7.TabIndex = 2;
            // 
            // btnCount7
            // 
            btnCount7.Location = new Point(20, 155);
            btnCount7.Name = "btnCount7";
            btnCount7.Size = new Size(120, 28);
            btnCount7.TabIndex = 3;
            btnCount7.Text = "Підрахувати";
            btnCount7.UseVisualStyleBackColor = true;
            btnCount7.Click += new EventHandler(btnCount7_Click);
            // 
            // lblAsterisk7
            // 
            lblAsterisk7.AutoSize = true;
            lblAsterisk7.Font = new Font("Segoe UI", 10F);
            lblAsterisk7.Location = new Point(20, 200);
            lblAsterisk7.Name = "lblAsterisk7";
            lblAsterisk7.Size = new Size(0, 19);
            // 
            // lblSemicolon7
            // 
            lblSemicolon7.AutoSize = true;
            lblSemicolon7.Font = new Font("Segoe UI", 10F);
            lblSemicolon7.Location = new Point(20, 225);
            lblSemicolon7.Name = "lblSemicolon7";
            lblSemicolon7.Size = new Size(0, 19);
            // 
            // lblColon7
            // 
            lblColon7.AutoSize = true;
            lblColon7.Font = new Font("Segoe UI", 10F);
            lblColon7.Location = new Point(20, 250);
            lblColon7.Name = "lblColon7";
            lblColon7.Size = new Size(0, 19);
            // 
            // lblTotal7
            // 
            lblTotal7.AutoSize = true;
            lblTotal7.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotal7.Location = new Point(20, 280);
            lblTotal7.Name = "lblTotal7";
            lblTotal7.Size = new Size(0, 19);

            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(841, 450);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Лабораторна робота 15";
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            tabPage4.ResumeLayout(false);
            tabPage4.PerformLayout();
            tabPage5.ResumeLayout(false);
            tabPage5.PerformLayout();
            tabPage6.ResumeLayout(false);
            tabPage6.PerformLayout();
            tabPage7.ResumeLayout(false);
            tabPage7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private TabPage tabPage4;
        private TabPage tabPage5;
        private TabPage tabPage6;
        private TabPage tabPage7;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private PictureBox pictureBox5;
        private PictureBox pictureBox6;
        private PictureBox pictureBox7;

        private TextBox txtX1;
        private TextBox txtY1;
        private Button btnCalculate1;
        private Label lblResult1;
        private Label lblX1;
        private Label lblY1;

        private TextBox txtRadians2;
        private Button btnConvert2;
        private Label lblResult2;
        private Label lblInputRadians;

        private TextBox txtNumber3;
        private Button btnCheck3;
        private Label lblResult3;
        private Label lblDetails3;
        private Label lblInputNumber3;

        private TextBox txtName4_1;
        private TextBox txtName4_2;
        private TextBox txtName4_3;
        private TextBox txtTime4_1;
        private TextBox txtTime4_2;
        private TextBox txtTime4_3;
        private Button btnFind4;
        private Label lblResult4;
        private Label lblSwimmer1;
        private Label lblSwimmer2;
        private Label lblSwimmer3;
        private Label lblNameHeader;
        private Label lblTimeHeader;

        private TextBox txtNumber5;
        private Button btnFind5;
        private ListBox listBox1;
        private Label lblCount5;
        private Label lblInputNumber5;

        private TextBox txtArray6;
        private Button btnProcess6;
        private ListBox listBox2;
        private Label lblMin6;
        private Label lblMax6;
        private Label lblMissing6;
        private Label lblInputArray6;

        private TextBox txtInput7;
        private Button btnCount7;
        private Label lblAsterisk7;
        private Label lblSemicolon7;
        private Label lblColon7;
        private Label lblTotal7;
        private Label lblInputString7;
    }
}