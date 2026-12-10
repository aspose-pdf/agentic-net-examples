// Concatenate PDFs and Copy to MemoryStream
//
// Demonstrates loading two PDF files via FileStream, merging them with
// Aspose.Pdf.Facades.PdfFileEditor, and copying the resulting PDF into a MemoryStream for further
// processing.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath1 = "first.pdf";
        const string pdfPath2 = "second.pdf";

        // Verify input files exist
        if (!File.Exists(pdfPath1) || !File.Exists(pdfPath2))
        {
            Console.Error.WriteLine("One or both input PDF files were not found.");
            return;
        }

        // Open the source PDFs via FileStream inside using blocks for deterministic disposal
        using (FileStream fs1 = new FileStream(pdfPath1, FileMode.Open, FileAccess.Read))
        using (FileStream fs2 = new FileStream(pdfPath2, FileMode.Open, FileAccess.Read))
        {
            // Prepare a temporary MemoryStream that will receive the concatenated PDF
            using (MemoryStream tempOutput = new MemoryStream())
            {
                // PdfFileEditor does NOT implement IDisposable; instantiate without using
                PdfFileEditor editor = new PdfFileEditor();

                // Concatenate the two input streams into the temporary output stream
                editor.Concatenate(new Stream[] { fs1, fs2 }, tempOutput);

                // Reset the position of the temporary stream before reading from it
                tempOutput.Position = 0;

                // Copy the concatenated PDF into a new MemoryStream for further processing
                MemoryStream resultStream = new MemoryStream();
                tempOutput.CopyTo(resultStream);
                resultStream.Position = 0; // Ready for downstream consumers

                // Example placeholder: further processing can be done with resultStream here
                Console.WriteLine("Successfully concatenated PDFs and copied to MemoryStream.");
            }
        }
    }
}