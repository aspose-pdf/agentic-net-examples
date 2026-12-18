// Import FreeText Annotation with Callout from XFDF
//
// Demonstrates how to import a FreeText annotation that includes a callout line from an XFDF string
// into a PDF document using Aspose.Pdf and then save the annotated PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "annotated_output.pdf";

        // Ensure the input PDF exists; create a minimal placeholder if it does not.
        if (!File.Exists(inputPdfPath))
        {
            using var placeholder = new Document();
            placeholder.Pages.Add();
            placeholder.Save(inputPdfPath);
        }

        string xfdfContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<xfdf xmlns=""http://ns.adobe.com/xfdf/"" xml:space=""preserve"">
  <annots>
    <freeText
      page=""0""
      rect=""100,500,300,550""
      contents=""Sample free text annotation""
      calloutLine=""150,525,200,525,250,525""
      color=""255,255,0""
      opacity=""0.5""
      borderStyle=""S,S,2""
      flags=""Print,ReadOnly""
      name=""FreeText1""/>
  </annots>
</xfdf>";

        // Write XFDF to a temporary file because Aspose.Pdf works with file paths.
        string tempXfdfPath = Path.Combine(Path.GetTempPath(), "temp_annotations.xfdf");
        File.WriteAllText(tempXfdfPath, xfdfContent);

        // Load the PDF and import the annotations.
        using (Document doc = new Document(inputPdfPath))
        {
            doc.ImportAnnotationsFromXfdf(tempXfdfPath);
            doc.Save(outputPdfPath);
        }

        // Clean up the temporary XFDF file.
        if (File.Exists(tempXfdfPath))
        {
            File.Delete(tempXfdfPath);
        }

        Console.WriteLine($"Annotations imported and saved to '{outputPdfPath}'.");
    }
}
