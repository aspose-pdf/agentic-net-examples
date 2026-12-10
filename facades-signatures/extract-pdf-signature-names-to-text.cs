// Extract PDF Signature Field Names to Text File
//
// Demonstrates how to bind a PDF with Aspose.Pdf.Facades.PdfFileSignature, retrieve all signature
// field names using GetSignatureNames, and write the names to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputTxt = "siglist.txt";

        // Verify the input PDF exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // PdfFileSignature implements IDisposable – use a using block for deterministic cleanup
        using (PdfFileSignature pdfSignature = new PdfFileSignature())
        {
            // Bind the PDF file to the signature handler
            pdfSignature.BindPdf(inputPdf);

            // Extract all signature field names – GetSignatureNames returns IList<SignatureName>
            IList<SignatureName> signatureInfo = pdfSignature.GetSignatureNames();

            // Convert the SignatureName objects to plain strings (ToString() returns the field name)
            string[] signatureNames = signatureInfo.Select(sn => sn.ToString()).ToArray();

            // Write the signature names to a text file (one name per line)
            try
            {
                File.WriteAllLines(outputTxt, signatureNames);
                Console.WriteLine($"Signature names saved to '{outputTxt}'.");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error writing to file: {ex.Message}");
            }
        }
    }
}
