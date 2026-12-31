// Export Signature Field Rectangle to Text File
//
// Shows how to locate a signature form field in a PDF with Aspose.Pdf, retrieve its rectangle
// coordinates, and write those values to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "signature_rect.txt";
        const string signatureFieldName = "Signature1"; // change to the actual field name

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document (Document implements IDisposable)
        using (Document doc = new Document(inputPdfPath))
        {
            // Locate the signature field by its name
            var field = doc.Form?.Fields?.FirstOrDefault(f => f.Name == signatureFieldName);
            if (field == null)
            {
                Console.Error.WriteLine($"Signature field '{signatureFieldName}' not found.");
                return;
            }

            // The rectangle is available via the field's Rect property
            Rectangle rect = field.Rect;

            string rectInfo = $"Signature Field: {signatureFieldName}{Environment.NewLine}" +
                              $"LLX: {rect.LLX}{Environment.NewLine}" +
                              $"LLY: {rect.LLY}{Environment.NewLine}" +
                              $"URX: {rect.URX}{Environment.NewLine}" +
                              $"URY: {rect.URY}";

            File.WriteAllText(outputTxtPath, rectInfo);
            Console.WriteLine($"Signature rectangle exported to '{outputTxtPath}'.");
        }
    }
}
