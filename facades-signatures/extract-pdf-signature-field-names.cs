// Extract PDF Signature Field Names to Text File
//
// Shows how to use Aspose.Pdf's PdfFileSignature to retrieve all signature field names from a PDF
// document and write them to a plain‑text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms; // SignatureName lives in this namespace

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "signatures.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // PdfFileSignature implements IDisposable, so wrap it in a using block.
        using (PdfFileSignature signatureExtractor = new PdfFileSignature())
        {
            // Load the PDF document.
            signatureExtractor.BindPdf(inputPdfPath);

            // Retrieve all signature field names. GetSignatureNames(true) returns a list of
            // SignatureName objects (including empty signature fields). The actual field name
            // is available via the Name property.
            var signatureNames = signatureExtractor.GetSignatureNames(true);
            string[] fieldNames = signatureNames.Select(sn => sn.Name).ToArray();

            // Write the field names to a plain text file (one per line).
            File.WriteAllLines(outputTxtPath, fieldNames);
        }

        Console.WriteLine($"Signature field names written to '{outputTxtPath}'.");
    }
}
