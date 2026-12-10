// List Form Field Names on Page 17 of a PDF
//
// Shows how to load a PDF with Aspose.Pdf, extract the names of form fields that belong to page 17,
// and write those names to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "forms_seventeen.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing for the Pages collection
            if (doc.Pages.Count < 17)
            {
                Console.Error.WriteLine("The document has fewer than 17 pages.");
                return;
            }

            // Collect the names of all form fields that belong to page 17
            var fieldNames = new List<string>();
            foreach (Field field in doc.Form.Fields)
            {
                // Field.PageIndex is zero‑based; page 17 => index 16
                if (field.PageIndex == 16)
                {
                    // Prefer FullName, fall back to PartialName if needed
                    string name = field.FullName ?? field.PartialName ?? string.Empty;
                    if (!string.IsNullOrEmpty(name))
                        fieldNames.Add(name);
                }
            }

            // Write the collected names to a text file
            File.WriteAllLines(outputPath, fieldNames);
        }

        Console.WriteLine($"Form field names on page 17 have been saved to '{outputPath}'.");
    }
}
