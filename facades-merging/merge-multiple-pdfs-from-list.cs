// Merge Multiple PDFs from a List Using PdfFileEditor
//
// Reads PDF file paths from a text file, validates them, and merges the valid PDFs into a single
// document using Aspose.Pdf.Facades.PdfFileEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Path to the text file that contains one PDF file path per line
        const string listFilePath = "pdf_list.txt";

        // Path for the merged output PDF
        const string mergedPdfPath = "merged.pdf";

        if (!File.Exists(listFilePath))
        {
            Console.Error.WriteLine($"List file not found: {listFilePath}");
            return;
        }

        // Read all lines, trim whitespace and filter out empty entries
        string[] inputFiles = File.ReadAllLines(listFilePath);
        var validFiles = new List<string>();
        foreach (var line in inputFiles)
        {
            string path = line.Trim();
            if (string.IsNullOrEmpty(path))
                continue;

            if (!File.Exists(path))
            {
                Console.Error.WriteLine($"Warning: PDF not found and will be skipped: {path}");
                continue;
            }

            validFiles.Add(path);
        }

        if (validFiles.Count == 0)
        {
            Console.Error.WriteLine("No valid PDF files to concatenate.");
            return;
        }

        // Create Document instances for each source PDF
        Document[] sourceDocs = validFiles.Select(p => new Document(p)).ToArray();

        // Create an empty Document that will hold the merged result
        using (Document mergedDoc = new Document())
        {
            // PdfFileEditor does NOT implement IDisposable – do NOT wrap it in a using block
            PdfFileEditor editor = new PdfFileEditor();
            try
            {
                // Use the overload that accepts Document[] and a target Document
                editor.Concatenate(sourceDocs, mergedDoc);
                mergedDoc.Save(mergedPdfPath);
                Console.WriteLine($"Merged PDF saved to '{mergedPdfPath}'.");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error during concatenation: {ex.Message}");
            }
        }

        // Dispose source documents (they implement IDisposable)
        foreach (var doc in sourceDocs)
        {
            doc.Dispose();
        }
    }
}
