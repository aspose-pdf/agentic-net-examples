// Add TextFragments with Different Character Spacing to PDF
//
// Loads an existing PDF, places several TextFragments on the first page and demonstrates default,
// increased, negative, and large character spacing values, then saves the result.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Use the first page (1‑based indexing)
            Page page = doc.Pages[1];

            // TextFragment with default character spacing
            TextFragment tf1 = new TextFragment("Default spacing");
            tf1.Position = new Position(50, 750);
            page.Paragraphs.Add(tf1);

            // TextFragment with increased character spacing
            TextFragment tf2 = new TextFragment("Increased spacing");
            tf2.Position = new Position(50, 720);
            tf2.TextState.CharacterSpacing = 2.0f; // 2 points between characters
            page.Paragraphs.Add(tf2);

            // TextFragment with decreased (negative) character spacing
            TextFragment tf3 = new TextFragment("Tight spacing");
            tf3.Position = new Position(50, 690);
            tf3.TextState.CharacterSpacing = -1.0f; // overlap characters
            page.Paragraphs.Add(tf3);

            // TextFragment with large character spacing
            TextFragment tf4 = new TextFragment("Wide spacing");
            tf4.Position = new Position(50, 660);
            tf4.TextState.CharacterSpacing = 5.0f; // wide gaps
            page.Paragraphs.Add(tf4);

            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
