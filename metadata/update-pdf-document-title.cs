// Update PDF Document Title
//
// Shows how to load a PDF with Aspose.Pdf, change its Info.Title metadata, and save the modified
// file.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "TitleUpdated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF, modify its metadata, and ensure proper disposal
        using (Document doc = new Document(inputPath))
        {
            // Set the document title
            doc.Info.Title = "Project Overview";

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Document title updated and saved to '{outputPath}'.");
    }
}