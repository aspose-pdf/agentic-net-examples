// Concatenate PDFs and Insert Cover Page
//
// Demonstrates merging two PDF files and then prepending a cover PDF using Aspose.Pdf's
// PdfFileEditor and Document page insertion.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Input PDF files
        const string firstPdf  = "first.pdf";
        const string secondPdf = "second.pdf";
        const string coverPdf  = "cover.pdf";

        // Intermediate and final output files
        const string tempConcat = "temp_concat.pdf";
        const string finalPdf   = "final.pdf";

        // Verify that all source files exist
        if (!File.Exists(firstPdf) || !File.Exists(secondPdf) || !File.Exists(coverPdf))
        {
            Console.Error.WriteLine("One or more input files are missing.");
            return;
        }

        try
        {
            // PdfFileEditor does NOT implement IDisposable – do NOT wrap it in a using block
            PdfFileEditor editor = new PdfFileEditor();

            // 1) Concatenate the two PDFs into a temporary file
            editor.Concatenate(new[] { firstPdf, secondPdf }, tempConcat);

            // 2) Load the concatenated PDF and the cover PDF as Document objects
            Document concatenatedDoc = new Document(tempConcat);
            Document coverDoc = new Document(coverPdf);

            // 3) Insert the cover pages at the beginning (page number 1)
            //    Pages.Insert takes the target page number (1‑based) and a PageCollection to insert.
            concatenatedDoc.Pages.Insert(1, coverDoc.Pages);

            // 4) Save the final result
            concatenatedDoc.Save(finalPdf);

            // Optional: clean up the intermediate file
            if (File.Exists(tempConcat))
                File.Delete(tempConcat);

            Console.WriteLine($"Successfully created '{finalPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
