// Extract PDF Signature Names and Save to Text File
//
// Demonstrates how to bind a PDF with Aspose.Pdf.Facades.PdfFileSignature, retrieve all digital
// signature names, and write them to a text file.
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
        const string pdfPath = "input.pdf";
        const string outputPath = "name_list.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        try
        {
            // PdfFileSignature does not implement IDisposable, so no using block is needed.
            PdfFileSignature pdfSignature = new PdfFileSignature();

            // Bind the PDF document to the signature handler.
            pdfSignature.BindPdf(pdfPath);

            // GetSignatureNames returns IList<SignatureName>. Convert it to a string array.
            IList<SignatureName> sigNames = pdfSignature.GetSignatureNames();
            string[] signatureNames = sigNames.Select(sn => sn.ToString()).ToArray();

            // Save the list of names to a text file (one name per line).
            File.WriteAllLines(outputPath, signatureNames);

            Console.WriteLine($"Signature names saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
