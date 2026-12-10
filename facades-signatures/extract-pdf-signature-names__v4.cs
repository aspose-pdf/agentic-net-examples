// Extract PDF Signature Names to Text File
//
// Loads a PDF, binds it with PdfFileSignature, retrieves all signature names (including invalid
// ones), and writes the list to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms; // for SignatureName

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputTxt = "signatures.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // PdfFileSignature does not implement IDisposable, so we instantiate it directly.
        PdfFileSignature pdfSignature = new PdfFileSignature();
        pdfSignature.BindPdf(inputPdf);

        // Retrieve all signature names. The boolean parameter includes invalid signatures.
        IList<SignatureName> signatureInfos = pdfSignature.GetSignatureNames(true);

        List<string> signatureNames = new List<string>();
        foreach (SignatureName info in signatureInfos)
        {
            // Guard against null or empty names.
            if (!string.IsNullOrEmpty(info.Name))
                signatureNames.Add(info.Name);
        }

        // Write each signature name to a text file, one per line.
        File.WriteAllLines(outputTxt, signatureNames);

        Console.WriteLine($"Found {signatureNames.Count} signature(s). List saved to '{outputTxt}'.");
    }
}
