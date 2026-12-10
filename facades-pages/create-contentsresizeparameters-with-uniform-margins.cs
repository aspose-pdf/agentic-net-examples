// Create ContentsResizeParameters with Uniform Margins
//
// Demonstrates how to instantiate a ContentsResizeParameters object with absolute margins of five
// points on all sides, ready for use with PdfFileEditor to resize page contents.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Create a ContentsResizeParameters instance with absolute margins of 5 points on all sides
        var resizeParams = PdfFileEditor.ContentsResizeParameters.Margins(5, 5, 5, 5);

        // Example usage with PdfFileEditor (optional)
        // PdfFileEditor editor = new PdfFileEditor();
        // editor.ResizeContents("input.pdf", "output.pdf", resizeParams);
    }
}