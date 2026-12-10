// Delete Page 15 and Add Blank Page to PDF
//
// Demonstrates loading a PDF, removing page 15 if it exists, appending a blank page at the end, and
// saving the result as a new file.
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
        const string outputPath = "DeleteAddEnd.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Delete page 15 if it exists (pages are 1‑based)
            if (doc.Pages.Count >= 15)
            {
                doc.Pages.Delete(15);
            }

            // Add a blank page at the end of the document
            doc.Pages.Add();

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved as '{outputPath}'.");
    }
}