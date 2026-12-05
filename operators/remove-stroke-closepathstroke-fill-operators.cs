using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Operators;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const int    pageNumber = 1; // page to process (1‑based index)

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document using the core Aspose.Pdf API.
            Document pdf = new Document(inputPath);

            // Get the target page.
            Page page = pdf.Pages[pageNumber];
            if (page == null)
            {
                Console.Error.WriteLine($"Page {pageNumber} does not exist in the document.");
                return;
            }

            // The page content is stored as an OperatorCollection.
            OperatorCollection operators = page.Contents;

            // Iterate backwards so that removal does not affect the index of yet‑to‑be‑checked items.
            for (int i = operators.Count - 1; i >= 0; i--)
            {
                var op = operators[i];
                // Remove Stroke (S), ClosePathStroke (s) and Fill (f) operators.
                if (op is Stroke || op is ClosePathStroke || op is Fill)
                {
                    operators.Delete(i);
                }
            }

            // Save the modified PDF.
            pdf.Save(outputPath);

            Console.WriteLine($"Operators removed and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
