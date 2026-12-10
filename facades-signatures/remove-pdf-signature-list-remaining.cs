// Remove a PDF Signature and List Remaining Signatures
//
// Demonstrates how to bind a PDF with PdfFileSignature, delete a specific signature, retrieve the
// remaining signature names, and save them to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "remaining.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        try
        {
            // PdfFileSignature implements IDisposable, so wrap it in a using block
            using (PdfFileSignature pdfSignature = new PdfFileSignature())
            {
                // Load the PDF document
                pdfSignature.BindPdf(inputPdfPath);

                // Find the signature named "Signature12"
                var signatureToRemove = pdfSignature.GetSignatureNames()
                                                    .FirstOrDefault(sn => sn.ToString() == "Signature12");

                // Remove it using the non‑obsolete overload
                if (signatureToRemove != null)
                {
                    pdfSignature.RemoveSignature(signatureToRemove);
                }

                // Retrieve the remaining signature names
                string[] remainingNames = pdfSignature.GetSignatureNames()
                                                      .Select(sn => sn.ToString())
                                                      .ToArray();

                // Write the names to a text file
                File.WriteAllLines(outputTxtPath, remainingNames);
            }

            Console.WriteLine($"Remaining signature names saved to '{outputTxtPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}