// Remove Specific AcroForm Fields from PDF
//
// Shows how to load a PDF, delete the "Signature" and "Date" AcroForm fields, and save the modified
// document as a new PDF.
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
        const string outputPath = "partial_removed.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Check that the document contains an AcroForm
            if (doc.Form != null)
            {
                // Remove the "Signature" field if it exists
                if (doc.Form["Signature"] != null)
                    doc.Form.Delete("Signature");

                // Remove the "Date" field if it exists
                if (doc.Form["Date"] != null)
                    doc.Form.Delete("Date");
            }

            // Save the modified PDF; default Save() writes PDF format
            doc.Save(outputPath);
        }

        Console.WriteLine($"Specified fields removed. Saved as '{outputPath}'.");
    }
}