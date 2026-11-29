using System;
using System.IO;
using System.Linq;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Folder containing the PDFs to merge
        const string folderPath = "pdfs";
        // Path for the merged output PDF
        const string outputPath = "merged.pdf";

        if (!Directory.Exists(folderPath))
        {
            Console.Error.WriteLine($"Folder not found: {folderPath}");
            return;
        }

        // Collect all PDF files in the folder, sorted alphabetically
        string[] pdfFiles = Directory.GetFiles(folderPath, "*.pdf")
                                     .OrderBy(f => f)
                                     .ToArray();

        if (pdfFiles.Length == 0)
        {
            Console.Error.WriteLine("No PDF files found to merge.");
            return;
        }

        // PdfFileEditor does NOT implement IDisposable, so no using block is needed
        PdfFileEditor editor = new PdfFileEditor();

        // Do not copy outlines (bookmarks) from the source PDFs into the merged document
        editor.CopyOutlines = false;

        // Concatenate the PDFs into a single file
        editor.Concatenate(pdfFiles, outputPath);

        Console.WriteLine($"Merged PDF saved to '{outputPath}'.");
    }
}