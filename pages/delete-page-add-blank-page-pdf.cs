// Delete Page and Add Blank Page to PDF
//
// Opens an existing PDF, removes page 7 if it exists, appends a new blank page, and saves the
// result as DeleteAdd.pdf.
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
        const string outputPath = "DeleteAdd.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Open the PDF with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Delete page 7 (pages are 1‑based) if it exists
            if (doc.Pages.Count >= 7)
                doc.Pages.Delete(7);

            // Add a new blank page at the end of the document
            doc.Pages.Add();

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved modified PDF to '{outputPath}'.");
    }
}