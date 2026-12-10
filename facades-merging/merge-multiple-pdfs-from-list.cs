// Merge Multiple PDFs from a List File
//
// Shows how to read PDF file paths from a text file, verify their existence, and concatenate them
// into a single PDF using Aspose.Pdf.Facades.PdfFileEditor.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Path to the text file that contains PDF file paths (one per line)
        const string listFilePath = "pdf_list.txt";
        // Path for the merged output PDF
        const string outputPath = "merged.pdf";

        if (!File.Exists(listFilePath))
        {
            Console.Error.WriteLine($"List file not found: {listFilePath}");
            return;
        }

        // Read all non‑empty lines, trim whitespace and verify each file exists
        string[] sourceFiles = File.ReadAllLines(listFilePath)
                                   .Select(line => line.Trim())
                                   .Where(line => !string.IsNullOrEmpty(line))
                                   .ToArray();

        if (sourceFiles.Length == 0)
        {
            Console.Error.WriteLine("No PDF paths found in the list file.");
            return;
        }

        foreach (string file in sourceFiles)
        {
            if (!File.Exists(file))
            {
                Console.Error.WriteLine($"Source PDF not found: {file}");
                return;
            }
        }

        try
        {
            // PdfFileEditor does NOT implement IDisposable; instantiate normally
            PdfFileEditor editor = new PdfFileEditor();

            // Concatenate the PDFs into a single file
            editor.Concatenate(sourceFiles, outputPath);

            Console.WriteLine($"Merged PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during concatenation: {ex.Message}");
        }
    }
}