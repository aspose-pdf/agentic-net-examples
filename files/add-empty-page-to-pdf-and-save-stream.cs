// Add Empty Page to PDF and Save via Stream
//
// Loads an existing PDF, inserts a blank page, saves the modified document to a MemoryStream, and
// writes the stream to a new file on disk.
//
// Aspose.PDF for .NET 26.11.0 example (Files), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF and ensure deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add a new empty page at the end of the document
            doc.Pages.Add();

            // Export the modified document to a memory stream
            using (MemoryStream ms = new MemoryStream())
            {
                // Save writes PDF content to the stream
                doc.Save(ms);

                // Ensure the stream position is at the beginning before reading
                ms.Position = 0;

                // Write the stream contents to a file on disk
                using (FileStream file = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    ms.CopyTo(file);
                }
            }
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}