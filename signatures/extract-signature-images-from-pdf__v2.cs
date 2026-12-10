// Extract Signature Images from PDF Form Fields
//
// Loads a PDF, finds signature form fields, extracts their visual appearance as images, and saves
// each as a PNG file.
//
// Aspose.PDF for .NET 26.11.0 example (Signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing.Imaging;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";   // source PDF
        const string outputFolder = "Signatures"; // folder for extracted PNGs

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Iterate over all form fields in the document
            foreach (var field in pdfDoc.Form.Fields)
            {
                // Locate signature fields
                if (field is SignatureField signatureField)
                {
                    // Extract the visual appearance of the signature as a stream
                    using (Stream appearanceStream = signatureField.ExtractImage())
                    {
                        if (appearanceStream != null && appearanceStream.Length > 0)
                        {
                            // Reset stream position in case ExtractImage does not return at start
                            if (appearanceStream.CanSeek)
                                appearanceStream.Position = 0;

                            // Load the stream into a System.Drawing.Image and save as PNG
                            using (System.Drawing.Image img = System.Drawing.Image.FromStream(appearanceStream))
                            {
                                string outputPath = Path.Combine(outputFolder,
                                    $"{signatureField.PartialName}.png");
                                img.Save(outputPath, ImageFormat.Png);
                                Console.WriteLine($"Signature image saved: {outputPath}");
                            }
                        }
                        else
                        {
                            Console.WriteLine($"Signature field '{signatureField.PartialName}' has no appearance image.");
                        }
                    }
                }
            }
        }
    }
}
