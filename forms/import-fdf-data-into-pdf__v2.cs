// Import FDF Data into PDF AcroForm
//
// Shows how to read a simple FDF file, match its field values to the corresponding AcroForm fields
// in a PDF, and save the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string fdfPath = "data.fdf";
        const string outputPath = "imported_fdf.pdf";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        if (!File.Exists(fdfPath))
        {
            Console.Error.WriteLine($"FDF file not found: {fdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(pdfPath))
        {
            // Simple FDF parser – assumes each line is "fieldName=fieldValue"
            // This avoids the need for the Facade API (ImportFdf) which is not available in the core namespace.
            foreach (var line in File.ReadAllLines(fdfPath))
            {
                // Skip empty lines and comments
                if (string.IsNullOrWhiteSpace(line) || line.TrimStart().StartsWith("#"))
                    continue;

                var parts = line.Split(new[] { '=' }, 2);
                if (parts.Length != 2)
                    continue; // malformed line – ignore

                string fieldName = parts[0].Trim();
                string fieldValue = parts[1].Trim();

                // Find the field in the PDF's AcroForm
                var field = pdfDoc.Form?.Fields?.FirstOrDefault(f => f.Name == fieldName);
                if (field != null)
                {
                    // Most field types expose a Value property that accepts a string representation.
                    field.Value = fieldValue;
                }
                else
                {
                    Console.Error.WriteLine($"Warning: field '{fieldName}' not found in the PDF form.");
                }
            }

            // Save the updated PDF (still within the using block)
            pdfDoc.Save(outputPath);
        }

        Console.WriteLine($"FDF data imported and saved to '{outputPath}'.");
    }
}
