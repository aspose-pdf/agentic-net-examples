// Extract PDF Signature Field Names
//
// Shows how to bind a PDF with PdfFileSignature, retrieve all signature field names via
// GetSignatureNames, and write the list to a text file.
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
        const string outputTxtPath = "signatures_list.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        try
        {
            // PdfFileSignature implements IDisposable, so wrap it in a using block.
            using (PdfFileSignature signatureFacade = new PdfFileSignature())
            {
                // Load the PDF document into the signature facade.
                signatureFacade.BindPdf(inputPdfPath);

                // Retrieve all signature field names present in the document.
                var signatureNames = signatureFacade.GetSignatureNames(); // IList<SignatureName>

                // Convert the collection of SignatureName objects to a string array.
                // SignatureName exposes a Name property; fallback to ToString() if null.
                string[] names = signatureNames
                    .Select(sn => sn.Name ?? sn.ToString())
                    .ToArray();

                // Write the list of signature names to a text file.
                File.WriteAllLines(outputTxtPath, names);
            }

            Console.WriteLine($"Signature names saved to '{outputTxtPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
