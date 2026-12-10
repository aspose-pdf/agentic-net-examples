// Extract Signature Images from a PDF
//
// Loads a signed PDF, enumerates all signature fields using PdfFileSignature, extracts each
// signature as a JPEG image, and saves the images to separate files.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms; // for SignatureName

class Program
{
    static void Main()
    {
        const string pdfPath = "signed.pdf";
        const string outputFolder = "ExtractedSignatures";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        try
        {
            // PdfFileSignature does NOT implement IDisposable, so we manage its lifetime manually
            PdfFileSignature signatureFacade = new PdfFileSignature();
            signatureFacade.BindPdf(pdfPath);

            // Retrieve all signature field names present in the document
            IList<SignatureName> signatureNames = signatureFacade.GetSignatureNames();

            if (signatureNames == null || signatureNames.Count == 0)
            {
                Console.WriteLine("No signatures found in the PDF.");
                return;
            }

            // Extract each signature as an image (JPG) and save it
            int counter = 1;
            foreach (SignatureName sigInfo in signatureNames)
            {
                string outputPath = Path.Combine(outputFolder, $"Signature_{counter}.jpg");

                // ExtractImage(SignatureName) returns a Stream containing the image data.
                using (Stream imgStream = signatureFacade.ExtractImage(sigInfo))
                {
                    if (imgStream != null)
                    {
                        using (FileStream fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                        {
                            imgStream.CopyTo(fs);
                        }
                        Console.WriteLine($"Extracted signature '{sigInfo.Name}' to '{outputPath}'.");
                    }
                    else
                    {
                        Console.WriteLine($"Signature '{sigInfo.Name}' does not contain an image.");
                    }
                }
                counter++;
            }

            // Close the facade to release any internal resources
            signatureFacade.Close();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing PDF signatures: {ex.Message}");
        }
    }
}
