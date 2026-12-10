using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputPath = "boolean.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        try
        {
            // Load the PDF and bind it to the signature handler
            using (PdfFileSignature pdfSignature = new PdfFileSignature())
            {
                pdfSignature.BindPdf(pdfPath);

                // Check if the PDF contains any digital signature
                bool containsSignature = pdfSignature.ContainsSignature();

                // Write the result (True/False) to a text file
                File.WriteAllText(outputPath, containsSignature.ToString());

                Console.WriteLine($"Contains signature: {containsSignature}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}