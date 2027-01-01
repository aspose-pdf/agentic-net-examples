// Append Pages from One PDF to Another
//
// Shows how to load two PDF documents with Aspose.Pdf, append all pages from the second PDF to the
// end of the first PDF, and save the merged result.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string firstPdf  = "first.pdf";
        const string secondPdf = "second.pdf";
        const string outputPdf = "merged.pdf";

        // Ensure input files exist
        if (!File.Exists(firstPdf))
        {
            Console.Error.WriteLine($"File not found: {firstPdf}");
            return;
        }
        if (!File.Exists(secondPdf))
        {
            Console.Error.WriteLine($"File not found: {secondPdf}");
            return;
        }

        try
        {
            // Load the first PDF – this will be the base document.
            Document targetDoc = new Document(firstPdf);

            // Load the second PDF whose pages we want to append.
            Document sourceDoc = new Document(secondPdf);

            // Append all pages from sourceDoc to the end of targetDoc.
            // Pages.Insert expects a one‑based index where the insertion starts.
            // targetDoc.Pages.Count + 1 points to the position after the last page.
            targetDoc.Pages.Insert(targetDoc.Pages.Count + 1, sourceDoc.Pages);

            // Save the merged result.
            targetDoc.Save(outputPdf);

            Console.WriteLine($"Successfully merged '{secondPdf}' into '{firstPdf}'. Result saved as '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during merge operation: {ex.Message}");
        }
    }
}
