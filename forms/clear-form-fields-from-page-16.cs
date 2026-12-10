// Clear Form Fields from a Specific PDF Page
//
// Shows how to load a PDF, locate all form fields on page 16, delete them using the Form.Delete
// method, and save the cleaned document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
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

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing; ensure page 16 exists
            if (doc.Pages.Count >= 16)
            {
                // Collect the names of all form fields that belong to page 16
                var fieldsOnPage = new List<string>();
                foreach (Field field in doc.Form.Fields)
                {
                    // Field.PageIndex is zero‑based, so page 16 corresponds to index 15
                    if (field.PageIndex == 15)
                    {
                        // Field.FullName is the unique identifier; fall back to Name if null
                        fieldsOnPage.Add(field.FullName ?? field.Name);
                    }
                }

                // Remove each collected field from the form
                foreach (string fieldName in fieldsOnPage)
                {
                    // Delete removes the field from the document's AcroForm
                    doc.Form.Delete(fieldName);
                }
            }
            else
            {
                Console.WriteLine("The document has fewer than 16 pages; no forms were cleared.");
            }

            // Save the cleaned PDF (no SaveOptions needed for PDF output)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Cleaned PDF saved to '{outputPath}'.");
    }
}
