// Remove a Form Field from a PDF
//
// Demonstrates loading a PDF with Aspose.Pdf, deleting a specific form field using the Form.Delete
// method, and saving the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const string fieldName  = "promoCode";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Delete the form field named "promoCode" if it exists
            // The Form.Delete method removes the field from the document's AcroForm
            doc.Form.Delete(fieldName);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Form field '{fieldName}' removed. Updated PDF saved to '{outputPath}'.");
    }
}