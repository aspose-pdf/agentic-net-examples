// Delete Pages and Add Blank Pages to PDF
//
// Demonstrates how to open a PDF, delete specific pages (1 and 3), append two blank pages, and save
// the result as a new file.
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
        const string outputPath = "DeleteAddMultiple2.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Delete pages in descending order to avoid index shift
                if (doc.Pages.Count >= 3)
                    doc.Pages.Delete(3); // original page 3
                if (doc.Pages.Count >= 1)
                    doc.Pages.Delete(1); // original page 1

                // Add two blank pages at the end of the document
                doc.Pages.Add(); // first blank page
                doc.Pages.Add(); // second blank page

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Document saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}