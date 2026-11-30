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

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document.
        Document doc = new Document(inputPath);

        // Use PdfPageEditor to modify page‑level properties that are not exposed on Page directly.
        using (PdfPageEditor editor = new PdfPageEditor(doc))
        {
            // Target page 46 (1‑based index).
            editor.ProcessPages = new int[] { 46 };

            // Set transition duration to 5 seconds.
            editor.TransitionDuration = 5;

            // Set the initial zoom factor for the page (1.2 = 120%).
            editor.Zoom = 1.2f;

            // Apply the changes to the selected pages.
            editor.ApplyChanges();

            // Save the modified PDF.
            editor.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
