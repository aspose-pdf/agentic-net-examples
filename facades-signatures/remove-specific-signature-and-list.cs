// Remove a Specific Signature and List Remaining Signatures
//
// Demonstrates how to bind a PDF with PdfFileSignature, remove a given digital signature, save the
// updated document, and export the remaining signature names to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms; // for SignatureName

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string signaturesList = "updated_names.txt";
        const string signatureToRemove = "Signature8";

        // Ensure the input PDF exists; create a minimal placeholder if it does not.
        if (!File.Exists(inputPdfPath))
        {
            using var placeholder = new Document();
            placeholder.Pages.Add();
            placeholder.Save(inputPdfPath);
        }

        // Bind the PDF file to the PdfFileSignature facade
        var pdfSignature = new PdfFileSignature();
        pdfSignature.BindPdf(inputPdfPath);

        // Remove the specified signature (if it exists) using the non‑obsolete overload.
        var existingNames = pdfSignature.GetSignatureNames();
        foreach (SignatureName sigInfo in existingNames)
        {
            if (string.Equals(sigInfo.Name, signatureToRemove, StringComparison.OrdinalIgnoreCase))
            {
                // Use the overload that accepts a SignatureName instance.
                pdfSignature.RemoveSignature(sigInfo);
                break;
            }
        }

        // Save the modified PDF (persist the removal)
        pdfSignature.Save(outputPdfPath);

        // Retrieve the updated list of signatures
        var remainingSignatures = pdfSignature.GetSignatureNames();

        // Write the signature names to a text file
        using (var writer = new StreamWriter(signaturesList, false))
        {
            foreach (SignatureName sigInfo in remainingSignatures)
            {
                writer.WriteLine(sigInfo.Name);
            }
        }

        Console.WriteLine($"Signature removal completed and list saved to {signaturesList}");
    }
}
