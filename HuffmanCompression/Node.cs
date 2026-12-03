namespace huffman;

public class Node
{
    public char Symbol { get; set; }
    public int Frequency { get; set; }
    public Node? Right { get; set; }
    public Node? Left { get; set; }

    public List<bool>? Traverse(char symbol, List<bool> data)
    {
        if (Left is null && Right is null)
        {
            return Symbol == symbol ? data : null;
        }

        if (Left is not null)
        {
            List<bool> leftPath = new(data) { false };
            List<bool>? leftResult = Left.Traverse(symbol, leftPath);

            if (leftResult is not null)
            {
                return leftResult;
            }
        }

        if (Right is not null)
        {
            List<bool> rightPath = new(data) { true };
            List<bool>? rightResult = Right.Traverse(symbol, rightPath);

            if (rightResult is not null)
            {
                return rightResult;
            }
        }

        return null;
    }
}
