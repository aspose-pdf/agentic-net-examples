// Extract PDF Signature Locations to CSV
//
// Shows how to load a PDF with Aspose.Pdf, enumerate its signature fields, obtain page numbers and
// rectangle coordinates, and export the data to a CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPdf = "signed_document.pdf";
        const string csvReport = "signature_locations.csv";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Load the PDF document
        Document pdfDoc = new Document(inputPdf);

        // Prepare CSV writer
        using (StreamWriter writer = new StreamWriter(csvReport, false, Encoding.UTF8))
        {
            // Write CSV header
            writer.WriteLine("SignatureName,PageNumber,LLX,LLY,URX,URY");

            // Iterate over all form fields and process only signature fields
            foreach (Field field in pdfDoc.Form.Fields)
            {
                if (field is SignatureField sigField)
                {
                    // The field name (PartialName) uniquely identifies the signature widget
                    string name = sigField.PartialName ?? string.Empty;

                    // SignatureField exposes PageIndex (zero‑based). Convert to 1‑based page number.
                    int pageNumber = sigField.PageIndex + 1;

                    // Bounds are stored in the Rect property (Aspose.Pdf.Rectangle)
                    Aspose.Pdf.Rectangle bounds = sigField.Rect;

                    writer.WriteLine($"{EscapeCsv(name)},{pageNumber},{bounds.LLX},{bounds.LLY},{bounds.URX},{bounds.URY}");
                }
            }
        }

        Console.WriteLine($"Signature locations saved to '{csvReport}'.");
    }

    // Helper to escape commas and quotes in CSV fields
    private static string EscapeCsv(string field)
    {
        if (field.Contains(",") || field.Contains("\"") || field.Contains("\n"))
        {
            field = field.Replace("\"", "\"\"");
            return $"\"{field}\"";
        }
        return field;
    }
}
