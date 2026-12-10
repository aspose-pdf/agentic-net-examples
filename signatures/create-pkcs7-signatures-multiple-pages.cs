// Create PKCS7 Signatures on Multiple PDF Pages
//
// Loads a PDF, adds a PKCS7 signature field to pages 1‑3, signs each field, and saves the signed
// document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Signatures), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "signed_output.pdf";
        const string certificatePath = "certificate.pfx";
        const string certificatePassword = "certPassword";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(certificatePath))
        {
            Console.Error.WriteLine($"Certificate file not found: {certificatePath}");
            return;
        }

        // Load the whole PDF into a byte array
        byte[] pdfBytes = File.ReadAllBytes(inputPdfPath);

        // Use an expandable MemoryStream – required for the core signing API
        using (var source = new MemoryStream())
        using (var doc = LoadExpandable(pdfBytes, source))
        {
            // Visual rectangle for each signature field
            var signatureRect = new Rectangle(100, 100, 250, 150);

            // Sign pages 1‑3 (or up to the last page if fewer exist)
            int maxPage = Math.Min(3, doc.Pages.Count);
            for (int i = 1; i <= maxPage; i++)
            {
                var field = new SignatureField(doc.Pages[i], signatureRect)
                {
                    PartialName = $"Signature_Page_{i}"
                };
                // Add the field to the form on the same page index
                doc.Form.Add(field, i);

                var pkcs7 = new PKCS7(certificatePath, certificatePassword)
                {
                    Reason = "Approved",
                    Location = "Head Office",
                    ContactInfo = "signer@example.com"
                };

                // Sign the field – this writes the signed bytes into the source stream
                field.Sign(pkcs7);
            }

            // Do NOT call doc.Save – the signature is already written into the stream.
            File.WriteAllBytes(outputPdfPath, source.ToArray());
        }

        Console.WriteLine($"Signed PDF saved to '{outputPdfPath}'.");
    }

    // Helper that copies a fixed‑size byte array into an expandable MemoryStream
    static Document LoadExpandable(byte[] bytes, MemoryStream target)
    {
        target.Write(bytes, 0, bytes.Length);
        target.Position = 0;
        return new Document(target);
    }
}
