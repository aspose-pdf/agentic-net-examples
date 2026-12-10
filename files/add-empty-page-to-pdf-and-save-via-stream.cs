// Add Empty Page to PDF and Save via Stream
//
// Demonstrates loading a PDF with Aspose.Pdf, adding an empty page, saving the document to a
// MemoryStream, and persisting the stream to a file.
//
// Aspose.PDF for .NET 26.11.0 example (Files), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";   // source PDF
        const string outputPath = "output.pdf";  // final file written from stream

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Source file not found: {inputPath}");
            return;
        }

        // Load the PDF and ensure deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add an empty page at the end of the document
            doc.Pages.Add();

            // Save the modified document into a memory stream
            using (MemoryStream ms = new MemoryStream())
            {
                doc.Save(ms);               // writes PDF bytes to the stream
                ms.Position = 0;            // reset position for reading

                // Persist the stream contents to a file
                using (FileStream file = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    ms.CopyTo(file);
                }
            }
        }

        Console.WriteLine($"PDF with added page saved to '{outputPath}'.");
    }
}