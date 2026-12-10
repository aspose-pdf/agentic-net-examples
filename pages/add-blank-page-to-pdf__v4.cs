// Add Blank Page to PDF
//
// Shows how to load an existing PDF with Aspose.Pdf, insert a new blank page using
// Document.Pages.Add(), and save the modified document.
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

        // Load the existing PDF; using ensures proper disposal
        using (Document doc = new Document(inputPath))
        {
            // Add a new blank page at the end of the document
            doc.Pages.Add();

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Blank page added and saved to '{outputPath}'.");
    }
}