// Insert Pages 2‑6 from One PDF into Another at Page 92
//
// Shows how to use Aspose.Pdf.Facades.PdfFileEditor to insert pages 2 through 6 from a source PDF
// into a target PDF at page 92, producing a final PDF file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string targetPath = "target.pdf";
        const string finalPath = "final.pdf";

        // Verify that the input files exist
        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }
        if (!File.Exists(targetPath))
        {
            Console.Error.WriteLine($"Target file not found: {targetPath}");
            return;
        }

        // PdfFileEditor does NOT implement IDisposable, so we just instantiate it.
        PdfFileEditor editor = new PdfFileEditor();

        // The version of Aspose.Pdf used in the project provides an overload where the
        // insert‑at page argument is an int[] (even for a single page). Therefore we pass
        // a one‑element array each time.
        string currentTarget = targetPath; // start with the original target PDF
        string tempFile = null;
        int insertAt = 92; // initial insertion point

        for (int page = 2; page <= 6; page++)
        {
            // Create a temporary file for the result of this iteration.
            tempFile = Path.GetTempFileName();

            // Insert the single page from sourcePath into the current target PDF.
            // Overload: Insert(string sourceFile, int startPage, string targetFile,
            //                 int[] insertAtPages, string outputFile)
            editor.Insert(sourcePath, page, currentTarget, new int[] { insertAt }, tempFile);

            // After insertion the newly added page occupies the position we inserted at,
            // so the next page should be inserted *after* it.
            insertAt++;

            // The output of this iteration becomes the input for the next one.
            // Delete the previous intermediate file (except the original target).
            if (currentTarget != targetPath && File.Exists(currentTarget))
            {
                try { File.Delete(currentTarget); } catch { /* ignore cleanup errors */ }
            }
            currentTarget = tempFile;
        }

        // Move the final temporary file to the requested finalPath.
        if (File.Exists(finalPath)) File.Delete(finalPath);
        File.Move(currentTarget, finalPath);

        Console.WriteLine($"Pages 2‑6 from '{sourcePath}' inserted into '{targetPath}' at page 92.");
        Console.WriteLine($"Result saved as '{finalPath}'.");
    }
}
