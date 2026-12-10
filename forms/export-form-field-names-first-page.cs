// Export Form Field Names from First Page to Text File
//
// Loads a PDF, extracts the names of form fields that reside on the first page, writes those names
// to a text file, and saves the (unchanged) PDF.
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
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "forms_list.txt";
        const string outputPdfPath = "output.pdf";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            var formNames = new List<string>();

            // Iterate over all form fields and collect those that belong to page 1 (zero‑based index 0)
            foreach (Field field in doc.Form.Fields)
            {
                // Field.PageIndex is zero‑based; page 1 => index 0
                if (field.PageIndex == 0)
                {
                    // Use PartialName (or FullName if preferred) as the field identifier
                    formNames.Add(field.PartialName);
                }
            }

            // Write the collected form names to a text file
            File.WriteAllLines(outputTxtPath, formNames);

            // Save the (unchanged) PDF document; adjust the path as needed
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"Form names exported to '{outputTxtPath}'. PDF saved as '{outputPdfPath}'.");
    }
}
