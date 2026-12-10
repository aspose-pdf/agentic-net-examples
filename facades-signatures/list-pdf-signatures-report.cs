// List PDF Signatures and Generate Report
//
// The example loads a PDF, binds it to the PdfFileSignature facade, retrieves all signature field
// names, and writes a summary report to a text file.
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
        const string inputPdfPath = "input.pdf";
        const string reportPath   = "signatures_report.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Error: File not found – {inputPdfPath}");
            return;
        }

        try
        {
            // Bind the PDF file to the PdfFileSignature facade
            PdfFileSignature signatureFacade = new PdfFileSignature();
            signatureFacade.BindPdf(inputPdfPath);

            // Retrieve all signature field names present in the document
            IList<SignatureName> signatureObjs = signatureFacade.GetSignatureNames();
            // Convert the collection of SignatureName objects to a string array
            string[] signatureNames = signatureObjs?.Select(sn => sn.ToString()).ToArray();

            // Prepare report content
            string[] reportLines;
            if (signatureNames != null && signatureNames.Length > 0)
            {
                reportLines = new string[signatureNames.Length + 1];
                reportLines[0] = $"Signatures found in '{Path.GetFileName(inputPdfPath)}':";
                for (int i = 0; i < signatureNames.Length; i++)
                {
                    reportLines[i + 1] = $"- {signatureNames[i]}";
                }
            }
            else
            {
                reportLines = new[] { $"No signatures found in '{Path.GetFileName(inputPdfPath)}'." };
            }

            // Write the report to a text file
            File.WriteAllLines(reportPath, reportLines);
            Console.WriteLine($"Signature report generated: {reportPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing PDF signatures: {ex.Message}");
        }
    }
}
