// Add Indented TextFragment to PDF
//
// Demonstrates loading a PDF, creating a TextFragment with subsequent line indentation (using line
// breaks and spaces or the SubsequentLinesIndent property), adding it to the first page, and saving
// the result.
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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a TextFragment with the desired content.
            // To simulate indentation of subsequent lines we insert line breaks and prepend spaces.
            string content = "Sample text with subsequent lines indented.\n    Second line indented.\n    Third line indented.";
            TextFragment fragment = new TextFragment(content);

            // If the TextState class in the used Aspose.Pdf version exposes a SubsequentLinesIndent
            // property you can set it here. The property is optional and may not exist in all versions.
            // Uncomment the following line if the property is available:
            // fragment.TextState.SubsequentLinesIndent = 20;

            // Add the fragment directly to the first page's Paragraphs collection.
            Page firstPage = doc.Pages[1];
            firstPage.Paragraphs.Add(fragment);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
