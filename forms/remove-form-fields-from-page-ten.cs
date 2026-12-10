// Remove Form Fields from Page Ten in a PDF
//
// Loads a PDF, finds AcroForm fields located on page 10, deletes those fields using the forms
// collection, and saves the modified document.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has an AcroForm and a non‑empty fields collection
            if (doc.Form != null && doc.Form.Fields != null && doc.Form.Fields.Length > 0)
            {
                // Collect the names of fields that reside on page 10 (PageIndex is zero‑based)
                List<string> fieldNamesToRemove = new List<string>();
                foreach (Field field in doc.Form.Fields)
                {
                    // PageIndex 9 corresponds to page number 10
                    if (field != null && field.PageIndex == 9)
                    {
                        fieldNamesToRemove.Add(field.Name);
                    }
                }

                // Delete the collected fields using Form.Delete(string fieldName)
                foreach (string name in fieldNamesToRemove)
                {
                    doc.Form.Delete(name);
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}
