// Apply Page Transition to Specific PDF Pages
//
// Shows how to use Aspose.Pdf.Facades.PdfPageEditor to set a transition type and duration on
// selected pages of a PDF and then save the modified document.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        Document doc = new Document(inputPath);

        // Apply page transition using PdfPageEditor
        using (PdfPageEditor editor = new PdfPageEditor(doc))
        {
            // Specify the pages to which the transition will be applied (1‑based indexing)
            editor.ProcessPages = new int[] { 3, 6, 9 };

            // Transition type 6 (as required) and duration of 2 seconds
            editor.TransitionType = 6;          // integer value representing the transition
            editor.TransitionDuration = 2;      // duration in seconds

            // Persist the changes
            editor.ApplyChanges();

            // Save the modified PDF
            editor.Save(outputPath);
        }
    }
}
