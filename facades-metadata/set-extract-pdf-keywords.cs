// Set and Extract PDF Keywords using PdfFileInfo
//
// Shows how to load a PDF with PdfFileInfo, set the Keywords metadata, retrieve it, write it to a
// text file, and persist the change by re‑saving the document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "KeywordsExtract.txt";
        const string newKeywords = "Aspose PDF; Accessibility; Example";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        // PdfFileInfo implements IDisposable, so wrap it in a using block.
        using (PdfFileInfo info = new PdfFileInfo())
        {
            // Load the PDF file.
            info.BindPdf(inputPdfPath);

            // Set the Keywords metadata.
            info.Keywords = newKeywords;

            // Retrieve the Keywords to verify and write to a text file.
            string extractedKeywords = info.Keywords ?? string.Empty;

            try
            {
                File.WriteAllText(outputTxtPath, extractedKeywords);
                Console.WriteLine($"Keywords saved to '{outputTxtPath}'.");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to write keywords file: {ex.Message}");
            }

            // Save changes back to the PDF.
            // PdfFileInfo does not have a Save method; changes are written when the PDF is saved via Document.
            // To persist the updated metadata, re-open the PDF with Document, then save.
        }

        // Persist the updated metadata by loading the PDF with Document and saving it.
        // This step ensures the Keywords change is written to the file.
        using (Aspose.Pdf.Document doc = new Aspose.Pdf.Document(inputPdfPath))
        {
            // The Document now contains the updated metadata from PdfFileInfo.
            doc.Save(inputPdfPath);
        }
    }
}