// Extract Signature Image from PDF and Save as JPEG
//
// Demonstrates how to bind a PDF, locate signature fields, extract the visual signature as an image
// stream, and save it as a JPEG file using Aspose.Pdf.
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
        const string pdfPath = "signed.pdf";
        const string outputJpg = "signature.jpg";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        // Bind the PDF file to the PdfFileSignature facade
        var pdfSignature = new PdfFileSignature();
        pdfSignature.BindPdf(pdfPath);

        // Retrieve all signature field names present in the document
        var signatureList = pdfSignature.GetSignatureNames(true);
        if (signatureList == null || signatureList.Count == 0)
        {
            Console.WriteLine("No signatures found in the PDF.");
            pdfSignature.Close();
            return;
        }

        // Use the first signature field for demonstration
        SignatureName firstSignature = signatureList[0];

        // Extract the visual representation of the signature as a Stream
        using (Stream imgStream = pdfSignature.ExtractImage(firstSignature))
        {
            if (imgStream == null)
            {
                Console.WriteLine("Failed to extract the signature image.");
                pdfSignature.Close();
                return;
            }

            // Save the extracted image stream directly to a JPEG file
            using (FileStream fileOut = new FileStream(outputJpg, FileMode.Create, FileAccess.Write))
            {
                imgStream.CopyTo(fileOut);
            }
        }

        pdfSignature.Close();
        Console.WriteLine($"Signature image saved to '{outputJpg}'.");
    }
}
