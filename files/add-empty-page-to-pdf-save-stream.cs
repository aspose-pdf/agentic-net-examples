// Add Empty Page to PDF and Save via Stream
//
// Demonstrates loading a PDF with Aspose.Pdf, adding a blank page, and saving the modified document
// using the Document.Save overload that accepts a Stream.
//
// Aspose.PDF for .NET 26.11.0 example (Files), compile-tested before publishing.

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
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Add an empty page at the end of the document
            doc.Pages.Add();

            // Save the modified PDF to a file stream
            using (FileStream stream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                doc.Save(stream);
            }
        }

        Console.WriteLine($"PDF saved with added page to '{outputPath}'.");
    }
}