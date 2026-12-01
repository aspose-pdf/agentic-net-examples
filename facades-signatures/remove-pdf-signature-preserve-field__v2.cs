using System;
using System.IO;
using System.Linq;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string signatureField = "Signature6";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the PDF to the PdfFileSignature facade
        var pdfSignature = new PdfFileSignature();
        pdfSignature.BindPdf(inputPath);

        // Remove the signature but keep the empty field definition
        // The second argument 'true' tells Aspose to preserve the field.
        pdfSignature.RemoveSignature(signatureField, true);

        // Verify that the field still exists after removal
        var names = pdfSignature.GetSignatureNames(); // IList<SignatureName>
        bool fieldExists = names.Any(n => n.Name.Equals(signatureField, StringComparison.Ordinal));
        Console.WriteLine($"Field '{signatureField}' exists after removal: {fieldExists}");

        // Save the modified PDF
        pdfSignature.Save(outputPath);
        pdfSignature.Close();
        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
