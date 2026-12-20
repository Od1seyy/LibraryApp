namespace LibraryApp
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
            listBoxGenre = new ListBox();
            listBoxAuthor = new ListBox();
            listBoxBook = new ListBox();
            Genre = new Label();
            label1 = new Label();
            label2 = new Label();
            textBoxGenre = new TextBox();
            textBoxFirstname = new TextBox();
            textBoxLastname = new TextBox();
            txtBirth = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            btnAddGenre = new Button();
            btnRemoveGenre = new Button();
            btnAddAuth = new Button();
            btnRemoveAuth = new Button();
            textBoxTitle = new TextBox();
            textBoxPublish = new TextBox();
            textBoxPrice = new TextBox();
            comboBoxGenres = new ComboBox();
            comboBoxAuthors = new ComboBox();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            checkBoxAvalible = new CheckBox();
            btnAddBook = new Button();
            btnRemoveBook = new Button();
            SuspendLayout();
            // 
            // listBoxGenre
            // 
            listBoxGenre.FormattingEnabled = true;
            listBoxGenre.Location = new Point(28, 35);
            listBoxGenre.Name = "listBoxGenre";
            listBoxGenre.Size = new Size(246, 124);
            listBoxGenre.TabIndex = 0;
            // 
            // listBoxAuthor
            // 
            listBoxAuthor.FormattingEnabled = true;
            listBoxAuthor.Location = new Point(323, 39);
            listBoxAuthor.Name = "listBoxAuthor";
            listBoxAuthor.Size = new Size(274, 124);
            listBoxAuthor.TabIndex = 1;
            // 
            // listBoxBook
            // 
            listBoxBook.FormattingEnabled = true;
            listBoxBook.HorizontalScrollbar = true;
            listBoxBook.Location = new Point(667, 42);
            listBoxBook.Name = "listBoxBook";
            listBoxBook.Size = new Size(290, 204);
            listBoxBook.TabIndex = 2;
            // 
            // Genre
            // 
            Genre.AutoSize = true;
            Genre.Location = new Point(28, 12);
            Genre.Name = "Genre";
            Genre.Size = new Size(48, 20);
            Genre.TabIndex = 3;
            Genre.Text = "Genre";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(323, 16);
            label1.Name = "label1";
            label1.Size = new Size(54, 20);
            label1.TabIndex = 4;
            label1.Text = "Author";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(667, 19);
            label2.Name = "label2";
            label2.Size = new Size(43, 20);
            label2.TabIndex = 5;
            label2.Text = "Book";
            // 
            // textBoxGenre
            // 
            textBoxGenre.Location = new Point(33, 197);
            textBoxGenre.Name = "textBoxGenre";
            textBoxGenre.Size = new Size(241, 27);
            textBoxGenre.TabIndex = 6;
            // 
            // textBoxFirstname
            // 
            textBoxFirstname.Location = new Point(323, 189);
            textBoxFirstname.Name = "textBoxFirstname";
            textBoxFirstname.Size = new Size(274, 27);
            textBoxFirstname.TabIndex = 7;
            // 
            // textBoxLastname
            // 
            textBoxLastname.Location = new Point(323, 244);
            textBoxLastname.Name = "textBoxLastname";
            textBoxLastname.Size = new Size(274, 27);
            textBoxLastname.TabIndex = 8;
            // 
            // txtBirth
            // 
            txtBirth.Location = new Point(323, 304);
            txtBirth.Name = "txtBirth";
            txtBirth.Size = new Size(270, 27);
            txtBirth.TabIndex = 9;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(33, 174);
            label3.Name = "label3";
            label3.Size = new Size(49, 20);
            label3.TabIndex = 10;
            label3.Text = "Name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(323, 166);
            label4.Name = "label4";
            label4.Size = new Size(73, 20);
            label4.TabIndex = 11;
            label4.Text = "Firstname";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(323, 219);
            label5.Name = "label5";
            label5.Size = new Size(72, 20);
            label5.TabIndex = 12;
            label5.Text = "Lastname";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(324, 281);
            label6.Name = "label6";
            label6.Size = new Size(40, 20);
            label6.TabIndex = 13;
            label6.Text = "Birth";
            // 
            // btnAddGenre
            // 
            btnAddGenre.Location = new Point(33, 281);
            btnAddGenre.Name = "btnAddGenre";
            btnAddGenre.Size = new Size(94, 29);
            btnAddGenre.TabIndex = 14;
            btnAddGenre.Text = "Add";
            btnAddGenre.UseVisualStyleBackColor = true;
            btnAddGenre.Click += btnAddGenre_Click;
            // 
            // btnRemoveGenre
            // 
            btnRemoveGenre.Location = new Point(180, 281);
            btnRemoveGenre.Name = "btnRemoveGenre";
            btnRemoveGenre.Size = new Size(94, 29);
            btnRemoveGenre.TabIndex = 15;
            btnRemoveGenre.Text = "Remove";
            btnRemoveGenre.UseVisualStyleBackColor = true;
            btnRemoveGenre.Click += btnRemoveGenre_Click;
            // 
            // btnAddAuth
            // 
            btnAddAuth.Location = new Point(324, 381);
            btnAddAuth.Name = "btnAddAuth";
            btnAddAuth.Size = new Size(94, 29);
            btnAddAuth.TabIndex = 16;
            btnAddAuth.Text = "Add";
            btnAddAuth.UseVisualStyleBackColor = true;
            btnAddAuth.Click += btnAddAuth_Click;
            // 
            // btnRemoveAuth
            // 
            btnRemoveAuth.Location = new Point(488, 381);
            btnRemoveAuth.Name = "btnRemoveAuth";
            btnRemoveAuth.Size = new Size(94, 29);
            btnRemoveAuth.TabIndex = 17;
            btnRemoveAuth.Text = "Remove";
            btnRemoveAuth.UseVisualStyleBackColor = true;
            btnRemoveAuth.Click += btnRemoveAuth_Click;
            // 
            // textBoxTitle
            // 
            textBoxTitle.Location = new Point(1014, 159);
            textBoxTitle.Name = "textBoxTitle";
            textBoxTitle.Size = new Size(237, 27);
            textBoxTitle.TabIndex = 18;
            // 
            // textBoxPublish
            // 
            textBoxPublish.Location = new Point(1014, 216);
            textBoxPublish.Name = "textBoxPublish";
            textBoxPublish.Size = new Size(237, 27);
            textBoxPublish.TabIndex = 19;
            // 
            // textBoxPrice
            // 
            textBoxPrice.Location = new Point(1014, 274);
            textBoxPrice.Name = "textBoxPrice";
            textBoxPrice.Size = new Size(237, 27);
            textBoxPrice.TabIndex = 20;
            // 
            // comboBoxGenres
            // 
            comboBoxGenres.FormattingEnabled = true;
            comboBoxGenres.Location = new Point(1014, 44);
            comboBoxGenres.Name = "comboBoxGenres";
            comboBoxGenres.Size = new Size(240, 28);
            comboBoxGenres.TabIndex = 21;
            // 
            // comboBoxAuthors
            // 
            comboBoxAuthors.FormattingEnabled = true;
            comboBoxAuthors.Location = new Point(1014, 103);
            comboBoxAuthors.Name = "comboBoxAuthors";
            comboBoxAuthors.Size = new Size(237, 28);
            comboBoxAuthors.TabIndex = 22;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(1017, 12);
            label7.Name = "label7";
            label7.Size = new Size(54, 20);
            label7.TabIndex = 23;
            label7.Text = "Genres";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(1017, 80);
            label8.Name = "label8";
            label8.Size = new Size(60, 20);
            label8.TabIndex = 24;
            label8.Text = "Authors";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(1017, 139);
            label9.Name = "label9";
            label9.Size = new Size(38, 20);
            label9.TabIndex = 25;
            label9.Text = "Title";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(1017, 196);
            label10.Name = "label10";
            label10.Size = new Size(84, 20);
            label10.TabIndex = 26;
            label10.Text = "PublishYear";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(1017, 251);
            label11.Name = "label11";
            label11.Size = new Size(41, 20);
            label11.TabIndex = 27;
            label11.Text = "Price";
            // 
            // checkBoxAvalible
            // 
            checkBoxAvalible.AutoSize = true;
            checkBoxAvalible.Location = new Point(1021, 338);
            checkBoxAvalible.Name = "checkBoxAvalible";
            checkBoxAvalible.Size = new Size(104, 24);
            checkBoxAvalible.TabIndex = 28;
            checkBoxAvalible.Text = "Is avalible?";
            checkBoxAvalible.UseVisualStyleBackColor = true;
            // 
            // btnAddBook
            // 
            btnAddBook.Location = new Point(667, 272);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(94, 29);
            btnAddBook.TabIndex = 29;
            btnAddBook.Text = "Add";
            btnAddBook.UseVisualStyleBackColor = true;
            btnAddBook.Click += btnAddBook_Click;
            // 
            // btnRemoveBook
            // 
            btnRemoveBook.Location = new Point(863, 272);
            btnRemoveBook.Name = "btnRemoveBook";
            btnRemoveBook.Size = new Size(94, 29);
            btnRemoveBook.TabIndex = 30;
            btnRemoveBook.Text = "Remove";
            btnRemoveBook.UseVisualStyleBackColor = true;
            btnRemoveBook.Click += btnRemoveBook_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1296, 499);
            Controls.Add(btnRemoveBook);
            Controls.Add(btnAddBook);
            Controls.Add(checkBoxAvalible);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(comboBoxAuthors);
            Controls.Add(comboBoxGenres);
            Controls.Add(textBoxPrice);
            Controls.Add(textBoxPublish);
            Controls.Add(textBoxTitle);
            Controls.Add(btnRemoveAuth);
            Controls.Add(btnAddAuth);
            Controls.Add(btnRemoveGenre);
            Controls.Add(btnAddGenre);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(txtBirth);
            Controls.Add(textBoxLastname);
            Controls.Add(textBoxFirstname);
            Controls.Add(textBoxGenre);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Genre);
            Controls.Add(listBoxBook);
            Controls.Add(listBoxAuthor);
            Controls.Add(listBoxGenre);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBoxGenre;
        private ListBox listBoxAuthor;
        private ListBox listBoxBook;
        private Label Genre;
        private Label label1;
        private Label label2;
        private TextBox textBoxGenre;
        private TextBox textBoxFirstname;
        private TextBox textBoxLastname;
        private TextBox txtBirth;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button btnAddGenre;
        private Button btnRemoveGenre;
        private Button btnAddAuth;
        private Button btnRemoveAuth;
        private TextBox textBoxTitle;
        private TextBox textBoxPublish;
        private TextBox textBoxPrice;
        private ComboBox comboBoxGenres;
        private ComboBox comboBoxAuthors;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private CheckBox checkBoxAvalible;
        private Button btnAddBook;
        private Button btnRemoveBook;
    }
}