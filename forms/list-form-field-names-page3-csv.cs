// List Form Field Names on Page 3 to CSV
//
// Loads a PDF, extracts the names of form fields that reside on page three, and writes those names
// to a CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "forms_page3.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Prepare a StreamWriter for the CSV output
            using (StreamWriter writer = new StreamWriter(outputCsvPath, false))
            {
                // Ensure the document actually contains a form and fields collection
                if (doc.Form != null && doc.Form.Fields != null)
                {
                    // Iterate over each form field and write the name if it belongs to page 3
                    foreach (Field field in doc.Form.Fields)
                    {
                        // Field.PageIndex is zero‑based; page 3 corresponds to index 2
                        if (field.PageIndex == 2)
                        {
                            // Use PartialName when available, otherwise fall back to Name
                            string name = field.PartialName ?? field.Name;
                            writer.WriteLine(name);
                        }
                    }
                }
            }
        }

        Console.WriteLine($"Form field names on page 3 have been written to '{outputCsvPath}'.");
    }
}
