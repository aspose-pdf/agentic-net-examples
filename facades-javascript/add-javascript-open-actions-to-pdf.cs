// Add JavaScript Open Actions to PDF Document and Pages
//
// Demonstrates loading a PDF with Aspose.Pdf, adding a document‑level JavaScript action that runs
// on opening the file, attaching page‑level JavaScript actions for each page, and saving the
// modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades javascript), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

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

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Add a document‑level JavaScript action that runs when the PDF is opened
                doc.OpenAction = new JavascriptAction("app.alert('Document opened');");

                // Iterate over all pages (1‑based indexing) and add a page‑open JavaScript action
                for (int i = 1; i <= doc.Pages.Count; i++)
                {
                    Page page = doc.Pages[i];
                    page.Actions.OnOpen = new JavascriptAction($"app.alert('Page {i} opened');");
                }

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF saved with actions to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
