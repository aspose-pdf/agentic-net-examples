// List PDF Signature Field Names
//
// Loads a PDF document, extracts the names of all signature fields using Aspose.Pdf, and writes the
// list to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputPath = "signatures.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Retrieve the names of all signature fields via the core Form API
            var signatureNames = doc?.Form?.Fields?
                .OfType<SignatureField>()
                .Select(sf => sf.PartialName)
                .ToArray() ?? Array.Empty<string>();

            // Write each name to a new line in the output text file
            File.WriteAllLines(outputPath, signatureNames);
        }

        Console.WriteLine($"Signature names written to '{outputPath}'.");
    }
}
