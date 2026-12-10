// Split PDF into Individual Page Files
//
// The example opens a PDF with a FileStream, determines the number of pages, and uses
// PdfFileEditor.SplitToPages with an output pattern to create separate PDF files for each page
// (Page1.pdf, Page2.pdf, …).
//
// Aspose.PDF for .NET 26.11.0 example (Facades splitting), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open the PDF with a FileStream (as required)
        using (FileStream fs = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            // Determine the number of pages – we need a Document instance.
            fs.Position = 0; // reset stream position
            using (Document doc = new Document(fs))
            {
                int pageCount = doc.Pages.Count; // Aspose.Pdf uses 1‑based indexing

                // PdfFileEditor.SplitToPages accepts a *pattern* string, not an array.
                // The pattern can contain a placeholder {0} that will be replaced with the page number.
                // Example: "Page{0}.pdf" will produce Page1.pdf, Page2.pdf, ...
                string outputPattern = "Page{0}.pdf";

                PdfFileEditor editor = new PdfFileEditor();
                editor.SplitToPages(inputPath, outputPattern);
            }
        }

        Console.WriteLine("PDF split into individual pages successfully.");
    }
}
