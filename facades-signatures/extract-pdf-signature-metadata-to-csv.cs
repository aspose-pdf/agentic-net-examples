// Extract PDF Signature Metadata to CSV
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileSignature to read signature field information
// (reason and contact) from a PDF and export the data into a CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Aspose.Pdf.Facades; // PdfFileSignature and SignatureName

// This program extracts signature field metadata (Reason and ContactInfo) from a PDF
// and writes the information to a CSV file.
class ExtractSignatureMetadata
{
    static void Main()
    {
        const string inputPdfPath = "signed_document.pdf";
        const string outputCsvPath = "signature_metadata.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        // Bind the PDF to PdfFileSignature – this class provides access to signature information.
        using (PdfFileSignature pdfSignature = new PdfFileSignature())
        {
            pdfSignature.BindPdf(inputPdfPath);

            // Get all signature names. The boolean argument indicates whether to include
            // signatures that are not visible (true = include all).
            IList<SignatureName> signatureNames = pdfSignature.GetSignatureNames(true);

            // Prepare CSV writer.
            using (StreamWriter writer = new StreamWriter(outputCsvPath, false, Encoding.UTF8))
            {
                // Write CSV header.
                writer.WriteLine("FieldName,Reason,ContactInfo");

                foreach (SignatureName sigName in signatureNames)
                {
                    // The logical name of the signature field.
                    string fieldName = sigName?.Name ?? string.Empty;

                    // Retrieve metadata – these methods return null if the value was not set.
                    string reason = pdfSignature.GetReason(sigName) ?? string.Empty;
                    string contact = pdfSignature.GetContactInfo(sigName) ?? string.Empty;

                    // Escape values that may contain commas, quotes, or newlines.
                    string escapedName = EscapeCsv(fieldName);
                    string escapedReason = EscapeCsv(reason);
                    string escapedContact = EscapeCsv(contact);

                    writer.WriteLine($"{escapedName},{escapedReason},{escapedContact}");
                }
            }
        }

        Console.WriteLine($"Signature metadata exported to '{outputCsvPath}'.");
    }

    // Helper method to escape CSV values that may contain commas, quotes, or newlines.
    private static string EscapeCsv(string value)
    {
        if (value == null)
            return string.Empty;

        bool mustQuote = value.Contains(",") || value.Contains("\"") || value.Contains("\n") || value.Contains("\r");
        if (mustQuote)
        {
            // Double up any existing quotes.
            string escaped = value.Replace("\"", "\"\"");
            return $"\"{escaped}\"";
        }
        else
        {
            return value;
        }
    }
}
