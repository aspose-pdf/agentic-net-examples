// Append Empty Page to PDF Document
//
// Demonstrates opening an existing PDF with Aspose.Pdf, adding a blank page at the end using
// Pages.Add(), and saving the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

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

        // Open the existing PDF; using ensures deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Append an empty page at the end of the document
            doc.Pages.Add();

            // Save the updated PDF (Document.Save without options writes PDF)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Empty page appended and saved to '{outputPath}'.");
    }
}