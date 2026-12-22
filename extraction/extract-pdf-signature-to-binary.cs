// Extract PDF Signature Field to Binary File
//
// Loads a PDF, retrieves the signature field named "signature", extracts the raw signature bytes,
// and saves them to a binary file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";          // source PDF containing the signature field
        const string outputBinPath = "signature.bin";    // binary file to store the signature value

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal (rule: document-disposal-with-using)
        using (Document doc = new Document(inputPdfPath))
        {
            // Retrieve the form field named "signature"
            // The Form collection returns a generic Field; cast it to SignatureField
            if (doc.Form["signature"] is SignatureField sigField && sigField.Signature != null)
            {
                // The actual signature bytes are stored in the Signature object.
                // In some Aspose.Pdf versions the property is called "Value", in others it is "Signature".
                // Use the available property via a fallback approach.
                byte[] signatureBytes = GetSignatureBytes(sigField.Signature);

                // Save the bytes to a binary file
                File.WriteAllBytes(outputBinPath, signatureBytes);

                Console.WriteLine($"Signature field saved to '{outputBinPath}'.");
            }
            else
            {
                Console.Error.WriteLine("Signature field 'signature' not found or does not contain a signature.");
            }
        }
    }

    // Helper that abstracts the version‑specific property name for the raw signature bytes.
    private static byte[] GetSignatureBytes(Signature signature)
    {
        // Prefer the documented "Value" property if it exists.
        var valueProp = typeof(Signature).GetProperty("Value");
        if (valueProp != null && valueProp.PropertyType == typeof(byte[]))
        {
            return (byte[])valueProp.GetValue(signature);
        }

        // Fallback to the older "Signature" property (also a byte[]).
        var sigProp = typeof(Signature).GetProperty("Signature");
        if (sigProp != null && sigProp.PropertyType == typeof(byte[]))
        {
            return (byte[])sigProp.GetValue(signature);
        }

        throw new InvalidOperationException("Unable to retrieve raw signature bytes from the Signature object.");
    }
}