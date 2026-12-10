// Remove All Signatures from PDF and Generate Report
//
// Demonstrates how to load a PDF, remove all existing signature fields using PdfFileSignature, save
// the unsigned document, and generate a text report of any remaining signatures.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string unsignedPdf = "unsigned.pdf";
        const string reportPath = "signature_report.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load PDF and bind the signature handler
        using (PdfFileSignature signatureHandler = new PdfFileSignature())
        {
            signatureHandler.BindPdf(inputPdf);

            // Retrieve all existing signature field names (as SignatureName objects)
            IList<SignatureName> existingSignatures = signatureHandler.GetSignatureNames();

            // Remove each signature field
            foreach (SignatureName sigName in existingSignatures)
            {
                // RemoveSignature accepts a SignatureName instance
                signatureHandler.RemoveSignature(sigName);
            }

            // Save the PDF without any signatures
            signatureHandler.Save(unsignedPdf);
        }

        // After removal, check for any remaining signature fields
        IList<SignatureName> remainingSignatures;
        using (PdfFileSignature signatureHandler = new PdfFileSignature())
        {
            signatureHandler.BindPdf(unsignedPdf);
            remainingSignatures = signatureHandler.GetSignatureNames();
        }

        // Write a simple text report
        using (StreamWriter writer = new StreamWriter(reportPath, false))
        {
            writer.WriteLine("Signature Removal Report");
            writer.WriteLine($"Original PDF: {inputPdf}");
            writer.WriteLine($"Processed PDF: {unsignedPdf}");
            writer.WriteLine("Remaining signature fields:");

            if (remainingSignatures.Count == 0)
            {
                writer.WriteLine("  (none)");
            }
            else
            {
                foreach (SignatureName name in remainingSignatures)
                {
                    writer.WriteLine($"  {name.Name}");
                }
            }
        }

        Console.WriteLine($"Report saved to '{reportPath}'.");
    }
}
