// Add Page Break to PDF Using PdfFileEditor
//
// Shows how to insert a page break into an existing PDF by using PdfFileEditor.AddPageBreak with
// source and destination Document objects, then saving the modified file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output_with_break.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the source PDF
        using (Document src = new Document(inputPath))
        {
            // Destination document – can be empty; AddPageBreak will copy pages from src
            using (Document dest = new Document())
            {
                // Define a page break. Here we split page 1 at vertical position 0 (top of the page).
                var breaks = new[]
                {
                    new PdfFileEditor.PageBreak(1, 0)
                };

                // Add the page break using the Document overloads of AddPageBreak
                PdfFileEditor editor = new PdfFileEditor();
                editor.AddPageBreak(src, dest, breaks);

                // Save the resulting PDF
                dest.Save(outputPath);
            }
        }

        Console.WriteLine($"PDF with page break saved to '{outputPath}'.");
    }
}
