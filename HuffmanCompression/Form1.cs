using System.Collections;
using System.Text;

namespace huffman;

public partial class Form1 : Form
{
    private HuffmanTree? _currentTree;
    private bool _isProgrammaticSelection;
    private bool _isUpdatingBinaryPreview;

    public Form1()
    {
        InitializeComponent();
        cboDTuru.SelectedIndex = 0;
    }

    private void button1_Click(object sender, EventArgs e)
    {
        using OpenFileDialog dialog = new()
        {
            Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*",
            Title = "Open Text File",
            CheckFileExists = true,
            Multiselect = false
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            UTF8Encoding strictUtf8 = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);
            string content = File.ReadAllText(dialog.FileName, strictUtf8);

            rtbDosyaIcerik.Text = content;
            txtDosya.Text = dialog.FileName;
            txtBoyut.Text = $"{new FileInfo(dialog.FileName).Length} Byte";

            _isProgrammaticSelection = true;
            cboDTuru.SelectedIndex = 0;
            _isProgrammaticSelection = false;

            ClearResults();
        }
        catch (DecoderFallbackException)
        {
            MessageBox.Show(this, "The selected file is not valid UTF-8 text.", "Invalid Text File", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (IOException ex)
        {
            MessageBox.Show(this, $"The file could not be read.\n\n{ex.Message}", "File Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (UnauthorizedAccessException ex)
        {
            MessageBox.Show(this, $"The file could not be opened because access was denied.\n\n{ex.Message}", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void button2_Click(object sender, EventArgs e)
    {
        string source = rtbDosyaIcerik.Text;

        if (string.IsNullOrEmpty(source))
        {
            MessageBox.Show(this, "Enter or open source text before compressing.", "Missing Source Text", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            HuffmanTree tree = new();
            tree.Build(source);

            BitArray encodedBits = tree.Encode(source);
            string bitString = BitArrayToString(encodedBits);

            _currentTree = tree;
            rtbDosyaSikistir.Text = bitString;
            rtbKodlar.Text = BuildCodeTableText(tree);
            rtbAyikla.Clear();
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(this, ex.Message, "Compression Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(this, ex.Message, "Compression Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void button3_Click(object sender, EventArgs e)
    {
        if (_currentTree is null)
        {
            MessageBox.Show(this, "Compress text first so the same Huffman tree can be used for decoding.", "No Huffman Tree", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (!TryCreateBitArray(rtbDosyaSikistir.Text, out BitArray bits, out string? errorMessage))
        {
            MessageBox.Show(this, errorMessage, "Invalid Bit String", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            rtbAyikla.Text = _currentTree.Decode(bits);
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(this, ex.Message, "Decode Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(this, ex.Message, "Decode Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void cboDTuru_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_isProgrammaticSelection)
        {
            return;
        }

        if (string.IsNullOrEmpty(rtbDosyaIcerik.Text))
        {
            return;
        }

        try
        {
            if (cboDTuru.SelectedIndex == 1)
            {
                rtbDosyaIcerik.Text = StringToBinary(rtbDosyaIcerik.Text);
            }
            else
            {
                rtbDosyaIcerik.Text = BinaryToString(rtbDosyaIcerik.Text);
            }

            ClearResults();
        }
        catch (DecoderFallbackException)
        {
            MessageBox.Show(this, "The binary data does not contain valid UTF-8 text.", "Data Conversion Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(this, ex.Message, "Data Conversion Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void rtbDosyaSikistir_TextChanged(object sender, EventArgs e)
    {
        if (_isUpdatingBinaryPreview)
        {
            return;
        }

        _isUpdatingBinaryPreview = true;
        rtbBinary.Text = BuildBinaryPreview(rtbDosyaSikistir.Text);
        _isUpdatingBinaryPreview = false;
    }

    private static string StringToBinary(string input)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(input);
        return string.Join(" ", bytes.Select(value => Convert.ToString(value, 2).PadLeft(8, '0')));
    }

    private static string BinaryToString(string data)
    {
        if (string.IsNullOrWhiteSpace(data))
        {
            return string.Empty;
        }

        if (data.Any(character => character is not ('0' or '1' or ' ')))
        {
            throw new ArgumentException("Binary text can contain only 0, 1, and spaces.");
        }

        string cleanData = data.Replace(" ", string.Empty);

        if (cleanData.Length % 8 != 0)
        {
            throw new ArgumentException("Binary text length must be a multiple of 8 after spaces are removed.");
        }

        byte[] bytes = new byte[cleanData.Length / 8];

        for (int index = 0; index < bytes.Length; index++)
        {
            string byteText = cleanData.Substring(index * 8, 8);
            bytes[index] = Convert.ToByte(byteText, 2);
        }

        UTF8Encoding strictUtf8 = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);
        return strictUtf8.GetString(bytes);
    }

    private static string BuildBinaryPreview(string bitText)
    {
        if (string.IsNullOrWhiteSpace(bitText))
        {
            return string.Empty;
        }

        if (bitText.Any(character => character is not ('0' or '1' or ' ')))
        {
            return string.Empty;
        }

        string cleanBits = bitText.Replace(" ", string.Empty);

        if (cleanBits.Length == 0)
        {
            return string.Empty;
        }

        int byteCount = (cleanBits.Length + 7) / 8;
        StringBuilder preview = new();

        for (int index = 0; index < byteCount; index++)
        {
            int start = index * 8;
            int length = Math.Min(8, cleanBits.Length - start);
            string byteText = cleanBits.Substring(start, length).PadRight(8, '0');
            byte value = Convert.ToByte(byteText, 2);

            if (preview.Length > 0)
            {
                preview.Append(' ');
            }

            preview.Append(ToSafeAscii(value));
        }

        return preview.ToString();
    }

    private static string ToSafeAscii(byte value)
    {
        return value switch
        {
            >= 32 and <= 126 when value != (byte)'\\' => ((char)value).ToString(),
            (byte)'\\' => @"\\",
            _ => $@"\x{value:X2}"
        };
    }

    private static bool TryCreateBitArray(string input, out BitArray bits, out string? errorMessage)
    {
        bits = null!;
        errorMessage = null;

        if (string.IsNullOrWhiteSpace(input))
        {
            errorMessage = "Enter a bit string before decoding.";
            return false;
        }

        if (input.Any(character => character is not ('0' or '1' or ' ')))
        {
            errorMessage = "The encoded bit string can contain only 0, 1, and spaces.";
            return false;
        }

        string cleanInput = input.Replace(" ", string.Empty);

        if (cleanInput.Length == 0)
        {
            errorMessage = "Enter a bit string before decoding.";
            return false;
        }

        bool[] values = cleanInput.Select(character => character == '1').ToArray();
        bits = new BitArray(values);
        return true;
    }

    private static string BitArrayToString(BitArray bits)
    {
        StringBuilder builder = new(bits.Length);

        foreach (bool bit in bits)
        {
            builder.Append(bit ? '1' : '0');
        }

        return builder.ToString();
    }

    private static string BuildCodeTableText(HuffmanTree tree)
    {
        StringBuilder builder = new();
        builder.AppendLine("Character    Frequency    Code");

        foreach ((char symbol, string code) in tree.GetCodes().OrderBy(pair => pair.Key))
        {
            int frequency = tree.Frequencies[symbol];
            builder.AppendLine($"{DisplaySymbol(symbol),-12} {frequency,-12} {code}");
        }

        return builder.ToString();
    }

    private static string DisplaySymbol(char symbol)
    {
        return symbol switch
        {
            ' ' => "[space]",
            '\n' => "[newline]",
            '\t' => "[tab]",
            '\r' => "[carriage return]",
            _ => symbol.ToString()
        };
    }

    private void ClearResults()
    {
        _currentTree = null;
        rtbDosyaSikistir.Clear();
        rtbBinary.Clear();
        rtbKodlar.Clear();
        rtbAyikla.Clear();
    }
}
