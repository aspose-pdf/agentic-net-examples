using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths of the PDFs to concatenate
        string[] inputFiles = { "first.pdf", "second.pdf", "third.pdf" };
        string outputFile = "merged.pdf";

        // Ensure all source files exist before proceeding
        foreach (string path in inputFiles)
        {
            if (!File.Exists(path))
            {
                Console.Error.WriteLine($"Input file not found: {path}");
                return;
            }
        }

        // PdfFileEditor does not implement IDisposable; instantiate directly
        PdfFileEditor editor = new PdfFileEditor();

        // Concatenate the PDFs into the output file
        editor.Concatenate(inputFiles, outputFile);

        Console.WriteLine($"PDFs concatenated successfully to '{outputFile}'.");
    }
}