// Create Uniform Content Scaling Parameters with 15% Margins
//
// Demonstrates how to instantiate a ContentsResizeParameters object with 15% margins for uniform
// scaling of PDF page contents using Aspose.Pdf.Facades.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Create a ContentsResizeParameters instance for uniform scaling using 15% margins
        PdfFileEditor.ContentsResizeParameters resizeParams =
            PdfFileEditor.ContentsResizeParameters.MarginsPercent(15, 15, 15, 15);

        // The resizeParams object can now be used with PdfFileEditor.ResizeContents(...)
        // Example (commented out):
        // PdfFileEditor editor = new PdfFileEditor();
        // editor.BindPdf("input.pdf");
        // editor.ResizeContents(resizeParams);
        // editor.Save("output.pdf");
    }
}
