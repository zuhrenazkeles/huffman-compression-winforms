namespace huffman;

partial class Form1
{
    private System.ComponentModel.IContainer components = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components is not null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        Label lblFile;
        Label lblSize;
        Label lblDataType;
        Label lblSourceText;
        Label lblEncodedBitString;
        Label lblBinary;
        Label lblHuffmanCodes;
        Label lblDecodedText;
        TableLayoutPanel mainLayout;
        TableLayoutPanel topLayout;
        TableLayoutPanel actionLayout;
        TableLayoutPanel contentLayout;
        TableLayoutPanel leftLayout;
        TableLayoutPanel middleLayout;
        TableLayoutPanel rightLayout;
        TableLayoutPanel fileLayout;
        TableLayoutPanel sizeLayout;
        TableLayoutPanel typeLayout;
        lblFile = new Label();
        lblSize = new Label();
        lblDataType = new Label();
        lblSourceText = new Label();
        lblEncodedBitString = new Label();
        lblBinary = new Label();
        lblHuffmanCodes = new Label();
        lblDecodedText = new Label();
        mainLayout = new TableLayoutPanel();
        topLayout = new TableLayoutPanel();
        fileLayout = new TableLayoutPanel();
        txtDosya = new TextBox();
        sizeLayout = new TableLayoutPanel();
        txtBoyut = new TextBox();
        typeLayout = new TableLayoutPanel();
        cboDTuru = new ComboBox();
        actionLayout = new TableLayoutPanel();
        button1 = new Button();
        button2 = new Button();
        button3 = new Button();
        contentLayout = new TableLayoutPanel();
        leftLayout = new TableLayoutPanel();
        rtbDosyaIcerik = new RichTextBox();
        middleLayout = new TableLayoutPanel();
        rtbDosyaSikistir = new RichTextBox();
        rtbBinary = new RichTextBox();
        rightLayout = new TableLayoutPanel();
        rtbKodlar = new RichTextBox();
        rtbAyikla = new RichTextBox();
        mainLayout.SuspendLayout();
        topLayout.SuspendLayout();
        fileLayout.SuspendLayout();
        sizeLayout.SuspendLayout();
        typeLayout.SuspendLayout();
        actionLayout.SuspendLayout();
        contentLayout.SuspendLayout();
        leftLayout.SuspendLayout();
        middleLayout.SuspendLayout();
        rightLayout.SuspendLayout();
        SuspendLayout();
        // 
        // lblFile
        // 
        lblFile.AutoSize = true;
        lblFile.Dock = DockStyle.Fill;
        lblFile.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblFile.Location = new Point(0, 0);
        lblFile.Margin = new Padding(0, 0, 0, 4);
        lblFile.Name = "lblFile";
        lblFile.Size = new Size(491, 17);
        lblFile.TabIndex = 0;
        lblFile.Text = "File";
        // 
        // lblSize
        // 
        lblSize.AutoSize = true;
        lblSize.Dock = DockStyle.Fill;
        lblSize.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblSize.Location = new Point(0, 0);
        lblSize.Margin = new Padding(0, 0, 0, 4);
        lblSize.Name = "lblSize";
        lblSize.Size = new Size(180, 17);
        lblSize.TabIndex = 0;
        lblSize.Text = "Size";
        // 
        // lblDataType
        // 
        lblDataType.AutoSize = true;
        lblDataType.Dock = DockStyle.Fill;
        lblDataType.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblDataType.Location = new Point(0, 0);
        lblDataType.Margin = new Padding(0, 0, 0, 4);
        lblDataType.Name = "lblDataType";
        lblDataType.Size = new Size(180, 17);
        lblDataType.TabIndex = 0;
        lblDataType.Text = "Data Type";
        // 
        // lblSourceText
        // 
        lblSourceText.AutoSize = true;
        lblSourceText.Dock = DockStyle.Fill;
        lblSourceText.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblSourceText.Location = new Point(0, 0);
        lblSourceText.Margin = new Padding(0, 0, 0, 6);
        lblSourceText.Name = "lblSourceText";
        lblSourceText.Size = new Size(362, 19);
        lblSourceText.TabIndex = 0;
        lblSourceText.Text = "Source Text";
        // 
        // lblEncodedBitString
        // 
        lblEncodedBitString.AutoSize = true;
        lblEncodedBitString.Dock = DockStyle.Fill;
        lblEncodedBitString.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblEncodedBitString.Location = new Point(0, 0);
        lblEncodedBitString.Margin = new Padding(0, 0, 0, 6);
        lblEncodedBitString.Name = "lblEncodedBitString";
        lblEncodedBitString.Size = new Size(362, 19);
        lblEncodedBitString.TabIndex = 0;
        lblEncodedBitString.Text = "Encoded Bit String";
        // 
        // lblBinary
        // 
        lblBinary.AutoSize = true;
        lblBinary.Dock = DockStyle.Fill;
        lblBinary.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblBinary.Location = new Point(0, 315);
        lblBinary.Margin = new Padding(0, 12, 0, 6);
        lblBinary.Name = "lblBinary";
        lblBinary.Size = new Size(362, 19);
        lblBinary.TabIndex = 2;
        lblBinary.Text = "Binary / ASCII Representation";
        // 
        // lblHuffmanCodes
        // 
        lblHuffmanCodes.AutoSize = true;
        lblHuffmanCodes.Dock = DockStyle.Fill;
        lblHuffmanCodes.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblHuffmanCodes.Location = new Point(0, 0);
        lblHuffmanCodes.Margin = new Padding(0, 0, 0, 6);
        lblHuffmanCodes.Name = "lblHuffmanCodes";
        lblHuffmanCodes.Size = new Size(362, 19);
        lblHuffmanCodes.TabIndex = 0;
        lblHuffmanCodes.Text = "Huffman Codes";
        // 
        // lblDecodedText
        // 
        lblDecodedText.AutoSize = true;
        lblDecodedText.Dock = DockStyle.Fill;
        lblDecodedText.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblDecodedText.Location = new Point(0, 315);
        lblDecodedText.Margin = new Padding(0, 12, 0, 6);
        lblDecodedText.Name = "lblDecodedText";
        lblDecodedText.Size = new Size(362, 19);
        lblDecodedText.TabIndex = 2;
        lblDecodedText.Text = "Decoded Text";
        // 
        // mainLayout
        // 
        mainLayout.ColumnCount = 1;
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        mainLayout.Controls.Add(topLayout, 0, 0);
        mainLayout.Controls.Add(actionLayout, 0, 1);
        mainLayout.Controls.Add(contentLayout, 0, 2);
        mainLayout.Dock = DockStyle.Fill;
        mainLayout.Location = new Point(16, 16);
        mainLayout.Name = "mainLayout";
        mainLayout.RowCount = 3;
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        mainLayout.Size = new Size(1130, 665);
        mainLayout.TabIndex = 0;
        // 
        // topLayout
        // 
        topLayout.ColumnCount = 3;
        topLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
        topLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21F));
        topLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21F));
        topLayout.Controls.Add(fileLayout, 0, 0);
        topLayout.Controls.Add(sizeLayout, 1, 0);
        topLayout.Controls.Add(typeLayout, 2, 0);
        topLayout.Dock = DockStyle.Fill;
        topLayout.Location = new Point(0, 0);
        topLayout.Margin = new Padding(0);
        topLayout.Name = "topLayout";
        topLayout.RowCount = 1;
        topLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        topLayout.Size = new Size(1130, 68);
        topLayout.TabIndex = 0;
        // 
        // fileLayout
        // 
        fileLayout.ColumnCount = 1;
        fileLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        fileLayout.Controls.Add(lblFile, 0, 0);
        fileLayout.Controls.Add(txtDosya, 0, 1);
        fileLayout.Dock = DockStyle.Fill;
        fileLayout.Location = new Point(0, 0);
        fileLayout.Margin = new Padding(0, 0, 12, 0);
        fileLayout.Name = "fileLayout";
        fileLayout.RowCount = 2;
        fileLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
        fileLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        fileLayout.Size = new Size(643, 68);
        fileLayout.TabIndex = 0;
        // 
        // txtDosya
        // 
        txtDosya.Dock = DockStyle.Fill;
        txtDosya.Location = new Point(0, 25);
        txtDosya.Margin = new Padding(0);
        txtDosya.Name = "txtDosya";
        txtDosya.ReadOnly = true;
        txtDosya.Size = new Size(643, 27);
        txtDosya.TabIndex = 1;
        // 
        // sizeLayout
        // 
        sizeLayout.ColumnCount = 1;
        sizeLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        sizeLayout.Controls.Add(lblSize, 0, 0);
        sizeLayout.Controls.Add(txtBoyut, 0, 1);
        sizeLayout.Dock = DockStyle.Fill;
        sizeLayout.Location = new Point(655, 0);
        sizeLayout.Margin = new Padding(0, 0, 12, 0);
        sizeLayout.Name = "sizeLayout";
        sizeLayout.RowCount = 2;
        sizeLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
        sizeLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        sizeLayout.Size = new Size(225, 68);
        sizeLayout.TabIndex = 1;
        // 
        // txtBoyut
        // 
        txtBoyut.Dock = DockStyle.Fill;
        txtBoyut.Location = new Point(0, 25);
        txtBoyut.Margin = new Padding(0);
        txtBoyut.Name = "txtBoyut";
        txtBoyut.ReadOnly = true;
        txtBoyut.Size = new Size(225, 27);
        txtBoyut.TabIndex = 1;
        // 
        // typeLayout
        // 
        typeLayout.ColumnCount = 1;
        typeLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        typeLayout.Controls.Add(lblDataType, 0, 0);
        typeLayout.Controls.Add(cboDTuru, 0, 1);
        typeLayout.Dock = DockStyle.Fill;
        typeLayout.Location = new Point(892, 0);
        typeLayout.Margin = new Padding(0);
        typeLayout.Name = "typeLayout";
        typeLayout.RowCount = 2;
        typeLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
        typeLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        typeLayout.Size = new Size(238, 68);
        typeLayout.TabIndex = 2;
        // 
        // cboDTuru
        // 
        cboDTuru.Dock = DockStyle.Fill;
        cboDTuru.DropDownStyle = ComboBoxStyle.DropDownList;
        cboDTuru.FormattingEnabled = true;
        cboDTuru.Items.AddRange(new object[] { "ASCII Text", "Binary" });
        cboDTuru.Location = new Point(0, 25);
        cboDTuru.Margin = new Padding(0);
        cboDTuru.Name = "cboDTuru";
        cboDTuru.Size = new Size(238, 28);
        cboDTuru.TabIndex = 1;
        cboDTuru.SelectedIndexChanged += cboDTuru_SelectedIndexChanged;
        // 
        // actionLayout
        // 
        actionLayout.ColumnCount = 4;
        actionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132F));
        actionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132F));
        actionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132F));
        actionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        actionLayout.Controls.Add(button1, 0, 0);
        actionLayout.Controls.Add(button2, 1, 0);
        actionLayout.Controls.Add(button3, 2, 0);
        actionLayout.Dock = DockStyle.Fill;
        actionLayout.Location = new Point(0, 68);
        actionLayout.Margin = new Padding(0);
        actionLayout.Name = "actionLayout";
        actionLayout.RowCount = 1;
        actionLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        actionLayout.Size = new Size(1130, 44);
        actionLayout.TabIndex = 1;
        // 
        // button1
        // 
        button1.Dock = DockStyle.Fill;
        button1.Location = new Point(0, 4);
        button1.Margin = new Padding(0, 4, 10, 4);
        button1.Name = "button1";
        button1.Size = new Size(122, 36);
        button1.TabIndex = 0;
        button1.Text = "Open File...";
        button1.UseVisualStyleBackColor = true;
        button1.Click += button1_Click;
        // 
        // button2
        // 
        button2.Dock = DockStyle.Fill;
        button2.Location = new Point(132, 4);
        button2.Margin = new Padding(0, 4, 10, 4);
        button2.Name = "button2";
        button2.Size = new Size(122, 36);
        button2.TabIndex = 1;
        button2.Text = "Compress >>";
        button2.UseVisualStyleBackColor = true;
        button2.Click += button2_Click;
        // 
        // button3
        // 
        button3.Dock = DockStyle.Fill;
        button3.Location = new Point(264, 4);
        button3.Margin = new Padding(0, 4, 10, 4);
        button3.Name = "button3";
        button3.Size = new Size(122, 36);
        button3.TabIndex = 2;
        button3.Text = "<< Decode";
        button3.UseVisualStyleBackColor = true;
        button3.Click += button3_Click;
        // 
        // contentLayout
        // 
        contentLayout.ColumnCount = 3;
        contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
        contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
        contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
        contentLayout.Controls.Add(leftLayout, 0, 0);
        contentLayout.Controls.Add(middleLayout, 1, 0);
        contentLayout.Controls.Add(rightLayout, 2, 0);
        contentLayout.Dock = DockStyle.Fill;
        contentLayout.Location = new Point(0, 112);
        contentLayout.Margin = new Padding(0);
        contentLayout.Name = "contentLayout";
        contentLayout.RowCount = 1;
        contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        contentLayout.Size = new Size(1130, 553);
        contentLayout.TabIndex = 2;
        // 
        // leftLayout
        // 
        leftLayout.ColumnCount = 1;
        leftLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        leftLayout.Controls.Add(lblSourceText, 0, 0);
        leftLayout.Controls.Add(rtbDosyaIcerik, 0, 1);
        leftLayout.Dock = DockStyle.Fill;
        leftLayout.Location = new Point(0, 0);
        leftLayout.Margin = new Padding(0, 0, 14, 0);
        leftLayout.Name = "leftLayout";
        leftLayout.RowCount = 2;
        leftLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
        leftLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        leftLayout.Size = new Size(362, 553);
        leftLayout.TabIndex = 0;
        // 
        // rtbDosyaIcerik
        // 
        rtbDosyaIcerik.BorderStyle = BorderStyle.FixedSingle;
        rtbDosyaIcerik.Dock = DockStyle.Fill;
        rtbDosyaIcerik.Font = new Font("Consolas", 10F);
        rtbDosyaIcerik.Location = new Point(0, 25);
        rtbDosyaIcerik.Margin = new Padding(0);
        rtbDosyaIcerik.Name = "rtbDosyaIcerik";
        rtbDosyaIcerik.Size = new Size(362, 528);
        rtbDosyaIcerik.TabIndex = 1;
        rtbDosyaIcerik.Text = "";
        // 
        // middleLayout
        // 
        middleLayout.ColumnCount = 1;
        middleLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        middleLayout.Controls.Add(lblEncodedBitString, 0, 0);
        middleLayout.Controls.Add(rtbDosyaSikistir, 0, 1);
        middleLayout.Controls.Add(lblBinary, 0, 2);
        middleLayout.Controls.Add(rtbBinary, 0, 3);
        middleLayout.Dock = DockStyle.Fill;
        middleLayout.Location = new Point(376, 0);
        middleLayout.Margin = new Padding(0, 0, 14, 0);
        middleLayout.Name = "middleLayout";
        middleLayout.RowCount = 4;
        middleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
        middleLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 56F));
        middleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
        middleLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 44F));
        middleLayout.Size = new Size(362, 553);
        middleLayout.TabIndex = 1;
        // 
        // rtbDosyaSikistir
        // 
        rtbDosyaSikistir.BorderStyle = BorderStyle.FixedSingle;
        rtbDosyaSikistir.Dock = DockStyle.Fill;
        rtbDosyaSikistir.Font = new Font("Consolas", 10F);
        rtbDosyaSikistir.Location = new Point(0, 25);
        rtbDosyaSikistir.Margin = new Padding(0);
        rtbDosyaSikistir.Name = "rtbDosyaSikistir";
        rtbDosyaSikistir.Size = new Size(362, 278);
        rtbDosyaSikistir.TabIndex = 1;
        rtbDosyaSikistir.Text = "";
        rtbDosyaSikistir.TextChanged += rtbDosyaSikistir_TextChanged;
        // 
        // rtbBinary
        // 
        rtbBinary.BorderStyle = BorderStyle.FixedSingle;
        rtbBinary.Dock = DockStyle.Fill;
        rtbBinary.Font = new Font("Consolas", 10F);
        rtbBinary.Location = new Point(0, 340);
        rtbBinary.Margin = new Padding(0);
        rtbBinary.Name = "rtbBinary";
        rtbBinary.ReadOnly = true;
        rtbBinary.Size = new Size(362, 213);
        rtbBinary.TabIndex = 3;
        rtbBinary.Text = "";
        // 
        // rightLayout
        // 
        rightLayout.ColumnCount = 1;
        rightLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rightLayout.Controls.Add(lblHuffmanCodes, 0, 0);
        rightLayout.Controls.Add(rtbKodlar, 0, 1);
        rightLayout.Controls.Add(lblDecodedText, 0, 2);
        rightLayout.Controls.Add(rtbAyikla, 0, 3);
        rightLayout.Dock = DockStyle.Fill;
        rightLayout.Location = new Point(752, 0);
        rightLayout.Margin = new Padding(0);
        rightLayout.Name = "rightLayout";
        rightLayout.RowCount = 4;
        rightLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
        rightLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 56F));
        rightLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
        rightLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 44F));
        rightLayout.Size = new Size(378, 553);
        rightLayout.TabIndex = 2;
        // 
        // rtbKodlar
        // 
        rtbKodlar.BorderStyle = BorderStyle.FixedSingle;
        rtbKodlar.Dock = DockStyle.Fill;
        rtbKodlar.Font = new Font("Consolas", 10F);
        rtbKodlar.Location = new Point(0, 25);
        rtbKodlar.Margin = new Padding(0);
        rtbKodlar.Name = "rtbKodlar";
        rtbKodlar.ReadOnly = true;
        rtbKodlar.Size = new Size(378, 278);
        rtbKodlar.TabIndex = 1;
        rtbKodlar.Text = "";
        // 
        // rtbAyikla
        // 
        rtbAyikla.BorderStyle = BorderStyle.FixedSingle;
        rtbAyikla.Dock = DockStyle.Fill;
        rtbAyikla.Font = new Font("Consolas", 10F);
        rtbAyikla.Location = new Point(0, 340);
        rtbAyikla.Margin = new Padding(0);
        rtbAyikla.Name = "rtbAyikla";
        rtbAyikla.ReadOnly = true;
        rtbAyikla.Size = new Size(378, 213);
        rtbAyikla.TabIndex = 3;
        rtbAyikla.Text = "";
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 249, 251);
        ClientSize = new Size(1162, 697);
        Controls.Add(mainLayout);
        Font = new Font("Segoe UI", 9F);
        MinimumSize = new Size(980, 600);
        Name = "Form1";
        Padding = new Padding(16);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Huffman Compression";
        mainLayout.ResumeLayout(false);
        topLayout.ResumeLayout(false);
        fileLayout.ResumeLayout(false);
        fileLayout.PerformLayout();
        sizeLayout.ResumeLayout(false);
        sizeLayout.PerformLayout();
        typeLayout.ResumeLayout(false);
        typeLayout.PerformLayout();
        actionLayout.ResumeLayout(false);
        contentLayout.ResumeLayout(false);
        leftLayout.ResumeLayout(false);
        leftLayout.PerformLayout();
        middleLayout.ResumeLayout(false);
        middleLayout.PerformLayout();
        rightLayout.ResumeLayout(false);
        rightLayout.PerformLayout();
        ResumeLayout(false);
    }

    private TextBox txtDosya;
    private TextBox txtBoyut;
    private ComboBox cboDTuru;
    private RichTextBox rtbDosyaIcerik;
    private RichTextBox rtbDosyaSikistir;
    private RichTextBox rtbBinary;
    private RichTextBox rtbKodlar;
    private RichTextBox rtbAyikla;
    private Button button1;
    private Button button2;
    private Button button3;
}
