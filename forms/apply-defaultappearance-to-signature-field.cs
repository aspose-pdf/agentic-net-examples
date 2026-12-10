// Apply DefaultAppearance to a PDF Signature Field
//
// Loads a PDF, locates a signature form field, sets its appearance to Courier New, size 11, gray
// using DefaultAppearance, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // Required for DefaultAppearance
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string signatureFieldName = "Signature1";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Check if the form contains the requested signature field
            if (doc.Form.HasField(signatureFieldName))
            {
                // Retrieve the field and ensure it is a SignatureField
                if (doc.Form[signatureFieldName] is SignatureField sigField)
                {
                    // Apply DefaultAppearance: Courier New, size 11, gray color
                    // DefaultAppearance constructor expects (fontName, fontSize, System.Drawing.Color)
                    sigField.DefaultAppearance = new DefaultAppearance("Courier New", 11, System.Drawing.Color.Gray);
                }
                else
                {
                    Console.Error.WriteLine($"Field '{signatureFieldName}' exists but is not a SignatureField.");
                }
            }
            else
            {
                Console.Error.WriteLine($"Signature field '{signatureFieldName}' not found.");
            }

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
