// Delete Typewriter TextBox Fields on Page 5
//
// Demonstrates loading a PDF with Aspose.Pdf, locating TextBox (typewriter) form fields on a
// specific page, removing them, and saving the updated document.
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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses zero‑based page indexes. Page 5 => index 4.
            const int targetPageIndex = 4;

            // Collect the names of fields that match the criteria:
            //   • Typewriter fields correspond to TextBoxField (derived from Field)
            //   • They are located on page 5 (index 4)
            List<string> fieldNamesToRemove = new List<string>();

            foreach (Field field in doc.Form.Fields)
            {
                if (field.PageIndex == targetPageIndex && field is TextBoxField)
                {
                    fieldNamesToRemove.Add(field.Name);
                }
            }

            // Remove the identified fields from the document using Form.Delete(string)
            foreach (string name in fieldNamesToRemove)
            {
                doc.Form.Delete(name);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}
