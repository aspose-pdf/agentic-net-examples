// Import XFDF Annotations into PDF using PdfAnnotationEditor
//
// Shows how to load a PDF, write XFDF annotation data to a temporary file, import those annotations
// with PdfAnnotationEditor, and save the updated PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths for input PDF, output PDF and temporary XFDF file
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string tempXfdfPath = "temp_annotations.xfdf";

        // Example XFDF content – replace with actual XFDF data as needed
        string xfdfContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<xfdf xmlns=""http://ns.adobe.com/xfdf/"" xml:space=""preserve"">
  <annots>
    <highlight page=""1"" color=""255 255 0"" />
  </annots>
</xfdf>";

        // Ensure the input PDF exists
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        // Write XFDF content to a temporary file because PdfAnnotationEditor.ImportAnnotations expects file paths
        File.WriteAllText(tempXfdfPath, xfdfContent, Encoding.UTF8);

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Create the annotation editor (does NOT implement IDisposable, so no using)
            PdfAnnotationEditor annotEditor = new PdfAnnotationEditor();

            // Bind the loaded PDF document to the editor
            annotEditor.BindPdf(pdfDoc);

            // Import annotations from the temporary XFDF file (method expects string[])
            annotEditor.ImportAnnotations(new string[] { tempXfdfPath });

            // Save the modified PDF with the imported annotations
            annotEditor.Save(outputPdfPath);
        }

        // Clean up the temporary XFDF file
        if (File.Exists(tempXfdfPath))
        {
            try { File.Delete(tempXfdfPath); } catch { /* ignore cleanup errors */ }
        }

        Console.WriteLine($"PDF saved with imported annotations to '{outputPdfPath}'.");
    }
}