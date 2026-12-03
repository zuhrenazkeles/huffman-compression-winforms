# Huffman Compression — Windows Forms

## Overview

Huffman Compression is a small Windows Forms course assignment based on instructor-provided starter code. It opens text files, builds a Huffman tree, encodes the text into a bit string, and decodes that bit string back into text.

The project is designed as an educational demo. It helps visualize the main steps of Huffman coding rather than producing a real compressed file format.

## Features

- Open UTF-8 text files.
- Display file path and byte size.
- Build a Huffman tree from the source text.
- Encode source text into a `0` and `1` bit string.
- Show a readable binary / ASCII representation of encoded bytes.
- Display character frequencies and Huffman codes.
- Decode the bit string using the same Huffman tree.
- Convert source text between UTF-8 text and grouped binary text.

## How Huffman Coding Works

Huffman coding assigns shorter bit codes to characters that appear more often and longer bit codes to characters that appear less often.

The application counts character frequencies, repeatedly combines the two lowest-frequency nodes, and builds a binary tree. A left edge represents `0`, and a right edge represents `1`. The path from the root to each character becomes that character's Huffman code.

## Project Structure

```text
HuffmanCompression.sln
HuffmanCompression/
├── HuffmanCompression.csproj
├── Program.cs
├── Form1.cs
├── Form1.Designer.cs
├── Form1.resx
├── HuffmanTree.cs
└── Node.cs
README.md
.gitignore
LICENSE
```

## Requirements

- Windows
- .NET 8 SDK
- Visual Studio 2022 or another editor that can build SDK-style .NET projects

## Running on Windows

1. Open `HuffmanCompression.sln` in Visual Studio.
2. Restore and build the solution.
3. Run the `HuffmanCompression` project.
4. Use **Open File...** to load a UTF-8 text file.
5. Use **Compress >>** to build the Huffman tree and encode the text.
6. Use **<< Decode** to decode the bit string back to text.

## Notes

- This application uses Windows Forms, so it requires Windows.
- The repository can be edited on macOS, but the GUI cannot be run on macOS.
- The project is meant to teach and visualize the compression algorithm.
- The output is not a real `.huff` file or a production compression format.
- No third-party UI library or unnecessary NuGet package is used.

## Screenshots

A screenshot will be added after the project is run on Windows.

## Academic Context

This project is a cleaned-up and reorganized version of a Huffman coding assignment prepared for the `Digital Watermarking and Data Hiding` course.

## Attribution

Original Huffman implementation and assignment structure were provided by the instructor as course material.

My contributions include reconstructing the project, fixing bugs, improving validation, adjusting the interface, writing documentation, and organizing the repository.

This repository does not claim exclusive ownership of the original course code. It is shared for educational and portfolio purposes only.

No MIT, Apache, GPL, or other open-source license is included.
