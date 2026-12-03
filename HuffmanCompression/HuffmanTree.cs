using System.Collections;
using System.Text;

namespace huffman;

public class HuffmanTree
{
    private readonly Dictionary<char, int> _frequencies = new();
    private readonly Dictionary<char, string> _codes = new();

    public Node? Root { get; private set; }
    public IReadOnlyDictionary<char, int> Frequencies => _frequencies;

    public void Build(string source)
    {
        if (string.IsNullOrEmpty(source))
        {
            throw new ArgumentException("Source text cannot be empty.", nameof(source));
        }

        Root = null;
        _frequencies.Clear();
        _codes.Clear();

        foreach (char symbol in source)
        {
            _frequencies[symbol] = _frequencies.TryGetValue(symbol, out int count) ? count + 1 : 1;
        }

        List<BuildNode> nodes = _frequencies
            .OrderBy(pair => pair.Value)
            .ThenBy(pair => pair.Key)
            .Select((pair, index) => new BuildNode(
                new Node { Symbol = pair.Key, Frequency = pair.Value },
                pair.Key,
                index))
            .ToList();

        int nextOrder = nodes.Count;

        while (nodes.Count > 1)
        {
            nodes = nodes
                .OrderBy(node => node.Node.Frequency)
                .ThenBy(node => node.SmallestSymbol)
                .ThenBy(node => node.Order)
                .ToList();

            BuildNode left = nodes[0];
            BuildNode right = nodes[1];
            nodes.RemoveRange(0, 2);

            Node parent = new()
            {
                Frequency = left.Node.Frequency + right.Node.Frequency,
                Left = left.Node,
                Right = right.Node
            };

            nodes.Add(new BuildNode(
                parent,
                left.SmallestSymbol < right.SmallestSymbol ? left.SmallestSymbol : right.SmallestSymbol,
                nextOrder++));
        }

        Root = nodes[0].Node;

        if (_frequencies.Count == 1)
        {
            _codes[_frequencies.Keys.Single()] = "0";
            return;
        }

        BuildCodeTable(Root, string.Empty);
    }

    public BitArray Encode(string source)
    {
        if (Root is null || _codes.Count == 0)
        {
            throw new InvalidOperationException("Build the Huffman tree before encoding text.");
        }

        if (string.IsNullOrEmpty(source))
        {
            throw new ArgumentException("Source text cannot be empty.", nameof(source));
        }

        List<bool> encodedSource = new();

        foreach (char symbol in source)
        {
            if (!_codes.TryGetValue(symbol, out string? code))
            {
                throw new InvalidOperationException($"The character {FormatSymbol(symbol)} is not present in the current Huffman tree.");
            }

            encodedSource.AddRange(code.Select(bit => bit == '1'));
        }

        return new BitArray(encodedSource.ToArray());
    }

    public string Decode(BitArray bits)
    {
        if (Root is null)
        {
            throw new InvalidOperationException("Build the Huffman tree before decoding bits.");
        }

        if (bits.Length == 0)
        {
            throw new ArgumentException("Bit data cannot be empty.", nameof(bits));
        }

        StringBuilder decodedText = new();

        if (Root.Left is null && Root.Right is null)
        {
            for (int index = 0; index < bits.Length; index++)
            {
                if (bits[index])
                {
                    throw new ArgumentException("Invalid bit data for a tree that contains only one symbol.");
                }

                decodedText.Append(Root.Symbol);
            }

            return decodedText.ToString();
        }

        Node current = Root;

        foreach (bool bit in bits)
        {
            current = bit ? current.Right! : current.Left!;

            if (current is null)
            {
                throw new ArgumentException("The bit data does not match the current Huffman tree.");
            }

            if (current.Left is null && current.Right is null)
            {
                decodedText.Append(current.Symbol);
                current = Root;
            }
        }

        if (!ReferenceEquals(current, Root))
        {
            throw new ArgumentException("The bit data ended before a complete Huffman code was read.");
        }

        return decodedText.ToString();
    }

    public IReadOnlyDictionary<char, string> GetCodes()
    {
        return _codes;
    }

    private void BuildCodeTable(Node node, string path)
    {
        if (node.Left is null && node.Right is null)
        {
            _codes[node.Symbol] = path;
            return;
        }

        if (node.Left is not null)
        {
            BuildCodeTable(node.Left, path + "0");
        }

        if (node.Right is not null)
        {
            BuildCodeTable(node.Right, path + "1");
        }
    }

    private static string FormatSymbol(char symbol)
    {
        return symbol switch
        {
            ' ' => "[space]",
            '\n' => "[newline]",
            '\t' => "[tab]",
            '\r' => "[carriage return]",
            _ => $"'{symbol}'"
        };
    }

    private sealed record BuildNode(Node Node, char SmallestSymbol, int Order);
}
