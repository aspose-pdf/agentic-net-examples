using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const int pageNumber = 35;
        // Zoom property of PdfPageEditor expects a float, not a double.
        // Use a float literal (suffix 'f') or cast the double to float.
        const float zoomFactor = 1.1f;

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Use PdfPageEditor with ProcessPages to target specific pages
        using (PdfPageEditor editor = new PdfPageEditor())
        {
            editor.BindPdf(inputPath);
            // Specify the page(s) to edit (1‑based indexing)
            editor.ProcessPages = new int[] { pageNumber };
            // Set horizontal alignment and zoom via properties that exist in the library
            editor.HorizontalAlignment = HorizontalAlignment.Center;
            editor.Zoom = zoomFactor; // now matches the expected float type
            // Save the modified PDF
            editor.Save(outputPath);
        }

        Console.WriteLine($"Page {pageNumber} updated and saved to '{outputPath}'.");
    }
}
