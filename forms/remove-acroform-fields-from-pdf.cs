// Remove AcroForm Fields from PDF
//
// Shows how to load a PDF with Aspose.Pdf, delete all AcroForm (form) fields, and save the cleaned
// document as a new file.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "formfree.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Remove all form fields (AcroForm) if any exist
            if (doc.Form != null && doc.Form.Count > 0)
            {
                // Collect field full names first to avoid modifying the collection while iterating
                string[] fieldNames = doc.Form.Fields.Select(f => f.FullName).ToArray();
                foreach (string name in fieldNames)
                {
                    doc.Form.Delete(name);
                }
            }

            // Save the modified document as a new PDF (PDF format is default)
            doc.Save(outputPath);
        }

        Console.WriteLine($"AcroForm objects removed. Saved as '{outputPath}'.");
    }
}
