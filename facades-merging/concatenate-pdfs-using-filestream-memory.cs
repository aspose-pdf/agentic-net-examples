// Concatenate Two PDFs into a MemoryStream
//
// Demonstrates opening two PDF files with FileStream, merging them using
// Aspose.Pdf.Facades.PdfFileEditor, and returning the combined document as a MemoryStream.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class PdfConcatenator
{
    /// <summary>
    /// Opens two PDF files via FileStream, concatenates them using PdfFileEditor,
    /// and returns the resulting PDF as a MemoryStream.
    /// </summary>
    /// <param name="firstPdfPath">Path to the first PDF file.</param>
    /// <param name="secondPdfPath">Path to the second PDF file.</param>
    /// <returns>MemoryStream containing the concatenated PDF.</returns>
    public static MemoryStream ConcatenateToMemory(string firstPdfPath, string secondPdfPath)
    {
        // Validate input files
        if (!File.Exists(firstPdfPath))
            throw new FileNotFoundException($"File not found: {firstPdfPath}");
        if (!File.Exists(secondPdfPath))
            throw new FileNotFoundException($"File not found: {secondPdfPath}");

        // Output stream that will hold the concatenated PDF
        MemoryStream resultStream = new MemoryStream();

        // Open source PDFs in read‑only FileStreams
        using (FileStream fs1 = new FileStream(firstPdfPath, FileMode.Open, FileAccess.Read))
        using (FileStream fs2 = new FileStream(secondPdfPath, FileMode.Open, FileAccess.Read))
        {
            // PdfFileEditor does NOT implement IDisposable – do NOT wrap it in a using block
            PdfFileEditor editor = new PdfFileEditor();

            // Concatenate the two streams into the result stream.
            // The overload accepts an array of input streams and a single output stream.
            editor.Concatenate(new Stream[] { fs1, fs2 }, resultStream);
        }

        // Reset position so the caller can read from the beginning
        resultStream.Position = 0;
        return resultStream;
    }

    // Example usage
    static void Main()
    {
        const string pdfA = "first.pdf";
        const string pdfB = "second.pdf";

        try
        {
            using (MemoryStream concatenated = ConcatenateToMemory(pdfA, pdfB))
            {
                // The MemoryStream now contains the merged PDF.
                // For demonstration, write it to a file.
                const string outputPath = "merged.pdf";
                using (FileStream fileOut = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    concatenated.CopyTo(fileOut);
                }

                Console.WriteLine($"Merged PDF saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}