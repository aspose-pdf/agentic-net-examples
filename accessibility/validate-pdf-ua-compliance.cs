// Validate PDF/UA Compliance and Generate Report
//
// Loads a tagged PDF, runs PDF/UA 1 validation using Aspose.Pdf, and writes an XML compliance
// report. The example also prints the validation result to the console.
//
// Aspose.PDF for .NET 26.12.0 example (Accessibility), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf; // Core Aspose.Pdf namespace

class Program
{
    static void Main()
    {
        const string inputPdf = "tagged_input.pdf";
        const string reportPath = "validation_report.xml";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Perform PDF/UA validation. The method writes an XML report and returns a bool.
            bool isCompliant = doc.Validate(reportPath, PdfFormat.PDF_UA_1);

            // Output basic validation status to console
            Console.WriteLine($"PDF/UA compliance: {(isCompliant ? "Valid" : "Invalid")}");
        }

        Console.WriteLine($"Validation report saved to '{reportPath}'.");
    }
}
