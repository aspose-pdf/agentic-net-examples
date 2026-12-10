// Extract PDF Signature Names to Text File
//
// Shows how to bind a PDF with PdfFileSignature, retrieve all digital signature names, and write
// them line‑by‑line to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms; // for SignatureName

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "signatures.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // PdfFileSignature implements IDisposable – wrap it in a using block.
        using (PdfFileSignature pdfSignature = new PdfFileSignature())
        {
            // Load the PDF document.
            pdfSignature.BindPdf(inputPdfPath);

            // Retrieve all signature name objects.
            var signatureInfos = pdfSignature.GetSignatureNames(true);

            // Extract the signature names as strings.
            string[] signatureNames = signatureInfos?.Select(info => info.Name).ToArray() ?? Array.Empty<string>();

            // Write the names to a text file (one name per line).
            File.WriteAllLines(outputTxtPath, signatureNames);
        }

        Console.WriteLine($"Signature names written to '{outputTxtPath}'.");
    }
}
