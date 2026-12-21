// Convert PDFs to PDF/X-3 with ICC Profile Embedding
//
// Demonstrates how to batch convert PDF files to PDF/X-3:2003 compliance using Aspose.Pdf, embed an
// ICC profile via an OutputIntent, and save the converted documents.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputDir = "directoryG";
        const string outputDir = "output";
        const string iccProfilePath = "profileM.icc";

        if (!Directory.Exists(inputDir))
        {
            Console.Error.WriteLine($"Input directory not found: {inputDir}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        foreach (string pdfPath in Directory.GetFiles(inputDir, "*.pdf"))
        {
            string fileName = Path.GetFileNameWithoutExtension(pdfPath);
            string outPath = Path.Combine(outputDir, $"{fileName}_pdfx3.pdf");

            try
            {
                using (Document doc = new Document(pdfPath))
                {
                    // Convert the document to PDF/X‑3 compliance.
                    doc.Convert("conversion.log", PdfFormat.PDF_X_3, ConvertErrorAction.Delete);

                    // Embed the ICC profile required for PDF/X‑3 via an OutputIntent.
                    if (File.Exists(iccProfilePath))
                    {
                        // OutputIntent expects a file path, not a byte array.
                        var intent = new OutputIntent(iccProfilePath);
                        doc.OutputIntents.Add(intent);
                    }
                    else
                    {
                        Console.Error.WriteLine($"ICC profile not found: {iccProfilePath}. Saving without embedded profile.");
                    }

                    // Save the converted document.
                    doc.Save(outPath);
                }

                Console.WriteLine($"Converted: {pdfPath} -> {outPath}");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing {pdfPath}: {ex.Message}");
            }
        }
    }
}
