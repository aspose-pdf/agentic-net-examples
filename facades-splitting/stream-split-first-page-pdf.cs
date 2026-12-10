// Stream‑Based Split of First PDF Page
//
// Demonstrates how to split the first page of a PDF using Aspose.Pdf's PdfFileEditor with
// FileStream objects, employing temporary files to bridge the path‑based API.
//
// Aspose.PDF for .NET 26.11.0 example (Facades splitting), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "first_page_split.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Temporary files used because the PdfFileEditor overloads work with file paths.
        string tempSourcePath = Path.GetTempFileName();
        string tempSplitPath = Path.GetTempFileName();

        // 1. Copy the source PDF to a temporary file.
        using (FileStream sourceStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        using (FileStream tempSource = new FileStream(tempSourcePath, FileMode.Create, FileAccess.Write))
        {
            sourceStream.CopyTo(tempSource);
        }

        // 2. Split the first page.  In Aspose.Pdf the SplitFromFirst overload expects:
        //    (string sourceFile, int endPage, string outputFile).
        //    The endPage is inclusive.
        PdfFileEditor editor = new PdfFileEditor();
        editor.SplitFromFirst(tempSourcePath, 1, tempSplitPath); // corrected argument order

        // 3. Stream the split result to the final destination.
        using (FileStream destStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        using (FileStream splitFile = new FileStream(tempSplitPath, FileMode.Open, FileAccess.Read))
        {
            splitFile.CopyTo(destStream);
        }

        // Clean‑up temporary files.
        File.Delete(tempSourcePath);
        File.Delete(tempSplitPath);

        Console.WriteLine($"First page saved to '{outputPath}'.");
    }
}
