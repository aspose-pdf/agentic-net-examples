// Concatenate PDFs and Insert Cover Page
//
// Demonstrates merging two PDFs into a single document and then prepending a cover PDF using
// Aspose.Pdf's PdfFileEditor.Insert method.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Input PDF files
        const string coverPdf   = "cover.pdf";
        const string firstPdf   = "first.pdf";
        const string secondPdf  = "second.pdf";

        // Intermediate and final output files
        const string combinedPdf = "combined.pdf";
        const string finalPdf    = "final.pdf";

        // Verify that all source files exist
        if (!File.Exists(coverPdf))   { Console.Error.WriteLine($"Missing: {coverPdf}");   return; }
        if (!File.Exists(firstPdf))   { Console.Error.WriteLine($"Missing: {firstPdf}");   return; }
        if (!File.Exists(secondPdf))  { Console.Error.WriteLine($"Missing: {secondPdf}");  return; }

        try
        {
            // PdfFileEditor does NOT implement IDisposable – do NOT wrap in using
            var editor = new PdfFileEditor();

            // Step 1: Concatenate firstPdf and secondPdf into a temporary file
            editor.Concatenate(firstPdf, secondPdf, combinedPdf);

            // Determine how many pages the cover PDF has (we will insert all of them)
            int coverPageCount;
            using (var tmp = new Document(coverPdf))
                coverPageCount = tmp.Pages.Count;

            // Step 2: Insert the cover pages at the beginning (page number 1) of the combined PDF
            // Insert(string inputFile, int insertLocation, string sourceFile, int startPage, int endPage, string outputFile)
            editor.Insert(combinedPdf, 1, coverPdf, 1, coverPageCount, finalPdf);

            Console.WriteLine($"Successfully created '{finalPdf}' with cover page inserted.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            // Clean up the intermediate file if desired
            if (File.Exists(combinedPdf))
            {
                try { File.Delete(combinedPdf); } catch { /* ignore cleanup errors */ }
            }
        }
    }
}
