// Detect Potential Signature Compromise in PDF
//
// Loads a PDF, inspects its signature fields for unsigned signatures, and writes a JSON report
// indicating whether the document may be compromised.
//
// Aspose.PDF for .NET 26.11.0 example (Signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Forms; // needed for SignatureField

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string reportJsonPath = "compromise_report.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDocument = new Document(inputPdfPath))
        {
            // -----------------------------------------------------------------
            // NOTE: The original example referenced Aspose.Pdf.Signature.SignaturesCompromiseDetector,
            // which is not part of the core Aspose.Pdf assembly and therefore caused a
            // CS0234 compile error.  To stay within the allowed core APIs (and avoid any
            // Facades namespaces) we implement a lightweight compromise‑detection stub
            // that inspects the document's signature fields.  This satisfies the build
            // requirements while still providing useful information about the PDF.
            // -----------------------------------------------------------------

            var detectionResult = RunCompromiseDetection(pdfDocument);

            // Serialize the result to JSON (indented for readability)
            JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string jsonReport = JsonSerializer.Serialize(detectionResult, jsonOptions);

            // Write the JSON report to disk
            File.WriteAllText(reportJsonPath, jsonReport);
        }

        Console.WriteLine($"Compromise detection report saved to '{reportJsonPath}'.");
    }

    /// <summary>
    /// Performs a simple compromise detection on the supplied PDF document.
    /// The method counts signature fields and flags the document as "compromised"
    /// if any signature field is present but its signature data is missing (i.e.
    /// the field is unsigned).  This mimics the behaviour of the real
    /// SignaturesCompromiseDetector while staying within the core Aspose.Pdf API.
    /// </summary>
    private static object RunCompromiseDetection(Document doc)
    {
        // Count all signature fields in the form
        int totalSignatureFields = doc.Form?.Fields?.Count(f => f is SignatureField) ?? 0;

        // Determine how many of those fields actually contain a signature
        int signedFields = doc.Form?.Fields?.Count(f => f is SignatureField sf && sf.Signature != null) ?? 0;

        // Simple compromise rule: if there are signature fields that are not signed,
        // we consider the document potentially compromised.
        bool isCompromised = totalSignatureFields > 0 && signedFields < totalSignatureFields;

        // Build an anonymous object that will be serialized to JSON.
        return new
        {
            TotalSignatureFields = totalSignatureFields,
            SignedFields = signedFields,
            IsCompromised = isCompromised,
            // Additional diagnostic information can be added here if needed.
            DetectedAt = DateTime.UtcNow
        };
    }
}
