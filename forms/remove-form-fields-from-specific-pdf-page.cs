// Remove Form Fields from Specific PDF Page
//
// Shows how to load a PDF with Aspose.Pdf, locate all form fields on page 26, delete those fields,
// and save the cleaned document.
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
        const string outputPath = "cleaned.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF, remove all form fields that belong to page 26, and save the result
        using (Document doc = new Document(inputPath))
        {
            var form = doc.Form;
            // Form.Fields is an array – use Length, not Count
            if (form != null && form.Fields != null && form.Fields.Length > 0)
            {
                // PageIndex is zero‑based; page 26 => index 25
                var fieldsToRemove = new List<string>();
                foreach (Field field in form.Fields)
                {
                    // Guard against a possible null field reference
                    if (field != null && field.PageIndex == 25)
                    {
                        fieldsToRemove.Add(field.FullName ?? field.Name);
                    }
                }

                // Delete the collected fields from the form
                foreach (string name in fieldsToRemove)
                {
                    form.Delete(name);
                }
            }

            doc.Save(outputPath);
        }

        Console.WriteLine($"Cleaned PDF saved to '{outputPath}'.");
    }
}
