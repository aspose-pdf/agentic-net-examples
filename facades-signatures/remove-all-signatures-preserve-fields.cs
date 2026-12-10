// Remove All Signatures While Preserving Form Fields from PDF
//
// Demonstrates how to load a PDF, enumerate its digital signature fields, remove each signature
// while keeping the associated form fields, and save the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms; // for SignatureName

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfFileSignature does NOT implement IDisposable, so do NOT wrap it in a using block.
        PdfFileSignature signatureFacade = new PdfFileSignature();

        // Bind the PDF file to the facade.
        signatureFacade.BindPdf(inputPath);

        // Retrieve all signature field names present in the document.
        // GetSignatureNames returns IList<SignatureName> – we need the Name property.
        var signatureNames = signatureFacade.GetSignatureNames();

        // Remove each signature while preserving the associated form fields.
        foreach (var sigName in signatureNames)
        {
            // The overload RemoveSignature(string name, bool preserveSignatureField) keeps the field.
            signatureFacade.RemoveSignature(sigName.Name, true);
        }

        // Save the modified PDF.
        signatureFacade.Save(outputPath);
        signatureFacade.Close();

        Console.WriteLine($"Signatures removed and PDF saved to '{outputPath}'.");
    }
}
