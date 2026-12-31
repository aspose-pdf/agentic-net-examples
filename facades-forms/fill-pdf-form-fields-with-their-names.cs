// Fill PDF Form Fields with Their Names
//
// Loads a PDF, iterates through all form fields and sets each field's value to its own name, then
// saves the modified document as Result.pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "Result.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document.
        Document doc = new Document(inputPath);

        // Ensure the document contains a form.
        if (doc.Form != null && doc.Form.Fields != null)
        {
            // Iterate over all fields and set each field's value to its own name.
            foreach (Field field in doc.Form.Fields)
            {
                // Prefer the explicit Name; fall back to FullName if Name is null.
                string fieldName = field.Name ?? field.FullName ?? string.Empty;
                field.Value = fieldName;
            }
        }
        else
        {
            Console.WriteLine("The PDF does not contain any form fields.");
        }

        // Save the modified PDF.
        doc.Save(outputPath);

        Console.WriteLine($"PDF saved with filled fields to '{outputPath}'.");
    }
}
