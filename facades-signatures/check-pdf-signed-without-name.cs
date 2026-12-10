// Check if PDF Is Signed Without a Name
//
// Loads a PDF, binds it to PdfFileSignature, retrieves all signature names, determines whether any
// signature has an empty or null name, and writes the result to a status file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms; // for SignatureName

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string statusFilePath = "generic_status.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Bind the document to PdfFileSignature (facade API)
            PdfFileSignature pdfSignature = new PdfFileSignature();
            pdfSignature.BindPdf(doc);

            // Retrieve all signature names present in the document
            IList<SignatureName> signatureNames = pdfSignature.GetSignatureNames();

            // Determine if the PDF has at least one signature with an empty or null name
            bool signedWithoutName = signatureNames != null &&
                                     signatureNames.Any(sn => string.IsNullOrEmpty(sn.Name));

            // Write the result to generic_status.txt
            string result = $"SignedWithoutName: {signedWithoutName}";
            File.WriteAllText(statusFilePath, result);
        }

        Console.WriteLine("Signature check completed. Result written to generic_status.txt.");
    }
}
