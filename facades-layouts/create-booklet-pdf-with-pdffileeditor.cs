// Create Booklet PDF with Custom Page Order
//
// Shows how to use Aspose.Pdf.Facades.PdfFileEditor to generate a booklet PDF by providing
// left‑page and right‑page arrays and saving the output.
//
// Aspose.PDF for .NET 26.12.0 example (Facades layouts), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "source.pdf";
        const string outputPath = "booklet_lr.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Error: File not found – {inputPath}");
            return;
        }

        // Define the page order for left and right pages in the booklet.
        // Example: for a 4‑page booklet, left pages are 4,2 and right pages are 1,3.
        // Adjust the arrays to match the desired pagination.
        int[] leftPagesArray  = { 4, 2 };
        int[] rightPagesArray = { 1, 3 };

        // PdfFileEditor does NOT implement IDisposable; do NOT wrap it in a using block.
        PdfFileEditor editor = new PdfFileEditor();

        // The MakeBooklet overload expects the output file path as the second argument,
        // followed by the left‑page and right‑page collections.
        editor.MakeBooklet(inputPath, outputPath, leftPagesArray, rightPagesArray);

        Console.WriteLine($"Booklet created successfully: {outputPath}");
    }
}
