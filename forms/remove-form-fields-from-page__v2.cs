// Remove All Form Fields from a Specific PDF Page
//
// Loads a PDF, removes every form field located on page six, and saves the cleaned document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "cleaned.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing for the Pages collection
            if (doc.Pages.Count >= 6)
            {
                // Page index for the Form fields is zero‑based (PageIndex)
                const int targetPageZeroBased = 5; // page 6

                // Collect all form fields that belong to page 6
                var fieldsOnPage6 = doc.Form.Fields
                                         .Where(f => f.PageIndex == targetPageZeroBased)
                                         .ToList();

                // Remove each field from the AcroForm; this also removes the widget annotation from the page
                foreach (var field in fieldsOnPage6)
                {
                    doc.Form.Delete(field);
                }
            }
            else
            {
                Console.WriteLine("The document has fewer than 6 pages; no forms were removed.");
            }

            // Save the cleaned PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Cleaned PDF saved to '{outputPath}'.");
    }
}
