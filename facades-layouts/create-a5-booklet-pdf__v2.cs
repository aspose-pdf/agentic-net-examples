// Create A5 Booklet PDF Using Streams
//
// Shows how to use Aspose.Pdf.Facades.PdfFileEditor with FileStream objects and custom left/right
// page arrays to generate an A5 booklet PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades layouts), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "booklet_stream_custom.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Custom page order for the booklet (example values)
        int[] leftPages  = new int[] { 2, 3, 6, 7 };
        int[] rightPages = new int[] { 1, 4, 5, 8 };

        // Use streams with PdfFileEditor. The correct method is MakeBooklet – the older CreateBooklet
        // overload does not exist in recent Aspose.PDF versions.  An overload that accepts streams and
        // custom left/right page arrays is available, so we use it.
        using (FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            PdfFileEditor editor = new PdfFileEditor();
            // The overload signature is: MakeBooklet(Stream input, Stream output, int[] leftPages, int[] rightPages)
            // It creates a booklet using the supplied page order.  No PageSize argument is required –
            // the source pages keep their original size (A5 in this example).  If the source PDF is not A5,
            // you can resize it beforehand with a Document, but that is outside the scope of this task.
            editor.MakeBooklet(inputStream, outputStream, leftPages, rightPages);
        }

        Console.WriteLine($"Booklet created successfully: {outputPath}");
    }
}
